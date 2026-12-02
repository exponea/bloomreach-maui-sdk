using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ExampleApp
{
    public sealed class CustomerTokenStorage
    {
        private static readonly CustomerTokenStorage instance = new CustomerTokenStorage();
        static CustomerTokenStorage()
        {

        }
        public static CustomerTokenStorage INSTANCE
        {
            get
            {
                return instance;
            }
        }

        private readonly HttpMessageHandler? httpHandler;
        private readonly object stateLock = new object();
        private string? host;
        private string? projectToken;
        private string? publicKey;
        private IDictionary<string, string>? customerIds;
        private string? tokenCache;
        private long lastTokenRequestTime;
        // Changes with every configuration, so a token that was loading for the previous customer isn't cached.
        private int configurationVersion;

        internal CustomerTokenStorage(HttpMessageHandler? httpHandler = null)
        {
            this.httpHandler = httpHandler;
        }

        /// <summary>
        /// Sets everything the token request needs, replacing the previous configuration (null clears a value),
        /// and drops the cached token.
        /// </summary>
        public void Configure(
            string? host,
            string? projectToken,
            string? publicKey,
            IDictionary<string, string>? customerIds
        )
        {
            lock (stateLock)
            {
                this.host = host;
                this.projectToken = projectToken;
                this.publicKey = publicKey;
                SetCustomerIdsLocked(customerIds);
            }
        }

        /// <summary>
        /// Sets the customer the token is requested for, e.g. when a customer is identified, and drops the cached token.
        /// </summary>
        public void SetCustomerIds(IDictionary<string, string>? customerIds)
        {
            lock (stateLock)
            {
                SetCustomerIdsLocked(customerIds);
            }
        }

        private void SetCustomerIdsLocked(IDictionary<string, string>? customerIds)
        {
            this.customerIds = customerIds == null ? null : new Dictionary<string, string>(customerIds);
            tokenCache = null;
            lastTokenRequestTime = 0;
            configurationVersion++;
        }

        public string? RetrieveJwtToken()
        {
            int version;
            string? requestHost, requestProjectToken, requestPublicKey;
            IDictionary<string, string>? requestCustomerIds;
            lock (stateLock)
            {
                long now = DateTime.Now.Ticks / TimeSpan.TicksPerSecond;
                long timeDiffMinutes = Math.Abs(now - lastTokenRequestTime) / 60;
                if (timeDiffMinutes < 5)
                {
                    // allows request for token once per 5 minutes, doesn't care if cache is NULL
                    return tokenCache;
                }
                lastTokenRequestTime = now;
                if (tokenCache != null)
                {
                    // return cached value
                    return tokenCache;
                }
                version = configurationVersion;
                requestHost = host;
                requestProjectToken = projectToken;
                requestPublicKey = publicKey;
                requestCustomerIds = customerIds;
            }
            // loads outside the lock, so configuring a new customer doesn't wait for the request
            var token = LoadJwtTokenAsync(requestHost, requestProjectToken, requestPublicKey, requestCustomerIds);
            lock (stateLock)
            {
                if (version != configurationVersion)
                {
                    // the customer changed while loading; the next call requests a token for the new one
                    return null;
                }
                tokenCache = token;
                return tokenCache;
            }
        }

        private string? LoadJwtTokenAsync(
            string? host,
            string? projectToken,
            string? publicKey,
            IDictionary<string, string>? customerIds
        )
        {
            if (
                host == null
                || projectToken == null
                || publicKey == null
                || customerIds == null
                || customerIds.Count == 0
                )
            {
                Console.WriteLine("CustomerTokenStorage not configured yet");
                return null;
            }
            var client = httpHandler == null ? new HttpClient() : new HttpClient(httpHandler, disposeHandler: false);
            client.BaseAddress = new Uri(host);
            var content = new StringContent(JsonConvert.SerializeObject(new
            {
                project_id = projectToken,
                kid = publicKey,
                sub = customerIds
            }), Encoding.UTF8, "application/json");
            Task<HttpResponseMessage> call = client.PostAsync("/webxp/exampleapp/customertokens", content);
            call.Wait();
            HttpResponseMessage response = call.Result;
            int statusCode = (int)response.StatusCode;
            if (statusCode == 404)
            {
                Console.WriteLine("BE has no token retrieval endpoint");
                return null;
            }
            if (statusCode >= 300 && statusCode < 599)
            {
                Console.WriteLine("Example token receiver returns " + statusCode);
                return null;
            }
            Task<string> responseTask = response.Content.ReadAsStringAsync();
            responseTask.Wait();
            string responseJson = responseTask.Result;
            TokenResponse? responseData = JsonConvert.DeserializeObject<TokenResponse>(responseJson);
            if (responseData == null || responseData.customer_token == null)
            {
                Console.WriteLine("Example token received NULL");
                return null;
            }
            Console.WriteLine("Example token received " + responseData.customer_token);
            return responseData.customer_token;
        }

        public class TokenResponse
        {
            public string? customer_token;
        }
    }
}

package com.bloomreach.sdk.maui.android

import androidx.test.core.app.ApplicationProvider
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.CustomerIdentity
import com.exponea.sdk.models.ExponeaConfiguration
import com.exponea.sdk.models.SdkAuthError
import com.exponea.sdk.models.SdkAuthErrorCode
import com.exponea.sdk.models.StreamConfig
import com.google.gson.Gson
import com.google.gson.reflect.TypeToken
import io.mockk.Runs
import io.mockk.every
import io.mockk.just
import io.mockk.mockkObject
import io.mockk.slot
import io.mockk.unmockkAll
import io.mockk.verify
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner

@RunWith(RobolectricTestRunner::class)
internal class SdkAuthApiTests {

    private lateinit var instance: BloomreachSdkAndroid

    @Before
    fun beforeTest() {
        mockkObject(Exponea)
        every { Exponea.init(any(), any(), any()) } just Runs
        every { Exponea.isInitialized } returns true
        every { Exponea.identifyCustomer(customerIdentity = any(), properties = any()) } just Runs
        every { Exponea.setSdkAuthToken(any()) } just Runs
        Exponea.sdkAuthCallback = null
        instance = BloomreachSdkAndroid(ApplicationProvider.getApplicationContext())
    }

    @After
    fun afterTest() {
        Exponea.sdkAuthCallback = null
        unmockkAll()
    }

    @Test
    fun Configure_Stream() {
        val config = slot<ExponeaConfiguration>()
        every { Exponea.init(any(), capture(config), any()) } just Runs
        val result = instance.invokeMethod(
            "Configure",
            """{"streamId":"stream-1","baseUrl":"https://stream.example.com","projectToken":"","authorization":""}"""
        )
        assertTrue(result.success)
        val integration = config.captured.integrationConfig as StreamConfig
        assertEquals("stream-1", integration.streamId)
        assertEquals("https://stream.example.com", integration.baseUrl)
    }

    @Test
    fun IdentifyCustomer_WithSdkAuthToken() {
        val result = instance.invokeMethod(
            "IdentifyCustomer",
            """{"customerIds":{"registered":"john"},"properties":{},"sdkAuthToken":"jwt-1"}"""
        )
        assertTrue(result.success)
        verify {
            Exponea.identifyCustomer(
                match<CustomerIdentity> {
                    it.customerIds == mapOf("registered" to "john") &&
                        it.sdkAuthToken == "jwt-1"
                },
                any()
            )
        }
    }

    @Test
    fun SetSdkAuthToken() {
        val result = instance.invokeMethod("SetSdkAuthToken", "jwt-2")
        assertTrue(result.success)
        verify { Exponea.setSdkAuthToken("jwt-2") }
    }

    @Test
    fun SdkAuthErrorCallback_ForwardsErrors() {
        val results = mutableListOf<MethodResult>()
        instance.invokeMethodAsync("SetSdkAuthErrorCallback", null) { results.add(it) }
        Exponea.sdkAuthCallback!!.onAuthFailure(
            SdkAuthError(
                SdkAuthErrorCode.TOKEN_EXPIRED,
                mapOf(
                    "registered" to "john",
                    "cookie" to null
                )
            )
        )
        assertEquals(1, results.size)
        val payload: Map<String, Any> = Gson().fromJson(
            results[0].data,
            object : TypeToken<Map<String, Any>>() {}.type
        )
        assertEquals("TOKEN_EXPIRED", payload["errorCode"])
        assertEquals(mapOf("registered" to "john"), payload["customerIds"])
        assertTrue(instance.invokeMethod("RemoveSdkAuthErrorCallback", null).success)
        assertNull(Exponea.sdkAuthCallback)
    }
}

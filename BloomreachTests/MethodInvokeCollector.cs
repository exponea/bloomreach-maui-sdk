using Bloomreach;

namespace BloomreachTests;

public class MethodInvokeCollector : IMethodChannelConsumerPlatformSpecific
{
    private struct MethodInvoke
    {
        public readonly string MethodName;
        public readonly string? InputData;

        public MethodInvoke(string methodName, string? inputData)
        {
            this.MethodName = methodName;
            this.InputData = inputData;
        }
    }

    /**
     * Simple wrapper for MethodMauiResult, used only for Testing purpose.
     * Main reason is to contain an exception for next `_methodResults` searching.
     */
    private class MethodMauiResultWithError : MethodMauiResult
    {
        public MethodMauiResultWithError(bool success, string? data, Exception error) : base(success, data, error.Message)
        {
            this.Exception = error;
        }

        public Exception Exception { get; set; }
    }

    /**
     * Simple wrapper for MethodMauiResultForView, used only for Testing purpose.
     * Main reason is to contain an exception for next `_uiMethodResults` searching.
     */
    private class MethodMauiResultForViewWithError : MethodMauiResultForView
    {
        public MethodMauiResultForViewWithError(bool success, IView? data, Exception error) : base(success, data, error.Message)
        {
            this.Exception = error;
        }

        public Exception Exception { get; set; }
    }

    private readonly List<MethodInvoke> _invokedMethods = new();
    private readonly Dictionary<string, MethodMauiResult?> _methodResults = new();
    private readonly Dictionary<string, MethodMauiResultForView?> _uiMethodResults = new();
    public MethodMauiResult? DefaultMethodResult { get; set; }
    public MethodMauiResultForView? DefaultMethodResultForView { get; set; }

    public MethodMauiResult InvokeMethod(string method, string? data)
    {
        _invokedMethods.Add(new MethodInvoke(method, data));
        return FindMethodResultForMethod(method);
    }

    public MethodMauiResultForView InvokeUiMethod(string method, string? data)
    {
        _invokedMethods.Add(new MethodInvoke(method, data));
        return FindMethodResultForUiMethod(method);
    }


    public MethodMauiResultForView InvokeInvokeMethodForUIWithMethod(string method, string? data, Action<MethodMauiResult, Exception?> action)
    {
        _invokedMethods.Add(new MethodInvoke(method, data));
        Task.Run(() =>
        {
            MethodMauiResult result;
            Exception? exception = null;
            try
            {
                result = FindMethodResultForMethod(method);
            }
            catch (Exception e)
            {
                exception = e;
                result = new MethodMauiResult(false, "", $"Registered result for {method} failed");
            }
            action.Invoke(result, exception);
        });
        return FindMethodResultForUiMethod(method);
    }

    // Last async action per method, so tests can emit further native updates (e.g. repeated callbacks).
    private readonly Dictionary<string, Action<MethodMauiResult, Exception?>> _asyncActions = new();

    // Every async registration in call order with the input it was made with, for methods registered more than once
    // (several segmentation callbacks, repeated push callbacks).
    private sealed record AsyncRegistration(string Method, string? Input, Action<MethodMauiResult, Exception?> Action);
    private readonly List<AsyncRegistration> _asyncRegistrations = new();

    public int GetInvokedMethodsCount(string method) => _invokedMethods.Count(invoke => invoke.MethodName == method);

    public void EmitAsyncResult(string method, string? data)
    {
        Assert.That(_asyncActions.ContainsKey(method), "No async action registered for " + method);
        _asyncActions[method].Invoke(new MethodMauiResult(true, data, ""), null);
    }

    /// <summary>
    /// Emits a native result to every registration of <paramref name="method"/> whose input satisfies
    /// <paramref name="inputMatches"/>, e.g. the one made for a particular callback id.
    /// </summary>
    public void EmitAsyncResult(string method, string? data, Func<string?, bool> inputMatches)
    {
        var targets = _asyncRegistrations.Where(r => r.Method == method && inputMatches(r.Input)).ToList();
        Assert.That(targets, Is.Not.Empty, "No async action registered for " + method + " with a matching input");
        foreach (var target in targets)
        {
            target.Action.Invoke(new MethodMauiResult(true, data, ""), null);
        }
    }

    /// <summary>Inputs of every call of the method, in call order.</summary>
    public IList<string?> FindMethodInputs(string methodName) =>
        _invokedMethods.Where(invoke => invoke.MethodName == methodName).Select(invoke => invoke.InputData).ToList();

    public void InvokeMethodAsync(string method, string? data, Action<MethodMauiResult, Exception?> action)
    {
        _invokedMethods.Add(new MethodInvoke(method, data));
        _asyncActions[method] = action;
        _asyncRegistrations.Add(new AsyncRegistration(method, data, action));
        Task.Run(() =>
        {
            MethodMauiResult result;
            Exception? exception = null;
            try
            {
                result = FindMethodResultForMethod(method);
            }
            catch (Exception e)
            {
                exception = e;
                result = new MethodMauiResult(false, "", $"Registered result for {method} failed");
            }
            action.Invoke(result, exception);
        });
    }

    public MethodMauiResultForView InvokeAsyncMethodForUIWithMethod(string method, string? data, Action<MethodMauiResult, Exception?> action)
    {
        _invokedMethods.Add(new MethodInvoke(method, data));
        _asyncActions[method] = action;
        _asyncRegistrations.Add(new AsyncRegistration(method, data, action));
        Task.Run(() =>
        {
            MethodMauiResult result;
            Exception? exception = null;
            try
            {
                result = FindMethodResultForMethod(method);
            }
            catch (Exception e)
            {
                exception = e;
                result = new MethodMauiResult(false, "", $"Registered result for {method} failed");
            }
            action.Invoke(result, exception);
        });
        return FindMethodResultForUiMethod(method);
    }

    private MethodMauiResultForView FindMethodResultForUiMethod(string method)
    {
        var result = _uiMethodResults.GetValueOrDefault(method, null)
                     ?? DefaultMethodResultForView
                     ?? new MethodMauiResultForView(false, null, $"Registered result for {method} not found");
        if (result is MethodMauiResultForViewWithError { Exception: not null } resultWithError)
        {
            throw resultWithError.Exception;
        }
        return result;
    }

    private MethodMauiResult FindMethodResultForMethod(string method)
    {
        var result = _methodResults.GetValueOrDefault(method, null)
                     ?? DefaultMethodResult
                     ?? new MethodMauiResult(false, "", $"Registered result for {method} not found");
        if (result is MethodMauiResultWithError { Exception: not null } resultWithError)
        {
            throw resultWithError.Exception;
        }
        return result;
    }

    public void Clear()
    {
        _invokedMethods.Clear();
        _methodResults.Clear();
        _uiMethodResults.Clear();
        _asyncActions.Clear();
        _asyncRegistrations.Clear();
    }

    public void VerifyMethodCalled(
        string methodName,
        int calledExactly = -1,
        int calledAtLeast = 1,
        int calledAtMost = -1)
    {
        var calledTimes = _invokedMethods.FindAll(invoke => invoke.MethodName == methodName).Count;
        if (calledExactly >= 0)
        {
            Assert.That(
                calledTimes,
                Is.EqualTo(calledExactly),
                "Method " + methodName + " is called " + calledTimes + " times, but expected to be called " + calledExactly + " times"
            );
        }
        if (calledAtLeast >= 0)
        {
            Assert.That(
                calledAtLeast,
                Is.LessThanOrEqualTo(calledTimes),
                "Method " + methodName + " is called " + calledTimes + " times, but expected to be called more than " + calledAtLeast + " times"
            );
        }
        if (calledAtMost >= 0)
        {
            Assert.That(
                calledAtMost,
                Is.GreaterThanOrEqualTo(calledTimes),
                "Method " + methodName + " is called " + calledTimes + " times, but expected to be called less than " + calledAtMost + " times"
            );
        }
    }

    public string? FindMethodInput(string methodName)
    {
        List<MethodInvoke> methodInvokes = _invokedMethods.FindAll(invoke => invoke.MethodName == methodName);
        Assert.That(
            methodInvokes.Count,
            Is.GreaterThan(0),
            "Method " + methodName + " has not been called at all"
        );
        return methodInvokes.First().InputData;
    }

    public void VerifyMethodInput(
        string methodName,
        string? equalsTo)
    {
        List<MethodInvoke> methodInvokes = _invokedMethods.FindAll(invoke => invoke.MethodName == methodName);
        Assert.That(
            methodInvokes.Count,
            Is.GreaterThan(0),
            "Method " + methodName + " has not been called at all"
        );
        var inputMatched = methodInvokes.Any(invoke => invoke.InputData == equalsTo);
        if (inputMatched)
        {
            // ok
            return;
        }
        // Failure, but for single method call we can write more details
        if (methodInvokes.Count == 1)
        {
            Assert.That(
                methodInvokes[0].InputData,
                Is.EqualTo(equalsTo),
                "Method " + methodName + " input mis-matched"
            );
            return;
        }
        Assert.That(
            methodInvokes.Any(invoke => invoke.InputData == equalsTo),
            "Method " + methodName + " was called " + methodInvokes.Count + " times but no input matched"
        );
    }

    public void RegisterSuccessMethodResult(string methodName, string? response)
    {
        _methodResults[methodName] = new MethodMauiResult(
            true, response, ""
        );
    }

    public void RegisterFailureMethodResult(string methodName, string error)
    {
        _methodResults[methodName] = new MethodMauiResult(
            false, null, error
        );
    }

    public void RegisterFailureMethodResult(string methodName, Exception error)
    {
        _methodResults[methodName] = new MethodMauiResultWithError(
            false, null, error
        );
    }

    public void RegisterSuccessUiMethodResult(string methodName, object? response)
    {
        _uiMethodResults[methodName] = new MethodMauiResultForView(
            true, response, ""
        );
    }

    public void RegisterFailureUiMethodResult(string methodName, string error)
    {
        _uiMethodResults[methodName] = new MethodMauiResultForView(
            false, null, error
        );
    }

    public void RegisterFailureUiMethodResult(string methodName, Exception error)
    {
        _uiMethodResults[methodName] = new MethodMauiResultForViewWithError(
            false, null, error
        );
    }

    public void RegisterDefaultMethodResult(MethodMauiResult defaultResult)
    {
        this.DefaultMethodResult = defaultResult;
    }
}

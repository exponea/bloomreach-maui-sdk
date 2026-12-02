using Bloomreach;
using Bloomreach.View;
using BloomreachTests.Utils;
using Newtonsoft.Json.Linq;

namespace BloomreachTests;

public class ContentBlocksTests
{

    private readonly MethodInvokeCollector _methodCollector = new MethodInvokeCollector();

    [SetUp]
    public void Setup()
    {
        _methodCollector.RegisterDefaultMethodResult(new MethodMauiResult(
            success: true,
            data: "",
            error: ""
        ));
        BloomreachSDK.Instance = new BloomreachSdkMock(_methodCollector);
    }

    [TearDown]
    public void TearDown()
    {
        _methodCollector.Clear();
    }

    private static InAppContentBlock CreateMock()
    {
        return new InAppContentBlock
        {
            Id = "abc123",
            Name = "Test CB",
            DateFilter = new InAppContentBlockDateFilter
            {
                Enabled = true,
                FromDate = 100,
                ToDate = 200
            },
            Frequency = InAppContentBlockFrequency.Always,
            Priority = 100,
            ConsentCategoryTracking = "Other",
            Content = new Dictionary<string, object> { ["html"] = "<html><body>Minimal</body></html>" },
            Placeholders = new List<string> { "placeholder1", "placeholder2" },
            Status = InAppContentBlockStatus.Ok,
            TtlSeconds = 2000,
            HasTrackingConsent = true,
            VariantId = 10,
            VariantName = "Variant A",
            ContentType = InAppContentBlockContentType.Html,
            IsContentPersonalized = true
        };
    }

    private IList<JObject> CreatePlaceholderViews(params InAppContentBlockPlaceholder[] placeholders)
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new object());
        foreach (var placeholder in placeholders)
        {
            placeholder.CreateNativeView(_ => { });
        }
        return _methodCollector.FindMethodInputs("GetInAppContentBlocksPlaceholder").Select(input => JObject.Parse(input!)).ToList();
    }

    [Test]
    public void In_App_CB_Placeholder_Lets_The_SDK_Handle_Events_Unless_Overridden()
    {
        var inputs = CreatePlaceholderViews(
            new InAppContentBlockPlaceholder("placeholder1"),
            new InAppContentBlockPlaceholder("placeholder1", new InAppContentBlockCallback()),
            new InAppContentBlockPlaceholder("placeholder1", new InAppContentBlockCallback(overrideDefaultBehavior: true))
        );
        Assert.That(inputs.Select(input => (bool?)input["invokeDefault"]), Is.EqualTo(new bool?[] { true, true, false }));
    }

    [Test]
    public void In_App_CB_Placeholder_Sends_Its_Id_To_The_Bridge()
    {
        var inputs = CreatePlaceholderViews(
            new InAppContentBlockPlaceholder("example_top"),
            new InAppContentBlockPlaceholder("example_list", new InAppContentBlockCallback())
        );
        Assert.That(inputs.Select(input => (string?)input["placeholderId"]), Is.EqualTo(new[] { "example_top", "example_list" }));
    }

    [Test]
    public void In_App_CB_onHeightUpdate()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onHeightUpdate"));
        var nativeActionMethod = "";
        var nativeActionHeightUpdate = "";
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativeActionHeightUpdate = nativeActionResult.HeightUpdate;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onHeightUpdate")
        );
        Assert.That(
            nativeActionHeightUpdate,
            Is.EqualTo("20")
        );
    }

    [Test]
    public void In_App_CB_onMessageShown()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onMessageShown"));
        var nativeActionMethod = "";
        var nativePlaceholderId = "";
        InAppContentBlock? nativeContentBlock = null;
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativePlaceholderId = nativeActionResult.PlaceholderId;
            nativeContentBlock = nativeActionResult.ContentBlock;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onMessageShown")
        );
        Assert.That(
            nativePlaceholderId,
            Is.EqualTo("placeholder1")
        );
        Assert.That(
            nativeContentBlock,
            Is.Not.Null
        );
        Assert.That(
            nativeContentBlock?.Id,
            Is.EqualTo("abc123")
        );
    }

    [Test]
    public void In_App_CB_onNoMessageFound()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onNoMessageFound"));
        var nativeActionMethod = "";
        var nativePlaceholderId = "";
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativePlaceholderId = nativeActionResult.PlaceholderId;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onNoMessageFound")
        );
        Assert.That(
            nativePlaceholderId,
            Is.EqualTo("placeholder1")
        );
    }

    [Test]
    public void In_App_CB_onError()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onError"));
        var nativeActionMethod = "";
        var nativePlaceholderId = "";
        InAppContentBlock? nativeContentBlock = null;
        var nativeErrorMessage = "";
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativePlaceholderId = nativeActionResult.PlaceholderId;
            nativeContentBlock = nativeActionResult.ContentBlock;
            nativeErrorMessage = nativeActionResult.ErrorMessage;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onError")
        );
        Assert.That(
            nativePlaceholderId,
            Is.EqualTo("placeholder1")
        );
        Assert.That(
            nativeContentBlock,
            Is.Not.Null
        );
        Assert.That(
            nativeContentBlock?.Id,
            Is.EqualTo("abc123")
        );
        Assert.That(
            nativeErrorMessage,
            Is.EqualTo("Error occurs")
        );
    }

    [Test]
    public void In_App_CB_onCloseClicked()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onCloseClicked"));
        var nativeActionMethod = "";
        var nativePlaceholderId = "";
        InAppContentBlock? nativeContentBlock = null;
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativePlaceholderId = nativeActionResult.PlaceholderId;
            nativeContentBlock = nativeActionResult.ContentBlock;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onCloseClicked")
        );
        Assert.That(
            nativePlaceholderId,
            Is.EqualTo("placeholder1")
        );
        Assert.That(
            nativeContentBlock,
            Is.Not.Null
        );
        Assert.That(
            nativeContentBlock?.Id,
            Is.EqualTo("abc123")
        );
    }

    [Test]
    public void In_App_CB_onActionClicked()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onActionClicked"));
        var nativeActionMethod = "";
        var nativePlaceholderId = "";
        InAppContentBlock? nativeContentBlock = null;
        InAppContentBlockAction? nativeAction = null;
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativePlaceholderId = nativeActionResult.PlaceholderId;
            nativeContentBlock = nativeActionResult.ContentBlock;
            nativeAction = nativeActionResult.Action;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onActionClicked")
        );
        Assert.That(
            nativePlaceholderId,
            Is.EqualTo("placeholder1")
        );
        Assert.That(
            nativeContentBlock,
            Is.Not.Null
        );
        Assert.That(
            nativeContentBlock?.Id,
            Is.EqualTo("abc123")
        );
        Assert.That(
            nativeAction,
            Is.Not.Null
        );
        Assert.That(
            nativeAction?.Url,
            Is.EqualTo("https://google.com")
        );
    }

    [Test]
    public void In_App_CB_onContentReady()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksPlaceholder", new InAppContentBlockPlaceholder("placeholder1"));
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksPlaceholder", TestUtils.ReadFile("In_App_CB_onContentReady"));
        var nativeActionMethod = "";
        var nativeContentReadyUpdate = false;
        var v = BloomreachSDK.GetInAppContentBlocksPlaceholder("placeholder1", true, (nativeActionResult) =>
        {
            nativeActionMethod = nativeActionResult.MethodName;
            nativeContentReadyUpdate = nativeActionResult.ContentReadyUpdate ?? false;
        });
        Thread.Sleep(new TimeSpan(0, 0, 1));
        Assert.That(
            nativeActionMethod,
            Is.EqualTo("onContentReady")
        );
        Assert.That(
            nativeContentReadyUpdate,
            Is.True
        );
    }

    [Test]
    public void In_App_CB_Track_Action_Click()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        var action = new InAppContentBlockAction
        {
            Name = "Action name",
            Url = "https://google.com",
            Type = InAppContentBlockActionType.Browser
        };
        BloomreachSDK.TrackInAppContentBlockClick(placeholderId, action, contentBlock);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockClick");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockClick");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockClick", TestUtils.ReadFile("TrackInAppContentBlockClick"));
    }

    [Test]
    public void In_App_CB_Track_Action_Click_WithoutTrackingConsent()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        var action = new InAppContentBlockAction
        {
            Name = "Action name",
            Url = "https://google.com",
            Type = InAppContentBlockActionType.Browser
        };
        BloomreachSDK.TrackInAppContentBlockClickWithoutTrackingConsent(placeholderId, action, contentBlock);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockClickWithoutTrackingConsent");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockClickWithoutTrackingConsent");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockClickWithoutTrackingConsent", TestUtils.ReadFile("TrackInAppContentBlockClick"));
    }

    [Test]
    public void In_App_CB_Track_Error()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        var errorMessage = "Something went wrong";
        BloomreachSDK.TrackInAppContentBlockError(placeholderId, contentBlock, errorMessage);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockError");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockError");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockError", TestUtils.ReadFile("TrackInAppContentBlockError"));
    }

    [Test]
    public void In_App_CB_Track_Error_WithoutTrackingConsent()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        var errorMessage = "Something went wrong";
        BloomreachSDK.TrackInAppContentBlockErrorWithoutTrackingConsent(placeholderId, contentBlock, errorMessage);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockErrorWithoutTrackingConsent");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockErrorWithoutTrackingConsent");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockErrorWithoutTrackingConsent", TestUtils.ReadFile("TrackInAppContentBlockError"));
    }

    [Test]
    public void In_App_CB_Track_Error_Requires_Content_Block()
    {
        // like the native SDKs, error tracking needs the content block; a nullable parameter let callers omit it
        foreach (var name in new[]
                 {
                     nameof(BloomreachSDK.TrackInAppContentBlockError),
                     nameof(BloomreachSDK.TrackInAppContentBlockErrorWithoutTrackingConsent)
                 })
        {
            var contentBlock = typeof(BloomreachSDK).GetMethod(name)!.GetParameters()[1];
            Assert.That(contentBlock.ParameterType, Is.EqualTo(typeof(InAppContentBlock)), name);
        }
    }

    [Test]
    public void In_App_CB_Track_Close()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        BloomreachSDK.TrackInAppContentBlockClose(placeholderId, contentBlock);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockClose");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockClose");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockClose", TestUtils.ReadFile("TrackInAppContentBlockClose"));
    }

    [Test]
    public void In_App_CB_Track_Close_WithoutTrackingConsent()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        BloomreachSDK.TrackInAppContentBlockCloseWithoutTrackingConsent(placeholderId, contentBlock);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockCloseWithoutTrackingConsent");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockCloseWithoutTrackingConsent");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockCloseWithoutTrackingConsent", TestUtils.ReadFile("TrackInAppContentBlockClose"));
    }

    [Test]
    public void In_App_CB_Track_Shown()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        BloomreachSDK.TrackInAppContentBlockShown(placeholderId, contentBlock);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockShown");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockShown");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockShown", TestUtils.ReadFile("TrackInAppContentBlockShown"));
    }

    [Test]
    public void In_App_CB_Track_Shown_WithoutTrackingConsent()
    {
        var placeholderId = "placeholder1";
        var contentBlock = CreateMock();
        BloomreachSDK.TrackInAppContentBlockShownWithoutTrackingConsent(placeholderId, contentBlock);
        _methodCollector.VerifyMethodCalled("TrackInAppContentBlockShownWithoutTrackingConsent");
        var methodInput = _methodCollector.FindMethodInput("TrackInAppContentBlockShownWithoutTrackingConsent");
        _methodCollector.VerifyMethodInput("TrackInAppContentBlockShownWithoutTrackingConsent", TestUtils.ReadFile("TrackInAppContentBlockShown"));
    }

}

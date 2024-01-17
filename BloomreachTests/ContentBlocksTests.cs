using BloomreachTests.Utils;
using Bloomreach;
using System.Net.Mime;
using System.Net.NetworkInformation;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using System;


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

    private ContentBlockMessage CreateMock()
    {
        string[] arrayplaceholders = { "example_top" };
        int[] tags = { 12, 3123, 123, 13430234 };
        return new ContentBlockMessage(
            "id",
            "name",
            new DateFilter(true, 1, 1),
            Frequency.always,
            1,
            "html",
            "<html>",
            "consent",
            arrayplaceholders,
            tags,
            new InAppContentBlocksDisplayStatus(DateTime.Now, DateTime.Now),
            new PersonalizedInAppContentBlockResponse(
                "id",
                InAppContentBlocksStatus.doesNotExist,
                1,
                2,
                true,
                "variant name",
                InAppContentBlockContentType.html,
                "html",
                DateTime.Now
            )
        );
    }

    [Test]
    public void CheckTTL()
    {

        var ttlSeenInFuture = DateTime.Now.AddSeconds(10);
        var ttlSeen = DateTime.Now;

        ContentBlockMessage[] blocks = { CreateMock() };
        blocks[0].personalized.ttlSeen = ttlSeen;

        var perzonalized = blocks[0].personalized;
        var savedTags = blocks[0].tags;

        ContentBlockMessage[] messagesNeedToRefresh = { };
        for (int i = 0; i < blocks.Length; i++)
        {
            if (blocks[i].tags == savedTags && DateTime.Now > perzonalized.ttlSeen.AddSeconds(perzonalized.ttlSeconds))
            {
                messagesNeedToRefresh.Append(blocks[i]);
            }
        }

        Assert.That(
            messagesNeedToRefresh,
            Has.Length.EqualTo(0)
        );
    }

    [Test]
    public void Filter()
    {
        var block = CreateMock();
        block.frequency = Frequency.always;
        block.displayState = new InAppContentBlocksDisplayStatus(DateTime.Now, DateTime.Now);

        var alwaysResult = CheckFilter(block);
        Assert.That(
            alwaysResult,
            Is.EqualTo(true)
        );

        block.frequency = Frequency.oncePerVisit;
        block.displayState = new InAppContentBlocksDisplayStatus(null, DateTime.Now);

        var oncePerVisitsResult = CheckFilter(block);
        Assert.That(
            oncePerVisitsResult,
            Is.EqualTo(true)
        );

        block.frequency = Frequency.oncePerVisit;
        block.displayState = new InAppContentBlocksDisplayStatus(DateTime.Now, null);

        var oncePerVisits2Result = CheckFilter(block);
        Assert.That(
            oncePerVisits2Result,
            Is.EqualTo(false)
        );

        block.frequency = Frequency.onlyOnce;
        block.displayState = new InAppContentBlocksDisplayStatus(DateTime.Now, null);

        var onlyOnceResult = CheckFilter(block);
        Assert.That(
            onlyOnceResult,
            Is.EqualTo(false)
        );

        block.frequency = Frequency.untilVisitorInteracts;
        block.displayState = new InAppContentBlocksDisplayStatus(DateTime.Now, null);

        var untilVisitorInteractsResult = CheckFilter(block);
        Assert.That(
            untilVisitorInteractsResult,
            Is.EqualTo(true)
        );


        block.frequency = Frequency.untilVisitorInteracts;
        block.displayState = new InAppContentBlocksDisplayStatus(DateTime.Now, DateTime.Now);

        var untilVisitorInteracts2Result = CheckFilter(block);
        Assert.That(
            untilVisitorInteracts2Result,
            Is.EqualTo(false)
        );
    }

    private bool CheckFilter(ContentBlockMessage message)
    {
        var sessionStart = DateTime.Now.AddMinutes(-10);
        switch (message.frequency) {
            case Frequency.always:
                return true;
            case Frequency.oncePerVisit:
                return message.displayState.displayed == null;
            case Frequency.onlyOnce:
                return message.displayState.displayed < sessionStart;
            case Frequency.untilVisitorInteracts:
                return message.displayState.interacted == null;
            default:
                return false;
        }
    }
}

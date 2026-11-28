package com.bloomreach.sdk.maui.android

import androidx.test.core.app.ApplicationProvider
import com.bloomreach.sdk.maui.android.util.setPersonalizedData
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.DateFilter
import com.exponea.sdk.models.ExponeaConfiguration
import com.exponea.sdk.models.InAppContentBlock
import com.exponea.sdk.models.InAppContentBlockAction
import com.exponea.sdk.models.InAppContentBlockActionType
import com.exponea.sdk.models.InAppContentBlockCallback
import com.exponea.sdk.models.InAppContentBlockPersonalizedData
import com.exponea.sdk.services.inappcontentblock.DefaultInAppContentCallback
import com.exponea.sdk.view.InAppContentBlockPlaceholderView
import io.mockk.Runs
import io.mockk.every
import io.mockk.just
import io.mockk.mockk
import io.mockk.mockkObject
import io.mockk.slot
import io.mockk.unmockkAll
import io.mockk.verify
import java.io.File
import java.nio.charset.StandardCharsets
import org.junit.After
import org.junit.Assert
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner

@RunWith(RobolectricTestRunner::class)
class InAppContentBlockApiTests {

    private lateinit var instance: BloomreachSdkAndroid
    private var contentReadyListener: ((Boolean) -> Unit)? = null

    // Directory that contains JSON files using by iOS, Maui and Android unit tests
    // Json files contain data that are expected while invoking native methods.
    private val mauiTestJsonDir = File("../../BloomreachTests/Jsons")

    @Before
    fun beforeTest() {
        mockkObject(Exponea)
        every { Exponea.anonymize(exponeaProject = any(), projectRouteMap = any()) } just Runs
        every { Exponea.init(any(), any()) } just Runs
        every { Exponea.customerCookie } returns null
        every { Exponea.defaultProperties } returns hashMapOf()
        every { Exponea.defaultProperties = capture(slot()) } just Runs
        every { Exponea.flushMode = capture(slot()) } just Runs
        every { Exponea.flushPeriod = capture(slot()) } just Runs
        every { Exponea.sessionTimeout } returns 0.0
        every { Exponea.sessionTimeout = capture(slot()) } just Runs
        every { Exponea.tokenTrackFrequency } returns
            ExponeaConfiguration.TokenFrequency.ON_TOKEN_CHANGE
        every { Exponea.identifyCustomer(customerIdentity = any(), properties = any()) } just Runs
        every { Exponea.isAutomaticSessionTracking } returns true
        every { Exponea.isAutomaticSessionTracking = capture(slot()) } just Runs
        every { Exponea.isAutoPushNotification } returns true
        every { Exponea.isAutoPushNotification = capture(slot()) } just Runs
        every { Exponea.flushData(any()) } just Runs
        every { Exponea.identifyCustomer(customerIdentity = any(), properties = any()) } just Runs
        every { Exponea.trackInAppMessageClick(any(), any(), any()) } just Runs
        every { Exponea.trackInAppMessageClickWithoutTrackingConsent(any(), any(), any()) } just
            Runs
        every {
            Exponea.trackInAppMessageClose(message = any(), buttonText = any(), interaction = any())
        } just Runs
        every {
            Exponea.trackInAppMessageCloseWithoutTrackingConsent(
                message = any(),
                buttonText = any(),
                interaction = any()
            )
        } just Runs
        val placeholderViewMock = mockk<InAppContentBlockPlaceholderView>()
        var behaviourCallback: InAppContentBlockCallback =
            DefaultInAppContentCallback(ApplicationProvider.getApplicationContext())
        every { placeholderViewMock.behaviourCallback = any() } answers {
            behaviourCallback = firstArg<InAppContentBlockCallback>()
        }
        every { placeholderViewMock.behaviourCallback } answers {
            behaviourCallback
        }
        every { placeholderViewMock.setOnContentReadyListener(any()) } answers {
            contentReadyListener = firstArg<(Boolean) -> Unit>()
        }
        every { Exponea.getInAppContentBlocksPlaceholder(any(), any(), any()) } returns
            placeholderViewMock
        instance = BloomreachSdkAndroid(ApplicationProvider.getApplicationContext())
    }

    @After
    fun afterTest() {
        unmockkAll()
        contentReadyListener = null
    }

    private fun readTestFile(fileName: String): String = File(mauiTestJsonDir, "$fileName.json")
        .readText(StandardCharsets.UTF_8)

    private fun createContentBlock(): InAppContentBlock = InAppContentBlock(
        id = "abc123",
        name = "Test CB",
        dateFilter = DateFilter(
            enabled = true,
            fromDate = 100,
            toDate = 200
        ),
        rawFrequency = "always",
        priority = 100,
        consentCategoryTracking = "Other",
        rawContentType = null,
        content = null,
        placeholders = listOf("placeholder1", "placeholder2")
    ).apply {
        setPersonalizedData(
            InAppContentBlockPersonalizedData(
                blockId = "abc123",
                rawStatus = "OK",
                timeToLive = 2000,
                rawHasTrackingConsent = true,
                variantId = 10,
                variantName = "Variant A",
                rawContentType = "html",
                content = mapOf(
                    "html" to "<html><body>Minimal</body></html>"
                )
            )
        )
    }

    @Test
    fun SetInAppContentBlockCallback_onActionClicked() {
        every { Exponea.flushData(any()) } answers {
            firstArg<
                (
                    Result<Unit>
                ) -> Unit
                >().invoke(Result.failure(NullPointerException("Developer likes this")))
        }
        var result: MethodResult? = null
        val viewResult = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksPlaceholder",
            readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
        ) {
            result = it
        }
        Assert.assertNotNull(viewResult.data)
        val placeholder = viewResult.data as? InAppContentBlockPlaceholderView
        Assert.assertNotNull(placeholder)
        placeholder?.behaviourCallback?.onActionClicked(
            "placeholder1",
            createContentBlock(),
            InAppContentBlockAction(
                InAppContentBlockActionType.DEEPLINK,
                "Test action",
                "https://google.com"
            )
        )
        Assert.assertNotNull(result)
        Assert.assertTrue(result!!.success)
        Assert.assertEquals(result!!.data, readTestFile("In_App_CB_onActionClicked"))
    }

    @Test
    fun SetInAppContentBlockCallback_onCloseClicked() {
        every { Exponea.flushData(any()) } answers {
            firstArg<
                (
                    Result<Unit>
                ) -> Unit
                >().invoke(Result.failure(NullPointerException("Developer likes this")))
        }
        var result: MethodResult? = null
        val viewResult = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksPlaceholder",
            readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
        ) {
            result = it
        }
        Assert.assertNotNull(viewResult.data)
        val placeholder = viewResult.data as? InAppContentBlockPlaceholderView
        Assert.assertNotNull(placeholder)
        placeholder?.behaviourCallback?.onCloseClicked(
            "placeholder1",
            createContentBlock()
        )
        Assert.assertNotNull(result)
        Assert.assertTrue(result!!.success)
        Assert.assertEquals(result!!.data, readTestFile("In_App_CB_onCloseClicked"))
    }

    @Test
    fun SetInAppContentBlockCallback_onError() {
        every { Exponea.flushData(any()) } answers {
            firstArg<
                (
                    Result<Unit>
                ) -> Unit
                >().invoke(Result.failure(NullPointerException("Developer likes this")))
        }
        var result: MethodResult? = null
        val viewResult = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksPlaceholder",
            readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
        ) {
            result = it
        }
        Assert.assertNotNull(viewResult.data)
        val placeholder = viewResult.data as? InAppContentBlockPlaceholderView
        Assert.assertNotNull(placeholder)
        placeholder?.behaviourCallback?.onError(
            "placeholder1",
            createContentBlock(),
            "Error occurs"
        )
        Assert.assertNotNull(result)
        Assert.assertTrue(result!!.success)
        Assert.assertEquals(result!!.data, readTestFile("In_App_CB_onError"))
    }

    @Test
    fun SetInAppContentBlockCallback_onMessageShown() {
        every { Exponea.flushData(any()) } answers {
            firstArg<
                (
                    Result<Unit>
                ) -> Unit
                >().invoke(Result.failure(NullPointerException("Developer likes this")))
        }
        var result: MethodResult? = null
        val viewResult = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksPlaceholder",
            readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
        ) {
            result = it
        }
        Assert.assertNotNull(viewResult.data)
        val placeholder = viewResult.data as? InAppContentBlockPlaceholderView
        Assert.assertNotNull(placeholder)
        placeholder?.behaviourCallback?.onMessageShown(
            "placeholder1",
            createContentBlock()
        )
        Assert.assertNotNull(result)
        Assert.assertTrue(result!!.success)
        Assert.assertEquals(result!!.data, readTestFile("In_App_CB_onMessageShown"))
    }

    @Test
    fun SetInAppContentBlockCallback_onNoMessageFound() {
        every { Exponea.flushData(any()) } answers {
            firstArg<
                (
                    Result<Unit>
                ) -> Unit
                >().invoke(Result.failure(NullPointerException("Developer likes this")))
        }
        var result: MethodResult? = null
        val viewResult = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksPlaceholder",
            readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
        ) {
            result = it
        }
        Assert.assertNotNull(viewResult.data)
        val placeholder = viewResult.data as? InAppContentBlockPlaceholderView
        Assert.assertNotNull(placeholder)
        placeholder?.behaviourCallback?.onNoMessageFound(
            "placeholder1"
        )
        Assert.assertNotNull(result)
        Assert.assertTrue(result!!.success)
        Assert.assertEquals(result!!.data, readTestFile("In_App_CB_onNoMessageFound"))
    }

    @Test
    fun SetInAppContentBlockCallback_onContentReady() {
        every { Exponea.flushData(any()) } answers {
            firstArg<
                (
                    Result<Unit>
                ) -> Unit
                >().invoke(Result.failure(NullPointerException("Developer likes this")))
        }
        var result: MethodResult? = null
        val viewResult = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksPlaceholder",
            readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
        ) {
            result = it
        }
        Assert.assertNotNull(viewResult.data)
        val placeholder = viewResult.data as? InAppContentBlockPlaceholderView
        Assert.assertNotNull(placeholder)
        contentReadyListener?.invoke(true)
        Assert.assertNotNull(result)
        Assert.assertTrue(result!!.success)
        Assert.assertEquals(result!!.data, readTestFile("In_App_CB_onContentReady"))
    }

    @Test
    fun TrackInAppContentBlockClick() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockClick",
            readTestFile("TrackInAppContentBlockClick")
        )
        verify {
            Exponea.trackInAppContentBlockClick(
                "placeholder1",
                InAppContentBlockAction(
                    InAppContentBlockActionType.BROWSER,
                    "Action name",
                    "https://google.com"
                ),
                createContentBlock()
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockClickWithoutTrackingConsent() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockClickWithoutTrackingConsent",
            readTestFile("TrackInAppContentBlockClick")
        )
        verify {
            Exponea.trackInAppContentBlockClickWithoutTrackingConsent(
                "placeholder1",
                InAppContentBlockAction(
                    InAppContentBlockActionType.BROWSER,
                    "Action name",
                    "https://google.com"
                ),
                createContentBlock()
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockClose() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockClose",
            readTestFile("TrackInAppContentBlockClose")
        )
        verify {
            Exponea.trackInAppContentBlockClose(
                "placeholder1",
                createContentBlock()
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockCloseWithoutTrackingConsent() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockCloseWithoutTrackingConsent",
            readTestFile("TrackInAppContentBlockClose")
        )
        verify {
            Exponea.trackInAppContentBlockCloseWithoutTrackingConsent(
                "placeholder1",
                createContentBlock()
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockShown() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockShown",
            readTestFile("TrackInAppContentBlockShown")
        )
        verify {
            Exponea.trackInAppContentBlockShown(
                "placeholder1",
                createContentBlock()
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockShownWithoutTrackingConsent() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockShownWithoutTrackingConsent",
            readTestFile("TrackInAppContentBlockShown")
        )
        verify {
            Exponea.trackInAppContentBlockShownWithoutTrackingConsent(
                "placeholder1",
                createContentBlock()
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockError() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockError",
            readTestFile("TrackInAppContentBlockError")
        )
        verify {
            Exponea.trackInAppContentBlockError(
                "placeholder1",
                createContentBlock(),
                "Something went wrong"
            )
        }
        Assert.assertTrue(result.success)
    }

    @Test
    fun TrackInAppContentBlockErrorWithoutTrackingConsent() {
        val result = instance.invokeMethod(
            "TrackInAppContentBlockErrorWithoutTrackingConsent",
            readTestFile("TrackInAppContentBlockError")
        )
        verify {
            Exponea.trackInAppContentBlockErrorWithoutTrackingConsent(
                "placeholder1",
                createContentBlock(),
                "Something went wrong"
            )
        }
        Assert.assertTrue(result.success)
    }
}

package com.bloomreach.sdk.maui.android

import MauiContentBlockCarouselHost
import androidx.test.core.app.ApplicationProvider
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.ContentBlockCarouselCallback
import com.exponea.sdk.models.DateFilter
import com.exponea.sdk.models.InAppContentBlock
import com.exponea.sdk.models.InAppContentBlockAction
import com.exponea.sdk.models.InAppContentBlockActionType
import com.exponea.sdk.view.ContentBlockCarouselView
import com.google.gson.Gson
import com.google.gson.reflect.TypeToken
import io.mockk.every
import io.mockk.mockk
import io.mockk.mockkObject
import io.mockk.slot
import io.mockk.unmockkAll
import io.mockk.verify
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertSame
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner

@RunWith(RobolectricTestRunner::class)
internal class ContentBlockCarouselApiTests {

    private lateinit var instance: BloomreachSdkAndroid
    private val carousel = mockk<ContentBlockCarouselView>(relaxed = true)
    private val installed = slot<ContentBlockCarouselCallback>()

    @Before
    fun beforeTest() {
        mockkObject(Exponea)
        every { Exponea.getInAppContentBlocksCarousel(any(), any(), any(), any()) } returns carousel
        every { carousel.behaviourCallback = capture(installed) } answers { }
        every { carousel.parent } returns null
        instance = BloomreachSdkAndroid(ApplicationProvider.getApplicationContext())
    }

    @After
    fun afterTest() = unmockkAll()

    private fun contentBlock(id: String) = InAppContentBlock(
        id = id,
        name = "CB $id",
        dateFilter = DateFilter(enabled = false, fromDate = null, toDate = null),
        rawFrequency = "always",
        priority = 1,
        consentCategoryTracking = null,
        rawContentType = "html",
        content = mapOf("html" to "<p>$id</p>"),
        placeholders = listOf("carousel1")
    )

    private fun parse(json: String): Map<String, Any?> =
        Gson().fromJson(json, object : TypeToken<Map<String, Any?>>() {}.type)

    @Test
    fun GetCarousel_PassesOptionsAndInstallsCallback() {
        val result = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1","maxMessagesCount":5,"scrollDelay":10,"overrideDefaultBehavior":true,"trackActions":false}"""
        ) {}
        assertTrue(result.success)
        assertSame(carousel, (result.data as MauiContentBlockCarouselHost).carousel)
        verify { Exponea.getInAppContentBlocksCarousel(any(), "carousel1", 5, 10) }
        assertTrue(installed.captured.overrideDefaultBehavior)
        assertFalse(installed.captured.trackActions)
    }

    @Test
    fun GetCarousel_ZeroMeansNativeDefaults() {
        instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1","maxMessagesCount":0,"scrollDelay":0}"""
        ) {}
        verify { Exponea.getInAppContentBlocksCarousel(any(), "carousel1", null, null) }
        assertFalse(installed.captured.overrideDefaultBehavior)
        assertTrue(installed.captured.trackActions)
    }

    @Test
    fun GetCarousel_NotAvailable() {
        every { Exponea.getInAppContentBlocksCarousel(any(), any(), any(), any()) } returns null
        val result = instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1"}"""
        ) {
        }
        assertFalse(result.success)
    }

    @Test
    fun CarouselEvents_AreForwarded() {
        val events = mutableListOf<Map<String, Any?>>()
        instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1"}"""
        ) {
            events.add(parse(it.data))
        }
        val callback = installed.captured
        callback.onMessageShown("carousel1", contentBlock("a"), 1, 3)
        callback.onMessagesChanged(2, listOf(contentBlock("a"), contentBlock("b")))
        callback.onActionClicked(
            "carousel1",
            contentBlock("a"),
            InAppContentBlockAction(
                InAppContentBlockActionType.BROWSER,
                "Open",
                "https://example.com"
            )
        )
        callback.onHeightUpdate("carousel1", 240)
        callback.onNoMessageFound("carousel1")

        assertEquals(
            listOf(
                "onMessageShown",
                "onMessagesChanged",
                "onActionClicked",
                "onHeightUpdate",
                "onNoMessageFound"
            ),
            events.map {
                it["methodName"]
            }
        )
        assertEquals(1.0, events[0]["index"])
        assertEquals(3.0, events[0]["count"])
        assertEquals("a", (events[0]["contentBlock"] as Map<*, *>)["id"])
        assertEquals(2, (events[1]["contentBlocks"] as List<*>).size)
        assertEquals("https://example.com", (events[2]["action"] as Map<*, *>)["url"])
        assertEquals(240.0, events[3]["height"])
    }

    @Test
    fun CarouselSelector_UsesDotNetFilterAndSortAnswers() {
        val selector = slot<com.exponea.sdk.models.ContentBlockSelector>()
        every { carousel.contentBlockSelector = capture(selector) } answers { }
        val requests = mutableListOf<Map<String, Any?>>()
        instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1","customFilter":true,"customSort":true}"""
        ) { result ->
            val request = parse(result.data)
            requests.add(request)
            // .NET answers synchronously: keep "b" and "a" (in that order) when filtering, reverse when sorting
            val ids = (request["contentBlocks"] as List<*>).map {
                (it as Map<*, *>)["id"] as String
            }
            val answer = if (request["methodName"] ==
                "filterContentBlocks"
            ) {
                ids.filter { it != "c" }
            } else {
                ids.reversed()
            }
            instance.invokeMethod(
                "ContentBlockCarouselSelectorResponse",
                Gson().toJson(mapOf("requestId" to request["requestId"], "ids" to answer))
            )
        }
        val blocks = listOf(contentBlock("a"), contentBlock("b"), contentBlock("c"))
        val filtered = selector.captured.filterContentBlocks(blocks)
        assertEquals(listOf("a", "b"), filtered.map { it.id })
        val sorted = selector.captured.sortContentBlocks(filtered)
        assertEquals(2, requests.size)
        assertEquals(sorted.map { it.id }.toSet(), setOf("a", "b"))
        assertEquals(
            sorted.map {
                it.id
            },
            com.exponea.sdk.models.ContentBlockSelector().sortContentBlocks(filtered).map {
                it.id
            }.reversed()
        )
    }

    @Test
    fun CarouselSelector_FallsBackWithoutAnswer() {
        val selector = slot<com.exponea.sdk.models.ContentBlockSelector>()
        every { carousel.contentBlockSelector = capture(selector) } answers { }
        instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1","customFilter":true}"""
        ) { }
        val blocks = listOf(contentBlock("a"), contentBlock("b"))
        assertEquals(listOf("a", "b"), selector.captured.filterContentBlocks(blocks).map { it.id })
    }

    @Test
    fun CarouselSelector_NotInstalledWithoutCustomHooks() {
        instance.invokeMethodAsyncForUI(
            "GetInAppContentBlocksCarousel",
            """{"placeholderId":"carousel1"}"""
        ) {
        }
        verify(exactly = 0) { carousel.contentBlockSelector = any() }
    }
}

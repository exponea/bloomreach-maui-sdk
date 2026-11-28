package com.bloomreach.sdk.maui.android

import MauiSegmentationDataCallback
import MauiSegmentationRegistry
import androidx.test.core.app.ApplicationProvider
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.Segment
import com.exponea.sdk.models.SegmentationDataCallback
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
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner

@RunWith(RobolectricTestRunner::class)
internal class SegmentationApiTests {

    private lateinit var instance: BloomreachSdkAndroid

    @Before
    fun beforeTest() {
        mockkObject(Exponea)
        every { Exponea.isInitialized } returns true
        every { Exponea.registerSegmentationDataCallback(any()) } just Runs
        every { Exponea.unregisterSegmentationDataCallback(any()) } just Runs
        MauiSegmentationRegistry.releaseAll()
        instance = BloomreachSdkAndroid(ApplicationProvider.getApplicationContext())
    }

    @After
    fun afterTest() {
        MauiSegmentationRegistry.releaseAll()
        unmockkAll()
    }

    private fun parseList(json: String): List<Map<String, String>> =
        Gson().fromJson(json, object : TypeToken<List<Map<String, String>>>() {}.type)

    private fun segment(id: String) = Segment(mapOf("id" to id, "segmentation_id" to "seg_$id"))

    @Test
    fun GetSegments_ReturnsSegments() {
        every { Exponea.getSegments("discovery", true, any()) } answers {
            thirdArg<(List<Segment>) -> Unit>().invoke(listOf(segment("1")))
        }
        var result: MethodResult? = null
        instance.invokeMethodAsync(
            "GetSegments",
            """{"exposingCategory":"discovery","force":true}"""
        ) {
            result =
                it
        }
        assertTrue(result!!.success)
        assertEquals(
            listOf(mapOf("id" to "1", "segmentation_id" to "seg_1")),
            parseList(result!!.data)
        )
    }

    @Test
    fun GetSegments_NotConfigured() {
        every { Exponea.isInitialized } returns false
        var result: MethodResult? = null
        instance.invokeMethodAsync("GetSegments", """{"exposingCategory":"discovery"}""") {
            result =
                it
        }
        verify(exactly = 0) { Exponea.getSegments(any(), any(), any()) }
        assertFalse(result!!.success)
    }

    @Test
    fun RegisterSegmentationDataCallback_DeliversUpdates() {
        val registered = slot<SegmentationDataCallback>()
        every { Exponea.registerSegmentationDataCallback(capture(registered)) } just Runs
        val results = mutableListOf<MethodResult>()
        instance.invokeMethodAsync(
            "RegisterSegmentationDataCallback",
            """{"callbackId":"cb1","exposingCategory":"content","includeFirstLoad":true}"""
        ) { results.add(it) }
        assertEquals("content", registered.captured.exposingCategory)
        assertTrue(registered.captured.includeFirstLoad)
        registered.captured.onNewData(listOf(segment("1")))
        registered.captured.onNewData(listOf(segment("2")))
        assertEquals(2, results.size)
        assertEquals(
            listOf(mapOf("id" to "2", "segmentation_id" to "seg_2")),
            parseList(results[1].data)
        )
    }

    @Test
    fun RegisterSegmentationDataCallback_SameIdReplacesPrevious() {
        val params = """{"callbackId":"cb1","exposingCategory":"content"}"""
        instance.invokeMethodAsync("RegisterSegmentationDataCallback", params) {}
        val first = MauiSegmentationRegistry.callbacks["cb1"]
        instance.invokeMethodAsync("RegisterSegmentationDataCallback", params) {}
        verify(exactly = 1) { Exponea.unregisterSegmentationDataCallback(first!!) }
        assertEquals(1, MauiSegmentationRegistry.callbacks.size)
    }

    @Test
    fun UnregisterSegmentationDataCallback_RemovesNativeCallback() {
        instance.invokeMethodAsync(
            "RegisterSegmentationDataCallback",
            """{"callbackId":"cb1","exposingCategory":"content"}"""
        ) {}
        val registered: MauiSegmentationDataCallback = MauiSegmentationRegistry.callbacks["cb1"]!!
        val result = instance.invokeMethod("UnregisterSegmentationDataCallback", "cb1")
        assertTrue(result.success)
        verify { Exponea.unregisterSegmentationDataCallback(registered) }
        assertNull(MauiSegmentationRegistry.callbacks["cb1"])
    }
}

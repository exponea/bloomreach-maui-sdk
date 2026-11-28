package com.bloomreach.sdk.maui.android

import androidx.test.core.app.ApplicationProvider
import com.exponea.sdk.Exponea
import com.exponea.sdk.InAppContentBlockAvailability
import com.exponea.sdk.InAppContentBlockAvailabilityDecision
import com.exponea.sdk.InAppContentBlockInvalidateMode
import com.exponea.sdk.RuntimeInAppContentBlockController
import com.google.gson.Gson
import com.google.gson.reflect.TypeToken
import io.mockk.every
import io.mockk.mockk
import io.mockk.mockkObject
import io.mockk.unmockkAll
import io.mockk.verify
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner

@RunWith(RobolectricTestRunner::class)
internal class ContentBlockControllerApiTests {

    private lateinit var instance: BloomreachSdkAndroid
    private val controller = mockk<RuntimeInAppContentBlockController>(relaxed = true)

    @Before
    fun beforeTest() {
        mockkObject(Exponea)
        every { Exponea.inAppContentBlocksController } returns controller
        every { Exponea.isInitialized } returns true
        instance = BloomreachSdkAndroid(ApplicationProvider.getApplicationContext())
    }

    @After
    fun afterTest() = unmockkAll()

    private fun parse(json: String): Map<String, String> =
        Gson().fromJson(json, object : TypeToken<Map<String, String>>() {}.type)

    @Test
    fun Prefetch_ReturnsAvailabilityPerId() {
        every { controller.prefetch(listOf("a", "b", "c"), 500L, any()) } answers {
            thirdArg<(Map<String, InAppContentBlockAvailability>) -> Unit>().invoke(
                mapOf(
                    "a" to InAppContentBlockAvailability.Ready,
                    "b" to InAppContentBlockAvailability.Loading,
                    "c" to InAppContentBlockAvailability.Empty
                )
            )
        }
        var result: MethodResult? = null
        instance.invokeMethodAsync(
            "InAppContentBlocksPrefetch",
            """{"ids":["a","b","c"],"deadlineMs":500}"""
        ) {
            result =
                it
        }
        assertTrue(result!!.success)
        assertEquals(mapOf("a" to "ready", "b" to "loading", "c" to "empty"), parse(result!!.data))
    }

    @Test
    fun Prefetch_WithoutDeadline() {
        instance.invokeMethodAsync("InAppContentBlocksPrefetch", """{"ids":["a"]}""") {}
        verify { controller.prefetch(listOf("a"), null, any()) }
    }

    @Test
    fun Availability_ResolvedAndTimedOut() {
        every { controller.availability("a", 1000L, any()) } answers {
            thirdArg<(InAppContentBlockAvailabilityDecision) -> Unit>()
                .invoke(
                    InAppContentBlockAvailabilityDecision.Resolved(
                        InAppContentBlockAvailability.Ready
                    )
                )
        }
        every { controller.availability("b", 0L, any()) } answers {
            thirdArg<
                (
                    InAppContentBlockAvailabilityDecision
                ) -> Unit
                >().invoke(InAppContentBlockAvailabilityDecision.TimedOut)
        }
        var resolved: MethodResult? = null
        var timedOut: MethodResult? = null
        instance.invokeMethodAsync(
            "InAppContentBlocksAvailability",
            """{"id":"a","deadlineMs":1000}"""
        ) {
            resolved =
                it
        }
        instance.invokeMethodAsync(
            "InAppContentBlocksAvailability",
            """{"id":"b","deadlineMs":0}"""
        ) {
            timedOut =
                it
        }
        assertEquals(
            mapOf("status" to "resolved", "availability" to "ready"),
            parse(resolved!!.data)
        )
        assertEquals(mapOf("status" to "timedOut"), parse(timedOut!!.data))
    }

    @Test
    fun Invalidate_Modes() {
        assertTrue(
            instance.invokeMethod(
                "InAppContentBlocksInvalidate",
                """{"ids":["a"],"reason":"r","mode":"lazy"}"""
            ).success
        )
        verify { controller.invalidate(listOf("a"), "r", InAppContentBlockInvalidateMode.LAZY) }
        assertTrue(
            instance.invokeMethod(
                "InAppContentBlocksInvalidate",
                """{"ids":["b"],"reason":"r"}"""
            ).success
        )
        verify { controller.invalidate(listOf("b"), "r", InAppContentBlockInvalidateMode.EAGER) }
        assertFalse(
            instance.invokeMethod(
                "InAppContentBlocksInvalidate",
                """{"ids":["c"],"mode":"weird"}"""
            ).success
        )
    }

    @Test
    fun NotConfigured_Fails() {
        every { Exponea.inAppContentBlocksController } returns null
        var result: MethodResult? = null
        instance.invokeMethodAsync("InAppContentBlocksPrefetch", """{"ids":["a"]}""") {
            result = it
        }
        assertFalse(result!!.success)
        assertFalse(
            instance.invokeMethod("InAppContentBlocksInvalidate", """{"ids":["a"]}""").success
        )
    }
}

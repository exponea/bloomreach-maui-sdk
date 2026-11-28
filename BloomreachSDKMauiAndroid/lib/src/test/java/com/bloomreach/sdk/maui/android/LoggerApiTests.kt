package com.bloomreach.sdk.maui.android

import MauiLoggerBridge
import androidx.test.core.app.ApplicationProvider
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.LoggerCallback
import com.exponea.sdk.util.Logger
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
internal class LoggerApiTests {

    private lateinit var instance: BloomreachSdkAndroid
    private val registered = slot<LoggerCallback>()

    @Before
    fun beforeTest() {
        mockkObject(Exponea)
        every { Exponea.registerLoggerCallback(capture(registered)) } just Runs
        every { Exponea.unregisterLoggerCallback(any()) } just Runs
        every { Exponea.loggerLevel } returns Logger.Level.WARN
        MauiLoggerBridge.callback = null
        instance = BloomreachSdkAndroid(ApplicationProvider.getApplicationContext())
    }

    @After
    fun afterTest() {
        MauiLoggerBridge.callback = null
        unmockkAll()
    }

    private fun parse(json: String): Map<String, String> =
        Gson().fromJson(json, object : TypeToken<Map<String, String>>() {}.type)

    @Test
    fun RegisterLoggerCallback_ForwardsEntriesAtOrAboveLevel() {
        val results = mutableListOf<MethodResult>()
        instance.invokeMethodAsync("RegisterLoggerCallback", null) { results.add(it) }
        registered.captured.onLog(Logger.Level.VERBOSE, "verbose", null)
        registered.captured.onLog(Logger.Level.INFO, "info", null)
        registered.captured.onLog(Logger.Level.WARN, "warn", null)
        registered.captured.onLog(Logger.Level.ERROR, "error", IllegalStateException("boom"))
        assertEquals(2, results.size)
        assertEquals(mapOf("level" to "warning", "message" to "warn"), parse(results[0].data))
        val error = parse(results[1].data)
        assertEquals("error", error["level"])
        assertTrue(error["throwable"]!!.contains("IllegalStateException: boom"))
    }

    @Test
    fun RegisterLoggerCallback_ReplacesPreviousCallback() {
        instance.invokeMethodAsync("RegisterLoggerCallback", null) {}
        val first = registered.captured
        instance.invokeMethodAsync("RegisterLoggerCallback", null) {}
        verify { Exponea.unregisterLoggerCallback(first) }
    }

    @Test
    fun UnregisterLoggerCallback_RemovesNativeCallback() {
        instance.invokeMethodAsync("RegisterLoggerCallback", null) {}
        val result = instance.invokeMethod("UnregisterLoggerCallback", null)
        assertTrue(result.success)
        verify { Exponea.unregisterLoggerCallback(registered.captured) }
        assertNull(MauiLoggerBridge.callback)
    }
}

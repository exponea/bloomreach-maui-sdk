package com.bloomreach.sdk.maui.android

import android.content.Intent
import android.graphics.Color
import androidx.test.core.app.ApplicationProvider
import com.bloomreach.sdk.maui.android.notifications.PushNotificationClickReceiver
import com.bloomreach.sdk.maui.android.util.SerializeUtils
import com.exponea.sdk.Exponea
import com.exponea.sdk.ExponeaExtras
import com.exponea.sdk.models.CustomerIdentity
import com.exponea.sdk.models.ExponeaConfiguration
import com.exponea.sdk.models.NotificationAction
import com.exponea.sdk.models.StreamConfig
import io.mockk.Runs
import io.mockk.every
import io.mockk.just
import io.mockk.slot
import io.mockk.verify
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner

@RunWith(RobolectricTestRunner::class)
internal class ParityFixesTests : TestsBase() {

    @Test
    fun OpenedPush_DeliveredToListener() {
        val received = mutableListOf<String>()
        instance.invokeMethodAsync("SetOpenedPushCallback", null) { received.add(it.data) }
        val intent = Intent(ExponeaExtras.ACTION_DEEPLINK_CLICKED).apply {
            putExtra(
                ExponeaExtras.EXTRA_ACTION_INFO,
                NotificationAction("deeplink", "Open", "app://detail")
            )
            putExtra(
                ExponeaExtras.EXTRA_CUSTOM_DATA,
                hashMapOf("attributes" to """{"campaign":"demo"}""")
            )
        }
        PushNotificationClickReceiver().onReceive(
            ApplicationProvider.getApplicationContext(),
            intent
        )
        assertEquals(1, received.size)
        val payload = SerializeUtils.parseAsMap(received[0])
        assertEquals("deeplink", payload["actionType"])
        assertEquals("Open", payload["actionName"])
        assertEquals("app://detail", payload["url"])
        assertEquals(mapOf("campaign" to "demo"), payload["attributes"])
    }

    @Test
    fun OpenedPush_BufferedUntilListenerSet() {
        BloomreachSdkAndroid.pushNotificationClickListener = null
        PushNotificationClickReceiver().onReceive(
            ApplicationProvider.getApplicationContext(),
            Intent(ExponeaExtras.ACTION_CLICKED)
        )
        val received = mutableListOf<String>()
        instance.invokeMethodAsync("SetOpenedPushCallback", null) { received.add(it.data) }
        assertEquals(1, received.size)
        assertEquals("app", SerializeUtils.parseAsMap(received[0])["actionType"])
    }

    @Test
    fun OpenedPush_UnknownActionIgnored() {
        // receiver is not exported, but must not crash on unexpected input either
        PushNotificationClickReceiver().onReceive(
            ApplicationProvider.getApplicationContext(),
            Intent("some.other.ACTION")
        )
    }

    @Test
    fun AsyncMethod_FailureCompletes() {
        val results = mutableListOf<MethodResult>()
        instance.invokeMethodAsync("GetSegments", "{}") { results.add(it) }
        instance.invokeMethodAsync("NotExistingMethod", null) { results.add(it) }
        assertEquals(2, results.size)
        assertTrue(results.all { !it.success && it.error.isNotEmpty() })
    }

    @Test
    fun SessionTimeout_MillisecondsRoundTrip() {
        every { Exponea.sessionTimeout } returns 20.0
        assertEquals("20000", instance.invokeMethod("GetSessionTimeout", null).data)
        val slot = slot<Double>()
        every { Exponea.sessionTimeout = capture(slot) } just Runs
        instance.invokeMethod("SetSessionTimeout", "45000")
        assertEquals(45.0, slot.captured, 0.001)
    }

    @Test
    fun Configure_MissingAuthorizationFails() {
        val result = instance.invokeMethod(
            "Configure",
            """{"projectToken":"projToken","baseUrl":"https://url.com"}"""
        )
        assertFalse(result.success)
    }

    @Test
    fun Configure_NotInitializedFails() {
        every { Exponea.isInitialized } returns false
        val result = instance.invokeMethod(
            "Configure",
            """{"projectToken":"projToken","authorization":"authToken","baseUrl":"https://url.com"}"""
        )
        assertFalse(result.success)
    }

    @Test
    fun Configure_AccentColorRgbaAndEmptyApplicationId() {
        val configSlot = slot<ExponeaConfiguration>()
        every { Exponea.init(any(), capture(configSlot)) } just Runs
        instance.invokeMethod(
            "Configure",
            """{"projectToken":"projToken","authorization":"authToken","baseUrl":"https://url.com",
                |"pushAccentColorRGBA":"161, 226, 200, 220","applicationId":"","allowWebViewCookies":true}
            """.trimMargin()
        )
        assertEquals(Color.argb(220, 161, 226, 200), configSlot.captured.pushAccentColor)
        assertEquals(ExponeaConfiguration().applicationId, configSlot.captured.applicationId)
        assertTrue(configSlot.captured.allowWebViewCookies)
    }

    @Test
    fun Configure_InvalidAccentColorRgbaFails() {
        val result = instance.invokeMethod(
            "Configure",
            """{"projectToken":"projToken","authorization":"authToken","pushAccentColorRGBA":"1,2,3"}"""
        )
        assertFalse(result.success)
    }

    @Test
    fun Configure_WithCustomerIdentity() {
        val identitySlot = slot<CustomerIdentity>()
        every { Exponea.init(any(), any(), capture(identitySlot)) } just Runs
        val result = instance.invokeMethod(
            "Configure",
            """{"projectToken":"projToken","authorization":"authToken","baseUrl":"https://url.com",
                |"customerIdentity":{"customerIds":{"registered":"john"},"sdkAuthToken":"jwt"}}
            """.trimMargin()
        )
        assertTrue(result.success)
        assertEquals(mapOf("registered" to "john"), identitySlot.captured.customerIds)
        assertEquals("jwt", identitySlot.captured.sdkAuthToken)
    }

    @Test
    fun Anonymize_ToStream() {
        every {
            Exponea.anonymize(integrationConfig = any(), exponeaConfigurationOverrides = any())
        } just Runs
        val result = instance.invokeMethod(
            "Anonymize",
            """{"stream":{"streamId":"stream-1","baseUrl":"https://stream.example.com"}}"""
        )
        assertTrue(result.success)
        verify {
            Exponea.anonymize(
                integrationConfig = match {
                    it is StreamConfig &&
                        it.streamId == "stream-1" &&
                        it.baseUrl == "https://stream.example.com"
                },
                exponeaConfigurationOverrides = null
            )
        }
    }

    @Test
    fun Anonymize_ToStreamWithoutBaseUrl_UsesSdkDefault() {
        every {
            Exponea.anonymize(integrationConfig = any(), exponeaConfigurationOverrides = any())
        } just Runs
        val result = instance.invokeMethod("Anonymize", """{"stream":{"streamId":"stream-1"}}""")
        assertTrue(result.success)
        verify {
            Exponea.anonymize(
                integrationConfig = match {
                    it is StreamConfig &&
                        it.streamId == "stream-1" &&
                        it.baseUrl == "https://api.exponea.com"
                },
                exponeaConfigurationOverrides = null
            )
        }
    }

    @Test
    fun Anonymize_ProjectAuthorizationNotPrefixedTwice() {
        instance.invokeMethod(
            "Anonymize",
            """{"project":{"projectToken":"projToken","authorization":"Token authToken","baseUrl":"https://url.com"}}"""
        )
        verify {
            Exponea.anonymize(
                exponeaProject = match { it.authorization == "Token authToken" },
                projectRouteMap = null
            )
        }
    }

    @Test
    fun HandleRemoteMessage_KeepsStringValues() {
        val payloadSlot = slot<Map<String, String>>()
        instance.invokeMethod(
            "HandleRemoteMessage",
            """{"title":" \"Quoted\" ","message":"text"}"""
        )
        verify { Exponea.handleRemoteMessage(any(), capture(payloadSlot), any(), any()) }
        assertEquals(" \"Quoted\" ", payloadSlot.captured["title"])
        assertNull(payloadSlot.captured["missing"])
    }

    @Test
    fun RemoveOpenedPushCallback_BuffersAgain() {
        val received = mutableListOf<String>()
        instance.invokeMethodAsync("SetOpenedPushCallback", null) { received.add(it.data) }
        assertTrue(instance.invokeMethod("RemoveOpenedPushCallback", null).success)
        PushNotificationClickReceiver().onReceive(
            ApplicationProvider.getApplicationContext(),
            Intent(ExponeaExtras.ACTION_CLICKED)
        )
        assertEquals(0, received.size)
        BloomreachSdkAndroid.pushNotificationClickListener = null
    }

    @Test
    fun RemoveReceivedPushCallback_ClearsNativeCallback() {
        every { Exponea.notificationDataCallback = any() } just Runs
        assertTrue(instance.invokeMethod("RemoveReceivedPushCallback", null).success)
        verify { Exponea.notificationDataCallback = null }
    }

    @Test
    fun RuntimeSetters() {
        every { Exponea.campaignTTL = any() } just Runs
        assertTrue(instance.invokeMethod("SetAutoPushNotification", "false").success)
        assertTrue(instance.invokeMethod("SetCampaignTTL", "120.0").success)
        verify { Exponea.isAutoPushNotification = false }
        verify { Exponea.campaignTTL = 120.0 }
    }
}

package com.bloomreach.sdk.maui.android.util

import android.app.Activity
import android.app.Application
import android.content.Context
import android.os.Bundle
import java.lang.ref.WeakReference

/**
 * Keeps the app's started activity. The native SDK shows in-app messages only in an activity it saw resume after
 * init, or in a started activity passed to init. MAUI apps usually configure the SDK from a screen whose activity is
 * already resumed, so configure passes this activity to init.
 */
internal object ForegroundActivityTracker {
    private var activity: WeakReference<Activity>? = null
    private var registered = false

    val current: Activity?
        get() = activity?.get()?.takeUnless { it.isFinishing || it.isDestroyed }

    @Synchronized
    fun register(context: Context) {
        if (registered) return
        registered = true
        (context as? Activity)?.let { activity = WeakReference(it) }
        (context.applicationContext as? Application)?.registerActivityLifecycleCallbacks(
            object : Application.ActivityLifecycleCallbacks {
                override fun onActivityStarted(activity: Activity) {
                    this@ForegroundActivityTracker.activity = WeakReference(activity)
                }

                override fun onActivityResumed(activity: Activity) {
                    this@ForegroundActivityTracker.activity = WeakReference(activity)
                }

                override fun onActivityStopped(activity: Activity) {
                    if (current == activity) this@ForegroundActivityTracker.activity = null
                }

                override fun onActivityCreated(activity: Activity, savedInstanceState: Bundle?) {}

                override fun onActivityPaused(activity: Activity) {}

                override fun onActivitySaveInstanceState(activity: Activity, outState: Bundle) {}

                override fun onActivityDestroyed(activity: Activity) {}
            }
        )
    }
}

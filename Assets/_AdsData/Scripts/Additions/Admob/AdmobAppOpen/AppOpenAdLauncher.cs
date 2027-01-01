
#if USE_ADMOB_OPEN_AD_8_5
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
#endif

using UnityEngine;
namespace FinzAdmobOpenAds
{
    public enum AppOpenShowCallStyle
    {
        AppState,
        AppPause,
        AppFocus
    }
    public enum AppOpenType
    {
        MaxAppOpen,
        AdmobAppOpen,
        Both,
        Off
    }

    /// <summary>
    /// Decides whether an AdMob App Open ad may be shown right now. It never lets an App Open ad appear:
    ///  - while an interstitial / rewarded / App Open ad is on screen,
    ///  - when the player is just returning from such an ad (the return from the ad is skipped once),
    ///  - for a short cooldown after any full-screen ad closed.
    /// It keeps its own state (the shared AdConstants.resumeFromAds flag is only read, never cleared),
    /// so the order in which Unity / MAX / AdMob deliver their callbacks does not matter.
    /// </summary>
    public static class AppOpenGuard
    {
        public static float cooldownSeconds = 3f;

        private const float StaleOpenAdSeconds = 180f; // a "displayed" event whose "hidden" never came
        private const float StaleFlagSeconds = 120f;   // AdConstants.resumeFromAds that never got cleared

        private static int openAds;
        private static float openSince;
        private static float lastCloseTime = -999f;
        private static bool leftWhileAdOpen;
        private static bool flagWasUp;
        private static float flagUpSince;
        private static bool hooksAttached;

        private static float Now { get { return Time.realtimeSinceStartup; } }

        /// <summary>Called by anything that shows a full-screen ad (AdMob App Open reports itself here).</summary>
        public static void AdOpened()
        {
            openAds++;
            openSince = Now;
        }

        public static void AdClosed()
        {
            openAds = Mathf.Max(0, openAds - 1);
            lastCloseTime = Now;
        }

        /// <summary>The app was paused / lost focus / went to background. Remember if an ad was open.</summary>
        public static void NotifyLeftApp()
        {
            Tick();
            if (IsAdOnScreen()) leftWhileAdOpen = true;
        }

        /// <summary>Per-frame bookkeeping for ads that only signal through AdConstants.resumeFromAds (AdMob's own).</summary>
        public static void Tick()
        {
            bool up = AdConstants.resumeFromAds;
            if (up && !flagWasUp)
            {
                flagWasUp = true;
                flagUpSince = Now;
            }
            else if (!up && flagWasUp)
            {
                flagWasUp = false;
                lastCloseTime = Now;
            }
        }

        public static void EnsureHooks()
        {
#if USE_MAX
            if (hooksAttached) return;
            hooksAttached = true;

            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnMaxDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnMaxHidden;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnMaxDisplayFailed;

            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnMaxDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnMaxHidden;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnMaxDisplayFailed;

            MaxSdkCallbacks.AppOpen.OnAdDisplayedEvent += OnMaxDisplayed;
            MaxSdkCallbacks.AppOpen.OnAdHiddenEvent += OnMaxHidden;
            MaxSdkCallbacks.AppOpen.OnAdDisplayFailedEvent += OnMaxDisplayFailed;
#endif
        }

#if USE_MAX
        private static void OnMaxDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo) { AdOpened(); }
        private static void OnMaxHidden(string adUnitId, MaxSdkBase.AdInfo adInfo) { AdClosed(); }
        private static void OnMaxDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo) { AdClosed(); }
#endif

        private static bool IsAdOnScreen()
        {
            if (openAds > 0)
            {
                if (Now - openSince > StaleOpenAdSeconds) openAds = 0;
                else return true;
            }

            if (AdConstants.resumeFromAds)
            {
                if (!flagWasUp)
                {
                    flagWasUp = true;
                    flagUpSince = Now;
                }
                if (Now - flagUpSince <= StaleFlagSeconds) return true;
            }
            return false;
        }

        private static string Evaluate(bool consumeLeftLatch)
        {
            Tick();

            bool returningFromAd = leftWhileAdOpen;
            if (consumeLeftLatch) leftWhileAdOpen = false;

            if (IsAdOnScreen()) return "ad on screen";
            if (returningFromAd) return "returning from ad";
            if (Now - lastCloseTime < cooldownSeconds) return "cooldown";
            return null;
        }

        /// <summary>Trigger entry point (app resumed / focused / foregrounded). Consumes the "returning from ad" latch.</summary>
        public static bool CanShow(string source)
        {
            return Evaluate(true) == null;
        }

        /// <summary>Last-moment check right before AdMob's Show(); does not consume the latch.</summary>
        public static bool AllowsShow(string source)
        {
            return Evaluate(false) == null;
        }
    }

    public class AppOpenAdLauncher : GenericSingletonClass<AppOpenAdLauncher>
    {

        public bool showShowOpenAdOnOpen = true;
        [Tooltip("When ticked, no App Open ad is shown at launch during the player's very first session (AdConstants.getGameSession()). Later sessions and resumes are unaffected.")]
        public bool skipOpenAdOnFirstSession = false;
        public AppOpenType addType = AppOpenType.Off;
        public AppOpenShowCallStyle callStyle = AppOpenShowCallStyle.AppState;

        // Seconds after any full-screen ad closes during which App Open is never shown (hidden from the Inspector).
        [HideInInspector] public float postAdCooldownSeconds = 3f;

        private void OnEnable()
        {
            DontDestroyOnLoad(gameObject);

        }
        private void Start()
        {
            // The launch-time App Open (both MAX and AdMob) is driven by showShowOpenAdOnOpen, which is read
            // after this point, so clearing it here suppresses it for this launch only.
            if (skipOpenAdOnFirstSession && showShowOpenAdOnOpen && AdConstants.getGameSession() <= 1)
            {
                showShowOpenAdOnOpen = false;
            }

            AppOpenGuard.cooldownSeconds = postAdCooldownSeconds;
            AppOpenGuard.EnsureHooks();

#if USE_ADMOB_OPEN_AD_8_5
            AppOpenAdManager.Instance.showFirstOpen = showShowOpenAdOnOpen;
            AdmobInitlizationManager.admobSdkInitializationAddition += LoadAd;
            if (callStyle == AppOpenShowCallStyle.AppState)
            {
                AppStateEventNotifier.AppStateChanged += OnAppStateChanged;
            }
#endif

        }

        private void Update()
        {
            AppOpenGuard.Tick();
        }

        private void OnDestroy()
        {
#if  USE_ADMOB_OPEN_AD_8_5
            if (callStyle == AppOpenShowCallStyle.AppState)
            {
                AppStateEventNotifier.AppStateChanged -= OnAppStateChanged;
            }
#endif
        }

        public void LoadAd()
        {
#if  USE_ADMOB_OPEN_AD_8_5
            AppOpenAdManager.Instance.LoadAd();
#endif
        }



#if USE_ADMOB_OPEN_AD_8_5 || USE_MAX_OPENADS


#if USE_ADMOB_OPEN_AD_8_5

        private void OnAppStateChanged(AppState state)
        {
            if (state == AppState.Background) AppOpenGuard.NotifyLeftApp();

            if (callStyle == AppOpenShowCallStyle.AppState)
            {
                Debug.Log("App State changed to : " + state);

                // if the app is Foregrounded and the ad is available, show it.
                if (state == AppState.Foreground)
                {

                    if (AppOpenGuard.CanShow("AppState"))
                    {

                        if (addType == AppOpenType.Both)
                        {

#if USE_MAX && USE_MAX_OPENADS
                            if (AdController.instance && AdController.instance.IsAppOpenAdAvailable())
                            {
                                AdController.instance.ShowAppLovinAppOpen();
                            }
                            else
#endif
                            {
#if USE_ADMOB_OPEN_AD_8_5
                                AppOpenAdManager.Instance.ShowAdIfAvailable();
#endif
                            }
                        }
                        else if (addType == AppOpenType.AdmobAppOpen)
                        {
#if USE_ADMOB_OPEN_AD_8_5
                            AppOpenAdManager.Instance.ShowAdIfAvailable();
#endif
                        }
                        else if (addType == AppOpenType.MaxAppOpen)
                        {
#if USE_MAX && USE_MAX_OPENADS
                            if (AdController.instance)
                            {
                                AdController.instance.ShowAppLovinAppOpen();
                            }
#endif
                        }
                        else {

                        }
                    }



                }
            }
        }
#endif

        private void OnApplicationFocus(bool focus)
        {
            if (!focus) AppOpenGuard.NotifyLeftApp();

            if (focus)
            {
                if (callStyle == AppOpenShowCallStyle.AppFocus)
                {

                    if (AppOpenGuard.CanShow("AppFocus"))
                    {

                        if (addType == AppOpenType.Both)
                        {

#if USE_MAX && USE_MAX_OPENADS
                            if (AdController.instance && AdController.instance.IsAppOpenAdAvailable())
                            {
                                AdController.instance.ShowAppLovinAppOpen();
                            }
                            else
#endif
                            {
#if USE_ADMOB_OPEN_AD_8_5
                                AppOpenAdManager.Instance.ShowAdIfAvailable();
#endif
                            }
                        }
                        else if (addType == AppOpenType.AdmobAppOpen)
                        {
#if USE_ADMOB_OPEN_AD_8_5
                            AppOpenAdManager.Instance.ShowAdIfAvailable();
#endif
                        }
                        else if (addType == AppOpenType.MaxAppOpen)
                        {
#if USE_MAX && USE_MAX_OPENADS
                            if (AdController.instance)
                            {
                                AdController.instance.ShowAppLovinAppOpen();
                            }
#endif
                        }
                        else
                        {

                        }
                    }
                }


            }
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause) AppOpenGuard.NotifyLeftApp();

            if (!pause)
            {
                if (callStyle == AppOpenShowCallStyle.AppPause)
                {

                    if (AppOpenGuard.CanShow("AppPause"))
                    {

                        if (addType == AppOpenType.Both)
                        {

#if USE_MAX && USE_MAX_OPENADS
                            if (AdController.instance && AdController.instance.IsAppOpenAdAvailable())
                            {
                                AdController.instance.ShowAppLovinAppOpen();
                            }
                            else
#endif
                            {
#if USE_ADMOB_OPEN_AD_8_5
                                AppOpenAdManager.Instance.ShowAdIfAvailable();
#endif
                            }
                        }
                        else if (addType == AppOpenType.AdmobAppOpen)
                        {
#if USE_ADMOB_OPEN_AD_8_5
                            AppOpenAdManager.Instance.ShowAdIfAvailable();
#endif
                        }
                        else if (addType == AppOpenType.MaxAppOpen)
                        {
#if USE_MAX && USE_MAX_OPENADS
                            if (AdController.instance)
                            {
                                AdController.instance.ShowAppLovinAppOpen();
                            }
#endif
                        }
                        else
                        {

                        }
                    }
                }


            }
        }

#endif

    }
}
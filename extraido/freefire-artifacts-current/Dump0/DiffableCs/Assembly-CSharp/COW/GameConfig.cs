// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class GameConfig // TypeDefIndex: 32070
{

	// Fields
	public static string ReleaseVersion; // 0x0
	public static string VerAddr; // 0x8
	public static string CDNAddr; // 0x10
	public static string ABHotUpdateCDNAddr; // 0x18
	public static string IconCDNAddr; // 0x20
	public static string ServerAddr; // 0x28
	public static string MajorServerAddr; // 0x30
	public static string LogServerAddr; // 0x38
	public static string NetworkLogServerAddr; // 0x40
	public static string NetworkDetectionServerAddr; // 0x48
	public static string GIProxyGatewayUrl; // 0x50
	private static bool _IsIOSReview; // 0x58
	private static long m_VerServerTimeStamp; // 0x60
	private static float m_VerServerTimeRealtime; // 0x68
	private static int backupAddrIndex; // 0x6C
	private static List<string> backupVerAddrs; // 0x70
	public const bool IsPcBuild = false;
	public const bool IsPcBuildHasHotAb = true;
	public const bool IsPcBuildHasOptAb = false;
	public const bool IsPcBuildHasWwise = true;
	public static bool SkipVersionCheck; // 0x78
	public static bool SkipResourceDownload; // 0x79
	public static bool EnableBackgroundThread; // 0x7A
	public static bool EnableRefreshFile; // 0x7B
	public static bool LegacyGuest; // 0x7C
	public static GameConfig.EAppStore AppStore; // 0x80
	public static string AppStoreAddr; // 0x88
	public static string BackupAppStoreAddr; // 0x90
	public static bool NeedBigFileDownloadForHotupdate; // 0x98
	public static bool OpenOptionalDownloadInLogin; // 0x99
	public static bool UseAssetBundle; // 0x9A
	public static LocLang CurrentLang; // 0x9C
	public static float CAM_OFFSET_FOR_SNIPER; // 0xA0
	public static string ClientIP; // 0xA8
	public static int EuroPolicyVersion; // 0xB0
	public static string MULTISESSION_CONNECTION_KEY; // 0xB8
	private static string _Country; // 0xC0
	public static bool IsFirewallOpen; // 0xC8
	public static bool MuteSound; // 0xC9
	public static string DevId; // 0xD0
	public static bool DebugMode; // 0xD8
	private static bool _ShowDebugInfo; // 0xD9
	public static string randomDevId; // 0xE0
	private static bool _ShowDebugUI; // 0xE8
	public static bool DrawAimAssistDebugInfo; // 0xE9
	public static bool TestModeEnabled; // 0xEA
	public static bool EnableRemoteConsole; // 0xEB
	public static string UrgentAnnouncement; // 0xF0
	public static bool DebugHack; // 0xF8
	public static bool garenaProduction; // 0xF9
	public static string garenaAppId; // 0x100
	public static string garenaAppKeySandbox; // 0x108
	public static string garenaAppKeyProduction; // 0x110
	private static string _OverrideGOPAuthUrl; // 0x118
	private static string _OverrideGOPPayUrl; // 0x120
	public const string GOP_CHECK_BIND = "oauth/token/checkbind";
	public static string garenaPushAppkeySandbox; // 0x128
	public static string garenaPushAppkeyProduction; // 0x130
	public static int NeedCheckLoginFailedCount; // 0x138
	private static bool _GarenaLogin; // 0x13C
	private static bool _GarenaLoginHint; // 0x13D
	private static GameConfig.LocalConfig m_LocalConfig; // 0x140
	private static Nullable<bool> _LivePayRuntimeStatus; // 0x148
	private static DateTime APOCH_UTC; // 0x150
	private static readonly string[] _WebViewLogUrlSeparators; // 0x158
	private static string[] _WebViewLogUrls; // 0x160
	private static string[] _AndroidWebViewHwAccOnUrls; // 0x168
	private static string[] _AndroidWebViewHwAccOffUrls; // 0x170
	[CompilerGenerated]
	private static bool <TestChangeClothIngame>k__BackingField; // 0x178
	[CompilerGenerated]
	private static bool <TestAutoChangeClothInGame>k__BackingField; // 0x179
	private static UserAgeMgr.AgeResult _AgeCtrlByStore_FakeResult; // 0x180

	// Properties
	public static bool IsIOSReview { get; set; }
	public static string Country { get; set; }
	public static bool ShowAllIngameTutorial { get; }
	public static bool ShowDebugInfo { get; set; }
	public static bool ShowDebugUI { get; set; }
	public static bool ShowServerTime { get; }
	public static string TestVersionTimeUTC8 { get; }
	public static long VerServerTimeStamp { get; }
	public static bool CheckHacker { get; }
	public static bool OpenBetaDebugUI { get; }
	public static bool IntegrationTest { get; }
	public static string GarenaAppKey { get; }
	public static string GoogleClientID { get; }
	public static bool OverrideDynamicFontFallbackNotDefGlyph { get; }
	public static bool DynamicFontFallbackNotDefGlyph { get; }
	public static string OverrideGOPAuthUrl { get; set; }
	public static string OverrideGOPPayUrl { get; set; }
	public static string GOP_URL { get; }
	public static string GarenaPushAppKey { get; }
	public static bool AutoResetHotUpdate { get; }
	public static bool HotUpdateUsePersistentDataPath { get; }
	public static bool LessIsMoreTest { get; }
	public static bool LessIsMoreOverride { get; }
	public static bool LessIsMoreUseGMSDK { get; }
	public static ulong LessIsMoreMinReloadInterval { get; }
	public static int LessIsMoreMaxReloadFailures { get; }
	public static ulong LessIsMorePendingReloadInterval { get; }
	public static bool TestCodePatch { get; }
	public static bool LogToken { get; }
	public static ulong GameVoiceDebugAccountId { get; }
	public static bool DebugSpeechRecognition { get; }
	public static string WebPageFallbackStrategy { get; }
	public static string TranslateDeepLinkInput { get; }
	public static string TranslateDeepLinkOutput { get; }
	public static int VeteranReminderDays { get; }
	public static Nullable<bool> DisplayDebugInfo { get; }
	public static bool DebugSkipRoomCheck { get; }
	public static string VersionOfIAPProducts { get; }
	public static float DurationForEatingChicken { get; }
	public static string VersionOfPaymentBundles { get; }
	public static string VersionOfRebateCardss { get; }
	public static ulong PaymentBundleNextResetTime { get; }
	public static string TestPayMainUrl_Paid { get; }
	public static string TestPayMainUrl_Unpaid { get; }
	public static string TestPaymentActivityImageUrl { get; }
	public static string TestPayItemUrl_iOS { get; }
	public static string TestPayIAPButtonUrl_Android { get; }
	public static string TestPayAdImageUrl_Android { get; }
	public static string TestPayAdClickUrl_Android { get; }
	public static string TestShareUrl { get; }
	public static string TestInviteUrl { get; }
	public static Dictionary<string, string> TestInstallReferrer { get; }
	public static string TestOpenedByUrl { get; }
	public static string TestOpenedByWebUrl { get; }
	public static string TestOpenedWithDeepLinkUrl { get; }
	public static string TestOpenedWithWebViewUrl { get; }
	public static string TestOpenedWithWebViewStyle { get; }
	public static string TestOpenedWithBrowserUrl { get; }
	public static uint PrepareForNavigatePos { get; }
	public static string PrepareForNavigateParam { get; }
	public static string BillboardTestDesc { get; }
	public static bool GMSDKEnableDebugLog { get; }
	public static bool GMSDKDebugLogShowSensitiveContent { get; }
	public static bool ResetGuest { get; }
	public static bool ResetGuestBeforeLogin { get; }
	public static bool RebateCardOverride { get; }
	public static bool RebateCardEnabled { get; }
	public static bool PaymentBundleOverride { get; }
	public static bool PaymentBundleEnabled { get; }
	public static bool BRMatchReviewFullAIThresholdOverride { get; }
	public static int BRMatchReviewFullAIThreshold { get; }
	public static bool PaymentShopOverride { get; }
	public static bool PaymentShopEnabled { get; }
	public static bool PaymentShopFirstOverride { get; }
	public static bool CDNLogFlushImmediate { get; }
	public static bool PaymentShopFirst { get; }
	public static string PaymentShopCdnUrl { get; }
	public static string PaymentShopFallbackStrategy { get; }
	public static bool PaymentShopFalseFaulty { get; }
	public static bool LogClipboard { get; }
	public static bool PreferExternalUnityPaymentShopOverride { get; }
	public static bool PreferExternalUnityPaymentShop { get; }
	public static bool RecommitBeforePaymentOverride { get; }
	public static bool RecommitBeforePayment { get; }
	public static bool ForceDisplayAllPaymentTabs { get; }
	public static bool ScreenshotForIAPBundles { get; }
	public static bool LogoutStopTPNS { get; }
	public static bool ForceWebView { get; }
	public static string TestWebViewUrl { get; }
	public static string TestReleaseVersion { get; }
	public static string TestTournamentUrl { get; }
	public static string TestLiveTVUrl { get; }
	public static string TestBooyahTVUrl { get; }
	public static string TestPaymentShopUrl { get; }
	public static uint OverrideProduction { get; }
	public static bool AndroidWebViewUseActivityOverride { get; }
	public static bool AndroidWebViewUseActivity { get; }
	public static bool AndroidEnhancedNetworkTypeOverride { get; }
	public static bool AndroidEnhancedNetworkType { get; }
	public static bool LivePaymentChannel { get; set; }
	public static bool ForceLowMemoryAndLowQuality { get; }
	public static long TestRebateCardNotifyTimeOfDay_Local_MS { get; }
	public static long TestPlayTestNotifyTimeOfDay_Local_MS { get; }
	public static string TestHook { get; }
	public static int TestIAPBundleStoreID { get; }
	public static int TestIAPBundleDuration { get; }
	public static int TestMinutesOfNotifyBeforeIAPBundleEnds { get; }
	public static bool TestIAPBundleFirstTime { get; }
	public static bool TestIAPBundleAllPurchasable { get; }
	public static uint ReviewIAPBundleStoreType { get; }
	public static int[] ReviewIAPBundleStoreIDs { get; }
	public static bool ForceIAPBundleFullyDisplay { get; }
	public static bool ForcePlatformFriendReunion { get; }
	public static Nullable<bool> TestSparkEventEnabled { get; }
	public static Nullable<bool> TestSparkEventDebugWithoutMTV { get; }
	public static Nullable<bool> TestSparkEventOnEnterLobby { get; }
	public static Nullable<bool> TestSparkEventDebugMode { get; }
	public static long TestFreeGachaNotifyTimeOfDay_Local_MS { get; }
	public static bool DisableRandomDelayForNotifies { get; }
	public static string DetectAndroidApplicationBundleIdentifier { get; }
	public static string TestDeviceIdForGoogleAdMob { get; }
	public static bool TestAdMobOverride { get; }
	public static string TestRewardedVideoAdUnitId { get; }
	public static bool TestAdMob { get; }
	public static bool ForceEnableRewardedVideo { get; }
	public static bool ForceEnableRewardVideoAfterMatch { get; }
	public static int PaymentBundlesReloadInterval { get; }
	public static long LocalNotifyStatsEventLogInterval { get; }
	public static bool ForceCrash { get; }
	public static bool EnableUGCFullCustom { get; }
	public static bool DisableCacheForFirebaseAnalytics { get; }
	public static bool DisableCacheForFirebaseMessaging { get; }
	public static bool FirebaseSettingsOverride { get; }
	public static bool FirebaseEnabled { get; }
	public static bool FirebaseMessagingEnabled { get; }
	public static bool FirebaseAnalyticsEnabled { get; }
	public static bool FirebaseCrashlyticsEnabled { get; }
	public static bool FirebaseMessagingSettingsOverride { get; }
	public static bool FirebaseMessagingUseUserProperties { get; }
	public static bool FirebaseMessagingUseTopics { get; }
	public static ulong FcmTokenInspectionMinutes { get; }
	public static bool GER_Override { get; }
	public static bool GER_Enabled { get; }
	public static int GER_Env { get; }
	public static string GER_SponsorId { get; }
	public static bool GER_BypassAllFilters { get; }
	public static string GER_ApiKey { get; }
	public static string GER_EP { get; }
	public static bool Subscription_Override { get; }
	public static bool Subscription_RebateCard_Enabled { get; }
	public static bool Subscription_EvoPass_Enabled { get; }
	public static bool Subscription_ElitePass_Enabled { get; }
	public static int Subscription_Bundles_Switch { get; }
	public static int Subscription_Membership_Switch { get; }
	public static int Subscription_EvoPass_Switch { get; }
	public static string Subscription_ProductIdentifier_ElitePass { get; }
	public static string Subscription_ProductIdentifier_MonthCard { get; }
	public static string Subscription_ProductIdentifier_WeekCard { get; }
	public static string Subscription_ProductIdentifier_MiniWeekCard { get; }
	public static int Subscription_GracePeriod_ProductId { get; }
	public static ulong Subscription_GracePeriod_ExpiryTime { get; }
	public static bool ShowPaymentFailureSignatureOverride { get; }
	public static bool ShowPaymentFailureSignature { get; }
	public static long ElitePassSubscribeStart_Seconds { get; }
	public static long ElitePassSubscribeEnd_Seconds { get; }
	public static bool ElitePassSubscribedOverride { get; }
	public static bool ElitePassSubscribed { get; }
	public static bool CopyOpenID { get; }
	public static bool TPNS_Override { get; }
	public static bool TPNS { get; }
	public static bool TPNS_FCM { get; }
	public static bool TPNS_NoCache { get; }
	public static bool TPNS_Preview { get; }
	public static bool WebViewOverride { get; }
	public static bool WebViewDisableJavaScriptInjection { get; }
	public static bool WebViewOnlyAutoPlayMediaWithWIFI { get; }
	public static bool WebViewOverrideReloadAsCaptureScreenshot { get; }
	public static bool WebViewDisableMediaManipulationOnHideAndShowByJavaScript { get; }
	public static bool WebViewProtect { get; }
	public static bool WebViewPromptFaulty { get; }
	public static bool WebViewFallbackToBrowser { get; }
	public static bool WebViewFalseFaulty { get; }
	public static string WebViewJavaScriptName { get; }
	public static string CustomAIChatLang { get; }
	public static bool WebViewRunJavaScript { get; }
	public static string WebViewJavaScriptEcho { get; }
	public static bool WebViewLogConsoleMessages { get; }
	public static bool AndroidWebViewActivityDebugLog { get; }
	public static bool WebViewWebContentDebugging { get; }
	public static bool WebViewDebugNativePromiseThen { get; }
	public static bool WebViewProgressBarOverride { get; }
	public static float WebViewProgressBarLaunchPercentage { get; }
	public static float WebViewProgressBarLaunchDuration { get; }
	public static string WebViewProgressTextLaunchColor { get; }
	public static string WebViewProgressTextLoadColor { get; }
	public static bool OverrideXHK { get; }
	public static bool XHK { get; }
	public static bool OverrideXHK_Revise { get; }
	public static bool XHK_Revise { get; }
	public static string[] WebViewLogUrls { get; }
	public static string[] AndroidWebViewHwAccOnUrls { get; }
	public static string[] AndroidWebViewHwAccOffUrls { get; }
	public static bool WebViewDeferredDisplay { get; }
	public static float WebViewLoadingProgressAnimationDuration { get; }
	public static float WebViewPromptReloadDuration { get; }
	public static bool MambetDebugVoiceOverride { get; }
	public static bool MambetDebugVoice { get; }
	public static bool LogNetworkType { get; }
	public static bool MsdkRegForm_ForceDisplay { get; }
	public static bool PretendUltraWideScreen { get; }
	public static bool PretendDisplayCutout { get; }
	public static bool AutoNotchOverride { get; }
	public static bool AutoNotch { get; }
	public static float AutoNotchSizeBias { get; }
	public static bool AccountOverride { get; }
	public static bool AccountGuestAllowed { get; }
	public static string LanguageCheckFlag { get; }
	public static bool TestChangeClothIngame { get; set; }
	public static bool TestAutoChangeClothInGame { get; set; }
	public static bool IsAnnouncementDebugMode { get; set; }
	public static bool UMALogErrors { get; }
	public static bool UMALogDetails { get; }
	public static bool UMALogDetails3P { get; }
	public static bool UMALogTimes { get; }
	public static bool InAppReviewOverride { get; }
	public static bool InAppReviewEnabled { get; }
	public static bool PGSRecallOverride { get; }
	public static bool PGSRecallRead { get; }
	public static bool PGSRecallWrite { get; }
	public static bool TestServerForPGS { get; }
	public static UserAgeMgr.AgeResult AgeCtrlByStore_FakeResult { get; }
	public static string IPRegion { get; set; }
	public static string IPAddress { get; set; }
	public static bool TestInvalidClientVersion { get; }
	public static bool ShowDebugLog { get; }
	public static bool ShowProfilerLogs { get; }
	public static bool IsFFAITraining { get; }
	public static string LatestReleaseVersion { get; }
	public static bool EnableBackendLogJson { get; }
	public static string FFAIParam { get; }
	public static bool EnableTrialDebugRemoteConsole { get; }
	public static bool ClearIconCDNCache { get; }
	public static string UnityMobileInfoViewerHostIp { get; }

	// Methods

	// RVA: 0x54CD57C Offset: 0x54CD57C VA: 0x54CD57C
	private static List<string> CreateBackupVerAddrs() { }

	// RVA: 0x54CD724 Offset: 0x54CD724 VA: 0x54CD724
	private static string BuildVerAddr(int[] codes) { }

	// RVA: 0x54CD86C Offset: 0x54CD86C VA: 0x54CD86C
	public static void OverrideServerAddr(string addr) { }

	// RVA: 0x54CD9F8 Offset: 0x54CD9F8 VA: 0x54CD9F8
	public static bool get_IsIOSReview() { }

	// RVA: 0x54CDB40 Offset: 0x54CDB40 VA: 0x54CDB40
	public static void set_IsIOSReview(bool value) { }

	// RVA: 0x54CDBEC Offset: 0x54CDBEC VA: 0x54CDBEC
	public static bool NeedRefreshFile() { }

	// RVA: 0x54CDCC4 Offset: 0x54CDCC4 VA: 0x54CDCC4
	public static void set_Country(string value) { }

	// RVA: 0x54CDD80 Offset: 0x54CDD80 VA: 0x54CDD80
	public static string get_Country() { }

	// RVA: 0x54CDE24 Offset: 0x54CDE24 VA: 0x54CDE24
	public static bool get_ShowAllIngameTutorial() { }

	// RVA: 0x54CDE64 Offset: 0x54CDE64 VA: 0x54CDE64
	public static void set_ShowDebugInfo(bool value) { }

	// RVA: 0x54CDF10 Offset: 0x54CDF10 VA: 0x54CDF10
	public static bool get_ShowDebugInfo() { }

	// RVA: 0x54CE164 Offset: 0x54CE164 VA: 0x54CE164
	public static void set_ShowDebugUI(bool value) { }

	// RVA: 0x54CE218 Offset: 0x54CE218 VA: 0x54CE218
	public static bool get_ShowDebugUI() { }

	// RVA: 0x54CE2BC Offset: 0x54CE2BC VA: 0x54CE2BC
	public static bool get_ShowServerTime() { }

	// RVA: 0x54CE390 Offset: 0x54CE390 VA: 0x54CE390
	public static string get_TestVersionTimeUTC8() { }

	// RVA: 0x54CE4B8 Offset: 0x54CE4B8 VA: 0x54CE4B8
	public static long get_VerServerTimeStamp() { }

	// RVA: 0x54CE564 Offset: 0x54CE564 VA: 0x54CE564
	public static void SetVerServerTimeStamp(long serverTime) { }

	// RVA: 0x54CE888 Offset: 0x54CE888 VA: 0x54CE888
	public static long GetCurrentVerServerTimeStamp() { }

	// RVA: 0x54CE9C8 Offset: 0x54CE9C8 VA: 0x54CE9C8
	public static bool get_CheckHacker() { }

	// RVA: 0x54CEA9C Offset: 0x54CEA9C VA: 0x54CEA9C
	public static bool get_OpenBetaDebugUI() { }

	// RVA: 0x54CEB78 Offset: 0x54CEB78 VA: 0x54CEB78
	public static bool get_IntegrationTest() { }

	// RVA: 0x54CEBC0 Offset: 0x54CEBC0 VA: 0x54CEBC0
	public static string get_GarenaAppKey() { }

	// RVA: 0x54CECAC Offset: 0x54CECAC VA: 0x54CECAC
	public static string get_GoogleClientID() { }

	// RVA: 0x54CEDE4 Offset: 0x54CEDE4 VA: 0x54CEDE4
	public static void SetOverrideGOPUrlFromVersion(string gop_url) { }

	// RVA: 0x54CF62C Offset: 0x54CF62C VA: 0x54CF62C
	public static bool get_OverrideDynamicFontFallbackNotDefGlyph() { }

	// RVA: 0x54CF700 Offset: 0x54CF700 VA: 0x54CF700
	public static bool get_DynamicFontFallbackNotDefGlyph() { }

	// RVA: 0x54CF324 Offset: 0x54CF324 VA: 0x54CF324
	public static string get_OverrideGOPAuthUrl() { }

	// RVA: 0x54CF1D4 Offset: 0x54CF1D4 VA: 0x54CF1D4
	public static void set_OverrideGOPAuthUrl(string value) { }

	// RVA: 0x54CF4A8 Offset: 0x54CF4A8 VA: 0x54CF4A8
	public static string get_OverrideGOPPayUrl() { }

	// RVA: 0x54CF27C Offset: 0x54CF27C VA: 0x54CF27C
	public static void set_OverrideGOPPayUrl(string value) { }

	// RVA: 0x54CF7D4 Offset: 0x54CF7D4 VA: 0x54CF7D4
	public static string get_GOP_URL() { }

	// RVA: 0x54CF8D4 Offset: 0x54CF8D4 VA: 0x54CF8D4
	public static string get_GarenaPushAppKey() { }

	// RVA: 0x54CF9C0 Offset: 0x54CF9C0 VA: 0x54CF9C0
	public static void SetGarenaLoginInfo(bool login, bool hint) { }

	// RVA: 0x54CFA78 Offset: 0x54CFA78 VA: 0x54CFA78
	public static bool get_AutoResetHotUpdate() { }

	// RVA: 0x54CFB54 Offset: 0x54CFB54 VA: 0x54CFB54
	public static bool get_HotUpdateUsePersistentDataPath() { }

	// RVA: 0x54CFC30 Offset: 0x54CFC30 VA: 0x54CFC30
	public static bool get_LessIsMoreTest() { }

	// RVA: 0x54CFD04 Offset: 0x54CFD04 VA: 0x54CFD04
	public static bool get_LessIsMoreOverride() { }

	// RVA: 0x54CFDD8 Offset: 0x54CFDD8 VA: 0x54CFDD8
	public static bool get_LessIsMoreUseGMSDK() { }

	// RVA: 0x54CFEAC Offset: 0x54CFEAC VA: 0x54CFEAC
	public static ulong get_LessIsMoreMinReloadInterval() { }

	// RVA: 0x54CFF84 Offset: 0x54CFF84 VA: 0x54CFF84
	public static int get_LessIsMoreMaxReloadFailures() { }

	// RVA: 0x54D005C Offset: 0x54D005C VA: 0x54D005C
	public static ulong get_LessIsMorePendingReloadInterval() { }

	// RVA: 0x54D0134 Offset: 0x54D0134 VA: 0x54D0134
	public static bool get_TestCodePatch() { }

	// RVA: 0x54D0174 Offset: 0x54D0174 VA: 0x54D0174
	public static bool get_LogToken() { }

	// RVA: 0x54D0250 Offset: 0x54D0250 VA: 0x54D0250
	public static ulong get_GameVoiceDebugAccountId() { }

	// RVA: 0x54D0320 Offset: 0x54D0320 VA: 0x54D0320
	public static bool get_DebugSpeechRecognition() { }

	// RVA: 0x54D03F4 Offset: 0x54D03F4 VA: 0x54D03F4
	public static string get_WebPageFallbackStrategy() { }

	// RVA: 0x54D0524 Offset: 0x54D0524 VA: 0x54D0524
	private static string[] ParsePaymentTypes(string types) { }

	// RVA: 0x54D05AC Offset: 0x54D05AC VA: 0x54D05AC
	public static bool IsOfferPersonalized(string lockRegion, string paymentType) { }

	// RVA: 0x54D14B8 Offset: 0x54D14B8 VA: 0x54D14B8
	public static string get_TranslateDeepLinkInput() { }

	// RVA: 0x54D15A4 Offset: 0x54D15A4 VA: 0x54D15A4
	public static string get_TranslateDeepLinkOutput() { }

	// RVA: 0x54D1690 Offset: 0x54D1690 VA: 0x54D1690
	public static bool LocalConfigFireWallOpen() { }

	// RVA: 0x54D176C Offset: 0x54D176C VA: 0x54D176C
	public static int get_VeteranReminderDays() { }

	// RVA: 0x54CE030 Offset: 0x54CE030 VA: 0x54CE030
	public static Nullable<bool> get_DisplayDebugInfo() { }

	// RVA: 0x54D1844 Offset: 0x54D1844 VA: 0x54D1844
	public static bool get_DebugSkipRoomCheck() { }

	// RVA: 0x54D191C Offset: 0x54D191C VA: 0x54D191C
	public static string get_VersionOfIAPProducts() { }

	// RVA: 0x54D1A08 Offset: 0x54D1A08 VA: 0x54D1A08
	public static float get_DurationForEatingChicken() { }

	// RVA: 0x54D1AD8 Offset: 0x54D1AD8 VA: 0x54D1AD8
	public static string get_VersionOfPaymentBundles() { }

	// RVA: 0x54D1BC4 Offset: 0x54D1BC4 VA: 0x54D1BC4
	public static string get_VersionOfRebateCardss() { }

	// RVA: 0x54D1CB0 Offset: 0x54D1CB0 VA: 0x54D1CB0
	public static ulong get_PaymentBundleNextResetTime() { }

	// RVA: 0x54D1D88 Offset: 0x54D1D88 VA: 0x54D1D88
	public static string get_TestPayMainUrl_Paid() { }

	// RVA: 0x54D1E7C Offset: 0x54D1E7C VA: 0x54D1E7C
	public static string get_TestPayMainUrl_Unpaid() { }

	// RVA: 0x54D1F70 Offset: 0x54D1F70 VA: 0x54D1F70
	public static string get_TestPaymentActivityImageUrl() { }

	// RVA: 0x54D2064 Offset: 0x54D2064 VA: 0x54D2064
	public static string get_TestPayItemUrl_iOS() { }

	// RVA: 0x54D2158 Offset: 0x54D2158 VA: 0x54D2158
	public static string get_TestPayIAPButtonUrl_Android() { }

	// RVA: 0x54D224C Offset: 0x54D224C VA: 0x54D224C
	public static string get_TestPayAdImageUrl_Android() { }

	// RVA: 0x54D2340 Offset: 0x54D2340 VA: 0x54D2340
	public static string get_TestPayAdClickUrl_Android() { }

	// RVA: 0x54D2434 Offset: 0x54D2434 VA: 0x54D2434
	public static string get_TestShareUrl() { }

	// RVA: 0x54D2528 Offset: 0x54D2528 VA: 0x54D2528
	public static string get_TestInviteUrl() { }

	// RVA: 0x54D2614 Offset: 0x54D2614 VA: 0x54D2614
	public static Dictionary<string, string> get_TestInstallReferrer() { }

	// RVA: 0x54D2660 Offset: 0x54D2660 VA: 0x54D2660
	public static string get_TestOpenedByUrl() { }

	// RVA: 0x54D274C Offset: 0x54D274C VA: 0x54D274C
	public static string get_TestOpenedByWebUrl() { }

	// RVA: 0x54D2838 Offset: 0x54D2838 VA: 0x54D2838
	public static string get_TestOpenedWithDeepLinkUrl() { }

	// RVA: 0x54D292C Offset: 0x54D292C VA: 0x54D292C
	public static string get_TestOpenedWithWebViewUrl() { }

	// RVA: 0x54D2A20 Offset: 0x54D2A20 VA: 0x54D2A20
	public static string get_TestOpenedWithWebViewStyle() { }

	// RVA: 0x54D2B14 Offset: 0x54D2B14 VA: 0x54D2B14
	public static string get_TestOpenedWithBrowserUrl() { }

	// RVA: 0x54D2C08 Offset: 0x54D2C08 VA: 0x54D2C08
	public static uint get_PrepareForNavigatePos() { }

	// RVA: 0x54D2CD8 Offset: 0x54D2CD8 VA: 0x54D2CD8
	public static string get_PrepareForNavigateParam() { }

	// RVA: 0x54D2DC4 Offset: 0x54D2DC4 VA: 0x54D2DC4
	public static string get_BillboardTestDesc() { }

	// RVA: 0x54D2EB8 Offset: 0x54D2EB8 VA: 0x54D2EB8
	public static bool get_GMSDKEnableDebugLog() { }

	// RVA: 0x54D2F8C Offset: 0x54D2F8C VA: 0x54D2F8C
	public static bool get_GMSDKDebugLogShowSensitiveContent() { }

	// RVA: 0x54D3060 Offset: 0x54D3060 VA: 0x54D3060
	public static bool get_ResetGuest() { }

	// RVA: 0x54D3134 Offset: 0x54D3134 VA: 0x54D3134
	public static bool get_ResetGuestBeforeLogin() { }

	// RVA: 0x54D3210 Offset: 0x54D3210 VA: 0x54D3210
	public static bool get_RebateCardOverride() { }

	// RVA: 0x54D32E4 Offset: 0x54D32E4 VA: 0x54D32E4
	public static bool get_RebateCardEnabled() { }

	// RVA: 0x54D33BC Offset: 0x54D33BC VA: 0x54D33BC
	public static bool get_PaymentBundleOverride() { }

	// RVA: 0x54D3498 Offset: 0x54D3498 VA: 0x54D3498
	public static bool get_PaymentBundleEnabled() { }

	// RVA: 0x54D3578 Offset: 0x54D3578 VA: 0x54D3578
	public static bool get_BRMatchReviewFullAIThresholdOverride() { }

	// RVA: 0x54D3654 Offset: 0x54D3654 VA: 0x54D3654
	public static int get_BRMatchReviewFullAIThreshold() { }

	// RVA: 0x54D372C Offset: 0x54D372C VA: 0x54D372C
	public static bool get_PaymentShopOverride() { }

	// RVA: 0x54D3800 Offset: 0x54D3800 VA: 0x54D3800
	public static bool get_PaymentShopEnabled() { }

	// RVA: 0x54D38D8 Offset: 0x54D38D8 VA: 0x54D38D8
	public static bool get_PaymentShopFirstOverride() { }

	// RVA: 0x54D39AC Offset: 0x54D39AC VA: 0x54D39AC
	public static bool get_CDNLogFlushImmediate() { }

	// RVA: 0x54D3A88 Offset: 0x54D3A88 VA: 0x54D3A88
	public static bool get_PaymentShopFirst() { }

	// RVA: 0x54D3B60 Offset: 0x54D3B60 VA: 0x54D3B60
	public static string get_PaymentShopCdnUrl() { }

	// RVA: 0x54D3C54 Offset: 0x54D3C54 VA: 0x54D3C54
	public static string get_PaymentShopFallbackStrategy() { }

	// RVA: 0x54D3D48 Offset: 0x54D3D48 VA: 0x54D3D48
	public static bool get_PaymentShopFalseFaulty() { }

	// RVA: 0x54D3E24 Offset: 0x54D3E24 VA: 0x54D3E24
	public static bool get_LogClipboard() { }

	// RVA: 0x54D3F00 Offset: 0x54D3F00 VA: 0x54D3F00
	public static bool get_PreferExternalUnityPaymentShopOverride() { }

	// RVA: 0x54D3FDC Offset: 0x54D3FDC VA: 0x54D3FDC
	public static bool get_PreferExternalUnityPaymentShop() { }

	// RVA: 0x54D40B8 Offset: 0x54D40B8 VA: 0x54D40B8
	public static bool get_RecommitBeforePaymentOverride() { }

	// RVA: 0x54D418C Offset: 0x54D418C VA: 0x54D418C
	public static bool get_RecommitBeforePayment() { }

	// RVA: 0x54D4260 Offset: 0x54D4260 VA: 0x54D4260
	public static bool get_ForceDisplayAllPaymentTabs() { }

	// RVA: 0x54D4334 Offset: 0x54D4334 VA: 0x54D4334
	public static bool get_ScreenshotForIAPBundles() { }

	// RVA: 0x54D4410 Offset: 0x54D4410 VA: 0x54D4410
	public static bool get_LogoutStopTPNS() { }

	// RVA: 0x54D44EC Offset: 0x54D44EC VA: 0x54D44EC
	public static bool get_ForceWebView() { }

	// RVA: 0x54D45C0 Offset: 0x54D45C0 VA: 0x54D45C0
	public static string get_TestWebViewUrl() { }

	// RVA: 0x54D46AC Offset: 0x54D46AC VA: 0x54D46AC
	public static string get_TestReleaseVersion() { }

	// RVA: 0x54D47A0 Offset: 0x54D47A0 VA: 0x54D47A0
	public static string get_TestTournamentUrl() { }

	// RVA: 0x54D4894 Offset: 0x54D4894 VA: 0x54D4894
	public static string get_TestLiveTVUrl() { }

	// RVA: 0x54D4988 Offset: 0x54D4988 VA: 0x54D4988
	public static string get_TestBooyahTVUrl() { }

	// RVA: 0x54D4A7C Offset: 0x54D4A7C VA: 0x54D4A7C
	public static string get_TestPaymentShopUrl() { }

	// RVA: 0x54D4B70 Offset: 0x54D4B70 VA: 0x54D4B70
	public static uint get_OverrideProduction() { }

	// RVA: 0x54D4C48 Offset: 0x54D4C48 VA: 0x54D4C48
	public static bool get_AndroidWebViewUseActivityOverride() { }

	// RVA: 0x54D4D24 Offset: 0x54D4D24 VA: 0x54D4D24
	public static bool get_AndroidWebViewUseActivity() { }

	// RVA: 0x54D4E00 Offset: 0x54D4E00 VA: 0x54D4E00
	public static bool get_AndroidEnhancedNetworkTypeOverride() { }

	// RVA: 0x54D4EDC Offset: 0x54D4EDC VA: 0x54D4EDC
	public static bool get_AndroidEnhancedNetworkType() { }

	// RVA: 0x54D4FB8 Offset: 0x54D4FB8 VA: 0x54D4FB8
	public static bool get_LivePaymentChannel() { }

	// RVA: 0x54D5004 Offset: 0x54D5004 VA: 0x54D5004
	public static void set_LivePaymentChannel(bool value) { }

	// RVA: 0x54D5060 Offset: 0x54D5060 VA: 0x54D5060
	public static bool get_ForceLowMemoryAndLowQuality() { }

	// RVA: 0x54D513C Offset: 0x54D513C VA: 0x54D513C
	public static long get_TestRebateCardNotifyTimeOfDay_Local_MS() { }

	// RVA: 0x54D540C Offset: 0x54D540C VA: 0x54D540C
	public static long get_TestPlayTestNotifyTimeOfDay_Local_MS() { }

	// RVA: 0x54D54E4 Offset: 0x54D54E4 VA: 0x54D54E4
	public static string get_TestHook() { }

	// RVA: 0x54D55D8 Offset: 0x54D55D8 VA: 0x54D55D8
	private static long _DateTimeToTimeStamp(string timeString) { }

	// RVA: 0x54D520C Offset: 0x54D520C VA: 0x54D520C
	private static long _TimeOfDayToMS(string timeString) { }

	// RVA: 0x54D5814 Offset: 0x54D5814 VA: 0x54D5814
	public static int get_TestIAPBundleStoreID() { }

	// RVA: 0x54D58EC Offset: 0x54D58EC VA: 0x54D58EC
	public static int get_TestIAPBundleDuration() { }

	// RVA: 0x54D59C4 Offset: 0x54D59C4 VA: 0x54D59C4
	public static int get_TestMinutesOfNotifyBeforeIAPBundleEnds() { }

	// RVA: 0x54D5A94 Offset: 0x54D5A94 VA: 0x54D5A94
	public static bool get_TestIAPBundleFirstTime() { }

	// RVA: 0x54D5B68 Offset: 0x54D5B68 VA: 0x54D5B68
	public static bool get_TestIAPBundleAllPurchasable() { }

	// RVA: 0x54D5C3C Offset: 0x54D5C3C VA: 0x54D5C3C
	public static uint get_ReviewIAPBundleStoreType() { }

	// RVA: 0x54D5D14 Offset: 0x54D5D14 VA: 0x54D5D14
	public static int[] get_ReviewIAPBundleStoreIDs() { }

	// RVA: 0x54D6288 Offset: 0x54D6288 VA: 0x54D6288
	public static bool get_ForceIAPBundleFullyDisplay() { }

	// RVA: 0x54D635C Offset: 0x54D635C VA: 0x54D635C
	public static bool get_ForcePlatformFriendReunion() { }

	// RVA: 0x54D6430 Offset: 0x54D6430 VA: 0x54D6430
	public static Nullable<bool> get_TestSparkEventEnabled() { }

	// RVA: 0x54D656C Offset: 0x54D656C VA: 0x54D656C
	public static Nullable<bool> get_TestSparkEventDebugWithoutMTV() { }

	// RVA: 0x54D66A8 Offset: 0x54D66A8 VA: 0x54D66A8
	public static Nullable<bool> get_TestSparkEventOnEnterLobby() { }

	// RVA: 0x54D67E4 Offset: 0x54D67E4 VA: 0x54D67E4
	public static Nullable<bool> get_TestSparkEventDebugMode() { }

	// RVA: 0x54D6920 Offset: 0x54D6920 VA: 0x54D6920
	public static long get_TestFreeGachaNotifyTimeOfDay_Local_MS() { }

	// RVA: 0x54D6A2C Offset: 0x54D6A2C VA: 0x54D6A2C
	public static bool get_DisableRandomDelayForNotifies() { }

	// RVA: 0x54D6B00 Offset: 0x54D6B00 VA: 0x54D6B00
	public static string get_DetectAndroidApplicationBundleIdentifier() { }

	// RVA: 0x54D6BF4 Offset: 0x54D6BF4 VA: 0x54D6BF4
	public static string get_TestDeviceIdForGoogleAdMob() { }

	// RVA: 0x54D6CE8 Offset: 0x54D6CE8 VA: 0x54D6CE8
	public static bool get_TestAdMobOverride() { }

	// RVA: 0x54D6DC4 Offset: 0x54D6DC4 VA: 0x54D6DC4
	public static string get_TestRewardedVideoAdUnitId() { }

	// RVA: 0x54D6EB8 Offset: 0x54D6EB8 VA: 0x54D6EB8
	public static bool get_TestAdMob() { }

	// RVA: 0x54D6F94 Offset: 0x54D6F94 VA: 0x54D6F94
	public static bool get_ForceEnableRewardedVideo() { }

	// RVA: 0x54D7070 Offset: 0x54D7070 VA: 0x54D7070
	public static bool get_ForceEnableRewardVideoAfterMatch() { }

	// RVA: 0x54D714C Offset: 0x54D714C VA: 0x54D714C
	public static int get_PaymentBundlesReloadInterval() { }

	// RVA: 0x54D7224 Offset: 0x54D7224 VA: 0x54D7224
	public static long get_LocalNotifyStatsEventLogInterval() { }

	// RVA: 0x54D72F4 Offset: 0x54D72F4 VA: 0x54D72F4
	public static bool get_ForceCrash() { }

	// RVA: 0x54D73D0 Offset: 0x54D73D0 VA: 0x54D73D0
	public static bool get_EnableUGCFullCustom() { }

	// RVA: 0x54D74A4 Offset: 0x54D74A4 VA: 0x54D74A4
	public static bool get_DisableCacheForFirebaseAnalytics() { }

	// RVA: 0x54D7580 Offset: 0x54D7580 VA: 0x54D7580
	public static bool get_DisableCacheForFirebaseMessaging() { }

	// RVA: 0x54D765C Offset: 0x54D765C VA: 0x54D765C
	public static bool get_FirebaseSettingsOverride() { }

	// RVA: 0x54D7730 Offset: 0x54D7730 VA: 0x54D7730
	public static bool get_FirebaseEnabled() { }

	// RVA: 0x54D7804 Offset: 0x54D7804 VA: 0x54D7804
	public static bool get_FirebaseMessagingEnabled() { }

	// RVA: 0x54D78D8 Offset: 0x54D78D8 VA: 0x54D78D8
	public static bool get_FirebaseAnalyticsEnabled() { }

	// RVA: 0x54D79AC Offset: 0x54D79AC VA: 0x54D79AC
	public static bool get_FirebaseCrashlyticsEnabled() { }

	// RVA: 0x54D7A80 Offset: 0x54D7A80 VA: 0x54D7A80
	public static bool get_FirebaseMessagingSettingsOverride() { }

	// RVA: 0x54D7B5C Offset: 0x54D7B5C VA: 0x54D7B5C
	public static bool get_FirebaseMessagingUseUserProperties() { }

	// RVA: 0x54D7C38 Offset: 0x54D7C38 VA: 0x54D7C38
	public static bool get_FirebaseMessagingUseTopics() { }

	// RVA: 0x54D7D14 Offset: 0x54D7D14 VA: 0x54D7D14
	public static ulong get_FcmTokenInspectionMinutes() { }

	// RVA: 0x54D7DE4 Offset: 0x54D7DE4 VA: 0x54D7DE4
	public static bool get_GER_Override() { }

	// RVA: 0x54D7EC0 Offset: 0x54D7EC0 VA: 0x54D7EC0
	public static bool get_GER_Enabled() { }

	// RVA: 0x54D7F9C Offset: 0x54D7F9C VA: 0x54D7F9C
	public static int get_GER_Env() { }

	// RVA: 0x54D8074 Offset: 0x54D8074 VA: 0x54D8074
	public static string get_GER_SponsorId() { }

	// RVA: 0x54D8168 Offset: 0x54D8168 VA: 0x54D8168
	public static bool get_GER_BypassAllFilters() { }

	// RVA: 0x54D8244 Offset: 0x54D8244 VA: 0x54D8244
	public static string get_GER_ApiKey() { }

	// RVA: 0x54D8338 Offset: 0x54D8338 VA: 0x54D8338
	public static string get_GER_EP() { }

	// RVA: 0x54D842C Offset: 0x54D842C VA: 0x54D842C
	public static bool get_Subscription_Override() { }

	// RVA: 0x54D8500 Offset: 0x54D8500 VA: 0x54D8500
	public static bool get_Subscription_RebateCard_Enabled() { }

	// RVA: 0x54D85DC Offset: 0x54D85DC VA: 0x54D85DC
	public static bool get_Subscription_EvoPass_Enabled() { }

	// RVA: 0x54D86B8 Offset: 0x54D86B8 VA: 0x54D86B8
	public static bool get_Subscription_ElitePass_Enabled() { }

	// RVA: 0x54D8794 Offset: 0x54D8794 VA: 0x54D8794
	public static int get_Subscription_Bundles_Switch() { }

	// RVA: 0x54D886C Offset: 0x54D886C VA: 0x54D886C
	public static int get_Subscription_Membership_Switch() { }

	// RVA: 0x54D8944 Offset: 0x54D8944 VA: 0x54D8944
	public static int get_Subscription_EvoPass_Switch() { }

	// RVA: 0x54D8A1C Offset: 0x54D8A1C VA: 0x54D8A1C
	public static string get_Subscription_ProductIdentifier_ElitePass() { }

	// RVA: 0x54D8B10 Offset: 0x54D8B10 VA: 0x54D8B10
	public static string get_Subscription_ProductIdentifier_MonthCard() { }

	// RVA: 0x54D8BFC Offset: 0x54D8BFC VA: 0x54D8BFC
	public static string get_Subscription_ProductIdentifier_WeekCard() { }

	// RVA: 0x54D8CE8 Offset: 0x54D8CE8 VA: 0x54D8CE8
	public static string get_Subscription_ProductIdentifier_MiniWeekCard() { }

	// RVA: 0x54D8DDC Offset: 0x54D8DDC VA: 0x54D8DDC
	public static int get_Subscription_GracePeriod_ProductId() { }

	// RVA: 0x54D8EB4 Offset: 0x54D8EB4 VA: 0x54D8EB4
	public static ulong get_Subscription_GracePeriod_ExpiryTime() { }

	// RVA: 0x54D8F8C Offset: 0x54D8F8C VA: 0x54D8F8C
	public static bool get_ShowPaymentFailureSignatureOverride() { }

	// RVA: 0x54D9060 Offset: 0x54D9060 VA: 0x54D9060
	public static bool get_ShowPaymentFailureSignature() { }

	// RVA: 0x54D9134 Offset: 0x54D9134 VA: 0x54D9134
	public static long get_ElitePassSubscribeStart_Seconds() { }

	// RVA: 0x54D920C Offset: 0x54D920C VA: 0x54D920C
	public static long get_ElitePassSubscribeEnd_Seconds() { }

	// RVA: 0x54D92E4 Offset: 0x54D92E4 VA: 0x54D92E4
	public static bool get_ElitePassSubscribedOverride() { }

	// RVA: 0x54D93C0 Offset: 0x54D93C0 VA: 0x54D93C0
	public static bool get_ElitePassSubscribed() { }

	// RVA: 0x54D949C Offset: 0x54D949C VA: 0x54D949C
	public static bool get_CopyOpenID() { }

	// RVA: 0x54D9578 Offset: 0x54D9578 VA: 0x54D9578
	public static bool get_TPNS_Override() { }

	// RVA: 0x54D9654 Offset: 0x54D9654 VA: 0x54D9654
	public static bool get_TPNS() { }

	// RVA: 0x54D9730 Offset: 0x54D9730 VA: 0x54D9730
	public static bool get_TPNS_FCM() { }

	// RVA: 0x54D980C Offset: 0x54D980C VA: 0x54D980C
	public static bool get_TPNS_NoCache() { }

	// RVA: 0x54D98E8 Offset: 0x54D98E8 VA: 0x54D98E8
	public static bool get_TPNS_Preview() { }

	// RVA: 0x54D99C4 Offset: 0x54D99C4 VA: 0x54D99C4
	public static bool get_WebViewOverride() { }

	// RVA: 0x54D9A98 Offset: 0x54D9A98 VA: 0x54D9A98
	public static bool get_WebViewDisableJavaScriptInjection() { }

	// RVA: 0x54D9B6C Offset: 0x54D9B6C VA: 0x54D9B6C
	public static bool get_WebViewOnlyAutoPlayMediaWithWIFI() { }

	// RVA: 0x54D9C40 Offset: 0x54D9C40 VA: 0x54D9C40
	public static bool get_WebViewOverrideReloadAsCaptureScreenshot() { }

	// RVA: 0x54D9D14 Offset: 0x54D9D14 VA: 0x54D9D14
	public static bool get_WebViewDisableMediaManipulationOnHideAndShowByJavaScript() { }

	// RVA: 0x54D9DE8 Offset: 0x54D9DE8 VA: 0x54D9DE8
	public static bool get_WebViewProtect() { }

	// RVA: 0x54D9EC4 Offset: 0x54D9EC4 VA: 0x54D9EC4
	public static bool get_WebViewPromptFaulty() { }

	// RVA: 0x54D9FA0 Offset: 0x54D9FA0 VA: 0x54D9FA0
	public static bool get_WebViewFallbackToBrowser() { }

	// RVA: 0x54DA07C Offset: 0x54DA07C VA: 0x54DA07C
	public static bool get_WebViewFalseFaulty() { }

	// RVA: 0x54DA158 Offset: 0x54DA158 VA: 0x54DA158
	public static string get_WebViewJavaScriptName() { }

	// RVA: 0x54DA244 Offset: 0x54DA244 VA: 0x54DA244
	public static string get_CustomAIChatLang() { }

	// RVA: 0x54DA330 Offset: 0x54DA330 VA: 0x54DA330
	public static bool get_WebViewRunJavaScript() { }

	// RVA: 0x54DA40C Offset: 0x54DA40C VA: 0x54DA40C
	public static string get_WebViewJavaScriptEcho() { }

	// RVA: 0x54DA4F8 Offset: 0x54DA4F8 VA: 0x54DA4F8
	public static bool get_WebViewLogConsoleMessages() { }

	// RVA: 0x54DA5CC Offset: 0x54DA5CC VA: 0x54DA5CC
	public static bool get_AndroidWebViewActivityDebugLog() { }

	// RVA: 0x54DA6A0 Offset: 0x54DA6A0 VA: 0x54DA6A0
	public static bool get_WebViewWebContentDebugging() { }

	// RVA: 0x54DA77C Offset: 0x54DA77C VA: 0x54DA77C
	public static bool get_WebViewDebugNativePromiseThen() { }

	// RVA: 0x54DA850 Offset: 0x54DA850 VA: 0x54DA850
	public static bool get_WebViewProgressBarOverride() { }

	// RVA: 0x54DA924 Offset: 0x54DA924 VA: 0x54DA924
	public static float get_WebViewProgressBarLaunchPercentage() { }

	// RVA: 0x54DA9F4 Offset: 0x54DA9F4 VA: 0x54DA9F4
	public static float get_WebViewProgressBarLaunchDuration() { }

	// RVA: 0x54DAAC4 Offset: 0x54DAAC4 VA: 0x54DAAC4
	public static string get_WebViewProgressTextLaunchColor() { }

	// RVA: 0x54DABB8 Offset: 0x54DABB8 VA: 0x54DABB8
	public static string get_WebViewProgressTextLoadColor() { }

	// RVA: 0x54DACAC Offset: 0x54DACAC VA: 0x54DACAC
	public static bool get_OverrideXHK() { }

	// RVA: 0x54DAD88 Offset: 0x54DAD88 VA: 0x54DAD88
	public static bool get_XHK() { }

	// RVA: 0x54DAE64 Offset: 0x54DAE64 VA: 0x54DAE64
	public static bool get_OverrideXHK_Revise() { }

	// RVA: 0x54DAF40 Offset: 0x54DAF40 VA: 0x54DAF40
	public static bool get_XHK_Revise() { }

	// RVA: 0x54DB01C Offset: 0x54DB01C VA: 0x54DB01C
	public static string[] get_WebViewLogUrls() { }

	// RVA: 0x54DB248 Offset: 0x54DB248 VA: 0x54DB248
	private static string[] SplitLocalConfigWebViewUrls(string urls) { }

	// RVA: 0x54DB330 Offset: 0x54DB330 VA: 0x54DB330
	public static string[] get_AndroidWebViewHwAccOnUrls() { }

	// RVA: 0x54DB490 Offset: 0x54DB490 VA: 0x54DB490
	public static string[] get_AndroidWebViewHwAccOffUrls() { }

	// RVA: 0x54DB5F0 Offset: 0x54DB5F0 VA: 0x54DB5F0
	public static bool get_WebViewDeferredDisplay() { }

	// RVA: 0x54DB6F8 Offset: 0x54DB6F8 VA: 0x54DB6F8
	public static float get_WebViewLoadingProgressAnimationDuration() { }

	// RVA: 0x54DB808 Offset: 0x54DB808 VA: 0x54DB808
	public static float get_WebViewPromptReloadDuration() { }

	// RVA: 0x54DB920 Offset: 0x54DB920 VA: 0x54DB920
	public static bool get_MambetDebugVoiceOverride() { }

	// RVA: 0x54DB9FC Offset: 0x54DB9FC VA: 0x54DB9FC
	public static bool get_MambetDebugVoice() { }

	// RVA: 0x54DBAD8 Offset: 0x54DBAD8 VA: 0x54DBAD8
	public static bool get_LogNetworkType() { }

	// RVA: 0x54DBBB4 Offset: 0x54DBBB4 VA: 0x54DBBB4
	public static bool get_MsdkRegForm_ForceDisplay() { }

	// RVA: 0x54DBC88 Offset: 0x54DBC88 VA: 0x54DBC88
	public static bool get_PretendUltraWideScreen() { }

	// RVA: 0x54DBD5C Offset: 0x54DBD5C VA: 0x54DBD5C
	public static bool get_PretendDisplayCutout() { }

	// RVA: 0x54DBE30 Offset: 0x54DBE30 VA: 0x54DBE30
	public static bool get_AutoNotchOverride() { }

	// RVA: 0x54DBF04 Offset: 0x54DBF04 VA: 0x54DBF04
	public static bool get_AutoNotch() { }

	// RVA: 0x54DBFD8 Offset: 0x54DBFD8 VA: 0x54DBFD8
	public static float get_AutoNotchSizeBias() { }

	// RVA: 0x54DC0A8 Offset: 0x54DC0A8 VA: 0x54DC0A8
	public static bool get_AccountOverride() { }

	// RVA: 0x54DC184 Offset: 0x54DC184 VA: 0x54DC184
	public static bool get_AccountGuestAllowed() { }

	// RVA: 0x54DC260 Offset: 0x54DC260 VA: 0x54DC260
	public static string get_LanguageCheckFlag() { }

	[CompilerGenerated]
	// RVA: 0x54DC354 Offset: 0x54DC354 VA: 0x54DC354
	public static bool get_TestChangeClothIngame() { }

	[CompilerGenerated]
	// RVA: 0x54DC3D0 Offset: 0x54DC3D0 VA: 0x54DC3D0
	public static void set_TestChangeClothIngame(bool value) { }

	[CompilerGenerated]
	// RVA: 0x54DC45C Offset: 0x54DC45C VA: 0x54DC45C
	public static bool get_TestAutoChangeClothInGame() { }

	[CompilerGenerated]
	// RVA: 0x54DC4D8 Offset: 0x54DC4D8 VA: 0x54DC4D8
	public static void set_TestAutoChangeClothInGame(bool value) { }

	// RVA: 0x54DC564 Offset: 0x54DC564 VA: 0x54DC564
	public static bool get_IsAnnouncementDebugMode() { }

	// RVA: 0x54DC640 Offset: 0x54DC640 VA: 0x54DC640
	public static void set_IsAnnouncementDebugMode(bool value) { }

	// RVA: 0x54DC71C Offset: 0x54DC71C VA: 0x54DC71C
	public static bool get_UMALogErrors() { }

	// RVA: 0x54DC7F8 Offset: 0x54DC7F8 VA: 0x54DC7F8
	public static bool get_UMALogDetails() { }

	// RVA: 0x54DC8CC Offset: 0x54DC8CC VA: 0x54DC8CC
	public static bool get_UMALogDetails3P() { }

	// RVA: 0x54DC9A0 Offset: 0x54DC9A0 VA: 0x54DC9A0
	public static bool get_UMALogTimes() { }

	// RVA: 0x54DCA7C Offset: 0x54DCA7C VA: 0x54DCA7C
	public static bool get_InAppReviewOverride() { }

	// RVA: 0x54DCB58 Offset: 0x54DCB58 VA: 0x54DCB58
	public static bool get_InAppReviewEnabled() { }

	// RVA: 0x54DCC34 Offset: 0x54DCC34 VA: 0x54DCC34
	public static bool get_PGSRecallOverride() { }

	// RVA: 0x54DCD08 Offset: 0x54DCD08 VA: 0x54DCD08
	public static bool get_PGSRecallRead() { }

	// RVA: 0x54DCDE4 Offset: 0x54DCDE4 VA: 0x54DCDE4
	public static bool get_PGSRecallWrite() { }

	// RVA: 0x54DCEB8 Offset: 0x54DCEB8 VA: 0x54DCEB8
	public static bool get_TestServerForPGS() { }

	// RVA: 0x54DCF94 Offset: 0x54DCF94 VA: 0x54DCF94
	public static UserAgeMgr.AgeResult get_AgeCtrlByStore_FakeResult() { }

	// RVA: 0x54DD710 Offset: 0x54DD710 VA: 0x54DD710
	public static void set_IPRegion(string value) { }

	// RVA: 0x54DD7F4 Offset: 0x54DD7F4 VA: 0x54DD7F4
	public static string get_IPRegion() { }

	// RVA: 0x54DD8D8 Offset: 0x54DD8D8 VA: 0x54DD8D8
	public static void set_IPAddress(string value) { }

	// RVA: 0x54DD9BC Offset: 0x54DD9BC VA: 0x54DD9BC
	public static string get_IPAddress() { }

	// RVA: 0x54DDAA8 Offset: 0x54DDAA8 VA: 0x54DDAA8
	public static bool get_TestInvalidClientVersion() { }

	// RVA: 0x54DDB84 Offset: 0x54DDB84 VA: 0x54DDB84
	public static bool get_ShowDebugLog() { }

	// RVA: 0x54DDC58 Offset: 0x54DDC58 VA: 0x54DDC58
	public static bool get_ShowProfilerLogs() { }

	// RVA: 0x54DDD2C Offset: 0x54DDD2C VA: 0x54DDD2C
	public static string GetClientIP() { }

	// RVA: 0x54DDE1C Offset: 0x54DDE1C VA: 0x54DDE1C
	private static string GetLocalIPAddress() { }

	// RVA: 0x54DDF28 Offset: 0x54DDF28 VA: 0x54DDF28
	public static void SelectServer(ServerSettingsData region) { }

	// RVA: 0x54DE058 Offset: 0x54DE058 VA: 0x54DE058
	public static void UpdateServerConfigFromHTTPVerGet(string serverAddr, string cdnAddr, bool isIOSReview, string abHotupdateAddr) { }

	// RVA: 0x54DE2FC Offset: 0x54DE2FC VA: 0x54DE2FC
	public static string GetRegion() { }

	// RVA: 0x54DE42C Offset: 0x54DE42C VA: 0x54DE42C
	private static GameConfig.LocalConfig ReadUrlFromLocalConfig() { }

	// RVA: 0x54DE8B8 Offset: 0x54DE8B8 VA: 0x54DE8B8
	private static void SetAppSrc() { }

	// RVA: 0x54DE9EC Offset: 0x54DE9EC VA: 0x54DE9EC
	public static void GotoAppSrc() { }

	// RVA: 0x54DEAD0 Offset: 0x54DEAD0 VA: 0x54DEAD0
	public static void Reset() { }

	// RVA: 0x54DF844 Offset: 0x54DF844 VA: 0x54DF844
	public static bool IsRTLLanguage() { }

	// RVA: 0x54DF760 Offset: 0x54DF760 VA: 0x54DF760
	public static bool CheckIsConfigVerAddr() { }

	// RVA: 0x54DF938 Offset: 0x54DF938 VA: 0x54DF938
	public static void UpdateVerBose(string verbose) { }

	// RVA: 0x54DF9E0 Offset: 0x54DF9E0 VA: 0x54DF9E0
	public static bool get_IsFFAITraining() { }

	// RVA: 0x54DFA28 Offset: 0x54DFA28 VA: 0x54DFA28
	public static string get_LatestReleaseVersion() { }

	// RVA: 0x54DFB1C Offset: 0x54DFB1C VA: 0x54DFB1C
	public static bool get_EnableBackendLogJson() { }

	// RVA: 0x54DFC28 Offset: 0x54DFC28 VA: 0x54DFC28
	public static string SwitchBackupVerAddr() { }

	// RVA: 0x54DFEE4 Offset: 0x54DFEE4 VA: 0x54DFEE4
	public static string get_FFAIParam() { }

	// RVA: 0x54DFFD0 Offset: 0x54DFFD0 VA: 0x54DFFD0
	public static bool get_EnableTrialDebugRemoteConsole() { }

	// RVA: 0x54E00AC Offset: 0x54E00AC VA: 0x54E00AC
	public static bool get_ClearIconCDNCache() { }

	// RVA: 0x54E0188 Offset: 0x54E0188 VA: 0x54E0188
	public static string get_UnityMobileInfoViewerHostIp() { }

	// RVA: 0x54E027C Offset: 0x54E027C VA: 0x54E027C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAppStore // TypeDefIndex: 32067
{

	// Fields
	public int value__; // 0x0
	public const GameConfig.EAppStore GooglePlay = 0;
	public const GameConfig.EAppStore GooglePlay_FullPackage = 1;
	public const GameConfig.EAppStore Apple = 2;
	public const GameConfig.EAppStore Official = 3;
	public const GameConfig.EAppStore Huawei = 4;
	public const GameConfig.EAppStore ThirdParty = 5;
	public const GameConfig.EAppStore Samsung = 6;
	public const GameConfig.EAppStore Trial = 7;
	public const GameConfig.EAppStore GooglePlay_Max = 8;
	public const GameConfig.EAppStore Apple_Max = 9;
	public const GameConfig.EAppStore GooglePlay_India = 10;
	public const GameConfig.EAppStore Apple_India = 11;
	public const GameConfig.EAppStore GooglePlay_Vietnam = 12;
	public const GameConfig.EAppStore Apple_Vietnam = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LocalConfig // TypeDefIndex: 32068
{

	// Fields
	public string serverUrl; // 0x10
	public string serverLoginUrl; // 0x18
	public string CDNAddr; // 0x20
	public string ABHotUpdaeCDNAddr; // 0x28
	public string region; // 0x30
	public string countryCode; // 0x38
	public string verAddr; // 0x40
	public bool skipVersionCheck; // 0x48
	public bool skipResourceDownload; // 0x49
	public bool hotUpdateUsePersistentDataPath; // 0x4A
	public string ipRegion; // 0x50
	public string ipAddress; // 0x58
	public string fakeVersion; // 0x60
	public string TestVersionTimeUTC8; // 0x68
	public bool forceReview; // 0x70
	public bool forceDisableReview; // 0x71
	public string verbose; // 0x78
	public string[] SomeLogCallStack; // 0x80
	public string AgeCtrlByStore_Status; // 0x88
	public string AgeCtrlByStore_ErrorCode; // 0x90
	public int AgeCtrlByStore_MinAge; // 0x98
	public int AgeCtrlByStore_MaxAge; // 0x9C
	public string BillboardDesc; // 0xA0
	public bool AnnouncementDebug; // 0xA8
	public bool garenaOverride; // 0xA9
	public bool garenaSandbox; // 0xAA
	public bool gmsdkEnableDebugLog; // 0xAB
	public bool gmsdkDebugLogShowSensitiveContent; // 0xAC
	public bool legacyGuest; // 0xAD
	public bool accountOverride; // 0xAE
	public bool accountGuestAllowed; // 0xAF
	public bool showAllIngameTutorial; // 0xB0
	public bool debugInfoOverride; // 0xB1
	public bool debugInfoDisplay; // 0xB2
	public bool debugSkipRoomCheck; // 0xB3
	public bool rebateCardOverride; // 0xB4
	public bool rebateCardEnabled; // 0xB5
	public bool paymentBundleOverride; // 0xB6
	public bool paymentBundleEnabled; // 0xB7
	public bool brMatchReviewFullAIThresholdOverride; // 0xB8
	public int brMatchReviewFullAIThreshold; // 0xBC
	public bool paymentShopOverride; // 0xC0
	public bool paymentShopEnabled; // 0xC1
	public bool paymentShopFirstOverride; // 0xC2
	public bool paymentShopFirst; // 0xC3
	public string paymentShopCdnUrl; // 0xC8
	public string paymentShopFallbackStrategy; // 0xD0
	public bool paymentShopFalseFaulty; // 0xD8
	public bool logClipboard; // 0xD9
	public bool preferExternalUnityPaymentShopOverride; // 0xDA
	public bool preferExternalUnityPaymentShop; // 0xDB
	public bool recommitBeforePaymentOverride; // 0xDC
	public bool recommitBeforePayment; // 0xDD
	public bool resetGuest; // 0xDE
	public bool resetGuestBeforeLogin; // 0xDF
	public string testOpenedByUrl; // 0xE0
	public string testOpenedByDeepLinkUrl; // 0xE8
	public string testOpenedByWebViewUrl; // 0xF0
	public string testOpenedByWebViewStyle; // 0xF8
	public string testOpenedByBrowserUrl; // 0x100
	public uint prepareForNavigatePos; // 0x108
	public string prepareForNavigateParam; // 0x110
	public string testOpenedByWebUrl; // 0x118
	public string testShareUrl; // 0x120
	public string testInviteUrl; // 0x128
	public string testReleaseVersion; // 0x130
	public string testPayMainUrl_Paid; // 0x138
	public string testPayMainUrl_Unpaid; // 0x140
	public string testPayItemUrl_iOS; // 0x148
	public string testPayIAPButtonUrl_Android; // 0x150
	public string testPaymentActivityImageUrl; // 0x158
	public string testPayAdImageUrl_Android; // 0x160
	public string testPayAdClickUrl_Android; // 0x168
	public string versionOfIAPProducts; // 0x170
	public string versionOfPaymentBundles; // 0x178
	public string versionOfRebateCards; // 0x180
	public ulong paymentBundleNextResetTime; // 0x188
	public ulong GameVoiceDebugAccountId; // 0x190
	public bool logoutStopTPNS; // 0x198
	public bool showDebugLog; // 0x199
	public bool showProfilerLogs; // 0x19A
	public bool debugHack; // 0x19B
	public bool showServerTime; // 0x19C
	public bool checkHacker; // 0x19D
	public bool openBetaDebugUI; // 0x19E
	public bool integrationTest; // 0x19F
	public bool enableRemoteConsoleOverride; // 0x1A0
	public bool enableRemoteConsole; // 0x1A1
	public bool forceWebView; // 0x1A2
	public string testWebViewUrl; // 0x1A8
	public string testTournamentUrl; // 0x1B0
	public string testLiveTVUrl; // 0x1B8
	public string testBooyahTVUrl; // 0x1C0
	public string testPaymentShopUrl; // 0x1C8
	public uint overrideProduction; // 0x1D0
	public bool androidWebViewUseActivityOverride; // 0x1D4
	public bool androidWebViewUseActivity; // 0x1D5
	public bool androidEnhancedNetworkTypeOverride; // 0x1D6
	public bool androidEnhancedNetworkType; // 0x1D7
	public string testRebateCardNotifyTime; // 0x1D8
	public string testPlayTestNotifyTime; // 0x1E0
	public int testIAPBundleStoreID; // 0x1E8
	public int testIAPBundleDuration; // 0x1EC
	public int testMinutesOfNotifyBeforeIAPBundleEnds; // 0x1F0
	public bool testIAPBundleFirstTime; // 0x1F4
	public bool testIAPBundleAllPurchasable; // 0x1F5
	public string reviewIAPBundleStoreIDs; // 0x1F8
	public bool forceIAPBundleFullyDisplay; // 0x200
	public bool forcePlatformFriendReunion; // 0x201
	public uint reviewIAPBundleStoreType; // 0x204
	public bool testSparkEventOverride; // 0x208
	public bool testSparkEventEnable; // 0x209
	public bool testSparkEventOnEnterLobby; // 0x20A
	public bool testSparkEventDebugMode; // 0x20B
	public bool testSparkEventDebugWithoutMTV; // 0x20C
	public string testDeviceIdForGoogleAdMob; // 0x210
	public bool testAdMob; // 0x218
	public bool testAdMobOverride; // 0x219
	public string testRewardedVideoAdUnitId; // 0x220
	public bool forceEnableRewardedVideo; // 0x228
	public bool forceEnableRewardVideoAfterMatch; // 0x229
	public string testFreeGachaNotifyTime; // 0x230
	public bool disableRandomDelayForNotifies; // 0x238
	public int paymentBundleReloadInterval; // 0x23C
	public bool forceDisplayAllPaymentTabs; // 0x240
	public bool screenshotForIAPBundles; // 0x241
	public long localNotifyStatsEventLogInterval; // 0x248
	public bool mambetDebugVoiceOverride; // 0x250
	public bool mambetDebugVoice; // 0x251
	public bool pretendUltraWideScreen; // 0x252
	public bool pretendDisplayCutout; // 0x253
	public bool autoNotchOverride; // 0x254
	public bool autoNotch; // 0x255
	public float autoNotchSizeBias; // 0x258
	public bool logNetworkType; // 0x25C
	public bool forceCrash; // 0x25D
	public bool enableCDNLogFlush; // 0x25E
	public bool enableUGCFullCustom; // 0x25F
	public bool firebaseSettingsOverride; // 0x260
	public bool firebaseEnabled; // 0x261
	public bool firebaseMessagingEnabled; // 0x262
	public bool firebaseAnalyticsEnabled; // 0x263
	public bool firebaseCrashlyticsEnabled; // 0x264
	public bool firebaseMessagingSettingsOverride; // 0x265
	public bool firebaseMessagingUseUserProperties; // 0x266
	public bool firebaseMessagingUseTopics; // 0x267
	public bool debugSpeechRecognition; // 0x268
	public ulong fcmTokenInspectionMinutes; // 0x270
	public bool firebaseCrashlyticsUnityLogTypesOverride; // 0x278
	public int firebaseCrashlyticsUnityLogTypes; // 0x27C
	public bool disableCacheForFirebaseAnalytics; // 0x280
	public bool disableCacheForFirebaseMessaging; // 0x281
	public string detectAndroidApplicationBundleIdentifier; // 0x288
	public bool testChangeClothIngame; // 0x290
	public float durationforEatingChicken; // 0x294
	public bool GER_Override; // 0x298
	public bool GER_Enabled; // 0x299
	public int GER_Env; // 0x29C
	public string GER_Region; // 0x2A0
	public bool GER_BypassAllFilters; // 0x2A8
	public string GER_SponsorId; // 0x2B0
	public string GER_ApiKey; // 0x2B8
	public string GER_EP; // 0x2C0
	public bool Subscription_Override; // 0x2C8
	public bool Subscription_RebateCard_Enabled; // 0x2C9
	public bool Subscription_ElitePass_Enabled; // 0x2CA
	public bool Subscription_EvoPass_Enabled; // 0x2CB
	public int Subscription_Bundles_Switch; // 0x2CC
	public int Subscription_Memership_Switch; // 0x2D0
	public int Subscription_EvoPass_Switch; // 0x2D4
	public string Subscription_ProductIdentifier_MiniWeekCard; // 0x2D8
	public string Subscription_ProductIdentifier_WeekCard; // 0x2E0
	public string Subscription_ProductIdentifier_MonthCard; // 0x2E8
	public string Subscription_ProductIdentifier_ElitePass; // 0x2F0
	public int Subscription_GracePeriod_ProductId; // 0x2F8
	public ulong Subscription_GracePeriod_ExpiryTime; // 0x300
	public string ElitePassSubscribeStart; // 0x308
	public string ElitePassSubscribeEnd; // 0x310
	public bool ElitePassSubscribedOverride; // 0x318
	public bool ElitePassSubscribed; // 0x319
	public bool showPaymentFailureSignatureOverride; // 0x31A
	public bool showPaymentFailureSignature; // 0x31B
	public bool copyOpenID; // 0x31C
	public string languageCheckFlag; // 0x320
	public bool livePaymentChannel; // 0x328
	public bool forceLowMemoryAndLowQuality; // 0x329
	public bool TPNS_Override; // 0x32A
	public bool TPNS; // 0x32B
	public bool TPNS_FCM; // 0x32C
	public bool TPNS_NoCache; // 0x32D
	public bool TPNS_Preview; // 0x32E
	public bool webViewOverride; // 0x32F
	public bool webViewDisableJavaScriptInjection; // 0x330
	public bool webViewDisableMediaManipulationOnHideAndShowByJavaScript; // 0x331
	public bool webViewProtect; // 0x332
	public bool webViewPromptFaulty; // 0x333
	public bool webViewFallbackToBrowser; // 0x334
	public bool webViewFalseFaulty; // 0x335
	public bool webViewDeferredDisplay; // 0x336
	public float webViewLoadingProgressAnimationDuration; // 0x338
	public float webViewPromptReloadDuration; // 0x33C
	public bool webViewOnlyAutoPlayMediaWithWIFI; // 0x340
	public bool webViewOverrideReloadAsCaptureScreenshot; // 0x341
	public bool webViewProgressBarOverride; // 0x342
	public float webViewProgressBarLaunchPercentage; // 0x344
	public float webViewProgressBarLaunchDuration; // 0x348
	public string webViewProgressTextLaunchColor; // 0x350
	public string webViewProgressTextLoadColor; // 0x358
	public string webViewJavaScriptName; // 0x360
	public bool webViewRunJavaScript; // 0x368
	public string webViewJavaScriptEcho; // 0x370
	public bool webViewLogConsoleMessages; // 0x378
	public bool androidWebViewActivityDebugLog; // 0x379
	public bool webViewWebContentDebugging; // 0x37A
	public bool webViewDebugNativePromiseThen; // 0x37B
	public bool overrideXHK; // 0x37C
	public bool XHK; // 0x37D
	public bool overrideXHK_Revise; // 0x37E
	public bool XHK_Revise; // 0x37F
	public string webViewLogUrls; // 0x380
	public string androidWebViewHwAccOnUrls; // 0x388
	public string androidWebViewHwAccOffUrls; // 0x390
	public string googleClientId; // 0x398
	public int veteranReminderDays; // 0x3A0
	public bool UMALogErrors; // 0x3A4
	public bool UMALogDetails; // 0x3A5
	public bool UMALogDetails3P; // 0x3A6
	public bool UMALogTimes; // 0x3A7
	public bool PGSRecallOverride; // 0x3A8
	public bool PGSRecallWrite; // 0x3A9
	public bool PGSRecallRead; // 0x3AA
	public bool testServerForPGS; // 0x3AB
	public bool inAppReviewOverride; // 0x3AC
	public bool inAppReviewEnabled; // 0x3AD
	public string test_hook; // 0x3B0
	public bool testFireWallOpen; // 0x3B8
	public bool lessIsMoreTest; // 0x3B9
	public bool lessIsMoreOverride; // 0x3BA
	public bool lessIsMoreUseGMSDK; // 0x3BB
	public ulong lessIsMoreMinReloadInterval; // 0x3C0
	public int lessIsMoreMaxReloadFailures; // 0x3C8
	public ulong lessIsMorePendingReloadInterval; // 0x3D0
	public string turnOnPersonalizedOffer; // 0x3D8
	public string turnOffPersonalizedOffer; // 0x3E0
	public string webPageFallbackStrategy; // 0x3E8
	public string translateDeepLinkInput; // 0x3F0
	public string translateDeepLinkOutput; // 0x3F8
	public string overrideGOPAuthUrl; // 0x400
	public string overrideGOPPayUrl; // 0x408
	public bool msdkRegForm_ForceDisplay; // 0x410
	public bool overrideDynamicFontFallbackNotDefGlyph; // 0x411
	public bool dynamicFontFallbackNotDefGlyph; // 0x412
	public bool testInvalidClientVersion; // 0x413
	public bool logToken; // 0x414
	public bool ffaiTraining; // 0x415
	public string ffaiParamStr; // 0x418
	public string LatestReleaseVersion; // 0x420
	public bool enableBackendLogJson; // 0x428
	public bool autoResetHotupdate; // 0x429
	public bool enableTrialDebugRemoteConsole; // 0x42A
	public bool clearIconCDNCache; // 0x42B
	public string CustomAIChatLang; // 0x430
	public string UnityMobileInfoViewerHostIp; // 0x438

	// Methods

	// RVA: 0x54DE740 Offset: 0x54DE740 VA: 0x54DE740
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32069
{

	// Fields
	public static readonly GameConfig.<>c <>9; // 0x0
	public static Converter<int, string> <>9__307_0; // 0x8

	// Methods

	// RVA: 0x54E06BC Offset: 0x54E06BC VA: 0x54E06BC
	private static void .cctor() { }

	// RVA: 0x54E0720 Offset: 0x54E0720 VA: 0x54E0720
	public void .ctor() { }

	// RVA: 0x54E0728 Offset: 0x54E0728 VA: 0x54E0728
	internal string <get_ReviewIAPBundleStoreIDs>b__307_0(int id) { }
}

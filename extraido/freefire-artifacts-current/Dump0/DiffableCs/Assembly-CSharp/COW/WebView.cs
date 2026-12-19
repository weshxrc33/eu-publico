// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WebView // TypeDefIndex: 32018
{

	// Fields
	private static readonly Dictionary<WebView.ILocalResProvider.LocalResType, WebView.LocalResRoot> _LocalResRoots; // 0x0
	private static readonly Dictionary<string, WebView.ILocalResProvider> _LocalResProviders; // 0x8
	private static readonly object _LocalResProvidersLock; // 0x10
	private const string VIBRATION_INFO_NAME_PREFIX = "WebView_";
	private static readonly Dictionary<string, VibrationInfo> _WebViewVibrationInfos; // 0x18
	private static int _NextVibrationInfoID; // 0x20
	private static readonly string[] MOD_USER_AGENTS_SEPARATORS; // 0x28
	private int m_Handler; // 0x10
	private static Dictionary<int, WebView> _HandlerToInstances; // 0x30
	public bool IsShow; // 0x14
	[CompilerGenerated]
	private static bool <Faulty>k__BackingField; // 0x38
	[CompilerGenerated]
	private static bool <CheckedForFaulty>k__BackingField; // 0x39
	private static Color _ProgressTextLaunchColor; // 0x3C
	private static Color _ProgressTextLoadColor; // 0x4C
	private static bool promptedFaulty; // 0x5C
	private static readonly Dictionary<string, WebView.iOSWebViewApplicationNameForUserAgentCustomization> _iOSWebViewApplicationNameForUserAgentCustomizations; // 0x60
	private UIBaseController _UIBaseController; // 0x18
	private WebViewEventLogScene _EventLogScene; // 0x20
	private bool _AutoPlayMedia; // 0x24
	private bool _HasLoadedHTML; // 0x25
	private string _FallbackRecoveryUrl; // 0x28
	private string _FallbackUrl; // 0x30
	private WebView.FallbackStatus _ErrorFallbackStatus; // 0x38
	private Action<WebView.FallbackStatus, WebView.FallbackStatus> _ErrorFallbackStatusCallback; // 0x40
	private const string YoutubeEmbedUrlFormat = "https://www.youtube.com/embed/{0}?playsinline=1&origin={1}";
	private static readonly Regex YoutubeVideoIdRegex; // 0x68
	private const string DOWNLOAD_ERROR_TYPE_PERMISSION = "permission";
	private const string DOWNLOAD_ERROR_CODE_DOMAIN_NOT_ALLOWED = "DOMAIN_NOT_ALLOWED";
	private const string DOWNLOAD_ERROR_CODE_WEBVIEW_NOT_FOUND = "WEBVIEW_NOT_FOUND";
	private const string WEBVIEW_CAPTURE_SCREENSHOT_FILE_NAME = "WebViewScreenshot";
	private List<int> _SharedPlatforms; // 0x48
	private const string WEBVIEW_SYSTEM_CALENDAR_EVENT_NAME_PREFIX = "WebView_";
	private const string WEBVIEW_SYSTEM_CALENDAR_ERROR_PARAMS = "PARAMS";
	private const string WEBVIEW_SYSTEM_CALENDAR_ERROR_TIME = "TIME";
	private const string WEBVIEW_SYSTEM_CALENDAR_ERROR_PERMISSION = "PERMISSION";
	private const string WEBVIEW_SYSTEM_CALENDAR_ERROR_NOT_FOUND = "NOT_FOUND";
	private const string WEBVIEW_SYSTEM_CALENDAR_ERROR_FAILED = "FAILED";
	private const string WEBVIEW_SYSTEM_CALENDAR_ERROR_EVENT = "EVENT";

	// Properties
	public static bool PromptFaulty { get; }
	public static bool FallbackToBrowser { get; }
	private static bool ShouldCheckForFaulty { get; }
	public static bool Faulty { get; set; }
	private static bool CheckedForFaulty { get; set; }
	public static string NameInJavaScript { get; }
	public static bool RunJavaScriptAllowed { get; }
	public static bool DeferredDisplay { get; }
	public static float ProgressBarLaunchPercentage { get; }
	public static float ProgressBarLaunchDuration { get; }
	public static Color ProgressTextLaunchColor { get; }
	public static Color ProgressTextLoadColor { get; }
	public static bool DisableJavaScriptInjection { get; }
	public static bool DisableMediaManipulationOnHideAndShow { get; }
	public WebView.FallbackStatus ErrorFallbackStatus { get; set; }

	// Methods

	// RVA: 0x549673C Offset: 0x549673C VA: 0x549673C
	private static void .cctor() { }

	// RVA: 0x549837C Offset: 0x549837C VA: 0x549837C
	public static void RegisterLocalResProvider(string command, WebView.ILocalResProvider provider) { }

	// RVA: 0x5498594 Offset: 0x5498594 VA: 0x5498594
	public static void UnregisterLocalResProvider(string command) { }

	// RVA: 0x5498740 Offset: 0x5498740 VA: 0x5498740
	private static void OnWebViewError(int webViewId, UnityWebView.WebViewError error, long timestamp) { }

	// RVA: 0x5498A94 Offset: 0x5498A94 VA: 0x5498A94
	private static void OnWebViewHttpError(int webViewId, UnityWebView.WebViewHttpError httpError, long timestamp) { }

	// RVA: 0x549884C Offset: 0x549884C VA: 0x549884C
	private void OnError(UnityWebView.WebViewError error, long timestamp) { }

	// RVA: 0x5498BA0 Offset: 0x5498BA0 VA: 0x5498BA0
	private void OnHttpError(UnityWebView.WebViewHttpError httpError, long timestamp) { }

	// RVA: 0x5498DE8 Offset: 0x5498DE8 VA: 0x5498DE8
	private void TryFallback(string failingUrl) { }

	// RVA: 0x549988C Offset: 0x549988C VA: 0x549988C
	private static void ForceCloseAll(string msg) { }

	// RVA: 0x5499CE0 Offset: 0x5499CE0 VA: 0x5499CE0
	private static string[] GetUserAgentModsFromSettingData(string url) { }

	// RVA: 0x5499DDC Offset: 0x5499DDC VA: 0x5499DDC
	public static WebViewSettingDesc GetSettingData(string url) { }

	// RVA: 0x549A06C Offset: 0x549A06C VA: 0x549A06C
	public static bool get_PromptFaulty() { }

	// RVA: 0x549A18C Offset: 0x549A18C VA: 0x549A18C
	public static bool get_FallbackToBrowser() { }

	// RVA: 0x549A2AC Offset: 0x549A2AC VA: 0x549A2AC
	private static bool get_ShouldCheckForFaulty() { }

	[CompilerGenerated]
	// RVA: 0x549A374 Offset: 0x549A374 VA: 0x549A374
	public static bool get_Faulty() { }

	[CompilerGenerated]
	// RVA: 0x549A3F0 Offset: 0x549A3F0 VA: 0x549A3F0
	private static void set_Faulty(bool value) { }

	[CompilerGenerated]
	// RVA: 0x549A47C Offset: 0x549A47C VA: 0x549A47C
	private static bool get_CheckedForFaulty() { }

	[CompilerGenerated]
	// RVA: 0x549A4F8 Offset: 0x549A4F8 VA: 0x549A4F8
	private static void set_CheckedForFaulty(bool value) { }

	// RVA: 0x549A584 Offset: 0x549A584 VA: 0x549A584
	private static void CheckForFaulty(Action<bool> callback) { }

	// RVA: 0x549A9A0 Offset: 0x549A9A0 VA: 0x549A9A0
	public static void ConfigureForStartup() { }

	// RVA: 0x549A9E8 Offset: 0x549A9E8 VA: 0x549A9E8
	public static void ConfigureForFrontEnd() { }

	// RVA: 0x549AAD4 Offset: 0x549AAD4 VA: 0x549AAD4
	private static bool IsAndroidWebViewUseActivityEnabled() { }

	// RVA: 0x549AB1C Offset: 0x549AB1C VA: 0x549AB1C
	private static bool ResolveSystemCalendarCrudRequestPermission(bool requestPermission) { }

	// RVA: 0x549AB7C Offset: 0x549AB7C VA: 0x549AB7C
	private static bool ShouldIgnorePermissionRequests() { }

	// RVA: 0x549ABC4 Offset: 0x549ABC4 VA: 0x549ABC4
	public static string get_NameInJavaScript() { }

	// RVA: 0x549ACD4 Offset: 0x549ACD4 VA: 0x549ACD4
	public static bool get_RunJavaScriptAllowed() { }

	// RVA: 0x549ADF4 Offset: 0x549ADF4 VA: 0x549ADF4
	public static bool get_DeferredDisplay() { }

	// RVA: 0x549AF0C Offset: 0x549AF0C VA: 0x549AF0C
	public static float get_ProgressBarLaunchPercentage() { }

	// RVA: 0x549B01C Offset: 0x549B01C VA: 0x549B01C
	public static float get_ProgressBarLaunchDuration() { }

	// RVA: 0x549B12C Offset: 0x549B12C VA: 0x549B12C
	public static Color get_ProgressTextLaunchColor() { }

	// RVA: 0x549B1DC Offset: 0x549B1DC VA: 0x549B1DC
	public static Color get_ProgressTextLoadColor() { }

	// RVA: 0x549B28C Offset: 0x549B28C VA: 0x549B28C
	public static string StripAutoPlayLinkTailURL(string url, out bool autoplay) { }

	// RVA: 0x549B57C Offset: 0x549B57C VA: 0x549B57C
	public static bool AutoPlayMedia(string networkType) { }

	// RVA: 0x549B6F0 Offset: 0x549B6F0 VA: 0x549B6F0
	public static bool get_DisableJavaScriptInjection() { }

	// RVA: 0x549B800 Offset: 0x549B800 VA: 0x549B800
	public static bool get_DisableMediaManipulationOnHideAndShow() { }

	// RVA: 0x549B910 Offset: 0x549B910 VA: 0x549B910
	public static void Check(string text, Action onContinue) { }

	// RVA: 0x549BAE8 Offset: 0x549BAE8 VA: 0x549BAE8
	private static void OnDeepLink(string deepLinkUrl, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x549BD7C Offset: 0x549BD7C VA: 0x549BD7C
	private string ApplyiOSWebViewApplicationNameForUserAgentCustomizations(string url) { }

	// RVA: 0x549C560 Offset: 0x549C560 VA: 0x549C560
	public void .ctor(UIBaseController controller, WebViewEventLogScene scene = 0) { }

	// RVA: 0x549C5E8 Offset: 0x549C5E8 VA: 0x549C5E8
	public void SetEventLogScene(WebViewEventLogScene scene) { }

	// RVA: 0x549C648 Offset: 0x549C648 VA: 0x549C648
	private void LogNavigationBlockedByHTML(string apiName) { }

	// RVA: 0x549C820 Offset: 0x549C820 VA: 0x549C820
	public WebView.FallbackStatus get_ErrorFallbackStatus() { }

	// RVA: 0x54996C8 Offset: 0x54996C8 VA: 0x54996C8
	public void set_ErrorFallbackStatus(WebView.FallbackStatus value) { }

	// RVA: 0x549C878 Offset: 0x549C878 VA: 0x549C878
	public void RegisterFallbackStatusListener(Action<WebView.FallbackStatus, WebView.FallbackStatus> callback) { }

	// RVA: 0x549C980 Offset: 0x549C980 VA: 0x549C980
	public void UnregisterFallbackStatusListener(Action<WebView.FallbackStatus, WebView.FallbackStatus> callback) { }

	// RVA: 0x549CA88 Offset: 0x549CA88 VA: 0x549CA88
	private static bool IsDomainBlacklisted(string url, out string domain, out string matchedDomain) { }

	// RVA: 0x549CDA8 Offset: 0x549CDA8 VA: 0x549CDA8
	private static string GetFallbackUrlForBlacklistedDomain(string url, out bool isRegionalFallback) { }

	// RVA: 0x549D20C Offset: 0x549D20C VA: 0x549D20C
	private static WebViewBlockReason GetWebViewBlockReason(string matchedDomain, bool isRegionalFallback) { }

	// RVA: 0x549D288 Offset: 0x549D288 VA: 0x549D288
	public void Open(string url, WebView.Rect rect, Nullable<bool> scaling, Nullable<bool> cookie, bool needCheck = true, bool forcePlay = false, string fallbackUrl = "") { }

	// RVA: 0x549F060 Offset: 0x549F060 VA: 0x549F060
	public void ShowWebView() { }

	// RVA: 0x549F12C Offset: 0x549F12C VA: 0x549F12C
	public void HideWebView() { }

	// RVA: 0x5499750 Offset: 0x5499750 VA: 0x5499750
	private void _UpdateVisibility() { }

	// RVA: 0x549F1F4 Offset: 0x549F1F4 VA: 0x549F1F4
	public static bool HasWebViewShowNow() { }

	// RVA: 0x549F3E8 Offset: 0x549F3E8 VA: 0x549F3E8
	public void RunJavaScript(string jsCode, string id, Action<int, UnityWebView.JavaScriptResult> callback) { }

	// RVA: 0x549F604 Offset: 0x549F604 VA: 0x549F604
	private static void ReturnMessageHandlerToJavaScript(int webViewId, string promiseId, string result, bool error = false, bool logResult = true) { }

	// RVA: 0x549F818 Offset: 0x549F818 VA: 0x549F818
	private static void OnMessageHandlerReturnToJavaScriptResult(int webViewId, UnityWebView.JavaScriptResult result) { }

	// RVA: 0x549FB08 Offset: 0x549FB08 VA: 0x549FB08
	private static void LogMessageHandlerReturnToJavaScriptWarning(int webViewId, UnityWebView.JavaScriptResult result) { }

	// RVA: 0x549FCA4 Offset: 0x549FCA4 VA: 0x549FCA4
	public void Close() { }

	// RVA: 0x549FEB0 Offset: 0x549FEB0 VA: 0x549FEB0
	public static void CloseAll() { }

	// RVA: 0x549FFB0 Offset: 0x549FFB0 VA: 0x549FFB0
	public bool IsOpen() { }

	// RVA: 0x54A0010 Offset: 0x54A0010 VA: 0x54A0010
	public bool IsLoading() { }

	// RVA: 0x54A00BC Offset: 0x54A00BC VA: 0x54A00BC
	public float GetLoadingProgress() { }

	// RVA: 0x54A0168 Offset: 0x54A0168 VA: 0x54A0168
	public void Reload() { }

	// RVA: 0x54A09D0 Offset: 0x54A09D0 VA: 0x54A09D0
	public void RedirectTo(string url) { }

	// RVA: 0x549ECF8 Offset: 0x549ECF8 VA: 0x549ECF8
	public void LoadHTML(string html, string canonicalUrlForHTML, string baseUrlForHTML) { }

	// RVA: 0x54A0DC4 Offset: 0x54A0DC4 VA: 0x54A0DC4
	public void LoadYoutubeEmbedVideo(string youtubeVideoId, int width, int height) { }

	// RVA: 0x549E734 Offset: 0x549E734 VA: 0x549E734
	private static bool TryBuildYoutubeHTMLForURL(string url, bool autoPlayMedia, out string html, out string baseUrl, out string canonicalUrlForHTML) { }

	// RVA: 0x54A16D8 Offset: 0x54A16D8 VA: 0x54A16D8
	private static string ExtractYoutubeVideoId(string url) { }

	// RVA: 0x54A1474 Offset: 0x54A1474 VA: 0x54A1474
	private static string BuildCanonicalUrlForYoutubeEmbedVideo(string youtubeVideoId) { }

	// RVA: 0x54A1EF4 Offset: 0x54A1EF4 VA: 0x54A1EF4
	private static void GetYoutubeEmbedVideoSize(out int width, out int height) { }

	// RVA: 0x54A0F0C Offset: 0x54A0F0C VA: 0x54A0F0C
	private static bool TryBuildYoutubeEmbedHTML(string youtubeVideoId, int width, int height, bool autoPlayMedia, out string html, out string baseUrl) { }

	// RVA: 0x54A2244 Offset: 0x54A2244 VA: 0x54A2244
	private static string GetYoutubeEmbedVideoTemplate() { }

	// RVA: 0x54A1FAC Offset: 0x54A1FAC VA: 0x54A1FAC
	private static string GetYoutubeEmbedVideoBaseUrl() { }

	// RVA: 0x54A2088 Offset: 0x54A2088 VA: 0x54A2088
	private static string GetOriginFromBaseUrl(string baseUrl) { }

	// RVA: 0x549961C Offset: 0x549961C VA: 0x549961C
	public string GetURL() { }

	// RVA: 0x54A22E8 Offset: 0x54A22E8 VA: 0x54A22E8
	public void FetchURL(Action<int, string> callback) { }

	// RVA: 0x54A23A0 Offset: 0x54A23A0 VA: 0x54A23A0
	public void CanGoBackward(Action<int, bool> callback) { }

	// RVA: 0x54A24B4 Offset: 0x54A24B4 VA: 0x54A24B4
	public void CanGoForward(Action<int, bool> callback) { }

	// RVA: 0x54A25D0 Offset: 0x54A25D0 VA: 0x54A25D0
	public void GoBackward() { }

	// RVA: 0x54A26B0 Offset: 0x54A26B0 VA: 0x54A26B0
	public void GoForward() { }

	// RVA: 0x54A2798 Offset: 0x54A2798 VA: 0x54A2798
	private static void OnVibrationPatternSetup(string name, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A2B58 Offset: 0x54A2B58 VA: 0x54A2B58
	private static long[] ParseWebViewLongArray(string json) { }

	// RVA: 0x54A2D4C Offset: 0x54A2D4C VA: 0x54A2D4C
	private static int[] ParseWebViewIntArray(string json) { }

	// RVA: 0x54A3254 Offset: 0x54A3254 VA: 0x54A3254
	private static void OnVibrate(string name, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A2F40 Offset: 0x54A2F40 VA: 0x54A2F40
	private static bool SetupWebViewVibrationPattern(string name, long[] patterns, long[] timings, int[] amplitudes) { }

	// RVA: 0x54A3620 Offset: 0x54A3620 VA: 0x54A3620
	private static bool IsWebViewVibrationEnabled() { }

	// RVA: 0x54A3794 Offset: 0x54A3794 VA: 0x54A3794
	private static bool IsValidWebViewVibrationPattern(long[] pattern) { }

	// RVA: 0x54A383C Offset: 0x54A383C VA: 0x54A383C
	private static void OnGetAudioVolume(string channel, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A39FC Offset: 0x54A39FC VA: 0x54A39FC
	private static void OnGetUserAgent(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A3B4C Offset: 0x54A3B4C VA: 0x54A3B4C
	private static void OnGetNetworkType(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A3C70 Offset: 0x54A3C70 VA: 0x54A3C70
	private static void OnGetMailAppealInfo(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A3DA0 Offset: 0x54A3DA0 VA: 0x54A3DA0
	private static void OnGetQuality(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A3FD8 Offset: 0x54A3FD8 VA: 0x54A3FD8
	private static void OnGetLiveTvEsportsReserve(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A4330 Offset: 0x54A4330 VA: 0x54A4330
	private static void OnGoToInternalBrowser(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A46C8 Offset: 0x54A46C8 VA: 0x54A46C8
	private static void OnGotoSocialMedia(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A4C54 Offset: 0x54A4C54 VA: 0x54A4C54
	private static void OnGotoStoreForApp(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A4F94 Offset: 0x54A4F94 VA: 0x54A4F94
	private static void OnEsportsAnnouncement(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A5234 Offset: 0x54A5234 VA: 0x54A5234
	private static void OnCanCaptureScreenshot(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A53B0 Offset: 0x54A53B0 VA: 0x54A53B0
	private static void OnGetPlayerReportAvatars(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A555C Offset: 0x54A555C VA: 0x54A555C
	private static void OnProvideLocalRes(string command, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A5F3C Offset: 0x54A5F3C VA: 0x54A5F3C
	private static void ResolveLocalResourceUrl(WebView.ILocalResProvider.Result result, out string url) { }

	// RVA: 0x54A6890 Offset: 0x54A6890 VA: 0x54A6890
	private static string BuildLocalResResponse(WebView.ILocalResProvider.Result result, string url) { }

	// RVA: 0x54A5CB4 Offset: 0x54A5CB4 VA: 0x54A5CB4
	private static void ReturnLocalResFailure(int webViewId, string promiseId, string error) { }

	// RVA: 0x54A6A20 Offset: 0x54A6A20 VA: 0x54A6A20
	private static void ReturnLocalResMessageHandlerToJavaScript(int webViewId, string promiseId, string response) { }

	// RVA: 0x54A6C20 Offset: 0x54A6C20 VA: 0x54A6C20
	private static void LogLocalResCompletion(int webViewId, string promiseId, string command, bool success, string error, long startedTimestamp, bool responseDropped = false) { }

	// RVA: 0x54A60C0 Offset: 0x54A60C0 VA: 0x54A60C0
	private static bool TryBuildLocalResourceUrl(WebView.ILocalResProvider.LocalResType localResType, string filePath, out string url) { }

	// RVA: 0x54A7114 Offset: 0x54A7114 VA: 0x54A7114
	private static bool IsPathWithinDirectory(string directoryPath, string candidatePath, StringComparison comparison) { }

	// RVA: 0x54A7224 Offset: 0x54A7224 VA: 0x54A7224
	private static string GetDirectoryPathPrefix(string directoryPath) { }

	// RVA: 0x54A73AC Offset: 0x54A73AC VA: 0x54A73AC
	private static void OnCanReadClipboardSilently(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A7D58 Offset: 0x54A7D58 VA: 0x54A7D58
	private static void OnCopyStringFromClipboard(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A78B4 Offset: 0x54A78B4 VA: 0x54A78B4
	private static bool IsClipboardUseAllowed(int webViewId, string apiName) { }

	// RVA: 0x54A82E0 Offset: 0x54A82E0 VA: 0x54A82E0
	private static bool IsDownloadUseAllowed(int webViewId, string promiseId, string apiName) { }

	// RVA: 0x54A89DC Offset: 0x54A89DC VA: 0x54A89DC
	private static string GetDownloadApiParameter(string[] parameters, int index) { }

	// RVA: 0x54A8AAC Offset: 0x54A8AAC VA: 0x54A8AAC
	private static void OnDownloadInitiate(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A9114 Offset: 0x54A9114 VA: 0x54A9114
	private static void OnDownloadCancel(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A92BC Offset: 0x54A92BC VA: 0x54A92BC
	private static void OnDownloadPause(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A9464 Offset: 0x54A9464 VA: 0x54A9464
	private static void OnDownloadResume(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A960C Offset: 0x54A960C VA: 0x54A960C
	private static void OnDownloadSetCellular(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A9B54 Offset: 0x54A9B54 VA: 0x54A9B54
	private static void OnDownloadQuery(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54A9F6C Offset: 0x54A9F6C VA: 0x54A9F6C
	private static void OnDownloadAcknowledge(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AA114 Offset: 0x54AA114 VA: 0x54AA114
	public void OnShareImage(bool success, int platform) { }

	// RVA: 0x54A0608 Offset: 0x54A0608 VA: 0x54A0608
	private static void OnCaptureAndShareScreenshot(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AA258 Offset: 0x54AA258 VA: 0x54AA258
	private static void OnDownloadImageToAlbum(string param, string[] parameters, int webViewId, string promiseId) { }

	[IteratorStateMachine]
	// RVA: 0x54AA728 Offset: 0x54AA728 VA: 0x54AA728
	private static IEnumerator _DownloadImageAndSaveToAlbum(string url, string title, string desc, int webViewId, string promiseId) { }

	// RVA: 0x54AA848 Offset: 0x54AA848 VA: 0x54AA848
	private static void OnScheduleNotify(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AAD40 Offset: 0x54AAD40 VA: 0x54AAD40
	private static void OnUnscheduleNotify(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AAF48 Offset: 0x54AAF48 VA: 0x54AAF48
	private static void OnRequestPermission(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AB31C Offset: 0x54AB31C VA: 0x54AB31C
	private static void RequestPermission(PermissionUtility.Permission permission, int webViewId, string promiseId) { }

	// RVA: 0x54ABD04 Offset: 0x54ABD04 VA: 0x54ABD04
	private static bool IsPermissionGranted(PermissionUtility.Permission permission, Dictionary<int, bool> results) { }

	// RVA: 0x54AB95C Offset: 0x54AB95C VA: 0x54AB95C
	private static bool IsSystemCalendarUseAllowed(int webViewId, PermissionUtility.Permission permission) { }

	// RVA: 0x54ABDE4 Offset: 0x54ABDE4 VA: 0x54ABDE4
	private static void OnCreateSystemCalendarEvent(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AD054 Offset: 0x54AD054 VA: 0x54AD054
	private static void OnGetSystemCalendarEvent(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AD7C0 Offset: 0x54AD7C0 VA: 0x54AD7C0
	private static void OnUpdateSystemCalendarEvent(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54ADEE0 Offset: 0x54ADEE0 VA: 0x54ADEE0
	private static void OnDeleteSystemCalendarEvent(string param, string[] parameters, int webViewId, string promiseId) { }

	// RVA: 0x54AC838 Offset: 0x54AC838 VA: 0x54AC838
	private static bool TryBuildSystemCalendarEventParams(string[] parameters, out UIModelSystemCalendar.SystemCalendarEventParams eventParams, out WebView.WebViewSystemCalendarEvent calendarEvent, out string error) { }

	// RVA: 0x54AE730 Offset: 0x54AE730 VA: 0x54AE730
	private static bool TryBuildSystemCalendarEventParamsFromEvent(string eventName, string eventId, WebView.WebViewSystemCalendarEvent calendarEvent, bool requireTrackingParams, out UIModelSystemCalendar.SystemCalendarEventParams eventParams, out string error) { }

	// RVA: 0x54ADCAC Offset: 0x54ADCAC VA: 0x54ADCAC
	private static bool TryBuildSystemCalendarEventInfoForUpdate(string[] parameters, out UIModelSystemCalendar.SystemCalendarEventInfo eventInfo, out WebView.WebViewSystemCalendarEvent calendarEvent, out string error) { }

	// RVA: 0x54AE404 Offset: 0x54AE404 VA: 0x54AE404
	private static bool TryBuildSystemCalendarEventDeleteParams(string[] parameters, out string nativeEventId, out string error) { }

	// RVA: 0x54AEE04 Offset: 0x54AEE04 VA: 0x54AEE04
	private static bool TryBuildSystemCalendarEventLookupParams(string[] parameters, out string ffEventName, out string ffEventId, out string error) { }

	// RVA: 0x54AD534 Offset: 0x54AD534 VA: 0x54AD534
	private static bool TryBuildSystemCalendarEventQueryParams(string[] parameters, out string ffEventName, out string ffEventId, out long queryStartEpochSec, out long queryEndEpochSec, out string error) { }

	// RVA: 0x54AEFD0 Offset: 0x54AEFD0 VA: 0x54AEFD0
	private static bool TryParseOptionalSystemCalendarEpochSec(string value, out long epochSec) { }

	// RVA: 0x54AECC8 Offset: 0x54AECC8 VA: 0x54AECC8
	private static UIModelSystemCalendar.SystemCalendarEventInfo ToSystemCalendarEventInfo(UIModelSystemCalendar.SystemCalendarEventParams eventParams, string nativeEventId) { }

	// RVA: 0x54AF064 Offset: 0x54AF064 VA: 0x54AF064
	private static CalendarMgr.CalendarEventParams ToCalendarEventParams(UIModelSystemCalendar.SystemCalendarEventParams eventParams) { }

	// RVA: 0x54AE560 Offset: 0x54AE560 VA: 0x54AE560
	private static bool TryParseSystemCalendarEvent(string eventJson, out WebView.WebViewSystemCalendarEvent calendarEvent, out string error) { }

	// RVA: 0x54AC4AC Offset: 0x54AC4AC VA: 0x54AC4AC
	private static bool TryParseSystemCalendarRequestPermission(string param, out bool requestPermission, out string error) { }

	// RVA: 0x54AEA28 Offset: 0x54AEA28 VA: 0x54AEA28
	private static string BuildWebViewSystemCalendarEventName(string eventName) { }

	// RVA: 0x54AEB24 Offset: 0x54AEB24 VA: 0x54AEB24
	private static bool TryResolveSystemCalendarTrackingParams(WebView.WebViewSystemCalendarEvent calendarEvent, out string ffEventName, out string ffEventId) { }

	// RVA: 0x54AF1A0 Offset: 0x54AF1A0 VA: 0x54AF1A0
	private static bool ShouldLogSystemCalendarEventDetails() { }

	// RVA: 0x54AC2CC Offset: 0x54AC2CC VA: 0x54AC2CC
	private static void LogSystemCalendarEventRawParameters(string operation, string[] parameters) { }

	// RVA: 0x54ACA1C Offset: 0x54ACA1C VA: 0x54ACA1C
	private static void LogSystemCalendarEventParsed(string operation, bool requestPermission, string ffEventName, string ffEventId, long queryStartEpochSec, long queryEndEpochSec, WebView.WebViewSystemCalendarEvent calendarEvent, object eventPayload) { }

	// RVA: 0x54AF4D4 Offset: 0x54AF4D4 VA: 0x54AF4D4
	private static string FormatSystemCalendarEventPayload(object eventPayload) { }

	// RVA: 0x54AC668 Offset: 0x54AC668 VA: 0x54AC668
	private static void LogSystemCalendarEventParseFailure(string operation, string error) { }

	// RVA: 0x54AF248 Offset: 0x54AF248 VA: 0x54AF248
	private static string FormatSystemCalendarEventRawParameters(string operation, string[] parameters) { }

	// RVA: 0x54AF59C Offset: 0x54AF59C VA: 0x54AF59C
	private static string GetSystemCalendarEventParameterName(string operation, int index) { }

	// RVA: 0x54AF7F8 Offset: 0x54AF7F8 VA: 0x54AF7F8
	private static void ReturnSystemCalendarEventResult(int webViewId, string promiseId, UIModelSystemCalendar.SystemCalendarEventInfo eventInfo, CalendarMgr.Result result) { }

	// RVA: 0x54AFA28 Offset: 0x54AFA28 VA: 0x54AFA28
	private static void ReturnSystemCalendarResult(int webViewId, string promiseId, CalendarMgr.Result result, string success) { }

	// RVA: 0x54ACE40 Offset: 0x54ACE40 VA: 0x54ACE40
	private static void ReturnSystemCalendarExceptionResult(string operation, int webViewId, string promiseId, Exception e) { }

	// RVA: 0x54AF9B0 Offset: 0x54AF9B0 VA: 0x54AF9B0
	private static bool IsSystemCalendarResultOk(CalendarMgr.Result result) { }

	// RVA: 0x54AFDB0 Offset: 0x54AFDB0 VA: 0x54AFDB0
	private static string ToWebViewSystemCalendarError(CalendarMgr.Result result) { }

	// RVA: 0x54AFBA8 Offset: 0x54AFBA8 VA: 0x54AFBA8
	private static WebView.WebViewSystemCalendarEvent ToWebViewSystemCalendarEventResult(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo) { }

	// RVA: 0x54AFEE0 Offset: 0x54AFEE0 VA: 0x54AFEE0
	public static bool CanClearData() { }

	// RVA: 0x54AFF80 Offset: 0x54AFF80 VA: 0x54AFF80
	public static void ClearData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface ILocalResProvider // TypeDefIndex: 31980
{

	// Fields
	public const string URL_SCHEME_FOR_LOCAL_RES_MAPPING = "ff-local-res";

	// Methods

	//  Slot: 0
	public abstract bool ProvideLocalRes(string command, string targetDirectory, string mimeType, string parameters, Action<WebView.ILocalResProvider.Result> complete);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LocalResType // TypeDefIndex: 31977
{

	// Fields
	public int value__; // 0x0
	public const WebView.ILocalResProvider.LocalResType PersistentDataPath = 0;
	public const WebView.ILocalResProvider.LocalResType StreamingAssets = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Result // TypeDefIndex: 31978
{

	// Fields
	public bool Success; // 0x10
	public string FilePath; // 0x18
	public string MimeType; // 0x20
	public WebView.ILocalResProvider.LocalResType LocalResType; // 0x28
	public string Error; // 0x30

	// Methods

	// RVA: 0x54B0020 Offset: 0x54B0020 VA: 0x54B0020
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Response // TypeDefIndex: 31979
{

	// Fields
	public bool Ok; // 0x10
	public string MimeType; // 0x18
	public string Url; // 0x20
	public string Error; // 0x28

	// Methods

	// RVA: 0x54B0028 Offset: 0x54B0028 VA: 0x54B0028
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class LocalResRoot // TypeDefIndex: 31981
{

	// Fields
	public string Host; // 0x10
	public string RootPath; // 0x18
	public string PermittedDir; // 0x20

	// Methods

	// RVA: 0x54B0030 Offset: 0x54B0030 VA: 0x54B0030
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Rect // TypeDefIndex: 31982
{

	// Fields
	public float x; // 0x10
	public float y; // 0x14
	public float width; // 0x18
	public float height; // 0x1C

	// Methods

	// RVA: 0x54B0038 Offset: 0x54B0038 VA: 0x54B0038
	public void .ctor() { }

	// RVA: 0x54B0040 Offset: 0x54B0040 VA: 0x54B0040
	public void .ctor(UIWidget widget) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class iOSWebViewApplicationNameForUserAgentCustomization // TypeDefIndex: 31983
{

	// Fields
	public Func<string> Customization; // 0x10

	// Methods

	// RVA: 0x54B01F8 Offset: 0x54B01F8 VA: 0x54B01F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FallbackStatus // TypeDefIndex: 31984
{

	// Fields
	public int value__; // 0x0
	public const WebView.FallbackStatus None = 0;
	public const WebView.FallbackStatus Url = 1;
	public const WebView.FallbackStatus Hide = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class QualityLevel // TypeDefIndex: 31985
{

	// Fields
	public int level; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x54B0200 Offset: 0x54B0200 VA: 0x54B0200
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class WebViewDownloadTaskRecord // TypeDefIndex: 31986
{

	// Fields
	public string taskId; // 0x10
	public string source; // 0x18
	public string status; // 0x20
	public string outputPath; // 0x28
	public string mediaId; // 0x30
	public string errorType; // 0x38
	public string errorCode; // 0x40
	public string errorMsg; // 0x48
	public long totalBytes; // 0x50
	public long downloadedBytes; // 0x58
	public int chunkSize; // 0x60
	public bool mediaSaved; // 0x64
	public bool sourceFileCanBeDeleted; // 0x65

	// Methods

	// RVA: 0x54B0208 Offset: 0x54B0208 VA: 0x54B0208
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class WebViewDownloadTaskStore // TypeDefIndex: 31987
{

	// Fields
	public List<WebView.WebViewDownloadTaskRecord> tasks; // 0x10

	// Methods

	// RVA: 0x54B0218 Offset: 0x54B0218 VA: 0x54B0218
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class WebViewDownloadTaskObserver : DownloadMgr.IObserver // TypeDefIndex: 31991
{

	// Fields
	private const string TASK_STORE_FILE = "WebViewDownloadTasks.json";
	private const string STATUS_SAVING_TO_ALBUM = "SavingToMediaMgr";
	private static readonly WebView.WebViewDownloadTaskObserver _Instance; // 0x0
	private readonly Dictionary<string, WebView.WebViewDownloadTaskRecord> _Tasks; // 0x10
	private bool _Initialized; // 0x18
	private string _StoreDirectory; // 0x20
	private string _StorePath; // 0x28

	// Properties
	public static WebView.WebViewDownloadTaskObserver Instance { get; }

	// Methods

	// RVA: 0x54B02A4 Offset: 0x54B02A4 VA: 0x54B02A4
	public static WebView.WebViewDownloadTaskObserver get_Instance() { }

	// RVA: 0x54B0350 Offset: 0x54B0350 VA: 0x54B0350
	public void Initialize() { }

	// RVA: 0x54B09D8 Offset: 0x54B09D8 VA: 0x54B09D8
	public void Start(string source, Nullable<bool> chunked, Nullable<int> chunkSize, Action<string, string> callback) { }

	// RVA: 0x54B0C50 Offset: 0x54B0C50 VA: 0x54B0C50
	public bool Cancel(string taskId) { }

	// RVA: 0x54B0E2C Offset: 0x54B0E2C VA: 0x54B0E2C
	public bool Pause(string taskId) { }

	// RVA: 0x54B1008 Offset: 0x54B1008 VA: 0x54B1008
	public bool Resume(string taskId) { }

	// RVA: 0x54B11E4 Offset: 0x54B11E4 VA: 0x54B11E4
	public bool SetDownloadWithCellular(bool allow) { }

	// RVA: 0x54B125C Offset: 0x54B125C VA: 0x54B125C
	public bool Acknowledge(string taskId) { }

	// RVA: 0x54B1A94 Offset: 0x54B1A94 VA: 0x54B1A94
	public void Query(string taskId, Action<WebView.WebViewDownloadTaskRecord> callback) { }

	// RVA: 0x54B1D8C Offset: 0x54B1D8C VA: 0x54B1D8C
	private void SetMediaQueryError(WebView.WebViewDownloadTaskRecord task, string error) { }

	// RVA: 0x54B1FC4 Offset: 0x54B1FC4 VA: 0x54B1FC4
	private static void InvokeQueryCallback(WebView.WebViewDownloadTaskRecord task, Action<WebView.WebViewDownloadTaskRecord> callback) { }

	// RVA: 0x54B2178 Offset: 0x54B2178 VA: 0x54B2178 Slot: 4
	public void OnDownloadCompleted(DownloadMgr.TaskStatus status) { }

	// RVA: 0x54B2970 Offset: 0x54B2970 VA: 0x54B2970 Slot: 5
	public void OnDownloadFailed(DownloadMgr.TaskStatus status) { }

	// RVA: 0x54B2A88 Offset: 0x54B2A88 VA: 0x54B2A88 Slot: 6
	public void OnDownloadCancelled(DownloadMgr.TaskStatus status) { }

	// RVA: 0x54B252C Offset: 0x54B252C VA: 0x54B252C
	private WebView.WebViewDownloadTaskRecord GetTrackedTask(DownloadMgr.TaskStatus status) { }

	// RVA: 0x54B26DC Offset: 0x54B26DC VA: 0x54B26DC
	private void Fail(WebView.WebViewDownloadTaskRecord task, string errorType, string errorCode, string errorMsg) { }

	// RVA: 0x54B2614 Offset: 0x54B2614 VA: 0x54B2614
	private static void CopyStatus(WebView.WebViewDownloadTaskRecord task, DownloadMgr.TaskStatus status) { }

	// RVA: 0x54B2BB8 Offset: 0x54B2BB8 VA: 0x54B2BB8
	private static string GetTargetDirectory() { }

	// RVA: 0x54B0BD4 Offset: 0x54B0BD4 VA: 0x54B0BD4
	private static void EnsureLegacyStoragePermission(Action<bool> callback) { }

	// RVA: 0x54B1600 Offset: 0x54B1600 VA: 0x54B1600
	private bool SaveTasks() { }

	// RVA: 0x54B06D0 Offset: 0x54B06D0 VA: 0x54B06D0
	private void RecoverTaskStoreFiles() { }

	// RVA: 0x54B2FE4 Offset: 0x54B2FE4 VA: 0x54B2FE4
	private static bool IsValidTaskStore(string path) { }

	// RVA: 0x54B2CFC Offset: 0x54B2CFC VA: 0x54B2CFC
	private static void ReplaceTaskStoreFile(string tempPath, string path) { }

	// RVA: 0x54B1464 Offset: 0x54B1464 VA: 0x54B1464
	private static void DeleteFile(string path) { }

	// RVA: 0x54B3110 Offset: 0x54B3110 VA: 0x54B3110
	public void .ctor() { }

	// RVA: 0x54B319C Offset: 0x54B319C VA: 0x54B319C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 31988
{

	// Fields
	public Action<string, string> callback; // 0x10
	public string source; // 0x18
	public Nullable<bool> chunked; // 0x20
	public Nullable<int> chunkSize; // 0x24
	public WebView.WebViewDownloadTaskObserver <>4__this; // 0x30

	// Methods

	// RVA: 0x54B0BCC Offset: 0x54B0BCC VA: 0x54B0BCC
	public void .ctor() { }

	// RVA: 0x54B3274 Offset: 0x54B3274 VA: 0x54B3274
	internal void <Start>b__0(bool granted) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 31989
{

	// Fields
	public bool callbackCompleted; // 0x10
	public Action<WebView.WebViewDownloadTaskRecord> callback; // 0x18
	public WebView.WebViewDownloadTaskRecord task; // 0x20
	public Action<WebView.WebViewDownloadTaskRecord> complete; // 0x28
	public WebView.WebViewDownloadTaskObserver <>4__this; // 0x30
	public Action<string, bool, string> <>9__2; // 0x38

	// Methods

	// RVA: 0x54B1D84 Offset: 0x54B1D84 VA: 0x54B1D84
	public void .ctor() { }

	// RVA: 0x54B3734 Offset: 0x54B3734 VA: 0x54B3734
	internal void <Query>b__0(WebView.WebViewDownloadTaskRecord result) { }

	// RVA: 0x54B37D8 Offset: 0x54B37D8 VA: 0x54B37D8
	internal void <Query>b__1(DownloadMgr.TaskStatus status) { }

	// RVA: 0x54B3AAC Offset: 0x54B3AAC VA: 0x54B3AAC
	internal void <Query>b__2(string nativeIdentifier, bool exists, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 31990
{

	// Fields
	public WebView.WebViewDownloadTaskObserver <>4__this; // 0x10
	public WebView.WebViewDownloadTaskRecord task; // 0x18
	public Action<string, string, string> <>9__2; // 0x20
	public Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> <>9__1; // 0x28

	// Methods

	// RVA: 0x54B2524 Offset: 0x54B2524 VA: 0x54B2524
	public void .ctor() { }

	// RVA: 0x54B3CE0 Offset: 0x54B3CE0 VA: 0x54B3CE0
	internal void <OnDownloadCompleted>b__0(bool granted) { }

	// RVA: 0x54B3F10 Offset: 0x54B3F10 VA: 0x54B3F10
	internal void <OnDownloadCompleted>b__1(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, MediaMgr.MediaAuthStatus authStatus, string authError) { }

	// RVA: 0x54B41F0 Offset: 0x54B41F0 VA: 0x54B41F0
	internal void <OnDownloadCompleted>b__2(string filePath, string mediaId, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class DownloadApiError // TypeDefIndex: 31992
{

	// Fields
	public string errorType; // 0x10
	public string errorCode; // 0x18
	public string errorMsg; // 0x20

	// Methods

	// RVA: 0x54B47C8 Offset: 0x54B47C8 VA: 0x54B47C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class WebViewCaptureScreenshotResult // TypeDefIndex: 31993
{

	// Fields
	public string Error; // 0x10
	public int[] Platforms; // 0x18

	// Methods

	// RVA: 0x54B47D0 Offset: 0x54B47D0 VA: 0x54B47D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class DownloadImageToAlbumFlag // TypeDefIndex: 31994
{

	// Fields
	public const int OK = 0;
	public const int NO_URL = 1;
	public const int MALFORMED_URL = 2;
	public const int NO_PARAMS = 3;
	public const int FAIL_NETWORK = 4;
	public const int FAIL_ALBUM = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class DownloadImageToAlbumResult // TypeDefIndex: 31995
{

	// Fields
	public int Flag; // 0x10
	public string Msg; // 0x18

	// Methods

	// RVA: 0x54B47D8 Offset: 0x54B47D8 VA: 0x54B47D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class WebViewNotifyExtras // TypeDefIndex: 31996
{

	// Fields
	public string DeepLink; // 0x10
	public int Times; // 0x18
	public int Interval_S; // 0x1C

	// Methods

	// RVA: 0x54B47E0 Offset: 0x54B47E0 VA: 0x54B47E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class WebViewSystemCalendarEvent // TypeDefIndex: 31997
{

	// Fields
	public string EventName; // 0x10
	public string EventId; // 0x18
	public string NativeEventId; // 0x20
	public string Title; // 0x28
	public string Content; // 0x30
	public string DeepLink; // 0x38
	public string DeepLinkToApp; // 0x40
	public long StartEpochSec; // 0x48
	public long EndEpochSec; // 0x50
	public int[] NotifyBeforeMins; // 0x58
	public int RecurrenceInterval; // 0x60
	public int RecurrencePeriod; // 0x64
	public long RecurrenceUntilEpochSec; // 0x68
	public int RecurrenceCount; // 0x70

	// Methods

	// RVA: 0x54B47E8 Offset: 0x54B47E8 VA: 0x54B47E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class WebPage // TypeDefIndex: 31998
{

	// Properties
	public static bool AnimateOpenClose { get; }

	// Methods

	// RVA: 0x54B47F0 Offset: 0x54B47F0 VA: 0x54B47F0
	public static bool get_AnimateOpenClose() { }

	// RVA: 0x54B4834 Offset: 0x54B4834 VA: 0x54B4834
	public static bool IsSupported() { }

	// RVA: 0x54B48CC Offset: 0x54B48CC VA: 0x54B48CC
	public static void OpenWebPage(string url) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 31999
{

	// Fields
	public static readonly WebView.<>c <>9; // 0x0
	public static Action<int, UnityWebView.JavaScriptResult> <>9__98_0; // 0x8
	public static Action<int, string, string> <>9__145_0; // 0x10
	public static Action<int, UnityWebView.JavaScriptResult> <>9__150_0; // 0x18
	public static Converter<int, string> <>9__178_3; // 0x20

	// Methods

	// RVA: 0x54B49C4 Offset: 0x54B49C4 VA: 0x54B49C4
	private static void .cctor() { }

	// RVA: 0x54B4A28 Offset: 0x54B4A28 VA: 0x54B4A28
	public void .ctor() { }

	// RVA: 0x54B4A30 Offset: 0x54B4A30 VA: 0x54B4A30
	internal string <.cctor>b__8_0() { }

	// RVA: 0x54B4A84 Offset: 0x54B4A84 VA: 0x54B4A84
	internal void <ReturnMessageHandlerToJavaScript>b__98_0(int _webViewId, UnityWebView.JavaScriptResult javaScriptResult) { }

	// RVA: 0x54B4AF0 Offset: 0x54B4AF0 VA: 0x54B4AF0
	internal void <OnGetPlayerReportAvatars>b__145_0(int id, string promise, string result) { }

	// RVA: 0x54B4B74 Offset: 0x54B4B74 VA: 0x54B4B74
	internal void <ReturnLocalResMessageHandlerToJavaScript>b__150_0(int returnedWebViewId, UnityWebView.JavaScriptResult result) { }

	// RVA: 0x54B4D80 Offset: 0x54B4D80 VA: 0x54B4D80
	internal string <OnCaptureAndShareScreenshot>b__178_3(int i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 32000
{

	// Fields
	public string promiseId; // 0x10

	// Methods

	// RVA: 0x54B4DA8 Offset: 0x54B4DA8 VA: 0x54B4DA8
	public void .ctor() { }

	// RVA: 0x54B4DB0 Offset: 0x54B4DB0 VA: 0x54B4DB0
	internal void <OnGetUserAgent>b__0(int _webViewId, string userAgent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 32001
{

	// Fields
	public int completionState; // 0x10
	public int webViewId; // 0x14
	public string promiseId; // 0x18
	public string command; // 0x20
	public long startedTimestamp; // 0x28

	// Methods

	// RVA: 0x54B4E38 Offset: 0x54B4E38 VA: 0x54B4E38
	public void .ctor() { }

	// RVA: 0x54B4E40 Offset: 0x54B4E40 VA: 0x54B4E40
	internal void <OnProvideLocalRes>b__0(WebView.ILocalResProvider.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_1 // TypeDefIndex: 32002
{

	// Fields
	public WebView.ILocalResProvider.Result result; // 0x10
	public WebView.<>c__DisplayClass146_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x54B4F78 Offset: 0x54B4F78 VA: 0x54B4F78
	public void .ctor() { }

	// RVA: 0x54B4F80 Offset: 0x54B4F80 VA: 0x54B4F80
	internal void <OnProvideLocalRes>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 32003
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B51F8 Offset: 0x54B51F8 VA: 0x54B51F8
	public void .ctor() { }

	// RVA: 0x54B5200 Offset: 0x54B5200 VA: 0x54B5200
	internal void <OnDownloadInitiate>b__0(string taskId, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass172_0 // TypeDefIndex: 32004
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B5410 Offset: 0x54B5410 VA: 0x54B5410
	public void .ctor() { }

	// RVA: 0x54B5418 Offset: 0x54B5418 VA: 0x54B5418
	internal void <OnDownloadQuery>b__0(WebView.WebViewDownloadTaskRecord status) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 32005
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18
	public Action <>9__2; // 0x20

	// Methods

	// RVA: 0x54B54E8 Offset: 0x54B54E8 VA: 0x54B54E8
	public void .ctor() { }

	// RVA: 0x54B54F0 Offset: 0x54B54F0 VA: 0x54B54F0
	internal void <OnCaptureAndShareScreenshot>b__0(string filePath) { }

	// RVA: 0x54B5A14 Offset: 0x54B5A14 VA: 0x54B5A14
	internal void <OnCaptureAndShareScreenshot>b__2() { }

	// RVA: 0x54B5F8C Offset: 0x54B5F8C VA: 0x54B5F8C
	internal void <OnCaptureAndShareScreenshot>b__1(string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass182_0 // TypeDefIndex: 32006
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B60E8 Offset: 0x54B60E8 VA: 0x54B60E8
	public void .ctor() { }

	// RVA: 0x54B60F0 Offset: 0x54B60F0 VA: 0x54B60F0
	internal void <_DownloadImageAndSaveToAlbum>b__0(byte[] data, string nativeId, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 32007
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B6298 Offset: 0x54B6298 VA: 0x54B6298
	public void .ctor() { }

	// RVA: 0x54B62A0 Offset: 0x54B62A0 VA: 0x54B62A0
	internal void <OnScheduleNotify>b__0(bool result, string msg) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass193_0 // TypeDefIndex: 32008
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B632C Offset: 0x54B632C VA: 0x54B632C
	public void .ctor() { }

	// RVA: 0x54B6334 Offset: 0x54B6334 VA: 0x54B6334
	internal void <OnUnscheduleNotify>b__0(bool result, string msg) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass195_0 // TypeDefIndex: 32009
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18
	public PermissionUtility.Permission permission; // 0x20
	public PermissionUtility.OnPermissionsResult <>9__1; // 0x28

	// Methods

	// RVA: 0x54B63C0 Offset: 0x54B63C0 VA: 0x54B63C0
	public void .ctor() { }

	// RVA: 0x54B63C8 Offset: 0x54B63C8 VA: 0x54B63C8
	internal void <RequestPermission>b__1(Dictionary<int, bool> results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass195_1 // TypeDefIndex: 32010
{

	// Fields
	public int[] permissions; // 0x10
	public WebView.<>c__DisplayClass195_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x54B64B4 Offset: 0x54B64B4 VA: 0x54B64B4
	public void .ctor() { }

	// RVA: 0x54B64BC Offset: 0x54B64BC VA: 0x54B64BC
	internal void <RequestPermission>b__0(bool granted) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass198_0 // TypeDefIndex: 32011
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B6624 Offset: 0x54B6624 VA: 0x54B6624
	public void .ctor() { }

	// RVA: 0x54B662C Offset: 0x54B662C VA: 0x54B662C
	internal void <OnCreateSystemCalendarEvent>b__0(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo, CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass199_0 // TypeDefIndex: 32012
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B66B4 Offset: 0x54B66B4 VA: 0x54B66B4
	public void .ctor() { }

	// RVA: 0x54B66BC Offset: 0x54B66BC VA: 0x54B66BC
	internal void <OnGetSystemCalendarEvent>b__0(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo, CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass200_0 // TypeDefIndex: 32013
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B6744 Offset: 0x54B6744 VA: 0x54B6744
	public void .ctor() { }

	// RVA: 0x54B674C Offset: 0x54B674C VA: 0x54B674C
	internal void <OnUpdateSystemCalendarEvent>b__0(UIModelSystemCalendar.SystemCalendarEventInfo updatedEventInfo, CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass201_0 // TypeDefIndex: 32014
{

	// Fields
	public int webViewId; // 0x10
	public string promiseId; // 0x18

	// Methods

	// RVA: 0x54B67D4 Offset: 0x54B67D4 VA: 0x54B67D4
	public void .ctor() { }

	// RVA: 0x54B67DC Offset: 0x54B67DC VA: 0x54B67DC
	internal void <OnDeleteSystemCalendarEvent>b__0(CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 32015
{

	// Fields
	public Action<bool> callback; // 0x10

	// Methods

	// RVA: 0x54B6880 Offset: 0x54B6880 VA: 0x54B6880
	public void .ctor() { }

	// RVA: 0x54B6888 Offset: 0x54B6888 VA: 0x54B6888
	internal void <CheckForFaulty>b__0(bool b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 32016
{

	// Fields
	public Action onContinue; // 0x10
	public string text; // 0x18

	// Methods

	// RVA: 0x54B69C4 Offset: 0x54B69C4 VA: 0x54B69C4
	public void .ctor() { }

	// RVA: 0x54B69CC Offset: 0x54B69CC VA: 0x54B69CC
	internal void <Check>b__0(bool faulty) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_DownloadImageAndSaveToAlbum>d__182 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32017
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int webViewId; // 0x20
	public string promiseId; // 0x28
	public string url; // 0x30
	private WebView.<>c__DisplayClass182_0 <>8__1; // 0x38
	public string title; // 0x40
	public string desc; // 0x48
	private UnityWebRequest <unityWebRequest>5__2; // 0x50
	private DownloadHandlerBuffer <downloadHandlerBuffer>5__3; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54B6D74 Offset: 0x54B6D74 VA: 0x54B6D74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54B6DA0 Offset: 0x54B6DA0 VA: 0x54B6DA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54B6E98 Offset: 0x54B6E98 VA: 0x54B6E98 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x54B7514 Offset: 0x54B7514 VA: 0x54B7514
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x54B7628 Offset: 0x54B7628 VA: 0x54B7628 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54B7630 Offset: 0x54B7630 VA: 0x54B7630 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54B7670 Offset: 0x54B7670 VA: 0x54B7670 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

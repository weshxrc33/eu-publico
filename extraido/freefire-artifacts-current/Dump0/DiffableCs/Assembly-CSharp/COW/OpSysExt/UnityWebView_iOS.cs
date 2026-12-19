// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public static class UnityWebView_iOS // TypeDefIndex: 32467
{

	// Fields
	private static bool _SendConsoleMessagesToUnity; // 0x0
	private const int USER_SCRIPT_INJECTION_TIME_DOC_START = 0;
	private const int USER_SCRIPT_INJECTION_TIME_DOC_END = 1;
	private const string UNITY_LOGGER = "unityLogger";
	private const string USER_SCRIPT_KEY_DISABLE_SCALING = "DisableScaling";

	// Methods

	// RVA: 0x562017C Offset: 0x562017C VA: 0x562017C
	public static string GetWebViewDeviceSystemVersion() { }

	// RVA: 0x56174D0 Offset: 0x56174D0 VA: 0x56174D0
	public static void SetUnitySendMessageGameObjectName(string name) { }

	// RVA: 0x5617860 Offset: 0x5617860 VA: 0x5617860
	public static void SetWebContentDebuggingEnabled(bool enabled) { }

	// RVA: 0x56175B0 Offset: 0x56175B0 VA: 0x56175B0
	public static void SetSendConsoleMessagesToUnity(bool send) { }

	// RVA: 0x5617F8C Offset: 0x5617F8C VA: 0x5617F8C
	public static int Open(string url, float x, float y, float width, float height, UnityWebView.WebViewParameters parameters) { }

	// RVA: 0x5618608 Offset: 0x5618608 VA: 0x5618608
	public static void Close(int webViewId) { }

	// RVA: 0x56189E0 Offset: 0x56189E0 VA: 0x56189E0
	public static void CloseAll() { }

	// RVA: 0x56203D0 Offset: 0x56203D0 VA: 0x56203D0
	public static void Move(int webViewId, float x, float y, float width, float height) { }

	// RVA: 0x56197A8 Offset: 0x56197A8 VA: 0x56197A8
	public static bool CanGoBackward(int webViewId) { }

	// RVA: 0x5619A48 Offset: 0x5619A48 VA: 0x5619A48
	public static bool CanGoForward(int webViewId) { }

	// RVA: 0x5619B2C Offset: 0x5619B2C VA: 0x5619B2C
	public static void GoBackward(int webViewId) { }

	// RVA: 0x5619C0C Offset: 0x5619C0C VA: 0x5619C0C
	public static void GoForward(int webViewId) { }

	// RVA: 0x5618D88 Offset: 0x5618D88 VA: 0x5618D88
	public static void Reload(int webViewId) { }

	// RVA: 0x5618F60 Offset: 0x5618F60 VA: 0x5618F60
	public static void RedirectTo(int webViewId, string url) { }

	// RVA: 0x5619164 Offset: 0x5619164 VA: 0x5619164
	public static void LoadHTML(int webViewId, string html, string canonicalUrlForHTML, string baseUrlForHTML) { }

	// RVA: 0x5619D00 Offset: 0x5619D00 VA: 0x5619D00
	public static string GetURL(int webViewId) { }

	// RVA: 0x561A028 Offset: 0x561A028 VA: 0x561A028
	public static float GetLoadingProgress(int webViewId) { }

	// RVA: 0x561A10C Offset: 0x561A10C VA: 0x561A10C
	public static bool IsLoading(int webViewId) { }

	// RVA: 0x561A26C Offset: 0x561A26C VA: 0x561A26C
	public static void SetNameInJavaScript(string name) { }

	// RVA: 0x5616AB4 Offset: 0x5616AB4 VA: 0x5616AB4
	public static void SetLocalResourceUrlScheme(string scheme) { }

	// RVA: 0x5616D0C Offset: 0x5616D0C VA: 0x5616D0C
	public static void MapLocalResourceRoot(string host, string rootPath) { }

	// RVA: 0x5616DA0 Offset: 0x5616DA0 VA: 0x5616DA0
	public static void AddLocalResourcePermittedDir(string host, string permittedDir) { }

	// RVA: 0x561C910 Offset: 0x561C910 VA: 0x561C910
	public static string RunJavaScript(int webViewId, string jsCode, string callback, string id) { }

	// RVA: 0x561D66C Offset: 0x561D66C VA: 0x561D66C
	public static bool CanClearCookies() { }

	// RVA: 0x561D848 Offset: 0x561D848 VA: 0x561D848
	public static void ClearCookies() { }

	// RVA: 0x561D6C0 Offset: 0x561D6C0 VA: 0x561D6C0
	public static bool CanClearCache() { }

	// RVA: 0x561D890 Offset: 0x561D890 VA: 0x561D890
	public static void ClearCache() { }

	// RVA: 0x561D930 Offset: 0x561D930 VA: 0x561D930
	public static void ShowWebView(int webViewId) { }

	// RVA: 0x561DBB0 Offset: 0x561DBB0 VA: 0x561DBB0
	public static void HideWebView(int webViewId) { }

	// RVA: 0x561DE74 Offset: 0x561DE74 VA: 0x561DE74
	public static bool CanCaptureScreenshot() { }

	// RVA: 0x561E09C Offset: 0x561E09C VA: 0x561E09C
	public static bool CaptureScreenshot(int webViewId, string fileName) { }

	// RVA: 0x561E190 Offset: 0x561E190 VA: 0x561E190
	public static bool SupportSafari() { }

	// RVA: 0x561E270 Offset: 0x561E270 VA: 0x561E270
	public static void OpenSafari(string url, bool animated) { }

	// RVA: 0x5620818 Offset: 0x5620818 VA: 0x5620818
	public static void CloseSafari(bool animated) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class _ // TypeDefIndex: 32466
{

	// Methods

	// RVA: 0x56201E4 Offset: 0x56201E4 VA: 0x56201E4
	public static extern string getWebViewDeviceSystemVersion() { }

	// RVA: 0x5620218 Offset: 0x5620218 VA: 0x5620218
	public static extern void setWebViewUnityGameObjectName(string name) { }

	// RVA: 0x5620268 Offset: 0x5620268 VA: 0x5620268
	public static extern void setWebViewWebContentDebuggingEnabled(bool enabled) { }

	// RVA: 0x56202DC Offset: 0x56202DC VA: 0x56202DC
	public static extern void createUserScript(string key, string script, int injectionTime, bool mainFrameOnly) { }

	// RVA: 0x562026C Offset: 0x562026C VA: 0x562026C
	public static extern void deleteUserScript(string key) { }

	// RVA: 0x562033C Offset: 0x562033C VA: 0x562033C
	public static extern int openWebView(string url, float x, float y, float width, float height, string parameters) { }

	// RVA: 0x56203C8 Offset: 0x56203C8 VA: 0x56203C8
	public static extern void closeWebView(int webViewId) { }

	// RVA: 0x56203CC Offset: 0x56203CC VA: 0x56203CC
	public static extern void closeAllWebViews() { }

	// RVA: 0x5620480 Offset: 0x5620480 VA: 0x5620480
	public static extern void moveWebView(int webViewId, float x, float y, float width, float height) { }

	// RVA: 0x5620484 Offset: 0x5620484 VA: 0x5620484
	public static extern bool canWebViewGoBackward(int webViewId) { }

	// RVA: 0x56204A0 Offset: 0x56204A0 VA: 0x56204A0
	public static extern bool canWebViewGoForward(int webViewId) { }

	// RVA: 0x56204BC Offset: 0x56204BC VA: 0x56204BC
	public static extern void makeWebViewGoBackward(int webViewId) { }

	// RVA: 0x56204C0 Offset: 0x56204C0 VA: 0x56204C0
	public static extern void makeWebViewGoForward(int webViewId) { }

	// RVA: 0x56204C4 Offset: 0x56204C4 VA: 0x56204C4
	public static extern void reloadWebView(int webViewId) { }

	// RVA: 0x56204C8 Offset: 0x56204C8 VA: 0x56204C8
	public static extern void redirectWebViewTo(int webViewId, string url) { }

	// RVA: 0x5620500 Offset: 0x5620500 VA: 0x5620500
	public static extern void loadHTML_WebView(int webViewId, string html, string canonicalUrlForHTML, string baseUrlForHTML) { }

	// RVA: 0x5620578 Offset: 0x5620578 VA: 0x5620578
	public static extern string getWebViewURL(int webViewId) { }

	// RVA: 0x56205AC Offset: 0x56205AC VA: 0x56205AC
	public static extern double getWebViewLoadingProgress(int webViewId) { }

	// RVA: 0x56205B0 Offset: 0x56205B0 VA: 0x56205B0
	public static extern bool isWebViewLoading(int webViewId) { }

	// RVA: 0x5620294 Offset: 0x5620294 VA: 0x5620294
	public static extern void setNameAndCallbackInJavaScript_WebView(string name, string callback) { }

	// RVA: 0x56205CC Offset: 0x56205CC VA: 0x56205CC
	public static extern void setWebViewLocalResourceUrlScheme(string scheme) { }

	// RVA: 0x56205F4 Offset: 0x56205F4 VA: 0x56205F4
	public static extern void mapWebViewLocalResourceRoot(string host, string rootPath) { }

	// RVA: 0x562063C Offset: 0x562063C VA: 0x562063C
	public static extern void addWebViewLocalResourcePermittedDir(string host, string permittedDir) { }

	// RVA: 0x5620684 Offset: 0x5620684 VA: 0x5620684
	public static extern string runJavaScript_WebView(int webViewId, string code, string callback, string id) { }

	// RVA: 0x5620720 Offset: 0x5620720 VA: 0x5620720
	public static extern bool canClearWebViewCookies() { }

	// RVA: 0x562073C Offset: 0x562073C VA: 0x562073C
	public static extern void clearWebViewCookies() { }

	// RVA: 0x5620740 Offset: 0x5620740 VA: 0x5620740
	public static extern bool canClearWebViewCache() { }

	// RVA: 0x562075C Offset: 0x562075C VA: 0x562075C
	public static extern void clearWebViewCache() { }

	// RVA: 0x5620760 Offset: 0x5620760 VA: 0x5620760
	public static extern void showWebView(int webViewId) { }

	// RVA: 0x5620764 Offset: 0x5620764 VA: 0x5620764
	public static extern void hideWebView(int webViewId) { }

	// RVA: 0x5620768 Offset: 0x5620768 VA: 0x5620768
	public static extern bool canCaptureScreenshot() { }

	// RVA: 0x5620784 Offset: 0x5620784 VA: 0x5620784
	public static extern bool captureScreenshot(int webViewId, string fileName) { }

	// RVA: 0x56207CC Offset: 0x56207CC VA: 0x56207CC
	public static extern bool supportSafari() { }

	// RVA: 0x5620240 Offset: 0x5620240 VA: 0x5620240
	public static extern void setSafariUnityGameObjectName(string gameObjectName) { }

	// RVA: 0x562087C Offset: 0x562087C VA: 0x562087C
	public static extern void setSafariBarTintColor(float red, float green, float blue, float alpha) { }

	// RVA: 0x5620880 Offset: 0x5620880 VA: 0x5620880
	public static extern void setSafariControlTintColor(float red, float green, float blue, float alpha) { }

	// RVA: 0x56207E8 Offset: 0x56207E8 VA: 0x56207E8
	public static extern void openSafari(string url, bool animated) { }

	// RVA: 0x5620878 Offset: 0x5620878 VA: 0x5620878
	public static extern void closeSafari(bool animated) { }
}

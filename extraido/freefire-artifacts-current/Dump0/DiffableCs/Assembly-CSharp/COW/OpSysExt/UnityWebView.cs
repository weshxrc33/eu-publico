// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public class UnityWebView : OpSysExt // TypeDefIndex: 32455
{

	// Fields
	[CompilerGenerated]
	private static string <JavaScriptName>k__BackingField; // 0x0
	private static string _LocalResourceUrlScheme; // 0x8
	private static Action<string> OnLog; // 0x10
	private static Action<string> OnLogError; // 0x18
	private static Action<int, UnityWebView.WebViewError, long> OnWebViewError; // 0x20
	private static Action<int, UnityWebView.WebViewHttpError, long> OnWebViewHttpError; // 0x28
	private static Action<string> OnForceCloseAll; // 0x30
	[CompilerGenerated]
	private static bool <UseJavaScriptInjection>k__BackingField; // 0x38
	[CompilerGenerated]
	private static bool <UseMediaManipulationOnHideAndShowByJavaScript>k__BackingField; // 0x39
	private static Dictionary<string, UnityWebView.JavaScriptMessageHandler> _JavaScriptMessageHandlers; // 0x40
	private const string PROMISE_ID_KEY = "PromiseId";
	private static Dictionary<int, Dictionary<string, Action<int, UnityWebView.JavaScriptResult>>> _JavaScriptCallbacks; // 0x48
	private static int _JavaScriptEchoId; // 0x50
	private static string _JavaScriptEchoMsg; // 0x58
	public const string NATIVE_TO_JAVASCRIPT_PROMISE_THEN = "nativePromiseThen";

	// Properties
	public static string JavaScriptName { get; set; }
	public static bool UseJavaScriptInjection { get; set; }
	public static bool UseMediaManipulationOnHideAndShowByJavaScript { get; set; }

	// Methods

	// RVA: 0x5616544 Offset: 0x5616544 VA: 0x5616544
	protected void .ctor() { }

	// RVA: 0x561654C Offset: 0x561654C VA: 0x561654C
	public static void Init() { }

	[CompilerGenerated]
	// RVA: 0x56167B0 Offset: 0x56167B0 VA: 0x56167B0
	public static string get_JavaScriptName() { }

	[CompilerGenerated]
	// RVA: 0x561682C Offset: 0x561682C VA: 0x561682C
	private static void set_JavaScriptName(string value) { }

	// RVA: 0x5616898 Offset: 0x5616898 VA: 0x5616898
	public static void SetLocalResourceUrlScheme(string scheme) { }

	// RVA: 0x5616B24 Offset: 0x5616B24 VA: 0x5616B24
	public static bool MapLocalResourcePath(string host, UnityWebView.LocalResPath localResPath) { }

	// RVA: 0x5616E34 Offset: 0x5616E34 VA: 0x5616E34
	public static void SetLogCallbacks(Action<string> onLog, Action<string> onLogError) { }

	// RVA: 0x5616F00 Offset: 0x5616F00 VA: 0x5616F00
	public static void SetWebViewErrorCallbacks(Action<int, UnityWebView.WebViewError, long> onWebViewError, Action<int, UnityWebView.WebViewHttpError, long> onWebViewHttpError) { }

	// RVA: 0x5616FCC Offset: 0x5616FCC VA: 0x5616FCC
	internal static void ReportWebViewError(int webViewId, UnityWebView.WebViewError error, long timestamp) { }

	// RVA: 0x56170DC Offset: 0x56170DC VA: 0x56170DC
	internal static void ReportWebViewHttpError(int webViewId, UnityWebView.WebViewHttpError httpError, long timestamp) { }

	// RVA: 0x56171EC Offset: 0x56171EC VA: 0x56171EC
	public static void SetForceCloseAllHandler(Action<string> closeAll) { }

	// RVA: 0x56172A8 Offset: 0x56172A8 VA: 0x56172A8
	internal static void ForceCloseAll(string msg) { }

	// RVA: 0x5617390 Offset: 0x5617390 VA: 0x5617390
	internal static void Log(string log) { }

	// RVA: 0x56169D4 Offset: 0x56169D4 VA: 0x56169D4
	internal static void LogError(string logError) { }

	// RVA: 0x5617470 Offset: 0x5617470 VA: 0x5617470
	public static void SetUnitySendMessageGameObjectName(string gameObjectName) { }

	// RVA: 0x5617558 Offset: 0x5617558 VA: 0x5617558
	public static void SetSendConsoleMessagesToUnity(bool send) { }

	// RVA: 0x56177D8 Offset: 0x56177D8 VA: 0x56177D8
	public static void SetWebContentDebuggingEnabled(bool enabled) { }

	// RVA: 0x56178C0 Offset: 0x56178C0 VA: 0x56178C0
	public static void SetCaptureScreenshotImpl(int implementation) { }

	[CompilerGenerated]
	// RVA: 0x561791C Offset: 0x561791C VA: 0x561791C
	public static bool get_UseJavaScriptInjection() { }

	[CompilerGenerated]
	// RVA: 0x5617998 Offset: 0x5617998 VA: 0x5617998
	public static void set_UseJavaScriptInjection(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5617A24 Offset: 0x5617A24 VA: 0x5617A24
	public static bool get_UseMediaManipulationOnHideAndShowByJavaScript() { }

	[CompilerGenerated]
	// RVA: 0x5617AA0 Offset: 0x5617AA0 VA: 0x5617AA0
	public static void set_UseMediaManipulationOnHideAndShowByJavaScript(bool value) { }

	// RVA: 0x5617B2C Offset: 0x5617B2C VA: 0x5617B2C
	public static bool SetFlag(string key, bool value) { }

	// RVA: 0x5617B88 Offset: 0x5617B88 VA: 0x5617B88
	public static int Open(string url, float x, float y, float width, float height, UnityWebView.WebViewParameters parameters) { }

	// RVA: 0x561822C Offset: 0x561822C VA: 0x561822C
	public static bool ThisProcessCanUseWebView() { }

	// RVA: 0x5618278 Offset: 0x5618278 VA: 0x5618278
	public static void Test(Action<bool> onTestResult) { }

	// RVA: 0x56182F4 Offset: 0x56182F4 VA: 0x56182F4
	public static string GetRuntimeVersion() { }

	// RVA: 0x561837C Offset: 0x561837C VA: 0x561837C
	public static bool CanFix() { }

	// RVA: 0x56183C4 Offset: 0x56183C4 VA: 0x56183C4
	public static void Fix() { }

	// RVA: 0x561840C Offset: 0x561840C VA: 0x561840C
	public static void Close(int webViewId) { }

	// RVA: 0x5618874 Offset: 0x5618874 VA: 0x5618874
	public static void CloseAll() { }

	// RVA: 0x5618D10 Offset: 0x5618D10 VA: 0x5618D10
	public static void Reload(int webViewId) { }

	// RVA: 0x5618DE0 Offset: 0x5618DE0 VA: 0x5618DE0
	public static void RedirectTo(int webViewId, string url) { }

	// RVA: 0x5618FD8 Offset: 0x5618FD8 VA: 0x5618FD8
	public static void LoadHTML(int webViewId, string html, string canonicalUrlForHTML, string baseUrlForHTML) { }

	// RVA: 0x5619228 Offset: 0x5619228 VA: 0x5619228
	internal static void OnGetUserAgentString(int webViewId, string userAgentString) { }

	// RVA: 0x5619460 Offset: 0x5619460 VA: 0x5619460
	public static void GetUserAgentString(int webViewId, Action<int, string> callback) { }

	// RVA: 0x5619528 Offset: 0x5619528 VA: 0x5619528
	public static void SetUserAgentString(int webViewId, string userAgentString) { }

	// RVA: 0x561958C Offset: 0x561958C VA: 0x561958C
	internal static void OnCanGoBackward(int webViewId, bool result) { }

	// RVA: 0x56196E8 Offset: 0x56196E8 VA: 0x56196E8
	public static void CanGoBackward(int webViewId, Action<int, bool> callback) { }

	// RVA: 0x561980C Offset: 0x561980C VA: 0x561980C
	internal static void OnCanGoForward(int webViewId, bool result) { }

	// RVA: 0x5619968 Offset: 0x5619968 VA: 0x5619968
	public static void CanGoForward(int webViewId, Action<int, bool> callback) { }

	// RVA: 0x5619AB4 Offset: 0x5619AB4 VA: 0x5619AB4
	public static void GoBackward(int webViewId) { }

	// RVA: 0x5619B84 Offset: 0x5619B84 VA: 0x5619B84
	public static void GoForward(int webViewId) { }

	// RVA: 0x5619C6C Offset: 0x5619C6C VA: 0x5619C6C
	public static string GetURL(int webViewId) { }

	// RVA: 0x5619D74 Offset: 0x5619D74 VA: 0x5619D74
	internal static void OnFetchWebViewURLResult(int webViewId, string result) { }

	// RVA: 0x5619ED0 Offset: 0x5619ED0 VA: 0x5619ED0
	public static void FetchWebViewURL(int webViewId, Action<int, string> callback) { }

	// RVA: 0x5619FA8 Offset: 0x5619FA8 VA: 0x5619FA8
	public static float GetLoadingProgress(int webViewId) { }

	// RVA: 0x561A088 Offset: 0x561A088 VA: 0x561A088
	public static bool IsLoading(int webViewId) { }

	// RVA: 0x561A170 Offset: 0x561A170 VA: 0x561A170
	public static void SetNameInJavaScript(string name) { }

	// RVA: 0x561A31C Offset: 0x561A31C VA: 0x561A31C
	public static void RegisterJavaScriptMessageHandler(string msg, string[] parameters, Action<string, string[], int, string> handler) { }

	// RVA: 0x561A554 Offset: 0x561A554 VA: 0x561A554
	public static void UnregisterJavaScriptMessageHandler(string msg) { }

	// RVA: 0x561A674 Offset: 0x561A674 VA: 0x561A674
	public static void MessageHandlerReturnToJavaScript(int webViewId, string promiseId, string result, bool error = false, Action<int, UnityWebView.JavaScriptResult> callback, bool catchJavaScriptError = false, bool logResult = true) { }

	// RVA: 0x561B1D8 Offset: 0x561B1D8 VA: 0x561B1D8
	private static void MessageHandlerReturnToJavaScriptCatch(int webViewId, string promiseId, string result, bool error, Action<int, UnityWebView.JavaScriptResult> callback, bool logCode) { }

	// RVA: 0x561B55C Offset: 0x561B55C VA: 0x561B55C
	internal static void OnJavaScriptPostMessage(int webViewId, string msg) { }

	// RVA: 0x561BF78 Offset: 0x561BF78 VA: 0x561BF78
	private static string JavaScriptResultCallbackString(int webViewId, Action<int, UnityWebView.JavaScriptResult> callback) { }

	// RVA: 0x561C28C Offset: 0x561C28C VA: 0x561C28C
	private static string SetJavaScriptCallback(int webViewId, Action<int, UnityWebView.JavaScriptResult> callback) { }

	// RVA: 0x561C4C4 Offset: 0x561C4C4 VA: 0x561C4C4
	internal static void DoJavaScriptCallback(int webViewId, UnityWebView.JavaScriptResult result) { }

	// RVA: 0x5618660 Offset: 0x5618660 VA: 0x5618660
	private static void ClearJavaScriptCallbacks(int webViewId) { }

	// RVA: 0x5618A28 Offset: 0x5618A28 VA: 0x5618A28
	private static void ClearAllJavaScriptCallbacks() { }

	// RVA: 0x561C5F0 Offset: 0x561C5F0 VA: 0x561C5F0
	private static bool TryTakeJavaScriptCallback(int webViewId, string callbackKey, out Action<int, UnityWebView.JavaScriptResult> callback) { }

	// RVA: 0x561ADE0 Offset: 0x561ADE0 VA: 0x561ADE0
	public static void RunJavaScript(int webViewId, string jsCode, string id, Action<int, UnityWebView.JavaScriptResult> callback, bool logCode = true) { }

	// RVA: 0x561CA04 Offset: 0x561CA04 VA: 0x561CA04
	public static void JavaScriptEcho(int webViewId, string msg) { }

	// RVA: 0x561CCF4 Offset: 0x561CCF4 VA: 0x561CCF4
	private static void OnJavaScriptEchoCallback(int webViewId, UnityWebView.JavaScriptResult jsr) { }

	// RVA: 0x561AA04 Offset: 0x561AA04 VA: 0x561AA04
	public static string ToLiteral(string input) { }

	// RVA: 0x561CFEC Offset: 0x561CFEC VA: 0x561CFEC
	public static string FromLiteral(string input) { }

	// RVA: 0x561D590 Offset: 0x561D590 VA: 0x561D590
	public static bool CanClearData() { }

	// RVA: 0x561D714 Offset: 0x561D714 VA: 0x561D714
	public static void ClearData() { }

	// RVA: 0x561D8D8 Offset: 0x561D8D8 VA: 0x561D8D8
	public static void ShowWebView(int webViewId) { }

	// RVA: 0x561DB58 Offset: 0x561DB58 VA: 0x561DB58
	public static void HideWebView(int webViewId) { }

	// RVA: 0x561DDEC Offset: 0x561DDEC VA: 0x561DDEC
	public static bool CanCaptureScreenshot() { }

	// RVA: 0x561DEC8 Offset: 0x561DEC8 VA: 0x561DEC8
	public static bool CaptureScreenshot(int webViewId, string fileName, Action<string> onSuccess, Action<string> onFailure) { }

	// RVA: 0x561E124 Offset: 0x561E124 VA: 0x561E124
	public static bool SupportWebPage() { }

	// RVA: 0x561E1DC Offset: 0x561E1DC VA: 0x561E1DC
	public static void OpenWebPage(string url, bool animated) { }

	// RVA: 0x561E2E4 Offset: 0x561E2E4 VA: 0x561E2E4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LocalResPath // TypeDefIndex: 32446
{

	// Fields
	public string RootPath; // 0x10
	public string[] PermittedDirs; // 0x18

	// Methods

	// RVA: 0x561E3E0 Offset: 0x561E3E0 VA: 0x561E3E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WebViewError // TypeDefIndex: 32447
{

	// Fields
	public int errorCode; // 0x10
	public string errorMessage; // 0x18
	public string failingUrl; // 0x20
	public bool isMainFrame; // 0x28

	// Methods

	// RVA: 0x561E3E8 Offset: 0x561E3E8 VA: 0x561E3E8
	public void .ctor(int errorCode, string errorMessage, string failingUrl, bool isMainFrame) { }

	// RVA: 0x561E4D4 Offset: 0x561E4D4 VA: 0x561E4D4 Slot: 3
	public override string ToString() { }

	// RVA: 0x561E6E4 Offset: 0x561E6E4 VA: 0x561E6E4
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WebViewHttpError // TypeDefIndex: 32448
{

	// Fields
	public int statusCode; // 0x10
	public string reasonPhrase; // 0x18
	public string failingUrl; // 0x20
	public bool isMainFrame; // 0x28

	// Methods

	// RVA: 0x561E6EC Offset: 0x561E6EC VA: 0x561E6EC
	public void .ctor(int statusCode, string reasonPhrase, string failingUrl, bool isMainFrame) { }

	// RVA: 0x561E7D8 Offset: 0x561E7D8 VA: 0x561E7D8 Slot: 3
	public override string ToString() { }

	// RVA: 0x561E9E8 Offset: 0x561E9E8 VA: 0x561E9E8
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WebViewParameters // TypeDefIndex: 32449
{

	// Fields
	public string UnitySendMessageGameObjectName; // 0x10
	public bool Scaling; // 0x18
	public bool UseCookie; // 0x19
	public bool DeferredDisplay; // 0x1A
	public bool AutoPlayMedia; // 0x1B
	public string ApplicationNameForUserAgent; // 0x20

	// Methods

	// RVA: 0x561E9F0 Offset: 0x561E9F0 VA: 0x561E9F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Flags // TypeDefIndex: 32450
{

	// Fields
	public const string IGNORE_INSETS_ON_TOUCH = "ignore_insets_on_touch";
	public const string NORMALIZE_COORDS_ON_TOUCH = "normalize_coords_on_touch";
	public const string IGNORE_INSETS_DURING_LAYOUT_IF_WINDOWED = "ignore_insets_during_layout_if_windowed";
	public const string ENFORCE_TRANSPARENT_BACKGROUND_26 = "enforce_transparent_background_26";
	public const string PROCESS_PERMISSION_REQUESTS = "process_permission_requests";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class JavaScriptMessageHandler // TypeDefIndex: 32451
{

	// Fields
	public string[] Parameters; // 0x10
	public Action<string, string[], int, string> Handler; // 0x18

	// Methods

	// RVA: 0x561A54C Offset: 0x561A54C VA: 0x561A54C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class JavaScriptResult // TypeDefIndex: 32452
{

	// Fields
	public string id; // 0x10
	public string callback; // 0x18
	public string error; // 0x20
	public string value; // 0x28

	// Methods

	// RVA: 0x561C9FC Offset: 0x561C9FC VA: 0x561C9FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32453
{

	// Fields
	public static readonly UnityWebView.<>c <>9; // 0x0
	public static MatchEvaluator <>9__88_0; // 0x8

	// Methods

	// RVA: 0x561E9F8 Offset: 0x561E9F8 VA: 0x561E9F8
	private static void .cctor() { }

	// RVA: 0x561EA5C Offset: 0x561EA5C VA: 0x561EA5C
	public void .ctor() { }

	// RVA: 0x561EA64 Offset: 0x561EA64 VA: 0x561EA64
	internal string <FromLiteral>b__88_0(Match match) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 32454
{

	// Fields
	public Action<int, UnityWebView.JavaScriptResult> callback; // 0x10

	// Methods

	// RVA: 0x561B554 Offset: 0x561B554 VA: 0x561B554
	public void .ctor() { }

	// RVA: 0x561EB2C Offset: 0x561EB2C VA: 0x561EB2C
	internal void <MessageHandlerReturnToJavaScriptCatch>b__0(int id, UnityWebView.JavaScriptResult javaScriptResult) { }
}

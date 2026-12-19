// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal class UnityWebViewInstanceHandler : MonoBehaviour // TypeDefIndex: 32465
{

	// Fields
	public Action<int, string> GetUserAgentStringCallback; // 0x20
	public Action<int, string> FetchWebViewURLCallback; // 0x28
	public Action<int, bool> CanGoBackwardCallback; // 0x30
	public Action<int, bool> CanGoForwardCallback; // 0x38
	private const string UNITY_WEBVIEW_INSTANCE_HANDLER_TEMPLATE = "UnityWebViewInstanceHandler_{0}";
	private static int _NextInstanceId; // 0x0
	private static Dictionary<int, UnityWebViewInstanceHandler> _Handlers; // 0x8
	private int _WebViewId; // 0x40
	public Action<string> CaptureScreenshotSuccessCallback; // 0x48
	public Action<string> CaptureScreenshotFailureCallback; // 0x50

	// Methods

	// RVA: 0x561EC8C Offset: 0x561EC8C VA: 0x561EC8C
	private static int NewInstanceId() { }

	// RVA: 0x5617E1C Offset: 0x5617E1C VA: 0x5617E1C
	public static UnityWebViewInstanceHandler Create() { }

	// RVA: 0x5619384 Offset: 0x5619384 VA: 0x5619384
	public static UnityWebViewInstanceHandler Get(int webViewId) { }

	// RVA: 0x5618154 Offset: 0x5618154 VA: 0x5618154
	public static void Bind(int webViewId, UnityWebViewInstanceHandler handler) { }

	// RVA: 0x5618718 Offset: 0x5618718 VA: 0x5618718
	public static void Destroy(int webViewId) { }

	// RVA: 0x5618ADC Offset: 0x5618ADC VA: 0x5618ADC
	public static void DestroyAll() { }

	// RVA: 0x561ED64 Offset: 0x561ED64 VA: 0x561ED64
	public void OnCaptureScreenshotSuccess(string filePath) { }

	// RVA: 0x561EEC4 Offset: 0x561EEC4 VA: 0x561EEC4
	public void OnCapturedScreenshotFailure(string error) { }

	// RVA: 0x561F024 Offset: 0x561F024 VA: 0x561F024
	public void CanGoBackwardResult(string result) { }

	// RVA: 0x561F228 Offset: 0x561F228 VA: 0x561F228
	public void CanGoForwardResult(string result) { }

	// RVA: 0x561F42C Offset: 0x561F42C VA: 0x561F42C
	public void OnFetchWebViewURLResult(string result) { }

	// RVA: 0x561F58C Offset: 0x561F58C VA: 0x561F58C
	public void OnJavaScriptPostMessage(string data) { }

	// RVA: 0x561F6EC Offset: 0x561F6EC VA: 0x561F6EC
	public void OnJavaScriptResult(string javaScriptResultString) { }

	// RVA: 0x561F84C Offset: 0x561F84C VA: 0x561F84C
	public void OnConsoleMessage_iOS(string consoleMessage) { }

	// RVA: 0x561FA60 Offset: 0x561FA60 VA: 0x561FA60
	public void OnSafariClose(string blah) { }

	// RVA: 0x561FAC4 Offset: 0x561FAC4 VA: 0x561FAC4
	public void .ctor() { }

	// RVA: 0x561FACC Offset: 0x561FACC VA: 0x561FACC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private struct ConsoleMessage_iOS // TypeDefIndex: 32457
{

	// Fields
	public string type; // 0x0
	public string[] message; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 32458
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public string filePath; // 0x18

	// Methods

	// RVA: 0x561EEBC Offset: 0x561EEBC VA: 0x561EEBC
	public void .ctor() { }

	// RVA: 0x561FBA8 Offset: 0x561FBA8 VA: 0x561FBA8
	internal void <OnCaptureScreenshotSuccess>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 32459
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public string error; // 0x18

	// Methods

	// RVA: 0x561F01C Offset: 0x561F01C VA: 0x561F01C
	public void .ctor() { }

	// RVA: 0x561FBDC Offset: 0x561FBDC VA: 0x561FBDC
	internal void <OnCapturedScreenshotFailure>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 32460
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public bool canGoBackward; // 0x18

	// Methods

	// RVA: 0x561F220 Offset: 0x561F220 VA: 0x561F220
	public void .ctor() { }

	// RVA: 0x561FC10 Offset: 0x561FC10 VA: 0x561FC10
	internal void <CanGoBackwardResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 32461
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public bool canGoForward; // 0x18

	// Methods

	// RVA: 0x561F424 Offset: 0x561F424 VA: 0x561F424
	public void .ctor() { }

	// RVA: 0x561FC94 Offset: 0x561FC94 VA: 0x561FC94
	internal void <CanGoForwardResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 32462
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public string result; // 0x18

	// Methods

	// RVA: 0x561F584 Offset: 0x561F584 VA: 0x561F584
	public void .ctor() { }

	// RVA: 0x561FD18 Offset: 0x561FD18 VA: 0x561FD18
	internal void <OnFetchWebViewURLResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 32463
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public string data; // 0x18

	// Methods

	// RVA: 0x561F6E4 Offset: 0x561F6E4 VA: 0x561F6E4
	public void .ctor() { }

	// RVA: 0x561FD9C Offset: 0x561FD9C VA: 0x561FD9C
	internal void <OnJavaScriptPostMessage>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 32464
{

	// Fields
	public UnityWebViewInstanceHandler <>4__this; // 0x10
	public string javaScriptResultString; // 0x18

	// Methods

	// RVA: 0x561F844 Offset: 0x561F844 VA: 0x561F844
	public void .ctor() { }

	// RVA: 0x561FE80 Offset: 0x561FE80 VA: 0x561FE80
	internal void <OnJavaScriptResult>b__0() { }
}

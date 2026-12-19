// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityWebviewController : UIActivityContentController // TypeDefIndex: 15440
{

	// Fields
	private UIActivityWebviewView m_View; // 0xB0
	private WebView m_WebView; // 0xB8
	private UIActivityWebviewController.ActivityWebViewData m_Data; // 0xC0
	private bool m_IsCoveredByPopupWnd; // 0xC8
	private const int RIGHTBUTTONWIDTH = 56;
	private const int LEFTTABWIDTH = 227;
	private const int TOPTABHEIGHT = 56;
	private uint m_UpdateDelayCallId; // 0xCC
	private float m_LastProgress; // 0xD0
	private float m_NextProgress; // 0xD4
	private long m_LastProgressTicks; // 0xD8
	private long m_LastLoadTicks; // 0xE0
	private long m_BeginLoadTicks; // 0xE8
	private bool m_ProgressLoading; // 0xF0
	private bool m_ProgressLoaded; // 0xF1
	private long m_OpenTicks; // 0xF8
	private WebView.Rect m_WebViewRect; // 0x100

	// Properties
	private float ProgressAnimationDuration { get; }

	// Methods

	// RVA: 0x19CA130 Offset: 0x19CA130 VA: 0x19CA130
	private float get_ProgressAnimationDuration() { }

	// RVA: 0x19CA248 Offset: 0x19CA248 VA: 0x19CA248
	private void UpdateProgress(float progress) { }

	// RVA: 0x19CA368 Offset: 0x19CA368 VA: 0x19CA368
	private float SmoothProgress() { }

	// RVA: 0x19CA504 Offset: 0x19CA504 VA: 0x19CA504
	public static ResourceID GetResourceID() { }

	// RVA: 0x19CA5A8 Offset: 0x19CA5A8 VA: 0x19CA5A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19CAAC0 Offset: 0x19CAAC0 VA: 0x19CAAC0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x19CAB1C Offset: 0x19CAB1C VA: 0x19CAB1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x19CAC8C Offset: 0x19CAC8C VA: 0x19CAC8C Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x19CB130 Offset: 0x19CB130 VA: 0x19CB130 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x19CB860 Offset: 0x19CB860 VA: 0x19CB860 Slot: 68
	public override void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x19CB98C Offset: 0x19CB98C VA: 0x19CB98C
	private void OnReturnBtnClick() { }

	// RVA: 0x19CB9EC Offset: 0x19CB9EC VA: 0x19CB9EC
	private void OnRefreshBtnClick() { }

	// RVA: 0x19CBB20 Offset: 0x19CBB20 VA: 0x19CBB20
	private void OnExternalBtnClick() { }

	// RVA: 0x19CA9F0 Offset: 0x19CA9F0 VA: 0x19CA9F0
	private void RefreshReturnButton(bool enabled) { }

	// RVA: 0x19CAFB0 Offset: 0x19CAFB0 VA: 0x19CAFB0
	private void UpdateScreenshotInfo() { }

	// RVA: 0x19CBBF4 Offset: 0x19CBBF4 VA: 0x19CBBF4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19CBC6C Offset: 0x19CBC6C VA: 0x19CBC6C
	private void <OnUIInit>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x19CC304 Offset: 0x19CC304 VA: 0x19CC304
	private void <OnUIInit>b__23_1(int id, bool canGoBackward) { }

	// RVA: 0x19CC30C Offset: 0x19CC30C VA: 0x19CC30C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19CC314 Offset: 0x19CC314 VA: 0x19CC314
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x19CC31C Offset: 0x19CC31C VA: 0x19CC31C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x19CC324 Offset: 0x19CC324 VA: 0x19CC324
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x19CC32C Offset: 0x19CC32C VA: 0x19CC32C
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19CC334 Offset: 0x19CC334 VA: 0x19CC334
	public void <>iFixBaseProxy_OnPopUpWindowListChange(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ActivityWebViewData // TypeDefIndex: 15438
{

	// Fields
	public uint id; // 0x10
	public uint groupId; // 0x14
	public uint goPos; // 0x18
	public string subGoPos; // 0x20
	public WebViewEventLogScene eventLogScene; // 0x28

	// Methods

	// RVA: 0x19CB850 Offset: 0x19CB850 VA: 0x19CB850
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15439
{

	// Fields
	public static readonly UIActivityWebviewController.<>c <>9; // 0x0
	public static Func<WebExternalBrowserLimit, string> <>9__27_0; // 0x8

	// Methods

	// RVA: 0x19CC33C Offset: 0x19CC33C VA: 0x19CC33C
	private static void .cctor() { }

	// RVA: 0x19CC3A0 Offset: 0x19CC3A0 VA: 0x19CC3A0
	public void .ctor() { }

	// RVA: 0x19CC3A8 Offset: 0x19CC3A8 VA: 0x19CC3A8
	internal string <SetData>b__27_0(WebExternalBrowserLimit t) { }
}

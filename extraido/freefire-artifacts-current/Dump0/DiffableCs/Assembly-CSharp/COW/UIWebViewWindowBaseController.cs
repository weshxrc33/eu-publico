// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWebViewWindowBaseController : UIPopupSpecialWindowController // TypeDefIndex: 23892
{

	// Fields
	public Action CloseCallBack; // 0xF0
	protected WebView m_WebView; // 0xF8
	protected string m_ActivityName; // 0x100
	private ulong m_StartShowTime; // 0x108
	private int m_ShowTime; // 0x110
	private ulong m_StartPauseTime; // 0x118
	private int m_PauseTime; // 0x120

	// Properties
	public override bool NeedInGamePopupListChangeNotify { get; }

	// Methods

	// RVA: 0x418CAE0 Offset: 0x418CAE0 VA: 0x418CAE0 Slot: 80
	protected virtual void OnWebViewErrorFallbackStatusChanging(WebView.FallbackStatus before, WebView.FallbackStatus after) { }

	// RVA: 0x418C43C Offset: 0x418C43C VA: 0x418C43C
	protected void OpenNativeWebView(string url, WebView.Rect rect, bool forcePlay = false) { }

	// RVA: 0x418BAB8 Offset: 0x418BAB8 VA: 0x418BAB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x418CB58 Offset: 0x418CB58 VA: 0x418CB58 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x418BFCC Offset: 0x418BFCC VA: 0x418BFCC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x418CBF8 Offset: 0x418CBF8 VA: 0x418CBF8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x418CCA8 Offset: 0x418CCA8 VA: 0x418CCA8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x418C728 Offset: 0x418C728 VA: 0x418C728 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x418CE0C Offset: 0x418CE0C VA: 0x418CE0C Slot: 74
	public override bool get_NeedInGamePopupListChangeNotify() { }

	// RVA: 0x418CE6C Offset: 0x418CE6C VA: 0x418CE6C Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x418D1B4 Offset: 0x418D1B4 VA: 0x418D1B4
	private void OnApplicationPauseEvent(bool pause) { }

	// RVA: 0x418BD00 Offset: 0x418BD00 VA: 0x418BD00
	public void SetWebViewEventLogScene(WebViewEventLogScene scene) { }

	// RVA: 0x418D304 Offset: 0x418D304 VA: 0x418D304
	public void SetEventLogInfo(string activityName) { }

	// RVA: 0x418D36C Offset: 0x418D36C VA: 0x418D36C Slot: 81
	protected virtual void UpdateScreenshotInfo() { }

	// RVA: 0x418CACC Offset: 0x418CACC VA: 0x418CACC
	public void .ctor() { }

	// RVA: 0x418D4F0 Offset: 0x418D4F0 VA: 0x418D4F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x418D4F8 Offset: 0x418D4F8 VA: 0x418D4F8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x418D500 Offset: 0x418D500 VA: 0x418D500
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x418D508 Offset: 0x418D508 VA: 0x418D508
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x418D510 Offset: 0x418D510 VA: 0x418D510
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x418D518 Offset: 0x418D518 VA: 0x418D518
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x418D520 Offset: 0x418D520 VA: 0x418D520
	public bool <>iFixBaseProxy_get_NeedInGamePopupListChangeNotify() { }

	// RVA: 0x418D528 Offset: 0x418D528 VA: 0x418D528
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

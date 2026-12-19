// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHighPingTipsBoxController : UIPopupWindowController // TypeDefIndex: 21055
{

	// Fields
	protected UIHighPingTipsBoxView m_View; // 0xF0
	private UIModelLobbyPing m_ModelLobbyPing; // 0xF8
	private float m_AcculatedTime; // 0x100
	private bool m_HasExpired; // 0x104
	private Action m_callBack; // 0x108
	private int m_CountDownLabelTime; // 0x110

	// Methods

	// RVA: 0x33A6950 Offset: 0x33A6950 VA: 0x33A6950
	public static ResourceID GetResourceID() { }

	// RVA: 0x33A69FC Offset: 0x33A69FC VA: 0x33A69FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33A6E50 Offset: 0x33A6E50 VA: 0x33A6E50 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33A6F48 Offset: 0x33A6F48 VA: 0x33A6F48
	public void OnBtnLaterClick() { }

	// RVA: 0x33A70CC Offset: 0x33A70CC VA: 0x33A70CC
	private void CloseAndInvokeCallBack(UIHighPingPopUpUserChoice choice) { }

	// RVA: 0x33A7068 Offset: 0x33A7068 VA: 0x33A7068
	public void OnTipsBoxClose() { }

	// RVA: 0x33A7230 Offset: 0x33A7230 VA: 0x33A7230
	public bool GetExpiredState() { }

	// RVA: 0x33A7288 Offset: 0x33A7288 VA: 0x33A7288
	public void SetExpireDelegate(Action action) { }

	// RVA: 0x33A72F0 Offset: 0x33A72F0 VA: 0x33A72F0
	public void SetOfflineTipsVisible(bool visible) { }

	// RVA: 0x33A736C Offset: 0x33A736C VA: 0x33A736C
	public void OpenOfflinePlayTips(Action onOfflinePlayClick) { }

	// RVA: 0x33A7528 Offset: 0x33A7528 VA: 0x33A7528
	private void Update() { }

	// RVA: 0x33A76EC Offset: 0x33A76EC VA: 0x33A76EC Slot: 78
	protected virtual float GetHighPingCountDownTime() { }

	// RVA: 0x33A77A0 Offset: 0x33A77A0 VA: 0x33A77A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33A77A8 Offset: 0x33A77A8 VA: 0x33A77A8
	private void <OnUIInit>b__7_0() { }

	[CompilerGenerated]
	// RVA: 0x33A77B0 Offset: 0x33A77B0 VA: 0x33A77B0
	private void <OnUIInit>b__7_1() { }

	// RVA: 0x33A77B8 Offset: 0x33A77B8 VA: 0x33A77B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33A77C0 Offset: 0x33A77C0 VA: 0x33A77C0
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 21054
{

	// Fields
	public UIHighPingTipsBoxController <>4__this; // 0x10
	public Action onOfflinePlayClick; // 0x18

	// Methods

	// RVA: 0x33A7520 Offset: 0x33A7520 VA: 0x33A7520
	public void .ctor() { }

	// RVA: 0x33A77C8 Offset: 0x33A77C8 VA: 0x33A77C8
	internal void <OpenOfflinePlayTips>b__0() { }
}

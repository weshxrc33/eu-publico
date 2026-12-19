// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonCountDownBoxController : UIPopupWindowController // TypeDefIndex: 20177
{

	// Fields
	private UICommonCountDownBoxView m_View; // 0xF0
	private float m_AcculatedTime; // 0xF8
	private bool m_HasExpired; // 0xFC
	private Action m_ExpireAction; // 0x100
	private Action m_ConfirmAction; // 0x108
	private Action m_LaterAction; // 0x110
	private int m_CountDownLabelTime; // 0x118
	private float m_ConstCountDownLabelTime; // 0x11C

	// Methods

	// RVA: 0x2F7F678 Offset: 0x2F7F678 VA: 0x2F7F678
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F7F724 Offset: 0x2F7F724 VA: 0x2F7F724 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F7FA08 Offset: 0x2F7FA08 VA: 0x2F7FA08 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F7FA6C Offset: 0x2F7FA6C VA: 0x2F7FA6C Slot: 28
	protected override void OnUIOpen() { }

	[IDTag(0)]
	// RVA: 0x2F7FB64 Offset: 0x2F7FB64 VA: 0x2F7FB64
	public void SetView(string title, string descInfo, float countDownTime) { }

	[IDTag(1)]
	// RVA: 0x2F7FD18 Offset: 0x2F7FD18 VA: 0x2F7FD18
	public void SetView(string title, string descInfo, float countDownTime, string leftLabel, string rightLabel) { }

	// RVA: 0x2F7FE60 Offset: 0x2F7FE60 VA: 0x2F7FE60
	public void SetConfirmCallback(Action action) { }

	// RVA: 0x2F7FEC8 Offset: 0x2F7FEC8 VA: 0x2F7FEC8
	public void SetLaterCallback(Action action) { }

	// RVA: 0x2F7FF30 Offset: 0x2F7FF30 VA: 0x2F7FF30
	public void SetLaterButtonVisible(bool visible) { }

	// RVA: 0x2F80040 Offset: 0x2F80040 VA: 0x2F80040
	public void OnBtnLaterClick() { }

	// RVA: 0x2F800BC Offset: 0x2F800BC VA: 0x2F800BC
	public void OnBtnConfirmClick() { }

	// RVA: 0x2F80138 Offset: 0x2F80138 VA: 0x2F80138
	private void CloseAndInvokeCallBack() { }

	// RVA: 0x2F801E4 Offset: 0x2F801E4 VA: 0x2F801E4
	public void OnTipsBoxClose() { }

	// RVA: 0x2F80248 Offset: 0x2F80248 VA: 0x2F80248
	public void SetExpireDelegate(Action action) { }

	// RVA: 0x2F802B0 Offset: 0x2F802B0 VA: 0x2F802B0
	private void Update() { }

	// RVA: 0x2F80428 Offset: 0x2F80428 VA: 0x2F80428
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2F80430 Offset: 0x2F80430 VA: 0x2F80430
	private void <OnUIInit>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x2F804AC Offset: 0x2F804AC VA: 0x2F804AC
	private void <OnUIInit>b__9_1() { }

	// RVA: 0x2F80528 Offset: 0x2F80528 VA: 0x2F80528
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F80530 Offset: 0x2F80530 VA: 0x2F80530
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F80538 Offset: 0x2F80538 VA: 0x2F80538
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEscortVehicleInfoController : UIBaseController // TypeDefIndex: 21357
{

	// Fields
	private UIHudEscortVehicleInfoView m_View; // 0xB0
	private HONKKOMAFHP mGame; // 0xB8
	private static readonly Color HP_COLOR_YELLOW; // 0x0
	private static readonly Color HP_COLOR_GREEN; // 0x10
	private static readonly Color HP_COLOR_RED; // 0x20
	private UIGuideTipsController m_GuideTipsCtrl; // 0xC0
	private UIHudCommonlTipsController m_CurrentTips; // 0xC8

	// Methods

	// RVA: 0x34F6FBC Offset: 0x34F6FBC VA: 0x34F6FBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x34F7068 Offset: 0x34F7068 VA: 0x34F7068 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34F7AEC Offset: 0x34F7AEC VA: 0x34F7AEC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34F7CF4 Offset: 0x34F7CF4 VA: 0x34F7CF4
	private void OnBtnBodyTipClick() { }

	// RVA: 0x34F7F40 Offset: 0x34F7F40 VA: 0x34F7F40
	private void OnBtnWheelTipClick() { }

	// RVA: 0x34F818C Offset: 0x34F818C VA: 0x34F818C
	private void OnBtnStatusTipClick() { }

	// RVA: 0x34F83D8 Offset: 0x34F83D8 VA: 0x34F83D8
	private void OnWheelHPChanged(int value) { }

	// RVA: 0x34F8440 Offset: 0x34F8440 VA: 0x34F8440
	private void OnBodyHPChanged(int value) { }

	// RVA: 0x34F84A8 Offset: 0x34F84A8 VA: 0x34F84A8
	private void OnStatusChanged() { }

	// RVA: 0x34F759C Offset: 0x34F759C VA: 0x34F759C
	private void UpdateWheelHPUI() { }

	// RVA: 0x34F76E8 Offset: 0x34F76E8 VA: 0x34F76E8
	private void UpdateBodyHPUI() { }

	// RVA: 0x34F7834 Offset: 0x34F7834 VA: 0x34F7834
	private void UpdateStatusUI() { }

	// RVA: 0x34F8508 Offset: 0x34F8508 VA: 0x34F8508
	public void .ctor() { }

	// RVA: 0x34F8590 Offset: 0x34F8590 VA: 0x34F8590
	private static void .cctor() { }

	// RVA: 0x34F862C Offset: 0x34F862C VA: 0x34F862C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34F8634 Offset: 0x34F8634 VA: 0x34F8634
	public void <>iFixBaseProxy_OnUIDestory() { }
}

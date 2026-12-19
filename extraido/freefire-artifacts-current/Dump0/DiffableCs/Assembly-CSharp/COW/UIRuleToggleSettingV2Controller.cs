// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleToggleSettingV2Controller : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18588
{

	// Fields
	private UIRuleToggleSettingV2View m_View; // 0xB0
	public CToggleData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0

	// Methods

	// RVA: 0x281AFA8 Offset: 0x281AFA8 VA: 0x281AFA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x281B054 Offset: 0x281B054 VA: 0x281B054 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x281B1F0 Offset: 0x281B1F0 VA: 0x281B1F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x281B254 Offset: 0x281B254 VA: 0x281B254 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x281B2B8 Offset: 0x281B2B8 VA: 0x281B2B8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2817C94 Offset: 0x2817C94 VA: 0x2817C94
	public void SetViewData(CToggleData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x281B4CC Offset: 0x281B4CC VA: 0x281B4CC
	private void OnToggle(UIToggleButton btn) { }

	// RVA: 0x281B598 Offset: 0x281B598 VA: 0x281B598
	private void SetValue(bool newValue) { }

	// RVA: 0x281B640 Offset: 0x281B640 VA: 0x281B640 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x281B6C8 Offset: 0x281B6C8 VA: 0x281B6C8 Slot: 57
	public UIWidget GetBindWidget() { }

	// RVA: 0x281B3B0 Offset: 0x281B3B0 VA: 0x281B3B0
	private void OnValueChanged() { }

	// RVA: 0x281B730 Offset: 0x281B730 VA: 0x281B730
	public void .ctor() { }

	// RVA: 0x281B7B8 Offset: 0x281B7B8 VA: 0x281B7B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x281B7C0 Offset: 0x281B7C0 VA: 0x281B7C0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x281B7C8 Offset: 0x281B7C8 VA: 0x281B7C8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x281B7D0 Offset: 0x281B7D0 VA: 0x281B7D0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

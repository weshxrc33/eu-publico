// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleToggleSettingV3Controller : UIBaseController // TypeDefIndex: 18589
{

	// Fields
	private UIRuleToggleSettingV3View m_View; // 0xB0
	public CToggleData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0
	private Action m_ValueChangeCallback; // 0xC8
	private FieldInfo m_FieldInfo; // 0xD0

	// Methods

	// RVA: 0x281B7D8 Offset: 0x281B7D8 VA: 0x281B7D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x281B884 Offset: 0x281B884 VA: 0x281B884 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x281BA20 Offset: 0x281BA20 VA: 0x281BA20 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x281BA84 Offset: 0x281BA84 VA: 0x281BA84 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x281BAE8 Offset: 0x281BAE8 VA: 0x281BAE8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x281BBE0 Offset: 0x281BBE0 VA: 0x281BBE0
	public void SetViewData(CToggleData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x281C084 Offset: 0x281C084 VA: 0x281C084
	private void OnBtnSwitchClick() { }

	// RVA: 0x281C1F4 Offset: 0x281C1F4 VA: 0x281C1F4
	private void SetValue(bool newValue) { }

	// RVA: 0x281C29C Offset: 0x281C29C VA: 0x281C29C
	private void Log() { }

	// RVA: 0x281BF50 Offset: 0x281BF50 VA: 0x281BF50
	private void OnValueChanged() { }

	// RVA: 0x281C5B0 Offset: 0x281C5B0 VA: 0x281C5B0
	public void SetValueChangeCallback(Action callback) { }

	// RVA: 0x281C620 Offset: 0x281C620 VA: 0x281C620
	private void OnValueChangedWithCallback() { }

	// RVA: 0x281C680 Offset: 0x281C680 VA: 0x281C680
	public void .ctor() { }

	// RVA: 0x281C708 Offset: 0x281C708 VA: 0x281C708
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x281C710 Offset: 0x281C710 VA: 0x281C710
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x281C718 Offset: 0x281C718 VA: 0x281C718
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x281C720 Offset: 0x281C720 VA: 0x281C720
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

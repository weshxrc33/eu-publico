// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISceneEditSecondLevelAttributeSliderBar : UIBaseController, IUISceneEditSecondLevelAttributeItem // TypeDefIndex: 18864
{

	// Fields
	protected UIRuleSlidableNumericSettingView m_View; // 0xB0
	public ItemEditAttributeUIDataSliderBar Data; // 0xB8
	public bool m_IsSliderChangedInternally; // 0xC0
	private float m_MinValue; // 0xC4
	private float m_MaxValue; // 0xC8
	private float m_StepValue; // 0xCC
	private float m_DefaultValue; // 0xD0

	// Methods

	// RVA: 0x2923A30 Offset: 0x2923A30 VA: 0x2923A30
	public static ResourceID GetResourceID() { }

	// RVA: 0x2923ADC Offset: 0x2923ADC VA: 0x2923ADC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2923E14 Offset: 0x2923E14 VA: 0x2923E14
	protected void OnEnable() { }

	// RVA: 0x2924158 Offset: 0x2924158 VA: 0x2924158 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x29241BC Offset: 0x29241BC VA: 0x29241BC
	public void SetViewData(ItemEditAttributeUIData_V2 data, float width, float height) { }

	// RVA: 0x2924684 Offset: 0x2924684 VA: 0x2924684
	private void OnPlusBtnClick() { }

	// RVA: 0x2924704 Offset: 0x2924704 VA: 0x2924704
	private void OnSubBtnClick() { }

	// RVA: 0x2924784 Offset: 0x2924784 VA: 0x2924784 Slot: 57
	protected virtual void OnSliderChanged() { }

	// RVA: 0x292492C Offset: 0x292492C VA: 0x292492C
	private void OnClickTip() { }

	// RVA: 0x2923E90 Offset: 0x2923E90 VA: 0x2923E90
	private float GetFloatValue() { }

	// RVA: 0x2924830 Offset: 0x2924830 VA: 0x2924830
	private void UpdateValueText() { }

	// RVA: 0x2923F84 Offset: 0x2923F84 VA: 0x2923F84
	protected void SetCurValue(float newValue) { }

	// RVA: 0x29245C0 Offset: 0x29245C0 VA: 0x29245C0
	protected void OnValueChanged() { }

	// RVA: 0x2924B68 Offset: 0x2924B68 VA: 0x2924B68 Slot: 56
	public int GetHeight() { }

	// RVA: 0x2924BD8 Offset: 0x2924BD8 VA: 0x2924BD8
	public void .ctor() { }

	// RVA: 0x2924C70 Offset: 0x2924C70 VA: 0x2924C70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2924C78 Offset: 0x2924C78 VA: 0x2924C78
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeSliderBar : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView // TypeDefIndex: 18542
{

	// Fields
	protected UISceneEditItemAttributeSliderView m_View; // 0xC8
	protected float m_CurFloatValue; // 0xD0
	protected int m_CurIntValue; // 0xD4
	protected bool m_IsIntType; // 0xD8
	protected string m_UGCType; // 0xE0
	protected string m_CurValueDisplay; // 0xE8
	protected float m_MinValue; // 0xF0
	protected float m_MaxValue; // 0xF4
	protected float m_StepValue; // 0xF8
	protected int m_DecimalPlaces; // 0xFC
	protected bool m_CheckStepValidation; // 0x100
	protected string m_TipKey; // 0x108
	protected LFNJAJDMGEN m_Condition; // 0x110

	// Methods

	// RVA: 0x27F0C20 Offset: 0x27F0C20 VA: 0x27F0C20
	public static ResourceID GetResourceID() { }

	// RVA: 0x27F0CCC Offset: 0x27F0CCC VA: 0x27F0CCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27F0FB4 Offset: 0x27F0FB4 VA: 0x27F0FB4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27EEAF0 Offset: 0x27EEAF0 VA: 0x27EEAF0 Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27F1054 Offset: 0x27F1054 VA: 0x27F1054
	protected void OnConditionHandler(bool value) { }

	// RVA: 0x27F1194 Offset: 0x27F1194 VA: 0x27F1194
	private void OnInputLabelChanged() { }

	// RVA: 0x27F1280 Offset: 0x27F1280 VA: 0x27F1280
	private void OnSliderBarChangedManully() { }

	// RVA: 0x27EEF9C Offset: 0x27EEF9C VA: 0x27EEF9C Slot: 59
	protected virtual void SetValue(float value) { }

	// RVA: 0x27EE500 Offset: 0x27EE500 VA: 0x27EE500
	protected float FormatAndValidateValue(float value) { }

	// RVA: 0x27EF16C Offset: 0x27EF16C VA: 0x27EF16C Slot: 60
	protected virtual void UpdateLabelText() { }

	// RVA: 0x27EE6D0 Offset: 0x27EE6D0 VA: 0x27EE6D0
	protected string FormatDisplayValue() { }

	// RVA: 0x27EE27C Offset: 0x27EE27C VA: 0x27EE27C
	protected void UpdateSliderBar() { }

	// RVA: 0x27F1348 Offset: 0x27F1348 VA: 0x27F1348
	protected void OnClickHintButton() { }

	// RVA: 0x27EF1FC Offset: 0x27EF1FC VA: 0x27EF1FC Slot: 61
	public virtual void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27F156C Offset: 0x27F156C VA: 0x27F156C Slot: 62
	public virtual void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27EEA70 Offset: 0x27EEA70 VA: 0x27EEA70
	public void .ctor() { }

	// RVA: 0x27F1740 Offset: 0x27F1740 VA: 0x27F1740
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27F1748 Offset: 0x27F1748 VA: 0x27F1748
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27F1750 Offset: 0x27F1750 VA: 0x27F1750
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

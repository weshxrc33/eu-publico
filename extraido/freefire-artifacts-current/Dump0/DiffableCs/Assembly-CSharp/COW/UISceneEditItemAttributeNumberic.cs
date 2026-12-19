// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISceneEditItemAttributeNumberic : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView // TypeDefIndex: 18532
{

	// Fields
	protected UISceneEditItemAttributeNumbericView m_View; // 0xC8
	protected float m_CurFloatValue; // 0xD0
	protected int m_CurIntValue; // 0xD4
	protected bool m_IsIntType; // 0xD8
	protected float m_CurValue; // 0xDC
	protected float m_MinValue; // 0xE0
	protected float m_MaxValue; // 0xE4
	protected float m_StepValue; // 0xE8
	protected string m_UGCType; // 0xF0
	protected int m_DecimalPlaces; // 0xF8
	protected bool m_CheckStepValidation; // 0xFC
	protected string m_TipKey; // 0x100
	protected LFNJAJDMGEN m_Condition; // 0x108

	// Properties
	protected virtual float CurValue { get; set; }

	// Methods

	// RVA: 0x27E2BA8 Offset: 0x27E2BA8 VA: 0x27E2BA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x27E2C54 Offset: 0x27E2C54 VA: 0x27E2C54 Slot: 59
	protected virtual void set_CurValue(float value) { }

	// RVA: 0x27E2EE8 Offset: 0x27E2EE8 VA: 0x27E2EE8 Slot: 60
	protected virtual float get_CurValue() { }

	// RVA: 0x27E2F48 Offset: 0x27E2F48 VA: 0x27E2F48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27E31DC Offset: 0x27E31DC VA: 0x27E31DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27E327C Offset: 0x27E327C VA: 0x27E327C Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27E3744 Offset: 0x27E3744 VA: 0x27E3744
	protected void OnConditionHandler(bool value) { }

	// RVA: 0x27E3884 Offset: 0x27E3884 VA: 0x27E3884
	private void OnInputLabelChanged() { }

	// RVA: 0x27E3984 Offset: 0x27E3984 VA: 0x27E3984 Slot: 61
	protected virtual void UpdateLabelText() { }

	// RVA: 0x27E3B8C Offset: 0x27E3B8C VA: 0x27E3B8C
	protected void OnClickHintButton() { }

	// RVA: 0x27E2D18 Offset: 0x27E2D18 VA: 0x27E2D18
	protected float FormatAndValidateValue(float value) { }

	// RVA: 0x27E3A08 Offset: 0x27E3A08 VA: 0x27E3A08
	private string FormatDisplay(float fDisplay) { }

	// RVA: 0x27E3DB0 Offset: 0x27E3DB0 VA: 0x27E3DB0 Slot: 57
	public void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27E3F4C Offset: 0x27E3F4C VA: 0x27E3F4C Slot: 58
	public void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27E40E8 Offset: 0x27E40E8 VA: 0x27E40E8
	public void .ctor() { }

	// RVA: 0x27E41BC Offset: 0x27E41BC VA: 0x27E41BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27E41C4 Offset: 0x27E41C4 VA: 0x27E41C4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27E41CC Offset: 0x27E41CC VA: 0x27E41CC
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

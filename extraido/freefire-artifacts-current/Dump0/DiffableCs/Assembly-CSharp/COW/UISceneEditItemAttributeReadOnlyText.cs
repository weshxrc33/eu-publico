// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeReadOnlyText : UISceneEditItemAttributeControllerBase // TypeDefIndex: 18538
{

	// Fields
	protected UISceneEditItemAttributeReadOnlyTextView m_View; // 0xC8
	protected string m_CurValue; // 0xD0
	protected float m_StepValue; // 0xD8
	protected string m_UGCType; // 0xE0
	protected int m_DecimalPlaces; // 0xE8
	protected bool m_CheckStepValidation; // 0xEC
	protected string m_TipKey; // 0xF0
	protected LFNJAJDMGEN m_Condition; // 0xF8

	// Properties
	protected virtual string CurValue { get; set; }

	// Methods

	// RVA: 0x27EC1D4 Offset: 0x27EC1D4 VA: 0x27EC1D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x27EC280 Offset: 0x27EC280 VA: 0x27EC280 Slot: 57
	protected virtual void set_CurValue(string value) { }

	// RVA: 0x27EC4A4 Offset: 0x27EC4A4 VA: 0x27EC4A4 Slot: 58
	protected virtual string get_CurValue() { }

	// RVA: 0x27EC504 Offset: 0x27EC504 VA: 0x27EC504 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27EC738 Offset: 0x27EC738 VA: 0x27EC738 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27EC88C Offset: 0x27EC88C VA: 0x27EC88C Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27ECC54 Offset: 0x27ECC54 VA: 0x27ECC54
	private void OnAttributeChange(long repDataIndex, UGCSimpleValue newValue) { }

	// RVA: 0x27ECD58 Offset: 0x27ECD58 VA: 0x27ECD58
	protected void OnConditionHandler(bool value) { }

	// RVA: 0x27ECE98 Offset: 0x27ECE98 VA: 0x27ECE98 Slot: 59
	protected virtual void UpdateLabelText() { }

	// RVA: 0x27ECF2C Offset: 0x27ECF2C VA: 0x27ECF2C
	protected void OnClickHintButton() { }

	// RVA: 0x27ED150 Offset: 0x27ED150 VA: 0x27ED150
	public void .ctor() { }

	// RVA: 0x27ED1CC Offset: 0x27ED1CC VA: 0x27ED1CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27ED1D4 Offset: 0x27ED1D4 VA: 0x27ED1D4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27ED1DC Offset: 0x27ED1DC VA: 0x27ED1DC
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

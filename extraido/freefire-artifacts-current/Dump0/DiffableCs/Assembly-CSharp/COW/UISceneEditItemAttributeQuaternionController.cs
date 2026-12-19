// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditItemAttributeQuaternionController : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView // TypeDefIndex: 18537
{

	// Fields
	private UISceneEditItemAttributeQuaternionView m_View; // 0xC8
	protected Vector3 m_CurValue; // 0xD0
	protected string m_UGCType; // 0xE0
	protected string m_TipKey; // 0xE8
	protected LFNJAJDMGEN m_Condition; // 0xF0

	// Properties
	protected virtual Vector3 CurValue { get; set; }

	// Methods

	// RVA: 0x27EAF18 Offset: 0x27EAF18 VA: 0x27EAF18
	public static ResourceID GetResourceID() { }

	// RVA: 0x27EAFC4 Offset: 0x27EAFC4 VA: 0x27EAFC4 Slot: 59
	protected virtual void set_CurValue(Vector3 value) { }

	// RVA: 0x27EB080 Offset: 0x27EB080 VA: 0x27EB080 Slot: 60
	protected virtual Vector3 get_CurValue() { }

	// RVA: 0x27EB0E8 Offset: 0x27EB0E8 VA: 0x27EB0E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27EB3FC Offset: 0x27EB3FC VA: 0x27EB3FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27EB49C Offset: 0x27EB49C VA: 0x27EB49C Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27EB838 Offset: 0x27EB838 VA: 0x27EB838
	protected void UpdateLabelText() { }

	// RVA: 0x27EB954 Offset: 0x27EB954 VA: 0x27EB954
	protected void OnConditionHandler(bool value) { }

	// RVA: 0x27EBA94 Offset: 0x27EBA94 VA: 0x27EBA94
	private void OnInputLabelChanged() { }

	// RVA: 0x27EBBC0 Offset: 0x27EBBC0 VA: 0x27EBBC0
	protected void OnClickHintButton() { }

	// RVA: 0x27EBDE4 Offset: 0x27EBDE4 VA: 0x27EBDE4 Slot: 57
	public void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27EBE9C Offset: 0x27EBE9C VA: 0x27EBE9C Slot: 58
	public void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27EC150 Offset: 0x27EC150 VA: 0x27EC150
	public void .ctor() { }

	// RVA: 0x27EC1BC Offset: 0x27EC1BC VA: 0x27EC1BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27EC1C4 Offset: 0x27EC1C4 VA: 0x27EC1C4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27EC1CC Offset: 0x27EC1CC VA: 0x27EC1CC
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

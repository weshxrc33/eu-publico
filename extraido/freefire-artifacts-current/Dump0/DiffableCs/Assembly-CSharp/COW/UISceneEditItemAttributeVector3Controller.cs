// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditItemAttributeVector3Controller : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView // TypeDefIndex: 18545
{

	// Fields
	private UISceneEditItemAttributeVector3View m_View; // 0xC8
	protected Vector3 m_CurValue; // 0xD0
	protected Vector3 m_MinValue; // 0xDC
	protected Vector3 m_MaxValue; // 0xE8
	protected string m_UGCType; // 0xF8
	protected string m_TipKey; // 0x100
	protected LFNJAJDMGEN m_Condition; // 0x108

	// Methods

	// RVA: 0x27F329C Offset: 0x27F329C VA: 0x27F329C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27F3348 Offset: 0x27F3348 VA: 0x27F3348 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27F365C Offset: 0x27F365C VA: 0x27F365C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27F36FC Offset: 0x27F36FC VA: 0x27F36FC Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27F3A90 Offset: 0x27F3A90 VA: 0x27F3A90
	protected void UpdateLabelText() { }

	// RVA: 0x27F3BAC Offset: 0x27F3BAC VA: 0x27F3BAC
	protected void OnConditionHandler(bool value) { }

	// RVA: 0x27F3CEC Offset: 0x27F3CEC VA: 0x27F3CEC
	private void OnInputLabelChanged() { }

	// RVA: 0x27F4054 Offset: 0x27F4054 VA: 0x27F4054
	protected void SetValue(Vector3 value) { }

	// RVA: 0x27F3F08 Offset: 0x27F3F08 VA: 0x27F3F08
	private bool CheckValueValid(Vector3 scale) { }

	// RVA: 0x27F418C Offset: 0x27F418C VA: 0x27F418C
	protected void OnClickHintButton() { }

	// RVA: 0x27F43B0 Offset: 0x27F43B0 VA: 0x27F43B0 Slot: 57
	public void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27F4440 Offset: 0x27F4440 VA: 0x27F4440 Slot: 58
	public void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27F46F4 Offset: 0x27F46F4 VA: 0x27F46F4
	public void .ctor() { }

	// RVA: 0x27F4760 Offset: 0x27F4760 VA: 0x27F4760
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27F4768 Offset: 0x27F4768 VA: 0x27F4768
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27F4770 Offset: 0x27F4770 VA: 0x27F4770
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

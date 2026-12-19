// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionPersonalSignatureItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18350
{

	// Fields
	private UIProfileCustomCollectionPersonalSignatureItemView m_View; // 0xD8
	private UIModelProfile m_ModelProfile; // 0xE0
	private UIModelUser m_ModelUser; // 0xE8
	private string m_PersonalSignature; // 0xF0
	private UIInput m_InputField; // 0xF8

	// Methods

	// RVA: 0x273179C Offset: 0x273179C VA: 0x273179C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2731848 Offset: 0x2731848 VA: 0x2731848 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2731C3C Offset: 0x2731C3C VA: 0x2731C3C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2731CA0 Offset: 0x2731CA0 VA: 0x2731CA0 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x2732174 Offset: 0x2732174 VA: 0x2732174 Slot: 61
	protected override void CaclulateItemOffset() { }

	// RVA: 0x2732260 Offset: 0x2732260 VA: 0x2732260
	private void OnInputFieldGetFocus() { }

	// RVA: 0x2732344 Offset: 0x2732344 VA: 0x2732344
	private void OnInputFieldLostFocus() { }

	// RVA: 0x273289C Offset: 0x273289C VA: 0x273289C Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x2732904 Offset: 0x2732904 VA: 0x2732904 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x273296C Offset: 0x273296C VA: 0x273296C
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x2732BE4 Offset: 0x2732BE4 VA: 0x2732BE4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2732D18 Offset: 0x2732D18 VA: 0x2732D18 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2732DA4 Offset: 0x2732DA4 VA: 0x2732DA4 Slot: 63
	public override void ShowBgByBriefBox() { }

	// RVA: 0x2732E20 Offset: 0x2732E20 VA: 0x2732E20
	public void .ctor() { }

	// RVA: 0x2732EA8 Offset: 0x2732EA8 VA: 0x2732EA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2732EAC Offset: 0x2732EAC VA: 0x2732EAC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2732EB4 Offset: 0x2732EB4 VA: 0x2732EB4
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }

	// RVA: 0x2732EB8 Offset: 0x2732EB8 VA: 0x2732EB8
	public void <>iFixBaseProxy_CaclulateItemOffset() { }

	// RVA: 0x2732F44 Offset: 0x2732F44 VA: 0x2732F44
	public void <>iFixBaseProxy_ShowBgByBriefBox() { }
}

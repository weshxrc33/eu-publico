// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionBigEventItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18333
{

	// Fields
	private UIProfileCustomCollectionBigEventItemView m_View; // 0xD8
	private UIModelAchievement m_Model; // 0xE0
	private UIModelProfile m_ModelProfile; // 0xE8
	private UIModelProfileCustom m_ModelProfileCustom; // 0xF0
	private List<AchievementEntryInfo> m_CompletedInfo; // 0xF8
	private ProfileCustomBigEventEquippedData m_Data; // 0x100

	// Methods

	// RVA: 0x27147B8 Offset: 0x27147B8 VA: 0x27147B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2714864 Offset: 0x2714864 VA: 0x2714864 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2714D54 Offset: 0x2714D54 VA: 0x2714D54 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x271521C Offset: 0x271521C VA: 0x271521C Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x2715284 Offset: 0x2715284 VA: 0x2715284 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x27152EC Offset: 0x27152EC VA: 0x27152EC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2715580 Offset: 0x2715580 VA: 0x2715580 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x271563C Offset: 0x271563C VA: 0x271563C
	private void OnBigEventPreviewBtn() { }

	// RVA: 0x27157F4 Offset: 0x27157F4 VA: 0x27157F4
	private void OnEditBtnClick() { }

	// RVA: 0x2715854 Offset: 0x2715854 VA: 0x2715854
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x2715A80 Offset: 0x2715A80 VA: 0x2715A80
	public void .ctor() { }

	// RVA: 0x2715A88 Offset: 0x2715A88 VA: 0x2715A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2715A90 Offset: 0x2715A90 VA: 0x2715A90
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }
}

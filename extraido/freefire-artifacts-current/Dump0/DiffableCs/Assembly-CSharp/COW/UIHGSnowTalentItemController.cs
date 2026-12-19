// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowTalentItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17062
{

	// Fields
	private List<UIHGSnowTalentBranchNodeController> m_BranchNodeList; // 0xC8
	private UIHGSnowTalentMainNodeController m_MainNode; // 0xD0
	private UIHGSnowTalentItemView m_View; // 0xD8
	private UIModelHuntingGround m_Model; // 0xE0
	private int m_ItemCount; // 0xE8
	private int m_DataIndex; // 0xEC
	private Dictionary<uint, uint> m_NodeItemPos; // 0xF0
	private List<UIHGSnowTalentItemLineAnimView> m_LineAnimList; // 0xF8

	// Methods

	// RVA: 0x20729C0 Offset: 0x20729C0 VA: 0x20729C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2072A6C Offset: 0x2072A6C VA: 0x2072A6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2072F1C Offset: 0x2072F1C VA: 0x2072F1C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2070AB8 Offset: 0x2070AB8 VA: 0x2070AB8
	public void GetGuideItem(out UIWidget guideWidge, out UIButton guideBtn) { }

	// RVA: 0x2073580 Offset: 0x2073580 VA: 0x2073580
	private void ResetNodeLine() { }

	// RVA: 0x20740D0 Offset: 0x20740D0 VA: 0x20740D0
	private void ResetNodeLineAnim(UIHGSnowTalentItemLineAnimParam param) { }

	// RVA: 0x2074208 Offset: 0x2074208 VA: 0x2074208
	private void UnlockLineByPos(UIHGSnowTalentItemLineAnimParam param, bool isPlayAnim) { }

	// RVA: 0x207375C Offset: 0x207375C VA: 0x207375C
	private void ShowNodeLine() { }

	// RVA: 0x20738AC Offset: 0x20738AC VA: 0x20738AC
	private void CreateBranchNode(Transform parent, uint talentId) { }

	// RVA: 0x2073F2C Offset: 0x2073F2C VA: 0x2073F2C
	private UIHGSnowTalentMainNodeController CreateMainNode(Transform parent, uint talentId) { }

	// RVA: 0x2073CA0 Offset: 0x2073CA0 VA: 0x2073CA0
	private void UnlockLine(uint talentId, bool isPlayAnim) { }

	// RVA: 0x207436C Offset: 0x207436C VA: 0x207436C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20744A4 Offset: 0x20744A4 VA: 0x20744A4 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2074530 Offset: 0x2074530 VA: 0x2074530
	public void .ctor() { }

	// RVA: 0x2074664 Offset: 0x2074664 VA: 0x2074664
	public void <>iFixBaseProxy_OnUIInit() { }
}

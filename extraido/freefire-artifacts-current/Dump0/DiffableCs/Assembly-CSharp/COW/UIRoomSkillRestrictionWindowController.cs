// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomSkillRestrictionWindowController : UIPopupWindowController, IEasyList, IRoomSkillRestrictionView, IUIModelDataChangeObserver // TypeDefIndex: 23379
{

	// Fields
	private readonly RoomSkillRestrictionPresenter m_Presenter; // 0xF0
	private readonly List<RoomSkillRestrictionItemData> m_ItemData; // 0xF8
	private readonly List<PopMenuData> m_CategoryMenuData; // 0x100
	private readonly List<uint> m_CategoryTags; // 0x108
	private readonly List<string> m_CategoryNames; // 0x110
	private UIRoomSkillRestrictionWindowView m_View; // 0x118
	private UIPopMenuSmallControler m_CategoryMenuController; // 0x120
	private UIPopMenuSmallControler m_SkillNatureMenuController; // 0x128
	private readonly List<PopMenuData> m_SkillNatureMenuData; // 0x130
	private Nullable<bool> m_FilterActiveSkill; // 0x138
	private string m_SearchKeyword; // 0x140
	private Action<RoomSkillRestriction> m_OnSave; // 0x148
	private Action m_OnCancel; // 0x150
	private bool m_Committed; // 0x158
	private bool m_IsRendering; // 0x159
	private int m_CategoryIndex; // 0x15C
	private bool m_ObserveCurrentRoom; // 0x160
	private bool m_ReadOnly; // 0x161
	private ulong m_RoomId; // 0x168
	private Vector2 m_SkillListPanelSize; // 0x170

	// Methods

	// RVA: 0x3F4B01C Offset: 0x3F4B01C VA: 0x3F4B01C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F4B0D0 Offset: 0x3F4B0D0 VA: 0x3F4B0D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F4BBC0 Offset: 0x3F4BBC0 VA: 0x3F4BBC0
	public void Init(RoomSkillRestriction restriction, bool readOnly, Action<RoomSkillRestriction> onSave, bool observeCurrentRoom = false, Action onCancel) { }

	// RVA: 0x3F4C260 Offset: 0x3F4C260 VA: 0x3F4C260 Slot: 80
	public void Render(RoomSkillRestriction restriction, IList<uint> visibleSkills, int totalCandidateCount, bool readOnly, bool isDirty, bool isSaving) { }

	// RVA: 0x3F4CED8 Offset: 0x3F4CED8 VA: 0x3F4CED8
	private void LateUpdate() { }

	// RVA: 0x3F4CB08 Offset: 0x3F4CB08 VA: 0x3F4CB08
	private void RefreshSkillList(bool resetScroll) { }

	// RVA: 0x3F4CFA0 Offset: 0x3F4CFA0 VA: 0x3F4CFA0 Slot: 81
	public void ShowSaveError(string message) { }

	// RVA: 0x3F4D054 Offset: 0x3F4D054 VA: 0x3F4D054 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3F4D134 Offset: 0x3F4D134 VA: 0x3F4D134 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3F4D1A4 Offset: 0x3F4D1A4 VA: 0x3F4D1A4 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3F4D27C Offset: 0x3F4D27C VA: 0x3F4D27C Slot: 83
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F4D308 Offset: 0x3F4D308 VA: 0x3F4D308 Slot: 82
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F4D4E8 Offset: 0x3F4D4E8 VA: 0x3F4D4E8 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x3F4B54C Offset: 0x3F4B54C VA: 0x3F4B54C
	private void InitCategories() { }

	// RVA: 0x3F4D6AC Offset: 0x3F4D6AC VA: 0x3F4D6AC
	private void OnSelectAllChanged() { }

	// RVA: 0x3F4D740 Offset: 0x3F4D740 VA: 0x3F4D740
	private void OnSearchChanged() { }

	// RVA: 0x3F4D7B0 Offset: 0x3F4D7B0 VA: 0x3F4D7B0
	private void OnSearchClick() { }

	// RVA: 0x3F4BDC8 Offset: 0x3F4BDC8 VA: 0x3F4BDC8
	private void InitFilterMenus() { }

	// RVA: 0x3F4D93C Offset: 0x3F4D93C VA: 0x3F4D93C
	private void BuildCategoryMenuData() { }

	// RVA: 0x3F4DC10 Offset: 0x3F4DC10 VA: 0x3F4DC10
	private void OnCategorySelected(object data) { }

	// RVA: 0x3F4D838 Offset: 0x3F4D838 VA: 0x3F4D838
	private void ApplyFilter() { }

	// RVA: 0x3F4DD90 Offset: 0x3F4DD90 VA: 0x3F4DD90
	private void BuildSkillNatureMenuData() { }

	// RVA: 0x3F4E1F4 Offset: 0x3F4E1F4 VA: 0x3F4E1F4
	private void OnSkillNatureSelected(object data) { }

	// RVA: 0x3F4E41C Offset: 0x3F4E41C VA: 0x3F4E41C
	private bool MatchesSearch(uint skillId) { }

	// RVA: 0x3F4E664 Offset: 0x3F4E664 VA: 0x3F4E664
	private void OnSkillSelected(uint skillId) { }

	// RVA: 0x3F4E6D8 Offset: 0x3F4E6D8 VA: 0x3F4E6D8
	private void OnSkillInfo(uint skillId) { }

	// RVA: 0x3F4D548 Offset: 0x3F4D548 VA: 0x3F4D548
	private void OnSaveClick() { }

	// RVA: 0x3F4E828 Offset: 0x3F4E828 VA: 0x3F4E828
	public void OnCloseClick() { }

	// RVA: 0x3F4E8F8 Offset: 0x3F4E8F8 VA: 0x3F4E8F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F4E98C Offset: 0x3F4E98C VA: 0x3F4E98C
	public void .ctor() { }

	// RVA: 0x3F4EB9C Offset: 0x3F4EB9C VA: 0x3F4EB9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F4EBA4 Offset: 0x3F4EBA4 VA: 0x3F4EBA4
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x3F4EBAC Offset: 0x3F4EBAC VA: 0x3F4EBAC
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x3F4EBB4 Offset: 0x3F4EBB4 VA: 0x3F4EBB4
	public void <>iFixBaseProxy_OnUIClose() { }
}

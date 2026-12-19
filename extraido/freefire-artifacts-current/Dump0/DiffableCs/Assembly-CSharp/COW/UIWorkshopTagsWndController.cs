// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopTagsWndController : UIPopupWindowController // TypeDefIndex: 23945
{

	// Fields
	private UIWorkshopTagsWndView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private SceneEditSlotInfo m_SlotInfo; // 0x100
	private List<WorkshopTagType> m_DataList; // 0x108
	private List<UIWorkshopTagsListController> m_ListControllers; // 0x110
	private List<uint> m_SelectedTags; // 0x118
	public Action<List<uint>> OnTagsChanged; // 0x120

	// Properties
	public List<uint> SelectedTags { get; }

	// Methods

	// RVA: 0x41F87F8 Offset: 0x41F87F8 VA: 0x41F87F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x41F8454 Offset: 0x41F8454 VA: 0x41F8454
	public List<uint> get_SelectedTags() { }

	// RVA: 0x41F88AC Offset: 0x41F88AC VA: 0x41F88AC Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x41F8934 Offset: 0x41F8934 VA: 0x41F8934 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41F8C18 Offset: 0x41F8C18 VA: 0x41F8C18
	private void InitView() { }

	// RVA: 0x41F8EFC Offset: 0x41F8EFC VA: 0x41F8EFC
	public void RefreshViewData(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x41F9014 Offset: 0x41F9014 VA: 0x41F9014
	private void RefreshTagLists() { }

	// RVA: 0x41F8C7C Offset: 0x41F8C7C VA: 0x41F8C7C
	private void RefreshBtn(bool hasSelected) { }

	// RVA: 0x41F9304 Offset: 0x41F9304 VA: 0x41F9304
	private void OnConfirmBtnClick() { }

	// RVA: 0x41F93E4 Offset: 0x41F93E4 VA: 0x41F93E4
	public void AddTag(uint tagId) { }

	// RVA: 0x41F852C Offset: 0x41F852C VA: 0x41F852C
	public void RemoveTag(uint tagId) { }

	// RVA: 0x41F6778 Offset: 0x41F6778 VA: 0x41F6778
	public void ToggleTag(uint tagId) { }

	// RVA: 0x41F5E60 Offset: 0x41F5E60 VA: 0x41F5E60
	public bool IsTagSelected(uint tagId) { }

	// RVA: 0x41F8368 Offset: 0x41F8368 VA: 0x41F8368
	public void RepositionTable() { }

	// RVA: 0x41F55B0 Offset: 0x41F55B0 VA: 0x41F55B0
	public UIScrollView GetScrollView() { }

	// RVA: 0x41F8210 Offset: 0x41F8210 VA: 0x41F8210
	public void CollapseOtherLists(UIWorkshopTagsListController exceptList) { }

	// RVA: 0x41F96A4 Offset: 0x41F96A4 VA: 0x41F96A4
	public void .ctor() { }

	// RVA: 0x41F97D8 Offset: 0x41F97D8 VA: 0x41F97D8
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x41F9824 Offset: 0x41F9824 VA: 0x41F9824
	public void <>iFixBaseProxy_OnUIInit() { }
}

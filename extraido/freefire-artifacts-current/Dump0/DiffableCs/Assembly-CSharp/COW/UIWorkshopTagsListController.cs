// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopTagsListController : UIBaseController // TypeDefIndex: 23944
{

	// Fields
	private UIWorkShopTagsListView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private UIWorkshopTagsWndController m_ParentWndController; // 0xC0
	private WorkshopTagType m_TagTypeData; // 0xC8
	private List<WorkshopModeTagData> m_TagsData; // 0xD0
	private List<UIWorkshopTagsItemController> m_TagItemControllers; // 0xD8
	private bool m_IsExpanded; // 0xE0
	private int m_FirstRowCount; // 0xE4

	// Properties
	private bool HasMoreTags { get; }

	// Methods

	// RVA: 0x41F6E98 Offset: 0x41F6E98 VA: 0x41F6E98
	public static ResourceID GetResourceID() { }

	// RVA: 0x41F6F4C Offset: 0x41F6F4C VA: 0x41F6F4C
	private bool get_HasMoreTags() { }

	// RVA: 0x41F6FF0 Offset: 0x41F6FF0 VA: 0x41F6FF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41F727C Offset: 0x41F727C VA: 0x41F727C
	public void SetViewData(WorkshopTagType tagTypeData, UIWorkshopTagsWndController parentController) { }

	// RVA: 0x41F7824 Offset: 0x41F7824 VA: 0x41F7824
	private void RefreshTagItemsVisibility() { }

	// RVA: 0x41F5F08 Offset: 0x41F5F08 VA: 0x41F5F08
	public void RefreshTagTitle() { }

	// RVA: 0x41F7C84 Offset: 0x41F7C84 VA: 0x41F7C84
	private void RefreshViewBtn(bool hasMoreTags) { }

	// RVA: 0x41F7F9C Offset: 0x41F7F9C VA: 0x41F7F9C
	private void RefreshAllTagItemsSelectedState() { }

	// RVA: 0x41F8098 Offset: 0x41F8098 VA: 0x41F8098
	private void OnViewBtnClick() { }

	// RVA: 0x41F7DC8 Offset: 0x41F7DC8 VA: 0x41F7DC8
	public int GetSelectedCountInCategory() { }

	// RVA: 0x41F66E8 Offset: 0x41F66E8 VA: 0x41F66E8
	public bool CanAddTagInCategory() { }

	// RVA: 0x41F84B4 Offset: 0x41F84B4 VA: 0x41F84B4
	public int GetNumberLimit() { }

	// RVA: 0x41F63F8 Offset: 0x41F63F8 VA: 0x41F63F8
	public bool IsSingleSelectMode() { }

	// RVA: 0x41F64C8 Offset: 0x41F64C8 VA: 0x41F64C8
	public void DeselectCurrentTagInCategory() { }

	// RVA: 0x41F8638 Offset: 0x41F8638 VA: 0x41F8638
	public void Collapse() { }

	// RVA: 0x41F7A28 Offset: 0x41F7A28 VA: 0x41F7A28
	private void UpdateContainerSize() { }

	// RVA: 0x41F86E4 Offset: 0x41F86E4 VA: 0x41F86E4
	public void .ctor() { }

	// RVA: 0x41F87F0 Offset: 0x41F87F0 VA: 0x41F87F0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopTagsItemController : UIBaseController // TypeDefIndex: 23943
{

	// Fields
	private const int LeftRightMarginSize = 14;
	private const int TopBottomMarginSize = 8;
	private UIWorkshopTagsItemView m_View; // 0xB0
	private UIWorkshopTagsWndController m_ParentWndController; // 0xB8
	private UIWorkshopTagsListController m_ParentListController; // 0xC0
	private WorkshopModeTagData m_TagData; // 0xC8
	private bool m_IsSelected; // 0xD0

	// Methods

	// RVA: 0x41F5078 Offset: 0x41F5078 VA: 0x41F5078
	public static ResourceID GetResourceID() { }

	// RVA: 0x41F512C Offset: 0x41F512C VA: 0x41F512C Slot: 26
	protected override void OnUIInit() { }

	[IDTag(1)]
	// RVA: 0x41F53E4 Offset: 0x41F53E4 VA: 0x41F53E4
	public void SetViewData(WorkshopModeTagData data, UIWorkshopTagsWndController parentController, UIWorkshopTagsListController listController) { }

	[IDTag(0)]
	// RVA: 0x41F5938 Offset: 0x41F5938 VA: 0x41F5938
	public void SetViewData(WorkshopModeTagData data) { }

	// RVA: 0x41F5618 Offset: 0x41F5618 VA: 0x41F5618
	private void RefreshView() { }

	// RVA: 0x41F57DC Offset: 0x41F57DC VA: 0x41F57DC
	public void RefreshSelectedState() { }

	// RVA: 0x41F61BC Offset: 0x41F61BC VA: 0x41F61BC
	private void OnTagClick() { }

	// RVA: 0x41F6848 Offset: 0x41F6848 VA: 0x41F6848
	public void SetOverflowCount(int count) { }

	// RVA: 0x41F6A8C Offset: 0x41F6A8C VA: 0x41F6A8C
	public void SetPosition(Vector2 position) { }

	// RVA: 0x41F6B24 Offset: 0x41F6B24 VA: 0x41F6B24
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x41F6BA0 Offset: 0x41F6BA0 VA: 0x41F6BA0
	public void SetNormalBgColor(Color color) { }

	// RVA: 0x41F6C58 Offset: 0x41F6C58 VA: 0x41F6C58
	public void SetNormalTxtColor(Color color) { }

	// RVA: 0x41F6D10 Offset: 0x41F6D10 VA: 0x41F6D10
	public int GetWidth() { }

	// RVA: 0x41F5BD4 Offset: 0x41F5BD4 VA: 0x41F5BD4
	private void UpdateBackgroundSize() { }

	// RVA: 0x41F5A68 Offset: 0x41F5A68 VA: 0x41F5A68
	private void UpdateSelectedVisual() { }

	// RVA: 0x41F6E08 Offset: 0x41F6E08 VA: 0x41F6E08
	public void .ctor() { }

	// RVA: 0x41F6E90 Offset: 0x41F6E90 VA: 0x41F6E90
	public void <>iFixBaseProxy_OnUIInit() { }
}

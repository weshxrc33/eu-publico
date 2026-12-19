// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisInventoryItemBigController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16922
{

	// Fields
	private UIHippoCrisisInventoryItemBigView m_View; // 0xB0
	private HippoCrisisStoreItemData m_StoreData; // 0xB8
	private HippoCrisisOutGameItemUIData m_InventoryData; // 0xC0
	private CHJDJHMPOJG m_ItemData; // 0xC8
	private UIHippoCrisisInventoryDragDropItem m_DropItem; // 0xD0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xD8
	private bool m_Selected; // 0xE0
	private bool m_IsInventoryItem; // 0xE1
	private UIHippoCrisisPreStartController m_ParentCtrl; // 0xE8

	// Methods

	// RVA: 0x1FBC054 Offset: 0x1FBC054 VA: 0x1FBC054
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FBC100 Offset: 0x1FBC100 VA: 0x1FBC100 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FBC3A4 Offset: 0x1FBC3A4 VA: 0x1FBC3A4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1FBC4EC Offset: 0x1FBC4EC VA: 0x1FBC4EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FBC550 Offset: 0x1FBC550 VA: 0x1FBC550 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	[IDTag(0)]
	// RVA: 0x1FBC758 Offset: 0x1FBC758 VA: 0x1FBC758
	private void SetViewData(HippoCrisisOutGameItemUIData inventoryData) { }

	[IDTag(1)]
	// RVA: 0x1FBCCFC Offset: 0x1FBCCFC VA: 0x1FBCCFC
	private void SetViewData(HippoCrisisStoreItemData storeData) { }

	// RVA: 0x1FBD2D0 Offset: 0x1FBD2D0 VA: 0x1FBD2D0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1FBD368 Offset: 0x1FBD368 VA: 0x1FBD368 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1FBD400 Offset: 0x1FBD400 VA: 0x1FBD400
	private void OnSelected() { }

	// RVA: 0x1FBDA28 Offset: 0x1FBDA28 VA: 0x1FBDA28
	public void SelectItem() { }

	// RVA: 0x1FBD120 Offset: 0x1FBD120 VA: 0x1FBD120
	public void RefreshSelectState() { }

	// RVA: 0x1FBD998 Offset: 0x1FBD998 VA: 0x1FBD998
	public ulong GetInstIDOrStoreId() { }

	// RVA: 0x1FBDA88 Offset: 0x1FBDA88 VA: 0x1FBDA88
	public bool GetIsInvnetoryItem() { }

	// RVA: 0x1FBDAE8 Offset: 0x1FBDAE8 VA: 0x1FBDAE8
	public void .ctor() { }

	// RVA: 0x1FBDB70 Offset: 0x1FBDB70 VA: 0x1FBDB70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FBDB78 Offset: 0x1FBDB78 VA: 0x1FBDB78
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1FBDB80 Offset: 0x1FBDB80 VA: 0x1FBDB80
	public void <>iFixBaseProxy_OnUIDestory() { }
}

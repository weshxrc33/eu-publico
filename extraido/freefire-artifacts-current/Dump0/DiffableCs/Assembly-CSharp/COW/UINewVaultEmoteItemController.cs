// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultEmoteItemController : UIEasyListItemController, IUIModelDataChangeObserver, IUINewVaultLovableItem // TypeDefIndex: 22861
{

	// Fields
	private UINewVaultEmoteItemView m_View; // 0xC8
	private UINewVaultItemViewData m_data; // 0xD0
	private ResourceID m_EmoteIconRes; // 0xD8
	private uint m_ItemIconGrey; // 0xDC
	private UINewVaultController m_ParentController; // 0xE0

	// Methods

	// RVA: 0x3CF3F68 Offset: 0x3CF3F68 VA: 0x3CF3F68
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CF07C0 Offset: 0x3CF07C0 VA: 0x3CF07C0
	public int GetEmoteID() { }

	// RVA: 0x3CF4014 Offset: 0x3CF4014 VA: 0x3CF4014
	private void SetIPTag() { }

	// RVA: 0x3CF4184 Offset: 0x3CF4184 VA: 0x3CF4184 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CF44D4 Offset: 0x3CF44D4 VA: 0x3CF44D4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x3CF470C Offset: 0x3CF470C VA: 0x3CF470C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3CF47F4 Offset: 0x3CF47F4 VA: 0x3CF47F4 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3CF4874 Offset: 0x3CF4874 VA: 0x3CF4874 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3CF3678 Offset: 0x3CF3678 VA: 0x3CF3678
	public void OnDragDropRelease(uint slotIndex, uint emoteID) { }

	// RVA: 0x3CF5244 Offset: 0x3CF5244 VA: 0x3CF5244 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CF504C Offset: 0x3CF504C VA: 0x3CF504C
	private void RefreshEquipState() { }

	// RVA: 0x3CF5310 Offset: 0x3CF5310 VA: 0x3CF5310 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CF539C Offset: 0x3CF539C VA: 0x3CF539C
	public void RefreshNewGetState() { }

	// RVA: 0x3CF547C Offset: 0x3CF547C VA: 0x3CF547C Slot: 66
	public void RefreshIsLoved(bool playVFX = false) { }

	// RVA: 0x3CF3C94 Offset: 0x3CF3C94 VA: 0x3CF3C94
	public void SetDragPanel() { }

	// RVA: 0x3CF3350 Offset: 0x3CF3350 VA: 0x3CF3350
	public void SetDragDropConActive(bool show) { }

	// RVA: 0x3CF3D6C Offset: 0x3CF3D6C VA: 0x3CF3D6C
	public void SetDragDropIcon() { }

	// RVA: 0x3CF2620 Offset: 0x3CF2620 VA: 0x3CF2620
	public void SetDragMove(Vector3 pos) { }

	// RVA: 0x3CF325C Offset: 0x3CF325C VA: 0x3CF325C
	public void SetEmoteTrashContainerActive(bool show) { }

	// RVA: 0x3CF5594 Offset: 0x3CF5594 VA: 0x3CF5594
	public void .ctor() { }

	// RVA: 0x3CF5610 Offset: 0x3CF5610 VA: 0x3CF5610
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CF5618 Offset: 0x3CF5618 VA: 0x3CF5618
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x3CF5620 Offset: 0x3CF5620 VA: 0x3CF5620
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3CF5628 Offset: 0x3CF5628 VA: 0x3CF5628
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

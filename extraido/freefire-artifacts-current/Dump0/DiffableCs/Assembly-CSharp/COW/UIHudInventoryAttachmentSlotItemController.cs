// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryAttachmentSlotItemController : UIInventoryItemControllerBase, IEventContext // TypeDefIndex: 21526
{

	// Fields
	protected UIHudInventoryAttachmentSlotItemView m_View; // 0xE0
	protected GameObject m_EmptyBG; // 0xE8
	private BitArrayBoolean m_DragEnabled; // 0xF0
	public const uint DRAG_ENABLED_NORMAL = 1;
	public const uint DRAG_ENABLED_ITEM = 2;
	public const uint DRAG_ENABLED_REINFORCED = 4;

	// Methods

	// RVA: 0x361DF00 Offset: 0x361DF00 VA: 0x361DF00
	public static ResourceID GetResourceID() { }

	// RVA: 0x361E2F4 Offset: 0x361E2F4 VA: 0x361E2F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x361BE9C Offset: 0x361BE9C VA: 0x361BE9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x361C1D0 Offset: 0x361C1D0 VA: 0x361C1D0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x361E414 Offset: 0x361E414 VA: 0x361E414
	private void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x361C26C Offset: 0x361C26C VA: 0x361C26C
	public void EnableDrageDrop(uint flag, bool enable) { }

	// RVA: 0x361E220 Offset: 0x361E220 VA: 0x361E220 Slot: 69
	public virtual void SetDrapDropType(KDPEMLEJPKM type, GameObject emptyBG, UIInventoryItemDragDropContainer parentContainer) { }

	// RVA: 0x361E5B0 Offset: 0x361E5B0 VA: 0x361E5B0
	public void HideQuality() { }

	// RVA: 0x361D430 Offset: 0x361D430 VA: 0x361D430 Slot: 70
	public virtual void SetUIData(UIItem item) { }

	// RVA: 0x361E658 Offset: 0x361E658 VA: 0x361E658
	private void OnSlotItemChanged() { }

	// RVA: 0x361E6DC Offset: 0x361E6DC VA: 0x361E6DC Slot: 60
	protected override bool HandleReleaseEvent(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x361DC64 Offset: 0x361DC64 VA: 0x361DC64 Slot: 58
	public override void OnDrapStart() { }

	// RVA: 0x361DD60 Offset: 0x361DD60 VA: 0x361DD60 Slot: 59
	public override bool OnDrapRelease(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x361F19C Offset: 0x361F19C VA: 0x361F19C Slot: 62
	public override UIToggle GetToggle() { }

	// RVA: 0x361F204 Offset: 0x361F204 VA: 0x361F204 Slot: 63
	public override GameObject GetHighlightGO() { }

	// RVA: 0x361F26C Offset: 0x361F26C VA: 0x361F26C Slot: 64
	public override void SetHighlightGoActive(bool paramActive) { }

	// RVA: 0x361F36C Offset: 0x361F36C VA: 0x361F36C Slot: 65
	public override GameObject GetDragGO() { }

	// RVA: 0x361F3D4 Offset: 0x361F3D4 VA: 0x361F3D4 Slot: 66
	public override GameObject GetNonDragGO() { }

	// RVA: 0x361F43C Offset: 0x361F43C VA: 0x361F43C Slot: 67
	public override GameObject GetDragRedGo() { }

	// RVA: 0x361F0FC Offset: 0x361F0FC VA: 0x361F0FC
	private PBJFPNMNEIK GetEquipSlotByContainerType(KDPEMLEJPKM containerType) { }

	// RVA: 0x361F4A4 Offset: 0x361F4A4 VA: 0x361F4A4
	public string GetAttachmentDesc() { }

	// RVA: 0x361F5B4 Offset: 0x361F5B4 VA: 0x361F5B4
	public bool NeedShowHelight(HIBNAJHCNIM attType) { }

	// RVA: 0x361F6F8 Offset: 0x361F6F8 VA: 0x361F6F8
	public KDPEMLEJPKM GetContainerType() { }

	// RVA: 0x361F768 Offset: 0x361F768 VA: 0x361F768
	public void ShowHelight(bool isHelight) { }

	// RVA: 0x361DBD8 Offset: 0x361DBD8 VA: 0x361DBD8
	public void .ctor() { }

	// RVA: 0x361F828 Offset: 0x361F828 VA: 0x361F828
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x361F830 Offset: 0x361F830 VA: 0x361F830
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x361F838 Offset: 0x361F838 VA: 0x361F838
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x361F840 Offset: 0x361F840 VA: 0x361F840
	public bool <>iFixBaseProxy_HandleReleaseEvent(UIInventoryItemDragDropContainer P0) { }

	// RVA: 0x361F848 Offset: 0x361F848 VA: 0x361F848
	public void <>iFixBaseProxy_OnDrapStart() { }

	// RVA: 0x361F850 Offset: 0x361F850 VA: 0x361F850
	public bool <>iFixBaseProxy_OnDrapRelease(UIInventoryItemDragDropContainer P0) { }
}

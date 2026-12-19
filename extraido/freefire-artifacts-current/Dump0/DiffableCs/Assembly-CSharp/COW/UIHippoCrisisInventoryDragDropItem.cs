// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHippoCrisisInventoryDragDropItem : UIDragDropItem // TypeDefIndex: 16921
{

	// Fields
	private EDragReleaseResponseAreaType m_DragAreaType; // 0x138
	private EHippoInventory.EquipType m_SourceType; // 0x13C
	private IHippoCrisisBackPackItemUIData m_Data; // 0x140
	protected UIModelHippoCrisis m_ModelHippoCrisis; // 0x148
	private HippoCrisisStoreItemData m_StoreData; // 0x150

	// Methods

	// RVA: 0x1FBB474 Offset: 0x1FBB474 VA: 0x1FBB474 Slot: 10
	protected override void OnDragStart() { }

	// RVA: 0x1FBB4D8 Offset: 0x1FBB4D8 VA: 0x1FBB4D8 Slot: 11
	public override bool StartDragging() { }

	// RVA: 0x1FBBA18 Offset: 0x1FBBA18 VA: 0x1FBBA18
	public void Init(EHippoInventory.EquipType sourceType, IHippoCrisisBackPackItemUIData data, EDragReleaseResponseAreaType areaType, HippoCrisisStoreItemData storeData) { }

	// RVA: 0x1FBBBC8 Offset: 0x1FBBBC8 VA: 0x1FBBBC8 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x1FBBE64 Offset: 0x1FBBE64 VA: 0x1FBBE64
	public HippoCrisisDragSourceInfo GenerateDragSourceInfo() { }

	// RVA: 0x1FBBFB4 Offset: 0x1FBBFB4 VA: 0x1FBBFB4
	public void .ctor() { }

	// RVA: 0x1FBC03C Offset: 0x1FBC03C VA: 0x1FBC03C
	public void <>iFixBaseProxy_OnDragStart() { }

	// RVA: 0x1FBC044 Offset: 0x1FBC044 VA: 0x1FBC044
	public bool <>iFixBaseProxy_StartDragging() { }

	// RVA: 0x1FBC04C Offset: 0x1FBC04C VA: 0x1FBC04C
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }
}

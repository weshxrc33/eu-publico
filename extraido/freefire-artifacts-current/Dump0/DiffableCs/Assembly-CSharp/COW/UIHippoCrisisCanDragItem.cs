// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHippoCrisisCanDragItem : UIBaseController // TypeDefIndex: 18316
{

	// Fields
	protected UIModelHippoCrisis m_modelHippoCrisis; // 0xB0
	protected UISprite DragIcon; // 0xB8
	public UIHudHippoCrisisDragDropItem m_DragItemUtil; // 0xC0
	protected IHippoCrisisBackPackItemUIData m_Data; // 0xC8
	protected EHippoCrisisEquipmentSlot m_Slot; // 0xD0
	public EHippoInventory.EquipType m_EquipType; // 0xD4
	protected UIHippoCrisisDragResponseContainer DragResponseContainer; // 0xD8
	protected UIButton ClickBtn; // 0xE0
	public bool IsAttachment; // 0xE8
	public BoxCollider ResponseContainerBox; // 0xF0
	protected UISprite ItemIcon; // 0xF8
	protected UIColor QualityBg; // 0x100
	protected UISprite LightBg; // 0x108
	protected UISprite QualityBG_NEW; // 0x110

	// Methods

	// RVA: 0x2708534 Offset: 0x2708534 VA: 0x2708534 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27088C4 Offset: 0x27088C4 VA: 0x27088C4 Slot: 56
	protected virtual void RefreshIcon() { }

	// RVA: 0x2708C90 Offset: 0x2708C90 VA: 0x2708C90 Slot: 57
	public virtual bool OnDragStart() { }

	// RVA: 0x270901C Offset: 0x270901C VA: 0x270901C Slot: 58
	public virtual void OnDragRelease(GameObject surface) { }

	// RVA: 0x2709318 Offset: 0x2709318 VA: 0x2709318
	private HippoCrisisDragSourceInfo CreateHippoCrisisDragSourceInfo() { }

	// RVA: 0x2709554 Offset: 0x2709554 VA: 0x2709554 Slot: 59
	public virtual void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x27095CC Offset: 0x27095CC VA: 0x27095CC Slot: 60
	public virtual void OnItemClick() { }

	// RVA: 0x2709B94 Offset: 0x2709B94 VA: 0x2709B94
	public void SetDragAreaType(EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x2709C04 Offset: 0x2709C04 VA: 0x2709C04
	public EDragReleaseResponseAreaType GetDragAreaType() { }

	// RVA: 0x2709CE0 Offset: 0x2709CE0 VA: 0x2709CE0
	public IHippoCrisisBackPackItemUIData GetDragData() { }

	// RVA: 0x2709D40 Offset: 0x2709D40 VA: 0x2709D40
	public void .ctor() { }

	// RVA: 0x2709DD8 Offset: 0x2709DD8 VA: 0x2709DD8
	public void <>iFixBaseProxy_OnUIInit() { }
}

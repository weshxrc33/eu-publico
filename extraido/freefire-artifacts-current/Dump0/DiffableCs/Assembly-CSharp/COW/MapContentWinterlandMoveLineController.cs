// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class MapContentWinterlandMoveLineController : UIManagedMapContentIconController // TypeDefIndex: 18008
{

	// Fields
	private MapContentWinterlandMoveLineView m_View; // 0xB0
	private Nullable<uint> m_IslandState; // 0xB8
	private Nullable<Vector3> m_StartPos; // 0xC0
	private Vector3 m_RotUp; // 0xD0

	// Methods

	// RVA: 0x25F9264 Offset: 0x25F9264 VA: 0x25F9264
	public static ResourceID GetResourceID() { }

	// RVA: 0x25F9318 Offset: 0x25F9318 VA: 0x25F9318 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x25F94E4 Offset: 0x25F94E4 VA: 0x25F94E4 Slot: 63
	public override void SetViewData(object viewData) { }

	// RVA: 0x25F9608 Offset: 0x25F9608 VA: 0x25F9608 Slot: 67
	protected override void RestoreBeforeRecycled() { }

	// RVA: 0x25F96B8 Offset: 0x25F96B8 VA: 0x25F96B8 Slot: 62
	public override void SetLocalScale(Vector3 localScale) { }

	// RVA: 0x25F9764 Offset: 0x25F9764 VA: 0x25F9764 Slot: 61
	public override void SetLocalRotation(Quaternion localRotation) { }

	// RVA: 0x25F9884 Offset: 0x25F9884 VA: 0x25F9884 Slot: 65
	public override bool IconBoundsContainsPos(Vector3 position) { }

	// RVA: 0x25F9A74 Offset: 0x25F9A74 VA: 0x25F9A74 Slot: 66
	protected override Nullable<Bounds> GetIconBounds() { }

	// RVA: 0x25F9B80 Offset: 0x25F9B80 VA: 0x25F9B80
	public void Show(Vector3 start, Vector3 end) { }

	// RVA: 0x25F9DC0 Offset: 0x25F9DC0 VA: 0x25F9DC0
	public void SetIslandState(DLNJLHLBPHC state, Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x25FA150 Offset: 0x25FA150 VA: 0x25FA150
	public void .ctor() { }

	// RVA: 0x25FA260 Offset: 0x25FA260 VA: 0x25FA260
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25FA268 Offset: 0x25FA268 VA: 0x25FA268
	public void <>iFixBaseProxy_SetViewData(object P0) { }

	// RVA: 0x25FA2CC Offset: 0x25FA2CC VA: 0x25FA2CC
	public void <>iFixBaseProxy_SetLocalScale(Vector3 P0) { }

	// RVA: 0x25FA374 Offset: 0x25FA374 VA: 0x25FA374
	public void <>iFixBaseProxy_SetLocalRotation(Quaternion P0) { }

	// RVA: 0x25FA430 Offset: 0x25FA430 VA: 0x25FA430
	public bool <>iFixBaseProxy_IconBoundsContainsPos(Vector3 P0) { }

	// RVA: 0x25FA674 Offset: 0x25FA674 VA: 0x25FA674
	public Nullable<Bounds> <>iFixBaseProxy_GetIconBounds() { }
}

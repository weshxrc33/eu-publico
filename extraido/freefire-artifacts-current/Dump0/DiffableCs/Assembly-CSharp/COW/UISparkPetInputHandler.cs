// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISparkPetInputHandler : UIItemInputHandler // TypeDefIndex: 19185
{

	// Fields
	private Camera m_RaycastCamera; // 0x58
	private Collider m_TargetCollider; // 0x60
	public Action OnRotateEndCallback; // 0x68

	// Methods

	// RVA: 0x2A9157C Offset: 0x2A9157C VA: 0x2A9157C Slot: 7
	protected override void OnDestroy() { }

	// RVA: 0x2A915F0 Offset: 0x2A915F0 VA: 0x2A915F0 Slot: 8
	protected override void OnRotateEnd() { }

	// RVA: 0x2A91678 Offset: 0x2A91678 VA: 0x2A91678
	public void Init(Collider targetCollider) { }

	// RVA: 0x2A91788 Offset: 0x2A91788 VA: 0x2A91788
	public void SetRaycastCamera(Camera camera) { }

	// RVA: 0x2A917F8 Offset: 0x2A917F8 VA: 0x2A917F8
	public void SetTargetCollider(Collider collider) { }

	// RVA: 0x2A91868 Offset: 0x2A91868 VA: 0x2A91868 Slot: 9
	public override bool IsTargetArea(Vector2 screenPosition) { }

	// RVA: 0x2A919C4 Offset: 0x2A919C4 VA: 0x2A919C4
	private bool IsRaycastHitSelf(Vector3 screenPosition) { }

	// RVA: 0x2A91BFC Offset: 0x2A91BFC VA: 0x2A91BFC
	public void .ctor() { }

	// RVA: 0x2A91C04 Offset: 0x2A91C04 VA: 0x2A91C04
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2A91C0C Offset: 0x2A91C0C VA: 0x2A91C0C
	public void <>iFixBaseProxy_OnRotateEnd() { }

	// RVA: 0x2A91C14 Offset: 0x2A91C14 VA: 0x2A91C14
	public bool <>iFixBaseProxy_IsTargetArea(Vector2 P0) { }
}

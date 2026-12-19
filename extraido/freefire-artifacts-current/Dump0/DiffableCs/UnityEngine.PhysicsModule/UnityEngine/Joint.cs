// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeClass("Unity::Joint")]
[NativeHeader("Modules/Physics/Joint.h")]
[RequireComponent]
public class Joint : Component // TypeDefIndex: 43969
{

	// Properties
	public Rigidbody connectedBody { get; }
	public Vector3 connectedAnchor { set; }

	// Methods

	// RVA: 0x8E2507C Offset: 0x8E2507C VA: 0x8E2507C
	public Rigidbody get_connectedBody() { }

	// RVA: 0x8E250CC Offset: 0x8E250CC VA: 0x8E250CC
	public void set_connectedAnchor(Vector3 value) { }

	// RVA: 0x8E25140 Offset: 0x8E25140 VA: 0x8E25140
	private void set_connectedAnchor_Injected(ref Vector3 value) { }
}

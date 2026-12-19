// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/CharacterController.h")]
public class CharacterController : Collider // TypeDefIndex: 43964
{

	// Properties
	public Vector3 velocity { get; }
	public bool isGrounded { get; }
	public CollisionFlags collisionFlags { get; }
	public float radius { get; set; }
	public float height { get; set; }
	public Vector3 center { get; set; }
	public float slopeLimit { get; set; }
	public float stepOffset { get; set; }
	public float skinWidth { get; set; }
	public float minMoveDistance { get; set; }
	public bool detectCollisions { get; set; }
	public bool enableOverlapRecovery { get; set; }
	public Vector3 upDirection { get; set; }

	// Methods

	// RVA: 0x8E23634 Offset: 0x8E23634 VA: 0x8E23634
	public bool SimpleMove(Vector3 speed) { }

	// RVA: 0x8E2370C Offset: 0x8E2370C VA: 0x8E2370C
	public CollisionFlags Move(Vector3 motion) { }

	// RVA: 0x8E237E4 Offset: 0x8E237E4 VA: 0x8E237E4
	public Vector3 get_velocity() { }

	[NativeName("IsGrounded")]
	// RVA: 0x8E238AC Offset: 0x8E238AC VA: 0x8E238AC
	public bool get_isGrounded() { }

	// RVA: 0x8E238FC Offset: 0x8E238FC VA: 0x8E238FC
	public CollisionFlags get_collisionFlags() { }

	// RVA: 0x8E2394C Offset: 0x8E2394C VA: 0x8E2394C
	public float get_radius() { }

	// RVA: 0x8E2399C Offset: 0x8E2399C VA: 0x8E2399C
	public void set_radius(float value) { }

	// RVA: 0x8E23A00 Offset: 0x8E23A00 VA: 0x8E23A00
	public float get_height() { }

	// RVA: 0x8E23A50 Offset: 0x8E23A50 VA: 0x8E23A50
	public void set_height(float value) { }

	// RVA: 0x8E23AB4 Offset: 0x8E23AB4 VA: 0x8E23AB4
	public Vector3 get_center() { }

	// RVA: 0x8E23B7C Offset: 0x8E23B7C VA: 0x8E23B7C
	public void set_center(Vector3 value) { }

	// RVA: 0x8E23C54 Offset: 0x8E23C54 VA: 0x8E23C54
	public float get_slopeLimit() { }

	// RVA: 0x8E23CA4 Offset: 0x8E23CA4 VA: 0x8E23CA4
	public void set_slopeLimit(float value) { }

	// RVA: 0x8E23D08 Offset: 0x8E23D08 VA: 0x8E23D08
	public float get_stepOffset() { }

	// RVA: 0x8E23D58 Offset: 0x8E23D58 VA: 0x8E23D58
	public void set_stepOffset(float value) { }

	// RVA: 0x8E23DBC Offset: 0x8E23DBC VA: 0x8E23DBC
	public float get_skinWidth() { }

	// RVA: 0x8E23E0C Offset: 0x8E23E0C VA: 0x8E23E0C
	public void set_skinWidth(float value) { }

	// RVA: 0x8E23E70 Offset: 0x8E23E70 VA: 0x8E23E70
	public float get_minMoveDistance() { }

	// RVA: 0x8E23EC0 Offset: 0x8E23EC0 VA: 0x8E23EC0
	public void set_minMoveDistance(float value) { }

	// RVA: 0x8E23F24 Offset: 0x8E23F24 VA: 0x8E23F24
	public bool get_detectCollisions() { }

	// RVA: 0x8E23F74 Offset: 0x8E23F74 VA: 0x8E23F74
	public void set_detectCollisions(bool value) { }

	// RVA: 0x8E23FD8 Offset: 0x8E23FD8 VA: 0x8E23FD8
	public bool get_enableOverlapRecovery() { }

	// RVA: 0x8E24028 Offset: 0x8E24028 VA: 0x8E24028
	public void set_enableOverlapRecovery(bool value) { }

	// RVA: 0x8E2408C Offset: 0x8E2408C VA: 0x8E2408C
	public Vector3 get_upDirection() { }

	// RVA: 0x8E24154 Offset: 0x8E24154 VA: 0x8E24154
	public void set_upDirection(Vector3 value) { }

	// RVA: 0x8E2422C Offset: 0x8E2422C VA: 0x8E2422C
	public void .ctor() { }

	// RVA: 0x8E236A8 Offset: 0x8E236A8 VA: 0x8E236A8
	private bool SimpleMove_Injected(ref Vector3 speed) { }

	// RVA: 0x8E23780 Offset: 0x8E23780 VA: 0x8E23780
	private CollisionFlags Move_Injected(ref Vector3 motion) { }

	// RVA: 0x8E23848 Offset: 0x8E23848 VA: 0x8E23848
	private void get_velocity_Injected(out Vector3 ret) { }

	// RVA: 0x8E23B18 Offset: 0x8E23B18 VA: 0x8E23B18
	private void get_center_Injected(out Vector3 ret) { }

	// RVA: 0x8E23BF0 Offset: 0x8E23BF0 VA: 0x8E23BF0
	private void set_center_Injected(ref Vector3 value) { }

	// RVA: 0x8E240F0 Offset: 0x8E240F0 VA: 0x8E240F0
	private void get_upDirection_Injected(out Vector3 ret) { }

	// RVA: 0x8E241C8 Offset: 0x8E241C8 VA: 0x8E241C8
	private void set_upDirection_Injected(ref Vector3 value) { }
}

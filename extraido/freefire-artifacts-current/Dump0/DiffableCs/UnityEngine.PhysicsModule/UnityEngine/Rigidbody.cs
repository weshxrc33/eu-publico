// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/Rigidbody.h")]
[RequireComponent]
public class Rigidbody : Component // TypeDefIndex: 43962
{

	// Properties
	public Vector3 velocity { get; set; }
	public Vector3 angularVelocity { get; set; }
	public float drag { get; set; }
	public float angularDrag { get; set; }
	public float mass { get; set; }
	public bool useGravity { get; set; }
	public float maxDepenetrationVelocity { get; set; }
	public bool isKinematic { get; set; }
	public bool freezeRotation { get; set; }
	public RigidbodyConstraints constraints { get; set; }
	public CollisionDetectionMode collisionDetectionMode { get; set; }
	public bool automaticCenterOfMass { get; set; }
	public Vector3 centerOfMass { get; set; }
	public Vector3 worldCenterOfMass { get; }
	public bool automaticInertiaTensor { get; set; }
	public Quaternion inertiaTensorRotation { get; set; }
	public Vector3 inertiaTensor { get; set; }
	public bool detectCollisions { get; set; }
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	public RigidbodyInterpolation interpolation { get; set; }
	public int solverIterations { get; set; }
	public float sleepThreshold { get; set; }
	public float maxAngularVelocity { get; set; }
	public float maxLinearVelocity { get; set; }
	public int solverVelocityIterations { get; set; }
	public LayerMask excludeLayers { get; set; }
	public LayerMask includeLayers { get; set; }
	[Obsolete("The sleepVelocity is no longer supported. Use sleepThreshold. Note that sleepThreshold is energy but not velocity.", true)]
	[EditorBrowsable]
	public float sleepVelocity { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , _compareInfo = , , IsConstructedGenericType = )]
	public float sleepAngularVelocity { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , CheckHelicopter = , , IsGenericMethodParameter = )]
	public bool useConeFriction { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , s_ordinal = , )]
	public int solverIterationCount { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , s_ordinal = , )]
	public int solverVelocityIterationCount { get; set; }

	// Methods

	// RVA: 0x8E1F62C Offset: 0x8E1F62C VA: 0x8E1F62C
	public Vector3 get_velocity() { }

	// RVA: 0x8E1F6F4 Offset: 0x8E1F6F4 VA: 0x8E1F6F4
	public void set_velocity(Vector3 value) { }

	// RVA: 0x8E1F7CC Offset: 0x8E1F7CC VA: 0x8E1F7CC
	public Vector3 get_angularVelocity() { }

	// RVA: 0x8E1F894 Offset: 0x8E1F894 VA: 0x8E1F894
	public void set_angularVelocity(Vector3 value) { }

	// RVA: 0x8E1F96C Offset: 0x8E1F96C VA: 0x8E1F96C
	public float get_drag() { }

	// RVA: 0x8E1F9BC Offset: 0x8E1F9BC VA: 0x8E1F9BC
	public void set_drag(float value) { }

	// RVA: 0x8E1FA20 Offset: 0x8E1FA20 VA: 0x8E1FA20
	public float get_angularDrag() { }

	// RVA: 0x8E1FA70 Offset: 0x8E1FA70 VA: 0x8E1FA70
	public void set_angularDrag(float value) { }

	// RVA: 0x8E1FAD4 Offset: 0x8E1FAD4 VA: 0x8E1FAD4
	public float get_mass() { }

	// RVA: 0x8E1FB24 Offset: 0x8E1FB24 VA: 0x8E1FB24
	public void set_mass(float value) { }

	// RVA: 0x8E1FB88 Offset: 0x8E1FB88 VA: 0x8E1FB88
	public void SetDensity(float density) { }

	// RVA: 0x8E1FBEC Offset: 0x8E1FBEC VA: 0x8E1FBEC
	public bool get_useGravity() { }

	// RVA: 0x8E1FC3C Offset: 0x8E1FC3C VA: 0x8E1FC3C
	public void set_useGravity(bool value) { }

	// RVA: 0x8E1FCA0 Offset: 0x8E1FCA0 VA: 0x8E1FCA0
	public float get_maxDepenetrationVelocity() { }

	// RVA: 0x8E1FCF0 Offset: 0x8E1FCF0 VA: 0x8E1FCF0
	public void set_maxDepenetrationVelocity(float value) { }

	// RVA: 0x8E1FD54 Offset: 0x8E1FD54 VA: 0x8E1FD54
	public bool get_isKinematic() { }

	// RVA: 0x8E1FDA4 Offset: 0x8E1FDA4 VA: 0x8E1FDA4
	public void set_isKinematic(bool value) { }

	// RVA: 0x8E1FE08 Offset: 0x8E1FE08 VA: 0x8E1FE08
	public bool get_freezeRotation() { }

	// RVA: 0x8E1FE58 Offset: 0x8E1FE58 VA: 0x8E1FE58
	public void set_freezeRotation(bool value) { }

	// RVA: 0x8E1FEBC Offset: 0x8E1FEBC VA: 0x8E1FEBC
	public RigidbodyConstraints get_constraints() { }

	// RVA: 0x8E1FF0C Offset: 0x8E1FF0C VA: 0x8E1FF0C
	public void set_constraints(RigidbodyConstraints value) { }

	// RVA: 0x8E1FF70 Offset: 0x8E1FF70 VA: 0x8E1FF70
	public CollisionDetectionMode get_collisionDetectionMode() { }

	// RVA: 0x8E1FFC0 Offset: 0x8E1FFC0 VA: 0x8E1FFC0
	public void set_collisionDetectionMode(CollisionDetectionMode value) { }

	// RVA: 0x8E20024 Offset: 0x8E20024 VA: 0x8E20024
	public bool get_automaticCenterOfMass() { }

	// RVA: 0x8E20074 Offset: 0x8E20074 VA: 0x8E20074
	public void set_automaticCenterOfMass(bool value) { }

	// RVA: 0x8E200D8 Offset: 0x8E200D8 VA: 0x8E200D8
	public Vector3 get_centerOfMass() { }

	// RVA: 0x8E201A0 Offset: 0x8E201A0 VA: 0x8E201A0
	public void set_centerOfMass(Vector3 value) { }

	// RVA: 0x8E20278 Offset: 0x8E20278 VA: 0x8E20278
	public Vector3 get_worldCenterOfMass() { }

	// RVA: 0x8E20340 Offset: 0x8E20340 VA: 0x8E20340
	public bool get_automaticInertiaTensor() { }

	// RVA: 0x8E20390 Offset: 0x8E20390 VA: 0x8E20390
	public void set_automaticInertiaTensor(bool value) { }

	// RVA: 0x8E203F4 Offset: 0x8E203F4 VA: 0x8E203F4
	public Quaternion get_inertiaTensorRotation() { }

	// RVA: 0x8E204B8 Offset: 0x8E204B8 VA: 0x8E204B8
	public void set_inertiaTensorRotation(Quaternion value) { }

	// RVA: 0x8E20590 Offset: 0x8E20590 VA: 0x8E20590
	public Vector3 get_inertiaTensor() { }

	// RVA: 0x8E20658 Offset: 0x8E20658 VA: 0x8E20658
	public void set_inertiaTensor(Vector3 value) { }

	// RVA: 0x8E20730 Offset: 0x8E20730 VA: 0x8E20730
	public bool get_detectCollisions() { }

	// RVA: 0x8E20780 Offset: 0x8E20780 VA: 0x8E20780
	public void set_detectCollisions(bool value) { }

	// RVA: 0x8E207E4 Offset: 0x8E207E4 VA: 0x8E207E4
	public Vector3 get_position() { }

	// RVA: 0x8E208AC Offset: 0x8E208AC VA: 0x8E208AC
	public void set_position(Vector3 value) { }

	// RVA: 0x8E20984 Offset: 0x8E20984 VA: 0x8E20984
	public Quaternion get_rotation() { }

	// RVA: 0x8E20A48 Offset: 0x8E20A48 VA: 0x8E20A48
	public void set_rotation(Quaternion value) { }

	// RVA: 0x8E20B20 Offset: 0x8E20B20 VA: 0x8E20B20
	public RigidbodyInterpolation get_interpolation() { }

	// RVA: 0x8E20B70 Offset: 0x8E20B70 VA: 0x8E20B70
	public void set_interpolation(RigidbodyInterpolation value) { }

	// RVA: 0x8E20BD4 Offset: 0x8E20BD4 VA: 0x8E20BD4
	public int get_solverIterations() { }

	// RVA: 0x8E20C24 Offset: 0x8E20C24 VA: 0x8E20C24
	public void set_solverIterations(int value) { }

	// RVA: 0x8E20C88 Offset: 0x8E20C88 VA: 0x8E20C88
	public float get_sleepThreshold() { }

	// RVA: 0x8E20CD8 Offset: 0x8E20CD8 VA: 0x8E20CD8
	public void set_sleepThreshold(float value) { }

	// RVA: 0x8E20D3C Offset: 0x8E20D3C VA: 0x8E20D3C
	public float get_maxAngularVelocity() { }

	// RVA: 0x8E20D8C Offset: 0x8E20D8C VA: 0x8E20D8C
	public void set_maxAngularVelocity(float value) { }

	// RVA: 0x8E20DF0 Offset: 0x8E20DF0 VA: 0x8E20DF0
	public float get_maxLinearVelocity() { }

	// RVA: 0x8E20E40 Offset: 0x8E20E40 VA: 0x8E20E40
	public void set_maxLinearVelocity(float value) { }

	// RVA: 0x8E20EA4 Offset: 0x8E20EA4 VA: 0x8E20EA4
	public void MovePosition(Vector3 position) { }

	// RVA: 0x8E20F7C Offset: 0x8E20F7C VA: 0x8E20F7C
	public void MoveRotation(Quaternion rot) { }

	// RVA: 0x8E21054 Offset: 0x8E21054 VA: 0x8E21054
	public void Move(Vector3 position, Quaternion rotation) { }

	// RVA: 0x8E21128 Offset: 0x8E21128 VA: 0x8E21128
	public void Sleep() { }

	// RVA: 0x8E21178 Offset: 0x8E21178 VA: 0x8E21178
	public bool IsSleeping() { }

	// RVA: 0x8E211C8 Offset: 0x8E211C8 VA: 0x8E211C8
	public void WakeUp() { }

	// RVA: 0x8E21218 Offset: 0x8E21218 VA: 0x8E21218
	public void ResetCenterOfMass() { }

	// RVA: 0x8E21268 Offset: 0x8E21268 VA: 0x8E21268
	public void ResetInertiaTensor() { }

	// RVA: 0x8E212B8 Offset: 0x8E212B8 VA: 0x8E212B8
	public Vector3 GetRelativePointVelocity(Vector3 relativePoint) { }

	// RVA: 0x8E21394 Offset: 0x8E21394 VA: 0x8E21394
	public Vector3 GetPointVelocity(Vector3 worldPoint) { }

	// RVA: 0x8E21470 Offset: 0x8E21470 VA: 0x8E21470
	public int get_solverVelocityIterations() { }

	// RVA: 0x8E214C0 Offset: 0x8E214C0 VA: 0x8E214C0
	public void set_solverVelocityIterations(int value) { }

	// RVA: 0x8E21524 Offset: 0x8E21524 VA: 0x8E21524
	public LayerMask get_excludeLayers() { }

	// RVA: 0x8E215E4 Offset: 0x8E215E4 VA: 0x8E215E4
	public void set_excludeLayers(LayerMask value) { }

	// RVA: 0x8E216B8 Offset: 0x8E216B8 VA: 0x8E216B8
	public LayerMask get_includeLayers() { }

	// RVA: 0x8E21778 Offset: 0x8E21778 VA: 0x8E21778
	public void set_includeLayers(LayerMask value) { }

	// RVA: 0x8E2184C Offset: 0x8E2184C VA: 0x8E2184C
	public Vector3 GetAccumulatedForce(float step) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21938 Offset: 0x8E21938 VA: 0x8E21938
	public Vector3 GetAccumulatedForce() { }

	// RVA: 0x8E219B0 Offset: 0x8E219B0 VA: 0x8E219B0
	public Vector3 GetAccumulatedTorque(float step) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21A9C Offset: 0x8E21A9C VA: 0x8E21A9C
	public Vector3 GetAccumulatedTorque() { }

	// RVA: 0x8E21B14 Offset: 0x8E21B14 VA: 0x8E21B14
	public void AddForce(Vector3 force, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21BEC Offset: 0x8E21BEC VA: 0x8E21BEC
	public void AddForce(Vector3 force) { }

	// RVA: 0x8E21C4C Offset: 0x8E21C4C VA: 0x8E21C4C
	public void AddForce(float x, float y, float z, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21CB8 Offset: 0x8E21CB8 VA: 0x8E21CB8
	public void AddForce(float x, float y, float z) { }

	// RVA: 0x8E21D18 Offset: 0x8E21D18 VA: 0x8E21D18
	public void AddRelativeForce(Vector3 force, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21DF0 Offset: 0x8E21DF0 VA: 0x8E21DF0
	public void AddRelativeForce(Vector3 force) { }

	// RVA: 0x8E21E50 Offset: 0x8E21E50 VA: 0x8E21E50
	public void AddRelativeForce(float x, float y, float z, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21EBC Offset: 0x8E21EBC VA: 0x8E21EBC
	public void AddRelativeForce(float x, float y, float z) { }

	// RVA: 0x8E21F1C Offset: 0x8E21F1C VA: 0x8E21F1C
	public void AddTorque(Vector3 torque, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E21FF4 Offset: 0x8E21FF4 VA: 0x8E21FF4
	public void AddTorque(Vector3 torque) { }

	// RVA: 0x8E22054 Offset: 0x8E22054 VA: 0x8E22054
	public void AddTorque(float x, float y, float z, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E220C0 Offset: 0x8E220C0 VA: 0x8E220C0
	public void AddTorque(float x, float y, float z) { }

	// RVA: 0x8E22120 Offset: 0x8E22120 VA: 0x8E22120
	public void AddRelativeTorque(Vector3 torque, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E221F8 Offset: 0x8E221F8 VA: 0x8E221F8
	public void AddRelativeTorque(Vector3 torque) { }

	// RVA: 0x8E22258 Offset: 0x8E22258 VA: 0x8E22258
	public void AddRelativeTorque(float x, float y, float z, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E222C4 Offset: 0x8E222C4 VA: 0x8E222C4
	public void AddRelativeTorque(float x, float y, float z) { }

	// RVA: 0x8E22324 Offset: 0x8E22324 VA: 0x8E22324
	public void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E2241C Offset: 0x8E2241C VA: 0x8E2241C
	public void AddForceAtPosition(Vector3 force, Vector3 position) { }

	// RVA: 0x8E22488 Offset: 0x8E22488 VA: 0x8E22488
	public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, float upwardsModifier, ForceMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8E225B8 Offset: 0x8E225B8 VA: 0x8E225B8
	public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius, float upwardsModifier) { }

	[ExcludeFromDocs]
	// RVA: 0x8E22640 Offset: 0x8E22640 VA: 0x8E22640
	public void AddExplosionForce(float explosionForce, Vector3 explosionPosition, float explosionRadius) { }

	[NativeName("ClosestPointOnBounds")]
	// RVA: 0x8E226BC Offset: 0x8E226BC VA: 0x8E226BC
	private void Internal_ClosestPointOnBounds(Vector3 point, ref Vector3 outPos, ref float distance) { }

	// RVA: 0x8E227B0 Offset: 0x8E227B0 VA: 0x8E227B0
	public Vector3 ClosestPointOnBounds(Vector3 position) { }

	// RVA: 0x8E22880 Offset: 0x8E22880 VA: 0x8E22880
	private RaycastHit SweepTest(Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction, ref bool hasHit) { }

	// RVA: 0x8E229CC Offset: 0x8E229CC VA: 0x8E229CC
	public bool SweepTest(Vector3 direction, out RaycastHit hitInfo, float maxDistance, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E22B24 Offset: 0x8E22B24 VA: 0x8E22B24
	public bool SweepTest(Vector3 direction, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E22B2C Offset: 0x8E22B2C VA: 0x8E22B2C
	public bool SweepTest(Vector3 direction, out RaycastHit hitInfo) { }

	[NativeName("SweepTestAll")]
	// RVA: 0x8E22B3C Offset: 0x8E22B3C VA: 0x8E22B3C
	private RaycastHit[] Internal_SweepTestAll(Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E22C38 Offset: 0x8E22C38 VA: 0x8E22C38
	public RaycastHit[] SweepTestAll(Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E22DA0 Offset: 0x8E22DA0 VA: 0x8E22DA0
	public RaycastHit[] SweepTestAll(Vector3 direction, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E22DA8 Offset: 0x8E22DA8 VA: 0x8E22DA8
	public RaycastHit[] SweepTestAll(Vector3 direction) { }

	// RVA: 0x8E22DB8 Offset: 0x8E22DB8 VA: 0x8E22DB8
	public float get_sleepVelocity() { }

	// RVA: 0x8E22DC0 Offset: 0x8E22DC0 VA: 0x8E22DC0
	public void set_sleepVelocity(float value) { }

	// RVA: 0x8E22DC4 Offset: 0x8E22DC4 VA: 0x8E22DC4
	public float get_sleepAngularVelocity() { }

	// RVA: 0x8E22DCC Offset: 0x8E22DCC VA: 0x8E22DCC
	public void set_sleepAngularVelocity(float value) { }

	[Obsolete("Use Rigidbody.maxAngularVelocity instead.")]
	[EditorBrowsable]
	// RVA: 0x8E22DD0 Offset: 0x8E22DD0 VA: 0x8E22DD0
	public void SetMaxAngularVelocity(float a) { }

	// RVA: 0x8E22E34 Offset: 0x8E22E34 VA: 0x8E22E34
	public bool get_useConeFriction() { }

	// RVA: 0x8E22E3C Offset: 0x8E22E3C VA: 0x8E22E3C
	public void set_useConeFriction(bool value) { }

	// RVA: 0x8E22E40 Offset: 0x8E22E40 VA: 0x8E22E40
	public int get_solverIterationCount() { }

	// RVA: 0x8E22E90 Offset: 0x8E22E90 VA: 0x8E22E90
	public void set_solverIterationCount(int value) { }

	// RVA: 0x8E22EF4 Offset: 0x8E22EF4 VA: 0x8E22EF4
	public int get_solverVelocityIterationCount() { }

	// RVA: 0x8E22F44 Offset: 0x8E22F44 VA: 0x8E22F44
	public void set_solverVelocityIterationCount(int value) { }

	// RVA: 0x8E22FA8 Offset: 0x8E22FA8 VA: 0x8E22FA8
	public void .ctor() { }

	// RVA: 0x8E1F690 Offset: 0x8E1F690 VA: 0x8E1F690
	private void get_velocity_Injected(out Vector3 ret) { }

	// RVA: 0x8E1F768 Offset: 0x8E1F768 VA: 0x8E1F768
	private void set_velocity_Injected(ref Vector3 value) { }

	// RVA: 0x8E1F830 Offset: 0x8E1F830 VA: 0x8E1F830
	private void get_angularVelocity_Injected(out Vector3 ret) { }

	// RVA: 0x8E1F908 Offset: 0x8E1F908 VA: 0x8E1F908
	private void set_angularVelocity_Injected(ref Vector3 value) { }

	// RVA: 0x8E2013C Offset: 0x8E2013C VA: 0x8E2013C
	private void get_centerOfMass_Injected(out Vector3 ret) { }

	// RVA: 0x8E20214 Offset: 0x8E20214 VA: 0x8E20214
	private void set_centerOfMass_Injected(ref Vector3 value) { }

	// RVA: 0x8E202DC Offset: 0x8E202DC VA: 0x8E202DC
	private void get_worldCenterOfMass_Injected(out Vector3 ret) { }

	// RVA: 0x8E20454 Offset: 0x8E20454 VA: 0x8E20454
	private void get_inertiaTensorRotation_Injected(out Quaternion ret) { }

	// RVA: 0x8E2052C Offset: 0x8E2052C VA: 0x8E2052C
	private void set_inertiaTensorRotation_Injected(ref Quaternion value) { }

	// RVA: 0x8E205F4 Offset: 0x8E205F4 VA: 0x8E205F4
	private void get_inertiaTensor_Injected(out Vector3 ret) { }

	// RVA: 0x8E206CC Offset: 0x8E206CC VA: 0x8E206CC
	private void set_inertiaTensor_Injected(ref Vector3 value) { }

	// RVA: 0x8E20848 Offset: 0x8E20848 VA: 0x8E20848
	private void get_position_Injected(out Vector3 ret) { }

	// RVA: 0x8E20920 Offset: 0x8E20920 VA: 0x8E20920
	private void set_position_Injected(ref Vector3 value) { }

	// RVA: 0x8E209E4 Offset: 0x8E209E4 VA: 0x8E209E4
	private void get_rotation_Injected(out Quaternion ret) { }

	// RVA: 0x8E20ABC Offset: 0x8E20ABC VA: 0x8E20ABC
	private void set_rotation_Injected(ref Quaternion value) { }

	// RVA: 0x8E20F18 Offset: 0x8E20F18 VA: 0x8E20F18
	private void MovePosition_Injected(ref Vector3 position) { }

	// RVA: 0x8E20FF0 Offset: 0x8E20FF0 VA: 0x8E20FF0
	private void MoveRotation_Injected(ref Quaternion rot) { }

	// RVA: 0x8E210BC Offset: 0x8E210BC VA: 0x8E210BC
	private void Move_Injected(ref Vector3 position, ref Quaternion rotation) { }

	// RVA: 0x8E21328 Offset: 0x8E21328 VA: 0x8E21328
	private void GetRelativePointVelocity_Injected(ref Vector3 relativePoint, out Vector3 ret) { }

	// RVA: 0x8E21404 Offset: 0x8E21404 VA: 0x8E21404
	private void GetPointVelocity_Injected(ref Vector3 worldPoint, out Vector3 ret) { }

	// RVA: 0x8E21580 Offset: 0x8E21580 VA: 0x8E21580
	private void get_excludeLayers_Injected(out LayerMask ret) { }

	// RVA: 0x8E21654 Offset: 0x8E21654 VA: 0x8E21654
	private void set_excludeLayers_Injected(ref LayerMask value) { }

	// RVA: 0x8E21714 Offset: 0x8E21714 VA: 0x8E21714
	private void get_includeLayers_Injected(out LayerMask ret) { }

	// RVA: 0x8E217E8 Offset: 0x8E217E8 VA: 0x8E217E8
	private void set_includeLayers_Injected(ref LayerMask value) { }

	// RVA: 0x8E218C0 Offset: 0x8E218C0 VA: 0x8E218C0
	private void GetAccumulatedForce_Injected(float step, out Vector3 ret) { }

	// RVA: 0x8E21A24 Offset: 0x8E21A24 VA: 0x8E21A24
	private void GetAccumulatedTorque_Injected(float step, out Vector3 ret) { }

	// RVA: 0x8E21B80 Offset: 0x8E21B80 VA: 0x8E21B80
	private void AddForce_Injected(ref Vector3 force, ForceMode mode) { }

	// RVA: 0x8E21D84 Offset: 0x8E21D84 VA: 0x8E21D84
	private void AddRelativeForce_Injected(ref Vector3 force, ForceMode mode) { }

	// RVA: 0x8E21F88 Offset: 0x8E21F88 VA: 0x8E21F88
	private void AddTorque_Injected(ref Vector3 torque, ForceMode mode) { }

	// RVA: 0x8E2218C Offset: 0x8E2218C VA: 0x8E2218C
	private void AddRelativeTorque_Injected(ref Vector3 torque, ForceMode mode) { }

	// RVA: 0x8E2239C Offset: 0x8E2239C VA: 0x8E2239C
	private void AddForceAtPosition_Injected(ref Vector3 force, ref Vector3 position, ForceMode mode) { }

	// RVA: 0x8E2251C Offset: 0x8E2251C VA: 0x8E2251C
	private void AddExplosionForce_Injected(float explosionForce, ref Vector3 explosionPosition, float explosionRadius, float upwardsModifier, ForceMode mode) { }

	// RVA: 0x8E22730 Offset: 0x8E22730 VA: 0x8E22730
	private void Internal_ClosestPointOnBounds_Injected(ref Vector3 point, ref Vector3 outPos, ref float distance) { }

	// RVA: 0x8E22930 Offset: 0x8E22930 VA: 0x8E22930
	private void SweepTest_Injected(ref Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction, ref bool hasHit, out RaycastHit ret) { }

	// RVA: 0x8E22BB8 Offset: 0x8E22BB8 VA: 0x8E22BB8
	private RaycastHit[] Internal_SweepTestAll_Injected(ref Vector3 direction, float maxDistance, QueryTriggerInteraction queryTriggerInteraction) { }
}

// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/Public/PhysicsSceneHandle.h")]
public struct PhysicsScene : IEquatable<PhysicsScene> // TypeDefIndex: 43971
{

	// Fields
	private int m_Handle; // 0x0

	// Methods

	// RVA: 0x8E251D4 Offset: 0x8E251D4 VA: 0x8E251D4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8E252D8 Offset: 0x8E252D8 VA: 0x8E252D8
	public static bool op_Equality(PhysicsScene lhs, PhysicsScene rhs) { }

	// RVA: 0x8E252E4 Offset: 0x8E252E4 VA: 0x8E252E4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8E252F4 Offset: 0x8E252F4 VA: 0x8E252F4 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8E2543C Offset: 0x8E2543C VA: 0x8E2543C Slot: 4
	public bool Equals(PhysicsScene other) { }

	// RVA: 0x8E2545C Offset: 0x8E2545C VA: 0x8E2545C
	public bool IsValid() { }

	[StaticAccessor("GetPhysicsManager()")]
	[NativeMethod(IntermediateScriptingStructName = )]
	// RVA: 0x8E254C4 Offset: 0x8E254C4 VA: 0x8E254C4
	private static bool IsValid_Internal(PhysicsScene physicsScene) { }

	// RVA: 0x8E255E0 Offset: 0x8E255E0 VA: 0x8E255E0
	public void Simulate(float step) { }

	// RVA: 0x8E1229C Offset: 0x8E1229C VA: 0x8E1229C
	public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("RaycastTest")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E258EC Offset: 0x8E258EC VA: 0x8E258EC
	private static bool Internal_RaycastTest(PhysicsScene physicsScene, Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E12A0C Offset: 0x8E12A0C VA: 0x8E12A0C
	public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E25A04 Offset: 0x8E25A04 VA: 0x8E25A04
	private static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E12D78 Offset: 0x8E12D78 VA: 0x8E12D78
	public bool RaycastExtraMask(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance = inf, int extraLayerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("RaycastExtraMask")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E25B34 Offset: 0x8E25B34 VA: 0x8E25B34
	private static bool Internal_RaycastExtraMask(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E15C40 Offset: 0x8E15C40 VA: 0x8E15C40
	public int Raycast(Vector3 origin, Vector3 direction, RaycastHit[] raycastHits, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("RaycastNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E25C64 Offset: 0x8E25C64 VA: 0x8E25C64
	private static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E25D94 Offset: 0x8E25D94 VA: 0x8E25D94
	private static bool Query_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E25EE4 Offset: 0x8E25EE4 VA: 0x8E25EE4
	private static bool Internal_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E13E5C Offset: 0x8E13E5C VA: 0x8E13E5C
	public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("CapsuleCastNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E26070 Offset: 0x8E26070 VA: 0x8E26070
	private static int Internal_CapsuleCastNonAlloc(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1A410 Offset: 0x8E1A410 VA: 0x8E1A410
	public int CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("OverlapCapsuleNonAlloc")]
	// RVA: 0x8E2631C Offset: 0x8E2631C VA: 0x8E2631C
	private static int OverlapCapsuleNonAlloc_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1D06C Offset: 0x8E1D06C VA: 0x8E1D06C
	public int OverlapCapsule(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask = -1, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E264DC Offset: 0x8E264DC VA: 0x8E264DC
	private static bool Query_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E26614 Offset: 0x8E26614 VA: 0x8E26614
	private static bool Internal_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1409C Offset: 0x8E1409C VA: 0x8E1409C
	public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("SphereCastNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E268C4 Offset: 0x8E268C4 VA: 0x8E268C4
	private static int Internal_SphereCastNonAlloc(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1A89C Offset: 0x8E1A89C VA: 0x8E1A89C
	public int SphereCast(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("BoxCast")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E26B40 Offset: 0x8E26B40 VA: 0x8E26B40
	private static bool Query_BoxCast(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, ref RaycastHit outHit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E26CA0 Offset: 0x8E26CA0 VA: 0x8E26CA0
	private static bool Internal_BoxCast(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E14434 Offset: 0x8E14434 VA: 0x8E14434
	public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance = inf, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeName("OverlapBoxNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E26E4C Offset: 0x8E26E4C VA: 0x8E26E4C
	private static int OverlapBoxNonAlloc_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1BF70 Offset: 0x8E1BF70 VA: 0x8E1BF70
	public int OverlapBox(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	// RVA: 0x8E25590 Offset: 0x8E25590 VA: 0x8E25590
	private static bool IsValid_Internal_Injected(ref PhysicsScene physicsScene) { }

	// RVA: 0x8E25970 Offset: 0x8E25970 VA: 0x8E25970
	private static bool Internal_RaycastTest_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E25A98 Offset: 0x8E25A98 VA: 0x8E25A98
	private static bool Internal_Raycast_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E25BC8 Offset: 0x8E25BC8 VA: 0x8E25BC8
	private static bool Internal_RaycastExtraMask_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, ref RaycastHit hit, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E25CF8 Offset: 0x8E25CF8 VA: 0x8E25CF8
	private static int Internal_RaycastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E25E40 Offset: 0x8E25E40 VA: 0x8E25E40
	private static bool Query_CapsuleCast_Injected(ref PhysicsScene physicsScene, ref Vector3 point1, ref Vector3 point2, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E2611C Offset: 0x8E2611C VA: 0x8E2611C
	private static int Internal_CapsuleCastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 p0, ref Vector3 p1, float radius, ref Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E263B0 Offset: 0x8E263B0 VA: 0x8E263B0
	private static int OverlapCapsuleNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 point0, ref Vector3 point1, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E26578 Offset: 0x8E26578 VA: 0x8E26578
	private static bool Query_SphereCast_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E26960 Offset: 0x8E26960 VA: 0x8E26960
	private static int Internal_SphereCastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E26BF4 Offset: 0x8E26BF4 VA: 0x8E26BF4
	private static bool Query_BoxCast_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, ref Quaternion orientation, float maxDistance, ref RaycastHit outHit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E26EDC Offset: 0x8E26EDC VA: 0x8E26EDC
	private static int OverlapBoxNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, Collider[] results, ref Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction) { }
}

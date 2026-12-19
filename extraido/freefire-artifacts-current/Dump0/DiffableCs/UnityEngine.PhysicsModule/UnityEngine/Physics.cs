// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/PhysicsManager.h")]
[StaticAccessor("GetPhysicsManager()")]
public class Physics // TypeDefIndex: 43958
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEvent; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEventCCD; // 0x8
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Physics.ContactEventDelegate ContactEvent; // 0x10
	private static readonly Collision s_ReusableCollision; // 0x18

	// Properties
	public static Vector3 gravity { get; set; }
	public static float defaultContactOffset { get; }
	public static float sleepThreshold { get; set; }
	public static SimulationMode simulationMode { get; set; }
	public static bool invokeCollisionCallbacks { get; }
	[NativeProperty("DefaultPhysicsSceneHandle", true)]
	public static PhysicsScene defaultPhysicsScene { get; }
	public static uint[] extraLayerCollisionMask { set; }
	public static bool autoSyncTransforms { get; set; }
	public static bool reuseCollisionCallbacks { get; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , s_ordinal = , , )]
	public static bool autoSimulation { get; set; }

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8E11AB0 Offset: 0x8E11AB0 VA: 0x8E11AB0
	private static void OnSceneContactModify(PhysicsScene scene, IntPtr buffer, int count, bool isCCD) { }

	[ThreadSafe]
	// RVA: 0x8E11BD4 Offset: 0x8E11BD4 VA: 0x8E11BD4
	public static Vector3 get_gravity() { }

	// RVA: 0x8E11CD8 Offset: 0x8E11CD8 VA: 0x8E11CD8
	public static void set_gravity(Vector3 value) { }

	// RVA: 0x8E11DE0 Offset: 0x8E11DE0 VA: 0x8E11DE0
	public static float get_defaultContactOffset() { }

	// RVA: 0x8E11E20 Offset: 0x8E11E20 VA: 0x8E11E20
	public static float get_sleepThreshold() { }

	// RVA: 0x8E11E60 Offset: 0x8E11E60 VA: 0x8E11E60
	public static void set_sleepThreshold(float value) { }

	// RVA: 0x8E11EB4 Offset: 0x8E11EB4 VA: 0x8E11EB4
	public static SimulationMode get_simulationMode() { }

	// RVA: 0x8E11EF4 Offset: 0x8E11EF4 VA: 0x8E11EF4
	public static void set_simulationMode(SimulationMode value) { }

	// RVA: 0x8E11F44 Offset: 0x8E11F44 VA: 0x8E11F44
	public static bool get_invokeCollisionCallbacks() { }

	// RVA: 0x8E11F84 Offset: 0x8E11F84 VA: 0x8E11F84
	public static PhysicsScene get_defaultPhysicsScene() { }

	// RVA: 0x8E1207C Offset: 0x8E1207C VA: 0x8E1207C
	public static bool GetIgnoreLayerCollision(int layer1, int layer2) { }

	// RVA: 0x8E120E0 Offset: 0x8E120E0 VA: 0x8E120E0
	public static void set_extraLayerCollisionMask(uint[] value) { }

	// RVA: 0x8E12130 Offset: 0x8E12130 VA: 0x8E12130
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E12478 Offset: 0x8E12478 VA: 0x8E12478
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E125E0 Offset: 0x8E125E0 VA: 0x8E125E0
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1273C Offset: 0x8E1273C VA: 0x8E1273C
	public static bool Raycast(Vector3 origin, Vector3 direction) { }

	// RVA: 0x8E12890 Offset: 0x8E12890 VA: 0x8E12890
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E12BFC Offset: 0x8E12BFC VA: 0x8E12BFC
	public static bool RaycastExtraMask(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[RequiredByNativeCode]
	[ExcludeFromDocs]
	// RVA: 0x8E12F68 Offset: 0x8E12F68 VA: 0x8E12F68
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E130D8 Offset: 0x8E130D8 VA: 0x8E130D8
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E13244 Offset: 0x8E13244 VA: 0x8E13244
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo) { }

	// RVA: 0x8E133A8 Offset: 0x8E133A8 VA: 0x8E133A8
	public static bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E134E4 Offset: 0x8E134E4 VA: 0x8E134E4
	public static bool Raycast(Ray ray, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E13614 Offset: 0x8E13614 VA: 0x8E13614
	public static bool Raycast(Ray ray, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E13740 Offset: 0x8E13740 VA: 0x8E13740
	public static bool Raycast(Ray ray) { }

	// RVA: 0x8E13864 Offset: 0x8E13864 VA: 0x8E13864
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E139A8 Offset: 0x8E139A8 VA: 0x8E139A8
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E13A6C Offset: 0x8E13A6C VA: 0x8E13A6C
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E13BA0 Offset: 0x8E13BA0 VA: 0x8E13BA0
	public static bool Raycast(Ray ray, out RaycastHit hitInfo) { }

	// RVA: 0x8E13CCC Offset: 0x8E13CCC VA: 0x8E13CCC
	public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E13E78 Offset: 0x8E13E78 VA: 0x8E13E78
	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E141F4 Offset: 0x8E141F4 VA: 0x8E141F4
	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	// RVA: 0x8E142C0 Offset: 0x8E142C0 VA: 0x8E142C0
	public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E14460 Offset: 0x8E14460 VA: 0x8E14460
	public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask) { }

	// RVA: 0x8E14590 Offset: 0x8E14590 VA: 0x8E14590
	public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E146F8 Offset: 0x8E146F8 VA: 0x8E146F8
	public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance, int layerMask) { }

	[NativeName("RaycastAll")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E14830 Offset: 0x8E14830 VA: 0x8E14830
	private static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1499C Offset: 0x8E1499C VA: 0x8E1499C
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E14CE0 Offset: 0x8E14CE0 VA: 0x8E14CE0
	private static RaycastHit[] Internal_RaycastExtraMaskAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E14E4C Offset: 0x8E14E4C VA: 0x8E14E4C
	public static RaycastHit[] RaycastExtraMaskAll(Vector3 origin, Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("RaycastExtraMaskAllNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E15190 Offset: 0x8E15190 VA: 0x8E15190
	private static int Internal_RaycastExtraMaskAllNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1530C Offset: 0x8E1530C VA: 0x8E1530C
	public static int RaycastExtraMaskAllNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1561C Offset: 0x8E1561C VA: 0x8E1561C
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E156D8 Offset: 0x8E156D8 VA: 0x8E156D8
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E15788 Offset: 0x8E15788 VA: 0x8E15788
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction) { }

	// RVA: 0x8E15830 Offset: 0x8E15830 VA: 0x8E15830
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	// RVA: 0x8E158F0 Offset: 0x8E158F0 VA: 0x8E158F0
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E159A4 Offset: 0x8E159A4 VA: 0x8E159A4
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E15A54 Offset: 0x8E15A54 VA: 0x8E15A54
	public static RaycastHit[] RaycastAll(Ray ray) { }

	// RVA: 0x8E15AFC Offset: 0x8E15AFC VA: 0x8E15AFC
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[RequiredByNativeCode]
	[ExcludeFromDocs]
	// RVA: 0x8E15EB4 Offset: 0x8E15EB4 VA: 0x8E15EB4
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E15FF4 Offset: 0x8E15FF4 VA: 0x8E15FF4
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E16128 Offset: 0x8E16128 VA: 0x8E16128
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results) { }

	// RVA: 0x8E16254 Offset: 0x8E16254 VA: 0x8E16254
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E163D0 Offset: 0x8E163D0 VA: 0x8E163D0
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E16540 Offset: 0x8E16540 VA: 0x8E16540
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance) { }

	[ExcludeFromDocs]
	// RVA: 0x8E166AC Offset: 0x8E166AC VA: 0x8E166AC
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E16810 Offset: 0x8E16810 VA: 0x8E16810
	private static RaycastHit[] Query_CapsuleCastExtraMaskAll(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E169AC Offset: 0x8E169AC VA: 0x8E169AC
	public static RaycastHit[] CapsuleCastExtraMaskAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E16C70 Offset: 0x8E16C70 VA: 0x8E16C70
	private static bool Query_CapsuleCastExtraMask(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E16E24 Offset: 0x8E16E24 VA: 0x8E16E24
	private static bool Internal_CapsuleCastExtraMask(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E17044 Offset: 0x8E17044 VA: 0x8E17044
	public static bool CapsuleCastExtraMask(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("CapsuleCastExtraMaskAllNonAlloc")]
	// RVA: 0x8E171C8 Offset: 0x8E171C8 VA: 0x8E171C8
	private static int Internal_CapsuleCastExtraMaskAllNonAlloc(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1737C Offset: 0x8E1737C VA: 0x8E1737C
	public static int CapsuleCastExtraMaskAllNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("SphereCastAll")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E1760C Offset: 0x8E1760C VA: 0x8E1760C
	private static RaycastHit[] Query_SphereCastAll(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E17798 Offset: 0x8E17798 VA: 0x8E17798
	public static RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E17A48 Offset: 0x8E17A48 VA: 0x8E17A48
	private static RaycastHit[] Query_SphereCastExtraMaskAll(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E17BD4 Offset: 0x8E17BD4 VA: 0x8E17BD4
	public static RaycastHit[] SphereCastExtraMaskAll(Vector3 origin, float radius, Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("SphereCastExtraMaskAllNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E17E84 Offset: 0x8E17E84 VA: 0x8E17E84
	private static int Internal_SphereCastExtraMaskAllNonAlloc(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18018 Offset: 0x8E18018 VA: 0x8E18018
	public static int SphereCastExtraMaskAllNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("OverlapCapsule")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E18288 Offset: 0x8E18288 VA: 0x8E18288
	private static Collider[] OverlapCapsule_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18404 Offset: 0x8E18404 VA: 0x8E18404
	public static Collider[] OverlapCapsule(Vector3 point0, Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E185DC Offset: 0x8E185DC VA: 0x8E185DC
	private static Collider[] OverlapCapsuleExtraMask_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18758 Offset: 0x8E18758 VA: 0x8E18758
	public static Collider[] OverlapCapsuleExtraMask(Vector3 point0, Vector3 point1, float radius, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("OverlapCapsuleExtraMaskNonAlloc")]
	// RVA: 0x8E18930 Offset: 0x8E18930 VA: 0x8E18930
	private static int OverlapCapsuleExtraMaskNonAlloc_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, Collider[] results, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18AB4 Offset: 0x8E18AB4 VA: 0x8E18AB4
	public static int OverlapCapsuleExtraMaskNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("OverlapSphere")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E18C9C Offset: 0x8E18C9C VA: 0x8E18C9C
	private static Collider[] OverlapSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18E04 Offset: 0x8E18E04 VA: 0x8E18E04
	public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName(TargetType = )]
	// RVA: 0x8E18FB4 Offset: 0x8E18FB4 VA: 0x8E18FB4
	private static Collider[] OverlapSphereExtraMask_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1911C Offset: 0x8E1911C VA: 0x8E1911C
	public static Collider[] OverlapSphereExtraMask(Vector3 position, float radius, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("OverlapSphereExtraMaskNonAlloc")]
	// RVA: 0x8E192CC Offset: 0x8E192CC VA: 0x8E192CC
	private static int OverlapSphereExtraMaskNonAlloc_Internal(PhysicsScene physicsScene, Vector3 position, float radius, Collider[] results, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1944C Offset: 0x8E1944C VA: 0x8E1944C
	public static int OverlapSphereExtraMaskNonAlloc(Vector3 position, float radius, Collider[] results, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1960C Offset: 0x8E1960C VA: 0x8E1960C
	public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask) { }

	[NativeName("Simulate")]
	// RVA: 0x8E196A0 Offset: 0x8E196A0 VA: 0x8E196A0
	internal static void Simulate_Internal(PhysicsScene physicsScene, float step) { }

	// RVA: 0x8E197B4 Offset: 0x8E197B4 VA: 0x8E197B4
	public static void Simulate(float step) { }

	// RVA: 0x8E199D0 Offset: 0x8E199D0 VA: 0x8E199D0
	public static void SyncTransforms() { }

	// RVA: 0x8E19A10 Offset: 0x8E19A10 VA: 0x8E19A10
	public static bool get_autoSyncTransforms() { }

	// RVA: 0x8E19A50 Offset: 0x8E19A50 VA: 0x8E19A50
	public static void set_autoSyncTransforms(bool value) { }

	// RVA: 0x8E19AA0 Offset: 0x8E19AA0 VA: 0x8E19AA0
	public static bool get_reuseCollisionCallbacks() { }

	[NativeName("ComputePenetration")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E19AE0 Offset: 0x8E19AE0 VA: 0x8E19AE0
	private static bool Query_ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, ref Vector3 direction, ref float distance) { }

	// RVA: 0x8E19C7C Offset: 0x8E19C7C VA: 0x8E19C7C
	public static bool ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, out Vector3 direction, out float distance) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("SphereTest")]
	// RVA: 0x8E19E3C Offset: 0x8E19E3C VA: 0x8E19E3C
	private static bool CheckSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E19FA4 Offset: 0x8E19FA4 VA: 0x8E19FA4
	public static bool CheckSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1A154 Offset: 0x8E1A154 VA: 0x8E1A154
	public static bool CheckSphere(Vector3 position, float radius, int layerMask) { }

	// RVA: 0x8E1A1E8 Offset: 0x8E1A1E8 VA: 0x8E1A1E8
	public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1A56C Offset: 0x8E1A56C VA: 0x8E1A56C
	public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	// RVA: 0x8E1A690 Offset: 0x8E1A690 VA: 0x8E1A690
	public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("CapsuleTest")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E1A9E0 Offset: 0x8E1A9E0 VA: 0x8E1A9E0
	private static bool CheckCapsule_Internal(PhysicsScene physicsScene, Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1AB5C Offset: 0x8E1AB5C VA: 0x8E1AB5C
	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1AD34 Offset: 0x8E1AD34 VA: 0x8E1AD34
	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("BoxTest")]
	// RVA: 0x8E1ADF0 Offset: 0x8E1ADF0 VA: 0x8E1ADF0
	private static bool CheckBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1AF68 Offset: 0x8E1AF68 VA: 0x8E1AF68
	public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1B154 Offset: 0x8E1B154 VA: 0x8E1B154
	public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("OverlapBox")]
	// RVA: 0x8E1B260 Offset: 0x8E1B260 VA: 0x8E1B260
	private static Collider[] OverlapBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1B3D8 Offset: 0x8E1B3D8 VA: 0x8E1B3D8
	public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("OverlapBoxExtraMask")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E1B5C4 Offset: 0x8E1B5C4 VA: 0x8E1B5C4
	private static Collider[] OverlapBoxExtraMask_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1B73C Offset: 0x8E1B73C VA: 0x8E1B73C
	public static Collider[] OverlapBoxExtraMask(Vector3 center, Vector3 halfExtents, Quaternion orientation, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("OverlapBoxExtraMaskNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E1B928 Offset: 0x8E1B928 VA: 0x8E1B928
	private static int OverlapBoxExtraMaskNonAlloc_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1BAB8 Offset: 0x8E1BAB8 VA: 0x8E1BAB8
	public static int OverlapBoxExtraMaskNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1BCB4 Offset: 0x8E1BCB4 VA: 0x8E1BCB4
	public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask) { }

	// RVA: 0x8E1BDC0 Offset: 0x8E1BDC0 VA: 0x8E1BDC0
	public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	[NativeName("BoxCastAll")]
	// RVA: 0x8E1C004 Offset: 0x8E1C004 VA: 0x8E1C004
	private static RaycastHit[] Internal_BoxCastAll(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1C1A4 Offset: 0x8E1C1A4 VA: 0x8E1C1A4
	public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("BoxCastExtraMaskAll")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E1C498 Offset: 0x8E1C498 VA: 0x8E1C498
	private static RaycastHit[] Internal_BoxCastExtraMaskAll(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1C638 Offset: 0x8E1C638 VA: 0x8E1C638
	public static RaycastHit[] BoxCastExtraMaskAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeName("BoxCastExtraMaskAllNonAlloc")]
	[StaticAccessor("GetPhysicsManager().GetPhysicsQuery()")]
	// RVA: 0x8E1C92C Offset: 0x8E1C92C VA: 0x8E1C92C
	private static int Internal_BoxCastExtraMaskAllNonAlloc(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] raycastHits, Quaternion orientation, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1CAEC Offset: 0x8E1CAEC VA: 0x8E1CAEC
	public static int BoxCastExtraMaskAllNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] results, Quaternion orientation, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1CDA0 Offset: 0x8E1CDA0 VA: 0x8E1CDA0
	public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask) { }

	// RVA: 0x8E1CED0 Offset: 0x8E1CED0 VA: 0x8E1CED0
	public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E1D104 Offset: 0x8E1D104 VA: 0x8E1D104
	public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask) { }

	[StaticAccessor("PhysicsManager")]
	// RVA: 0x8E1D1C8 Offset: 0x8E1D1C8 VA: 0x8E1D1C8
	internal static Collider GetColliderByInstanceID(int instanceID) { }

	[StaticAccessor("PhysicsManager")]
	// RVA: 0x8E1D218 Offset: 0x8E1D218 VA: 0x8E1D218
	internal static Component GetBodyByInstanceID(int instanceID) { }

	[StaticAccessor("PhysicsManager")]
	// RVA: 0x8E1D268 Offset: 0x8E1D268 VA: 0x8E1D268
	private static void SendOnCollisionEnter(Component component, Collision collision) { }

	[StaticAccessor("PhysicsManager")]
	// RVA: 0x8E1D2CC Offset: 0x8E1D2CC VA: 0x8E1D2CC
	private static void SendOnCollisionStay(Component component, Collision collision) { }

	[StaticAccessor("PhysicsManager")]
	// RVA: 0x8E1D330 Offset: 0x8E1D330 VA: 0x8E1D330
	private static void SendOnCollisionExit(Component component, Collision collision) { }

	// RVA: 0x8E1D394 Offset: 0x8E1D394 VA: 0x8E1D394
	public static bool get_autoSimulation() { }

	// RVA: 0x8E1D43C Offset: 0x8E1D43C VA: 0x8E1D43C
	public static void set_autoSimulation(bool value) { }

	[RequiredByNativeCode]
	// RVA: 0x8E1D4E0 Offset: 0x8E1D4E0 VA: 0x8E1D4E0
	private static void OnSceneContact(PhysicsScene scene, IntPtr buffer, int count) { }

	// RVA: 0x8E1D7A4 Offset: 0x8E1D7A4 VA: 0x8E1D7A4
	private static void ReportContacts(NativeArray.ReadOnly<ContactPairHeader> array) { }

	// RVA: 0x8E1E450 Offset: 0x8E1E450 VA: 0x8E1E450
	private static Collision GetCollisionToReport(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	// RVA: 0x8E1E5CC Offset: 0x8E1E5CC VA: 0x8E1E5CC
	private static void .cctor() { }

	// RVA: 0x8E11C88 Offset: 0x8E11C88 VA: 0x8E11C88
	private static void get_gravity_Injected(out Vector3 ret) { }

	// RVA: 0x8E11D90 Offset: 0x8E11D90 VA: 0x8E11D90
	private static void set_gravity_Injected(ref Vector3 value) { }

	// RVA: 0x8E1202C Offset: 0x8E1202C VA: 0x8E1202C
	private static void get_defaultPhysicsScene_Injected(out PhysicsScene ret) { }

	// RVA: 0x8E14908 Offset: 0x8E14908 VA: 0x8E14908
	private static RaycastHit[] Internal_RaycastAll_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E14DB8 Offset: 0x8E14DB8 VA: 0x8E14DB8
	private static RaycastHit[] Internal_RaycastExtraMaskAll_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E15270 Offset: 0x8E15270 VA: 0x8E15270
	private static int Internal_RaycastExtraMaskAllNonAlloc_Injected(ref PhysicsScene physicsScene, ref Ray ray, RaycastHit[] raycastHits, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E16910 Offset: 0x8E16910 VA: 0x8E16910
	private static RaycastHit[] Query_CapsuleCastExtraMaskAll_Injected(ref PhysicsScene physicsScene, ref Vector3 p0, ref Vector3 p1, float radius, ref Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E16D80 Offset: 0x8E16D80 VA: 0x8E16D80
	private static bool Query_CapsuleCastExtraMask_Injected(ref PhysicsScene physicsScene, ref Vector3 point1, ref Vector3 point2, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E172D8 Offset: 0x8E172D8 VA: 0x8E172D8
	private static int Internal_CapsuleCastExtraMaskAllNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 p0, ref Vector3 p1, float radius, ref Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E176F4 Offset: 0x8E176F4 VA: 0x8E176F4
	private static RaycastHit[] Query_SphereCastAll_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E17B30 Offset: 0x8E17B30 VA: 0x8E17B30
	private static RaycastHit[] Query_SphereCastExtraMaskAll_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E17F7C Offset: 0x8E17F7C VA: 0x8E17F7C
	private static int Internal_SphereCastExtraMaskAllNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18368 Offset: 0x8E18368 VA: 0x8E18368
	private static Collider[] OverlapCapsule_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 point0, ref Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E186BC Offset: 0x8E186BC VA: 0x8E186BC
	private static Collider[] OverlapCapsuleExtraMask_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 point0, ref Vector3 point1, float radius, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18A20 Offset: 0x8E18A20 VA: 0x8E18A20
	private static int OverlapCapsuleExtraMaskNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 point0, ref Vector3 point1, float radius, Collider[] results, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E18D70 Offset: 0x8E18D70 VA: 0x8E18D70
	private static Collider[] OverlapSphere_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E19088 Offset: 0x8E19088 VA: 0x8E19088
	private static Collider[] OverlapSphereExtraMask_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E193B0 Offset: 0x8E193B0 VA: 0x8E193B0
	private static int OverlapSphereExtraMaskNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, Collider[] results, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E19750 Offset: 0x8E19750 VA: 0x8E19750
	private static void Simulate_Internal_Injected(ref PhysicsScene physicsScene, float step) { }

	// RVA: 0x8E19BE0 Offset: 0x8E19BE0 VA: 0x8E19BE0
	private static bool Query_ComputePenetration_Injected(Collider colliderA, ref Vector3 positionA, ref Quaternion rotationA, Collider colliderB, ref Vector3 positionB, ref Quaternion rotationB, ref Vector3 direction, ref float distance) { }

	// RVA: 0x8E19F10 Offset: 0x8E19F10 VA: 0x8E19F10
	private static bool CheckSphere_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1AAC0 Offset: 0x8E1AAC0 VA: 0x8E1AAC0
	private static bool CheckCapsule_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 start, ref Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1AECC Offset: 0x8E1AECC VA: 0x8E1AECC
	private static bool CheckBox_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1B33C Offset: 0x8E1B33C VA: 0x8E1B33C
	private static Collider[] OverlapBox_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1B6A0 Offset: 0x8E1B6A0 VA: 0x8E1B6A0
	private static Collider[] OverlapBoxExtraMask_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Quaternion orientation, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1BA14 Offset: 0x8E1BA14 VA: 0x8E1BA14
	private static int OverlapBoxExtraMaskNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, Collider[] results, ref Quaternion orientation, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1C108 Offset: 0x8E1C108 VA: 0x8E1C108
	private static RaycastHit[] Internal_BoxCastAll_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, ref Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1C59C Offset: 0x8E1C59C VA: 0x8E1C59C
	private static RaycastHit[] Internal_BoxCastExtraMaskAll_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, ref Quaternion orientation, float maxDistance, int extraLayerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x8E1CA40 Offset: 0x8E1CA40 VA: 0x8E1CA40
	private static int Internal_BoxCastExtraMaskAllNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, RaycastHit[] raycastHits, ref Quaternion orientation, float maxDistance, int extraMask, QueryTriggerInteraction queryTriggerInteraction) { }
}

// Dll : UnityEngine.PhysicsModule.dll
// Namespace: 
public sealed class ContactEventDelegate : MulticastDelegate // TypeDefIndex: 43957
{

	// Methods

	// RVA: 0x8E1E720 Offset: 0x8E1E720 VA: 0x8E1E720
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E1E7C4 Offset: 0x8E1E7C4 VA: 0x8E1E7C4 Slot: 13
	public virtual void Invoke(PhysicsScene scene, NativeArray.ReadOnly<ContactPairHeader> headerArray);
}

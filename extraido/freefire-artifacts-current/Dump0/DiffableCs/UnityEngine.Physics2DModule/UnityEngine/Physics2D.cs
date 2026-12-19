// Dll : UnityEngine.Physics2DModule.dll
// Namespace: UnityEngine
[NativeHeader("Physics2DScriptingClasses.h")]
[StaticAccessor("GetPhysicsManager2D()")]
[NativeHeader(<HasExplicitThis>k__BackingField = , <Token>k__BackingField = , )]
[NativeHeader(CurPhaseStartTime = , , ItemMaterialNode1_NoAlpha = , <SlideNumber>k__BackingField = , , AnimType_LigthThenToFade = , , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , invalidCastDelegate = , <SlideNumber>k__BackingField = , TrainMoveRoot = , Center = , , , Instrument = , m_ColInitialYOffset = , <Name>k__BackingField = , DoubleColon = , )]
public class Physics2D // TypeDefIndex: 44391
{

	// Fields
	private static List<Rigidbody2D> m_LastDisabledRigidbody2D; // 0x0

	// Properties
	public static PhysicsScene2D defaultPhysicsScene { get; }
	[StaticAccessor("GetPhysics2DSettings()")]
	public static int positionIterations { set; }
	[StaticAccessor("GetPhysics2DSettings()")]
	public static bool queriesHitTriggers { get; }
	[StaticAccessor("GetPhysics2DSettings()")]
	public static float linearSleepTolerance { set; }
	[StaticAccessor("GetPhysics2DSettings()")]
	public static float angularSleepTolerance { set; }

	// Methods

	// RVA: 0x8E0ED58 Offset: 0x8E0ED58 VA: 0x8E0ED58
	public static PhysicsScene2D get_defaultPhysicsScene() { }

	// RVA: 0x8E0ED60 Offset: 0x8E0ED60 VA: 0x8E0ED60
	public static void set_positionIterations(int value) { }

	// RVA: 0x8E0EDB0 Offset: 0x8E0EDB0 VA: 0x8E0EDB0
	public static bool get_queriesHitTriggers() { }

	// RVA: 0x8E0EDF0 Offset: 0x8E0EDF0 VA: 0x8E0EDF0
	public static void set_linearSleepTolerance(float value) { }

	// RVA: 0x8E0EE44 Offset: 0x8E0EE44 VA: 0x8E0EE44
	public static void set_angularSleepTolerance(float value) { }

	// RVA: 0x8E0EE98 Offset: 0x8E0EE98 VA: 0x8E0EE98
	public static void SetLayerCollisionMask(int layer, int layerMask) { }

	[StaticAccessor("GetPhysics2DSettings()")]
	[NativeMethod("SetLayerCollisionMask")]
	// RVA: 0x8E0EF94 Offset: 0x8E0EF94 VA: 0x8E0EF94
	private static void SetLayerCollisionMask_Internal(int layer, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0EFF8 Offset: 0x8E0EFF8 VA: 0x8E0EFF8
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0F108 Offset: 0x8E0F108 VA: 0x8E0F108
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	// RVA: 0x8E0F220 Offset: 0x8E0F220 VA: 0x8E0F220
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0F364 Offset: 0x8E0F364 VA: 0x8E0F364
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth) { }

	// RVA: 0x8E0F4A8 Offset: 0x8E0F4A8 VA: 0x8E0F4A8
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0F5F4 Offset: 0x8E0F5F4 VA: 0x8E0F5F4
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	// RVA: 0x8E0F6D8 Offset: 0x8E0F6D8 VA: 0x8E0F6D8
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, float distance) { }

	// RVA: 0x8E0F7C4 Offset: 0x8E0F7C4 VA: 0x8E0F7C4
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance = inf) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0F8B0 Offset: 0x8E0F8B0 VA: 0x8E0F8B0
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0FA98 Offset: 0x8E0FA98 VA: 0x8E0FA98
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance) { }

	[RequiredByNativeCode]
	// RVA: 0x8E0FBB0 Offset: 0x8E0FBB0 VA: 0x8E0FBB0
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance, int layerMask) { }

	[StaticAccessor("PhysicsQuery2D")]
	[NativeMethod(Field = , HitFlySpeedXZ = , swigCMemOwn = , lightOpenFlag = , url = )]
	// RVA: 0x8E0F9C0 Offset: 0x8E0F9C0 VA: 0x8E0F9C0
	private static RaycastHit2D[] GetRayIntersectionAll_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0FD60 Offset: 0x8E0FD60 VA: 0x8E0FD60
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0FE2C Offset: 0x8E0FE2C VA: 0x8E0FE2C
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance) { }

	[RequiredByNativeCode]
	// RVA: 0x8E0FF00 Offset: 0x8E0FF00 VA: 0x8E0FF00
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E0FFE0 Offset: 0x8E0FFE0 VA: 0x8E0FFE0
	public static Collider2D OverlapPoint(Vector2 point, int layerMask) { }

	[ExcludeFromDocs]
	// RVA: 0x8E100BC Offset: 0x8E100BC VA: 0x8E100BC
	public static Collider2D[] OverlapPointAll(Vector2 point, int layerMask) { }

	[NativeMethod("OverlapPointAll_Binding")]
	[StaticAccessor("PhysicsQuery2D")]
	// RVA: 0x8E101E4 Offset: 0x8E101E4 VA: 0x8E101E4
	private static Collider2D[] OverlapPointAll_Internal(PhysicsScene2D physicsScene, Vector2 point, ContactFilter2D contactFilter) { }

	// RVA: 0x8E10308 Offset: 0x8E10308 VA: 0x8E10308
	private static void .cctor() { }

	// RVA: 0x8E0FCCC Offset: 0x8E0FCCC VA: 0x8E0FCCC
	private static RaycastHit2D[] GetRayIntersectionAll_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask) { }

	// RVA: 0x8E1029C Offset: 0x8E1029C VA: 0x8E1029C
	private static Collider2D[] OverlapPointAll_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref ContactFilter2D contactFilter) { }
}

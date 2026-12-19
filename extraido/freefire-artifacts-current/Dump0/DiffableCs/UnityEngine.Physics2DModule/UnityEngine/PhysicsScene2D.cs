// Dll : UnityEngine.Physics2DModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics2D/Public/PhysicsSceneHandle2D.h")]
public struct PhysicsScene2D : IEquatable<PhysicsScene2D> // TypeDefIndex: 44390
{

	// Fields
	private int m_Handle; // 0x0

	// Methods

	// RVA: 0x8E0DCE0 Offset: 0x8E0DCE0 VA: 0x8E0DCE0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8E0DDE4 Offset: 0x8E0DDE4 VA: 0x8E0DDE4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8E0DDF4 Offset: 0x8E0DDF4 VA: 0x8E0DDF4 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8E0DF3C Offset: 0x8E0DF3C VA: 0x8E0DF3C Slot: 4
	public bool Equals(PhysicsScene2D other) { }

	// RVA: 0x8E0DF5C Offset: 0x8E0DF5C VA: 0x8E0DF5C
	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask = -5) { }

	// RVA: 0x8E0E2EC Offset: 0x8E0E2EC VA: 0x8E0E2EC
	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	[NativeMethod("Raycast_Binding")]
	[StaticAccessor("PhysicsQuery2D")]
	// RVA: 0x8E0E16C Offset: 0x8E0E16C VA: 0x8E0E16C
	private static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	// RVA: 0x8E0E4E0 Offset: 0x8E0E4E0 VA: 0x8E0E4E0
	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	[NativeMethod("RaycastArray_Binding")]
	[StaticAccessor("PhysicsQuery2D")]
	// RVA: 0x8E0E56C Offset: 0x8E0E56C VA: 0x8E0E56C
	private static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	// RVA: 0x8E0E718 Offset: 0x8E0E718 VA: 0x8E0E718
	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	[NativeMethod("RaycastList_Binding")]
	[StaticAccessor("PhysicsQuery2D")]
	// RVA: 0x8E0E7A4 Offset: 0x8E0E7A4 VA: 0x8E0E7A4
	private static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	// RVA: 0x8E0E950 Offset: 0x8E0E950 VA: 0x8E0E950
	public int GetRayIntersection(Ray ray, float distance, RaycastHit2D[] results, int layerMask = -5) { }

	[NativeMethod("GetRayIntersectionArray_Binding")]
	[StaticAccessor("PhysicsQuery2D")]
	// RVA: 0x8E0E9F0 Offset: 0x8E0E9F0 VA: 0x8E0E9F0
	private static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { }

	// RVA: 0x8E0EBB8 Offset: 0x8E0EBB8 VA: 0x8E0EBB8
	public Collider2D OverlapPoint(Vector2 point, ContactFilter2D contactFilter) { }

	[StaticAccessor("PhysicsQuery2D")]
	[NativeMethod(Field = , m_Materials = , argumentNullDelegate = , , )]
	// RVA: 0x8E0EC24 Offset: 0x8E0EC24 VA: 0x8E0EC24
	private static Collider2D OverlapPoint_Internal(PhysicsScene2D physicsScene, Vector2 point, ContactFilter2D contactFilter) { }

	// RVA: 0x8E0E444 Offset: 0x8E0E444 VA: 0x8E0E444
	private static void Raycast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret) { }

	// RVA: 0x8E0E67C Offset: 0x8E0E67C VA: 0x8E0E67C
	private static int RaycastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	// RVA: 0x8E0E8B4 Offset: 0x8E0E8B4 VA: 0x8E0E8B4
	private static int RaycastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	// RVA: 0x8E0EB1C Offset: 0x8E0EB1C VA: 0x8E0EB1C
	private static int GetRayIntersectionArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { }

	// RVA: 0x8E0ECEC Offset: 0x8E0ECEC VA: 0x8E0ECEC
	private static Collider2D OverlapPoint_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 point, ref ContactFilter2D contactFilter) { }
}

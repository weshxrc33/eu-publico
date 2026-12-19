// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Geometry/Ray.h")]
[NativeType(Header = "Runtime/Geometry/AABB.h")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeHeader("Runtime/Geometry/Intersection.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[NativeClass("AABB")]
[NativeHeader("Runtime/Geometry/AABB.h")]
public struct Bounds : IEquatable<Bounds>, IFormattable // TypeDefIndex: 42245
{

	// Fields
	private Vector3 m_Center; // 0x0
	[NativeName("m_Extent")]
	private Vector3 m_Extents; // 0xC

	// Properties
	public Vector3 center { get; set; }
	public Vector3 size { get; set; }
	public Vector3 extents { get; set; }
	public Vector3 min { get; set; }
	public Vector3 max { get; set; }

	// Methods

	// RVA: 0x8D49B58 Offset: 0x8D49B58 VA: 0x8D49B58
	public void .ctor(Vector3 center, Vector3 size) { }

	// RVA: 0x8D49BA8 Offset: 0x8D49BA8 VA: 0x8D49BA8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D49D40 Offset: 0x8D49D40 VA: 0x8D49D40 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D49EF8 Offset: 0x8D49EF8 VA: 0x8D49EF8 Slot: 4
	public bool Equals(Bounds other) { }

	// RVA: 0x8D49FA0 Offset: 0x8D49FA0 VA: 0x8D49FA0
	public Vector3 get_center() { }

	// RVA: 0x8D49FB8 Offset: 0x8D49FB8 VA: 0x8D49FB8
	public void set_center(Vector3 value) { }

	// RVA: 0x8D49FD0 Offset: 0x8D49FD0 VA: 0x8D49FD0
	public Vector3 get_size() { }

	// RVA: 0x8D4A000 Offset: 0x8D4A000 VA: 0x8D4A000
	public void set_size(Vector3 value) { }

	// RVA: 0x8D4A040 Offset: 0x8D4A040 VA: 0x8D4A040
	public Vector3 get_extents() { }

	// RVA: 0x8D4A058 Offset: 0x8D4A058 VA: 0x8D4A058
	public void set_extents(Vector3 value) { }

	// RVA: 0x8D4A070 Offset: 0x8D4A070 VA: 0x8D4A070
	public Vector3 get_min() { }

	// RVA: 0x8D4A0B0 Offset: 0x8D4A0B0 VA: 0x8D4A0B0
	public void set_min(Vector3 value) { }

	// RVA: 0x8D4A150 Offset: 0x8D4A150 VA: 0x8D4A150
	public Vector3 get_max() { }

	// RVA: 0x8D4A190 Offset: 0x8D4A190 VA: 0x8D4A190
	public void set_max(Vector3 value) { }

	// RVA: 0x8D4A230 Offset: 0x8D4A230 VA: 0x8D4A230
	public static bool op_Equality(Bounds lhs, Bounds rhs) { }

	// RVA: 0x8D4A2AC Offset: 0x8D4A2AC VA: 0x8D4A2AC
	public static bool op_Inequality(Bounds lhs, Bounds rhs) { }

	// RVA: 0x8D4A32C Offset: 0x8D4A32C VA: 0x8D4A32C
	public void SetMinMax(Vector3 min, Vector3 max) { }

	// RVA: 0x8D4A39C Offset: 0x8D4A39C VA: 0x8D4A39C
	public void Encapsulate(Vector3 point) { }

	// RVA: 0x8D4A48C Offset: 0x8D4A48C VA: 0x8D4A48C
	public void Encapsulate(Bounds bounds) { }

	// RVA: 0x8D4A664 Offset: 0x8D4A664 VA: 0x8D4A664
	public bool Intersects(Bounds bounds) { }

	// RVA: 0x8D4A79C Offset: 0x8D4A79C VA: 0x8D4A79C Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4A7C0 Offset: 0x8D4A7C0 VA: 0x8D4A7C0 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	[NativeMethod("IsInside", IsThreadSafe = true)]
	// RVA: 0x8D4A988 Offset: 0x8D4A988 VA: 0x8D4A988
	public bool Contains(Vector3 point) { }

	[FreeFunction("BoundsScripting::SqrDistance", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D4AAB8 Offset: 0x8D4AAB8 VA: 0x8D4AAB8
	public float SqrDistance(Vector3 point) { }

	[FreeFunction("BoundsScripting::ClosestPoint", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D4ABE8 Offset: 0x8D4ABE8 VA: 0x8D4ABE8
	public Vector3 ClosestPoint(Vector3 point) { }

	// RVA: 0x8D4A9FC Offset: 0x8D4A9FC VA: 0x8D4A9FC
	private static bool Contains_Injected(ref Bounds _unity_self, ref Vector3 point) { }

	// RVA: 0x8D4AB2C Offset: 0x8D4AB2C VA: 0x8D4AB2C
	private static float SqrDistance_Injected(ref Bounds _unity_self, ref Vector3 point) { }

	// RVA: 0x8D4AC58 Offset: 0x8D4AC58 VA: 0x8D4AC58
	private static void ClosestPoint_Injected(ref Bounds _unity_self, ref Vector3 point, out Vector3 ret) { }
}

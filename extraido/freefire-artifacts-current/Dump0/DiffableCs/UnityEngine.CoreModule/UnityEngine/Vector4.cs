// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeClass("Vector4f")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeHeader("Runtime/Math/Vector4.h")]
[Il2CppEagerStaticClassConstruction]
[DefaultMember("Item")]
public struct Vector4 : IEquatable<Vector4>, IFormattable // TypeDefIndex: 42378
{

	// Fields
	public const float kEpsilon = 0.00001;
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
	public float w; // 0xC
	private static readonly Vector4 zeroVector; // 0x0
	private static readonly Vector4 oneVector; // 0x10
	private static readonly Vector4 positiveInfinityVector; // 0x20
	private static readonly Vector4 negativeInfinityVector; // 0x30

	// Properties
	public float Item { get; set; }
	public Vector4 normalized { get; }
	public float sqrMagnitude { get; }
	public static Vector4 zero { get; }
	public static Vector4 one { get; }

	// Methods

	// RVA: 0x8D93FAC Offset: 0x8D93FAC VA: 0x8D93FAC
	public float get_Item(int index) { }

	// RVA: 0x8D940E8 Offset: 0x8D940E8 VA: 0x8D940E8
	public void set_Item(int index, float value) { }

	// RVA: 0x8D94224 Offset: 0x8D94224 VA: 0x8D94224
	public void .ctor(float x, float y, float z, float w) { }

	// RVA: 0x8D9423C Offset: 0x8D9423C VA: 0x8D9423C
	public void Set(float newX, float newY, float newZ, float newW) { }

	// RVA: 0x8D94254 Offset: 0x8D94254 VA: 0x8D94254
	public static Vector4 Lerp(Vector4 a, Vector4 b, float t) { }

	// RVA: 0x8D942A4 Offset: 0x8D942A4 VA: 0x8D942A4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D94378 Offset: 0x8D94378 VA: 0x8D94378 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D94520 Offset: 0x8D94520 VA: 0x8D94520 Slot: 4
	public bool Equals(Vector4 other) { }

	// RVA: 0x8D94598 Offset: 0x8D94598 VA: 0x8D94598
	public static Vector4 Normalize(Vector4 a) { }

	// RVA: 0x8D94698 Offset: 0x8D94698 VA: 0x8D94698
	public Vector4 get_normalized() { }

	// RVA: 0x8D94888 Offset: 0x8D94888 VA: 0x8D94888
	public static float Dot(Vector4 a, Vector4 b) { }

	// RVA: 0x8D948A8 Offset: 0x8D948A8 VA: 0x8D948A8
	public static float Magnitude(Vector4 a) { }

	// RVA: 0x8D94938 Offset: 0x8D94938 VA: 0x8D94938
	public float get_sqrMagnitude() { }

	// RVA: 0x8D94980 Offset: 0x8D94980 VA: 0x8D94980
	public static Vector4 get_zero() { }

	// RVA: 0x8D949D0 Offset: 0x8D949D0 VA: 0x8D949D0
	public static Vector4 get_one() { }

	// RVA: 0x8D94A20 Offset: 0x8D94A20 VA: 0x8D94A20
	public static Vector4 op_Addition(Vector4 a, Vector4 b) { }

	// RVA: 0x8D94A34 Offset: 0x8D94A34 VA: 0x8D94A34
	public static Vector4 op_Subtraction(Vector4 a, Vector4 b) { }

	// RVA: 0x8D94A48 Offset: 0x8D94A48 VA: 0x8D94A48
	public static Vector4 op_Multiply(Vector4 a, float d) { }

	// RVA: 0x8D94A5C Offset: 0x8D94A5C VA: 0x8D94A5C
	public static Vector4 op_Division(Vector4 a, float d) { }

	// RVA: 0x8D94A70 Offset: 0x8D94A70 VA: 0x8D94A70
	public static bool op_Equality(Vector4 lhs, Vector4 rhs) { }

	// RVA: 0x8D94AB4 Offset: 0x8D94AB4 VA: 0x8D94AB4
	public static bool op_Inequality(Vector4 lhs, Vector4 rhs) { }

	// RVA: 0x8D94AF8 Offset: 0x8D94AF8 VA: 0x8D94AF8
	public static Vector4 op_Implicit(Vector3 v) { }

	// RVA: 0x8D94B00 Offset: 0x8D94B00 VA: 0x8D94B00
	public static Vector3 op_Implicit(Vector4 v) { }

	// RVA: 0x8D94B04 Offset: 0x8D94B04 VA: 0x8D94B04
	public static Vector4 op_Implicit(Vector2 v) { }

	// RVA: 0x8D94B10 Offset: 0x8D94B10 VA: 0x8D94B10
	public static Vector2 op_Implicit(Vector4 v) { }

	// RVA: 0x8D94B14 Offset: 0x8D94B14 VA: 0x8D94B14 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D94B38 Offset: 0x8D94B38 VA: 0x8D94B38 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D94D98 Offset: 0x8D94D98 VA: 0x8D94D98
	private static void .cctor() { }
}

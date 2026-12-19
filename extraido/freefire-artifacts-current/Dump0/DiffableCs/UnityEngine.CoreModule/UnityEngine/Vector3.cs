// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[DefaultMember("Item")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[Il2CppEagerStaticClassConstruction]
[NativeHeader("Runtime/Math/Vector3.h")]
[NativeClass("Vector3f")]
[NativeType(Header = "Runtime/Math/Vector3.h")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
public struct Vector3 : IEquatable<Vector3>, IFormattable // TypeDefIndex: 42372
{

	// Fields
	public const float kEpsilon = 0.00001;
	public const float kEpsilonNormalSqrt = 0.000000000000001;
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
	private static readonly Vector3 zeroVector; // 0x0
	private static readonly Vector3 oneVector; // 0xC
	private static readonly Vector3 upVector; // 0x18
	private static readonly Vector3 downVector; // 0x24
	private static readonly Vector3 leftVector; // 0x30
	private static readonly Vector3 rightVector; // 0x3C
	private static readonly Vector3 forwardVector; // 0x48
	private static readonly Vector3 backVector; // 0x54
	private static readonly Vector3 positiveInfinityVector; // 0x60
	private static readonly Vector3 negativeInfinityVector; // 0x6C

	// Properties
	public float Item { get; set; }
	public Vector3 normalized { get; }
	public float magnitude { get; }
	public float sqrMagnitude { get; }
	public static Vector3 zero { get; }
	public static Vector3 one { get; }
	public static Vector3 forward { get; }
	public static Vector3 back { get; }
	public static Vector3 up { get; }
	public static Vector3 down { get; }
	public static Vector3 left { get; }
	public static Vector3 right { get; }
	public static Vector3 negativeInfinity { get; }

	// Methods

	[FreeFunction("VectorScripting::Slerp", IsThreadSafe = true)]
	// RVA: 0x8D8CD64 Offset: 0x8D8CD64 VA: 0x8D8CD64
	public static Vector3 Slerp(Vector3 a, Vector3 b, float t) { }

	[FreeFunction("VectorScripting::OrthoNormalize", IsThreadSafe = true)]
	// RVA: 0x8D8CE64 Offset: 0x8D8CE64 VA: 0x8D8CE64
	private static void OrthoNormalize2(ref Vector3 a, ref Vector3 b) { }

	// RVA: 0x8D8CEC8 Offset: 0x8D8CEC8 VA: 0x8D8CEC8
	public static void OrthoNormalize(ref Vector3 normal, ref Vector3 tangent) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D8CF2C Offset: 0x8D8CF2C VA: 0x8D8CF2C
	public static Vector3 RotateTowards(Vector3 current, Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta) { }

	// RVA: 0x8D8D03C Offset: 0x8D8D03C VA: 0x8D8D03C
	public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { }

	// RVA: 0x8D8D07C Offset: 0x8D8D07C VA: 0x8D8D07C
	public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) { }

	// RVA: 0x8D8D0A4 Offset: 0x8D8D0A4 VA: 0x8D8D0A4
	public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta) { }

	// RVA: 0x8D8D1C4 Offset: 0x8D8D1C4 VA: 0x8D8D1C4
	public float get_Item(int index) { }

	// RVA: 0x8D8D2CC Offset: 0x8D8D2CC VA: 0x8D8D2CC
	public void set_Item(int index, float value) { }

	// RVA: 0x8D8D3D4 Offset: 0x8D8D3D4 VA: 0x8D8D3D4
	public void .ctor(float x, float y, float z) { }

	// RVA: 0x8D8D3EC Offset: 0x8D8D3EC VA: 0x8D8D3EC
	public void .ctor(float x, float y) { }

	// RVA: 0x8D8D404 Offset: 0x8D8D404 VA: 0x8D8D404
	public void Set(float newX, float newY, float newZ) { }

	// RVA: 0x8D8D41C Offset: 0x8D8D41C VA: 0x8D8D41C
	public static Vector3 Scale(Vector3 a, Vector3 b) { }

	// RVA: 0x8D8D42C Offset: 0x8D8D42C VA: 0x8D8D42C
	public void Scale(Vector3 scale) { }

	// RVA: 0x8D8D46C Offset: 0x8D8D46C VA: 0x8D8D46C
	public static Vector3 Cross(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x8D8D49C Offset: 0x8D8D49C VA: 0x8D8D49C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D8D548 Offset: 0x8D8D548 VA: 0x8D8D548 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D8D6D0 Offset: 0x8D8D6D0 VA: 0x8D8D6D0 Slot: 4
	public bool Equals(Vector3 other) { }

	// RVA: 0x8D8D730 Offset: 0x8D8D730 VA: 0x8D8D730
	public static Vector3 Reflect(Vector3 inDirection, Vector3 inNormal) { }

	// RVA: 0x8D8D768 Offset: 0x8D8D768 VA: 0x8D8D768
	public static Vector3 Normalize(Vector3 value) { }

	// RVA: 0x8D8D858 Offset: 0x8D8D858 VA: 0x8D8D858
	public void Normalize() { }

	// RVA: 0x8D8DA38 Offset: 0x8D8DA38 VA: 0x8D8DA38
	public Vector3 get_normalized() { }

	// RVA: 0x8D8DC10 Offset: 0x8D8DC10 VA: 0x8D8DC10
	public static float Dot(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x8D8DC28 Offset: 0x8D8DC28 VA: 0x8D8DC28
	public static Vector3 Project(Vector3 vector, Vector3 onNormal) { }

	// RVA: 0x8D8DD3C Offset: 0x8D8DD3C VA: 0x8D8DD3C
	public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal) { }

	// RVA: 0x8D8DE18 Offset: 0x8D8DE18 VA: 0x8D8DE18
	public static float Angle(Vector3 from, Vector3 to) { }

	// RVA: 0x8D8DF44 Offset: 0x8D8DF44 VA: 0x8D8DF44
	public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis) { }

	// RVA: 0x8D8E0D4 Offset: 0x8D8E0D4 VA: 0x8D8E0D4
	public static float Distance(Vector3 a, Vector3 b) { }

	// RVA: 0x8D8E178 Offset: 0x8D8E178 VA: 0x8D8E178
	public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) { }

	// RVA: 0x8D8E250 Offset: 0x8D8E250 VA: 0x8D8E250
	public static float Magnitude(Vector3 vector) { }

	// RVA: 0x8D8E2D4 Offset: 0x8D8E2D4 VA: 0x8D8E2D4
	public float get_magnitude() { }

	// RVA: 0x8D8E3DC Offset: 0x8D8E3DC VA: 0x8D8E3DC
	public static float SqrMagnitude(Vector3 vector) { }

	// RVA: 0x8D8E3F4 Offset: 0x8D8E3F4 VA: 0x8D8E3F4
	public float get_sqrMagnitude() { }

	// RVA: 0x8D8E434 Offset: 0x8D8E434 VA: 0x8D8E434
	public static Vector3 Min(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x8D8E450 Offset: 0x8D8E450 VA: 0x8D8E450
	public static Vector3 Max(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x8D8E46C Offset: 0x8D8E46C VA: 0x8D8E46C
	public static Vector3 get_zero() { }

	// RVA: 0x8D8E4BC Offset: 0x8D8E4BC VA: 0x8D8E4BC
	public static Vector3 get_one() { }

	// RVA: 0x8D8E50C Offset: 0x8D8E50C VA: 0x8D8E50C
	public static Vector3 get_forward() { }

	// RVA: 0x8D8E55C Offset: 0x8D8E55C VA: 0x8D8E55C
	public static Vector3 get_back() { }

	// RVA: 0x8D8E5AC Offset: 0x8D8E5AC VA: 0x8D8E5AC
	public static Vector3 get_up() { }

	// RVA: 0x8D8E5FC Offset: 0x8D8E5FC VA: 0x8D8E5FC
	public static Vector3 get_down() { }

	// RVA: 0x8D8E64C Offset: 0x8D8E64C VA: 0x8D8E64C
	public static Vector3 get_left() { }

	// RVA: 0x8D8E69C Offset: 0x8D8E69C VA: 0x8D8E69C
	public static Vector3 get_right() { }

	// RVA: 0x8D8E6EC Offset: 0x8D8E6EC VA: 0x8D8E6EC
	public static Vector3 get_negativeInfinity() { }

	// RVA: 0x8D8E73C Offset: 0x8D8E73C VA: 0x8D8E73C
	public static Vector3 op_Addition(Vector3 a, Vector3 b) { }

	// RVA: 0x8D8E74C Offset: 0x8D8E74C VA: 0x8D8E74C
	public static Vector3 op_Subtraction(Vector3 a, Vector3 b) { }

	// RVA: 0x8D8E75C Offset: 0x8D8E75C VA: 0x8D8E75C
	public static Vector3 op_UnaryNegation(Vector3 a) { }

	// RVA: 0x8D8E76C Offset: 0x8D8E76C VA: 0x8D8E76C
	public static Vector3 op_Multiply(Vector3 a, float d) { }

	// RVA: 0x8D8E77C Offset: 0x8D8E77C VA: 0x8D8E77C
	public static Vector3 op_Multiply(float d, Vector3 a) { }

	// RVA: 0x8D8E790 Offset: 0x8D8E790 VA: 0x8D8E790
	public static Vector3 op_Division(Vector3 a, float d) { }

	// RVA: 0x8D8E7A0 Offset: 0x8D8E7A0 VA: 0x8D8E7A0
	public static bool op_Equality(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x8D8E7D8 Offset: 0x8D8E7D8 VA: 0x8D8E7D8
	public static bool op_Inequality(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x8D8E810 Offset: 0x8D8E810 VA: 0x8D8E810 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D8E834 Offset: 0x8D8E834 VA: 0x8D8E834
	public string ToString(string format) { }

	// RVA: 0x8D8E850 Offset: 0x8D8E850 VA: 0x8D8E850 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D8EA64 Offset: 0x8D8EA64 VA: 0x8D8EA64
	private static void .cctor() { }

	// RVA: 0x8D8CDE4 Offset: 0x8D8CDE4 VA: 0x8D8CDE4
	private static void Slerp_Injected(ref Vector3 a, ref Vector3 b, float t, out Vector3 ret) { }

	// RVA: 0x8D8CFB4 Offset: 0x8D8CFB4 VA: 0x8D8CFB4
	private static void RotateTowards_Injected(ref Vector3 current, ref Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta, out Vector3 ret) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[Il2CppEagerStaticClassConstruction]
[NativeType(Header = "Runtime/Math/Quaternion.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[DefaultMember("Item")]
public struct Quaternion : IEquatable<Quaternion>, IFormattable // TypeDefIndex: 42373
{

	// Fields
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
	public float w; // 0xC
	private static readonly Quaternion identityQuaternion; // 0x0
	public const float kEpsilon = 0.000001;

	// Properties
	public static Quaternion identity { get; }
	public Vector3 eulerAngles { get; set; }
	public Quaternion normalized { get; }

	// Methods

	[FreeFunction("FromToQuaternionSafe", IsThreadSafe = true)]
	// RVA: 0x8D8EAF4 Offset: 0x8D8EAF4 VA: 0x8D8EAF4
	public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D8EBCC Offset: 0x8D8EBCC VA: 0x8D8EBCC
	public static Quaternion Inverse(Quaternion rotation) { }

	[FreeFunction("QuaternionScripting::Slerp", IsThreadSafe = true)]
	// RVA: 0x8D8EC90 Offset: 0x8D8EC90 VA: 0x8D8EC90
	public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { }

	[FreeFunction("QuaternionScripting::SlerpUnclamped", IsThreadSafe = true)]
	// RVA: 0x8D8ED8C Offset: 0x8D8ED8C VA: 0x8D8ED8C
	public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t) { }

	[FreeFunction("QuaternionScripting::Lerp", IsThreadSafe = true)]
	// RVA: 0x8D8EE88 Offset: 0x8D8EE88 VA: 0x8D8EE88
	public static Quaternion Lerp(Quaternion a, Quaternion b, float t) { }

	[FreeFunction("EulerToQuaternion", IsThreadSafe = true)]
	// RVA: 0x8D8EF84 Offset: 0x8D8EF84 VA: 0x8D8EF84
	private static Quaternion Internal_FromEulerRad(Vector3 euler) { }

	[FreeFunction("QuaternionScripting::ToEuler", IsThreadSafe = true)]
	// RVA: 0x8D8F048 Offset: 0x8D8F048 VA: 0x8D8F048
	private static Vector3 Internal_ToEulerRad(Quaternion rotation) { }

	[FreeFunction("QuaternionScripting::ToAxisAngle", IsThreadSafe = true)]
	// RVA: 0x8D8F110 Offset: 0x8D8F110 VA: 0x8D8F110
	private static void Internal_ToAxisAngleRad(Quaternion q, out Vector3 axis, out float angle) { }

	[FreeFunction("QuaternionScripting::AngleAxis", IsThreadSafe = true)]
	// RVA: 0x8D8F1E4 Offset: 0x8D8F1E4 VA: 0x8D8F1E4
	public static Quaternion AngleAxis(float angle, Vector3 axis) { }

	[FreeFunction("QuaternionScripting::LookRotation", IsThreadSafe = true)]
	// RVA: 0x8D8F2CC Offset: 0x8D8F2CC VA: 0x8D8F2CC
	public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) { }

	[ExcludeFromDocs]
	// RVA: 0x8D8F3A4 Offset: 0x8D8F3A4 VA: 0x8D8F3A4
	public static Quaternion LookRotation(Vector3 forward) { }

	// RVA: 0x8D8F464 Offset: 0x8D8F464 VA: 0x8D8F464
	public void .ctor(float x, float y, float z, float w) { }

	// RVA: 0x8D8F47C Offset: 0x8D8F47C VA: 0x8D8F47C
	public static Quaternion get_identity() { }

	// RVA: 0x8D8F4CC Offset: 0x8D8F4CC VA: 0x8D8F4CC
	public static Quaternion op_Multiply(Quaternion lhs, Quaternion rhs) { }

	// RVA: 0x8D8F54C Offset: 0x8D8F54C VA: 0x8D8F54C
	public static Vector3 op_Multiply(Quaternion rotation, Vector3 point) { }

	// RVA: 0x8D8F5F0 Offset: 0x8D8F5F0 VA: 0x8D8F5F0
	private static bool IsEqualUsingDot(float dot) { }

	// RVA: 0x8D8F608 Offset: 0x8D8F608 VA: 0x8D8F608
	public static bool op_Equality(Quaternion lhs, Quaternion rhs) { }

	// RVA: 0x8D8F63C Offset: 0x8D8F63C VA: 0x8D8F63C
	public static bool op_Inequality(Quaternion lhs, Quaternion rhs) { }

	// RVA: 0x8D8F670 Offset: 0x8D8F670 VA: 0x8D8F670
	public static float Dot(Quaternion a, Quaternion b) { }

	[ExcludeFromDocs]
	// RVA: 0x8D8F690 Offset: 0x8D8F690 VA: 0x8D8F690
	public void SetLookRotation(Vector3 view) { }

	// RVA: 0x8D8F828 Offset: 0x8D8F828 VA: 0x8D8F828
	public void SetLookRotation(Vector3 view, Vector3 up) { }

	// RVA: 0x8D8F908 Offset: 0x8D8F908 VA: 0x8D8F908
	public static float Angle(Quaternion a, Quaternion b) { }

	// RVA: 0x8D8F974 Offset: 0x8D8F974 VA: 0x8D8F974
	private static Vector3 Internal_MakePositive(Vector3 euler) { }

	// RVA: 0x8D8FA34 Offset: 0x8D8FA34 VA: 0x8D8FA34
	public Vector3 get_eulerAngles() { }

	// RVA: 0x8D8FCA4 Offset: 0x8D8FCA4 VA: 0x8D8FCA4
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x8D8FDA4 Offset: 0x8D8FDA4 VA: 0x8D8FDA4
	public static Quaternion Euler(float x, float y, float z) { }

	// RVA: 0x8D8FE20 Offset: 0x8D8FE20 VA: 0x8D8FE20
	public static Quaternion Euler(Vector3 euler) { }

	// RVA: 0x8D8FE9C Offset: 0x8D8FE9C VA: 0x8D8FE9C
	public void ToAngleAxis(out float angle, out Vector3 axis) { }

	// RVA: 0x8D8FF9C Offset: 0x8D8FF9C VA: 0x8D8FF9C
	public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta) { }

	// RVA: 0x8D900D4 Offset: 0x8D900D4 VA: 0x8D900D4
	public static Quaternion Normalize(Quaternion q) { }

	// RVA: 0x8D901C4 Offset: 0x8D901C4 VA: 0x8D901C4
	public Quaternion get_normalized() { }

	// RVA: 0x8D90394 Offset: 0x8D90394 VA: 0x8D90394 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D90468 Offset: 0x8D90468 VA: 0x8D90468 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D90568 Offset: 0x8D90568 VA: 0x8D90568 Slot: 4
	public bool Equals(Quaternion other) { }

	// RVA: 0x8D9068C Offset: 0x8D9068C VA: 0x8D9068C Slot: 3
	public override string ToString() { }

	// RVA: 0x8D906B0 Offset: 0x8D906B0 VA: 0x8D906B0 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D90910 Offset: 0x8D90910 VA: 0x8D90910
	private static void .cctor() { }

	// RVA: 0x8D8EB60 Offset: 0x8D8EB60 VA: 0x8D8EB60
	private static void FromToRotation_Injected(ref Vector3 fromDirection, ref Vector3 toDirection, out Quaternion ret) { }

	// RVA: 0x8D8EC2C Offset: 0x8D8EC2C VA: 0x8D8EC2C
	private static void Inverse_Injected(ref Quaternion rotation, out Quaternion ret) { }

	// RVA: 0x8D8ED0C Offset: 0x8D8ED0C VA: 0x8D8ED0C
	private static void Slerp_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret) { }

	// RVA: 0x8D8EE08 Offset: 0x8D8EE08 VA: 0x8D8EE08
	private static void SlerpUnclamped_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret) { }

	// RVA: 0x8D8EF04 Offset: 0x8D8EF04 VA: 0x8D8EF04
	private static void Lerp_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret) { }

	// RVA: 0x8D8EFE4 Offset: 0x8D8EFE4 VA: 0x8D8EFE4
	private static void Internal_FromEulerRad_Injected(ref Vector3 euler, out Quaternion ret) { }

	// RVA: 0x8D8F0AC Offset: 0x8D8F0AC VA: 0x8D8F0AC
	private static void Internal_ToEulerRad_Injected(ref Quaternion rotation, out Vector3 ret) { }

	// RVA: 0x8D8F178 Offset: 0x8D8F178 VA: 0x8D8F178
	private static void Internal_ToAxisAngleRad_Injected(ref Quaternion q, out Vector3 axis, out float angle) { }

	// RVA: 0x8D8F254 Offset: 0x8D8F254 VA: 0x8D8F254
	private static void AngleAxis_Injected(float angle, ref Vector3 axis, out Quaternion ret) { }

	// RVA: 0x8D8F338 Offset: 0x8D8F338 VA: 0x8D8F338
	private static void LookRotation_Injected(ref Vector3 forward, ref Vector3 upwards, out Quaternion ret) { }
}

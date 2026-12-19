// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[Il2CppEagerStaticClassConstruction]
[NativeClass("Vector2f")]
[DefaultMember("Item")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
public struct Vector2 : IEquatable<Vector2>, IFormattable // TypeDefIndex: 42375
{

	// Fields
	public float x; // 0x0
	public float y; // 0x4
	private static readonly Vector2 zeroVector; // 0x0
	private static readonly Vector2 oneVector; // 0x8
	private static readonly Vector2 upVector; // 0x10
	private static readonly Vector2 downVector; // 0x18
	private static readonly Vector2 leftVector; // 0x20
	private static readonly Vector2 rightVector; // 0x28
	private static readonly Vector2 positiveInfinityVector; // 0x30
	private static readonly Vector2 negativeInfinityVector; // 0x38
	public const float kEpsilon = 0.00001;
	public const float kEpsilonNormalSqrt = 0.000000000000001;

	// Properties
	public float Item { get; set; }
	public Vector2 normalized { get; }
	public float magnitude { get; }
	public float sqrMagnitude { get; }
	public static Vector2 zero { get; }
	public static Vector2 one { get; }
	public static Vector2 up { get; }
	public static Vector2 down { get; }
	public static Vector2 left { get; }
	public static Vector2 right { get; }
	public static Vector2 positiveInfinity { get; }

	// Methods

	// RVA: 0x8D91E44 Offset: 0x8D91E44 VA: 0x8D91E44
	public float get_Item(int index) { }

	// RVA: 0x8D91F28 Offset: 0x8D91F28 VA: 0x8D91F28
	public void set_Item(int index, float value) { }

	// RVA: 0x8D9200C Offset: 0x8D9200C VA: 0x8D9200C
	public void .ctor(float x, float y) { }

	// RVA: 0x8D9201C Offset: 0x8D9201C VA: 0x8D9201C
	public void Set(float newX, float newY) { }

	// RVA: 0x8D9202C Offset: 0x8D9202C VA: 0x8D9202C
	public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { }

	// RVA: 0x8D92060 Offset: 0x8D92060 VA: 0x8D92060
	public static Vector2 Scale(Vector2 a, Vector2 b) { }

	// RVA: 0x8D9206C Offset: 0x8D9206C VA: 0x8D9206C
	public void Scale(Vector2 scale) { }

	// RVA: 0x8D92094 Offset: 0x8D92094 VA: 0x8D92094
	public void Normalize() { }

	// RVA: 0x8D9225C Offset: 0x8D9225C VA: 0x8D9225C
	public Vector2 get_normalized() { }

	// RVA: 0x8D923F4 Offset: 0x8D923F4 VA: 0x8D923F4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D92418 Offset: 0x8D92418 VA: 0x8D92418 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D925E0 Offset: 0x8D925E0 VA: 0x8D925E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D92654 Offset: 0x8D92654 VA: 0x8D92654 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D927BC Offset: 0x8D927BC VA: 0x8D927BC Slot: 4
	public bool Equals(Vector2 other) { }

	// RVA: 0x8D92804 Offset: 0x8D92804 VA: 0x8D92804
	public static Vector2 Reflect(Vector2 inDirection, Vector2 inNormal) { }

	// RVA: 0x8D9282C Offset: 0x8D9282C VA: 0x8D9282C
	public static float Dot(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x8D9283C Offset: 0x8D9283C VA: 0x8D9283C
	public float get_magnitude() { }

	// RVA: 0x8D92924 Offset: 0x8D92924 VA: 0x8D92924
	public float get_sqrMagnitude() { }

	// RVA: 0x8D92944 Offset: 0x8D92944 VA: 0x8D92944
	public static float Angle(Vector2 from, Vector2 to) { }

	// RVA: 0x8D92A48 Offset: 0x8D92A48 VA: 0x8D92A48
	public static float SignedAngle(Vector2 from, Vector2 to) { }

	// RVA: 0x8D92B64 Offset: 0x8D92B64 VA: 0x8D92B64
	public static float Distance(Vector2 a, Vector2 b) { }

	// RVA: 0x8D92BEC Offset: 0x8D92BEC VA: 0x8D92BEC
	public static Vector2 ClampMagnitude(Vector2 vector, float maxLength) { }

	// RVA: 0x8D92CC8 Offset: 0x8D92CC8 VA: 0x8D92CC8
	public static float SqrMagnitude(Vector2 a) { }

	// RVA: 0x8D92CD8 Offset: 0x8D92CD8 VA: 0x8D92CD8
	public float SqrMagnitude() { }

	// RVA: 0x8D92CF8 Offset: 0x8D92CF8 VA: 0x8D92CF8
	public static Vector2 Min(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x8D92D0C Offset: 0x8D92D0C VA: 0x8D92D0C
	public static Vector2 Max(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x8D92D20 Offset: 0x8D92D20 VA: 0x8D92D20
	public static Vector2 SmoothDamp(Vector2 current, Vector2 target, ref Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	// RVA: 0x8D92EC4 Offset: 0x8D92EC4 VA: 0x8D92EC4
	public static Vector2 op_Addition(Vector2 a, Vector2 b) { }

	// RVA: 0x8D92ED0 Offset: 0x8D92ED0 VA: 0x8D92ED0
	public static Vector2 op_Subtraction(Vector2 a, Vector2 b) { }

	// RVA: 0x8D92EDC Offset: 0x8D92EDC VA: 0x8D92EDC
	public static Vector2 op_Multiply(Vector2 a, Vector2 b) { }

	// RVA: 0x8D92EE8 Offset: 0x8D92EE8 VA: 0x8D92EE8
	public static Vector2 op_Division(Vector2 a, Vector2 b) { }

	// RVA: 0x8D92EF4 Offset: 0x8D92EF4 VA: 0x8D92EF4
	public static Vector2 op_UnaryNegation(Vector2 a) { }

	// RVA: 0x8D92F00 Offset: 0x8D92F00 VA: 0x8D92F00
	public static Vector2 op_Multiply(Vector2 a, float d) { }

	// RVA: 0x8D92F0C Offset: 0x8D92F0C VA: 0x8D92F0C
	public static Vector2 op_Multiply(float d, Vector2 a) { }

	// RVA: 0x8D92F1C Offset: 0x8D92F1C VA: 0x8D92F1C
	public static Vector2 op_Division(Vector2 a, float d) { }

	// RVA: 0x8D92F28 Offset: 0x8D92F28 VA: 0x8D92F28
	public static bool op_Equality(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x8D92F54 Offset: 0x8D92F54 VA: 0x8D92F54
	public static bool op_Inequality(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x8D92F80 Offset: 0x8D92F80 VA: 0x8D92F80
	public static Vector2 op_Implicit(Vector3 v) { }

	// RVA: 0x8D92F84 Offset: 0x8D92F84 VA: 0x8D92F84
	public static Vector3 op_Implicit(Vector2 v) { }

	// RVA: 0x8D92F8C Offset: 0x8D92F8C VA: 0x8D92F8C
	public static Vector2 get_zero() { }

	// RVA: 0x8D92FD8 Offset: 0x8D92FD8 VA: 0x8D92FD8
	public static Vector2 get_one() { }

	// RVA: 0x8D93024 Offset: 0x8D93024 VA: 0x8D93024
	public static Vector2 get_up() { }

	// RVA: 0x8D93070 Offset: 0x8D93070 VA: 0x8D93070
	public static Vector2 get_down() { }

	// RVA: 0x8D930BC Offset: 0x8D930BC VA: 0x8D930BC
	public static Vector2 get_left() { }

	// RVA: 0x8D93108 Offset: 0x8D93108 VA: 0x8D93108
	public static Vector2 get_right() { }

	// RVA: 0x8D93154 Offset: 0x8D93154 VA: 0x8D93154
	public static Vector2 get_positiveInfinity() { }

	// RVA: 0x8D931A0 Offset: 0x8D931A0 VA: 0x8D931A0
	private static void .cctor() { }
}

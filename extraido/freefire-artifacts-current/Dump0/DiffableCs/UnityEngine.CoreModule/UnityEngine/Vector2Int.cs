// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[DefaultMember("Item")]
[NativeType("Runtime/Math/Vector2Int.h")]
[Il2CppEagerStaticClassConstruction]
[UsedByNativeCode]
public struct Vector2Int : IEquatable<Vector2Int>, IFormattable // TypeDefIndex: 42376
{

	// Fields
	private int m_X; // 0x0
	private int m_Y; // 0x4
	private static readonly Vector2Int s_Zero; // 0x0
	private static readonly Vector2Int s_One; // 0x8
	private static readonly Vector2Int s_Up; // 0x10
	private static readonly Vector2Int s_Down; // 0x18
	private static readonly Vector2Int s_Left; // 0x20
	private static readonly Vector2Int s_Right; // 0x28

	// Properties
	public int x { get; set; }
	public int y { get; set; }
	public static Vector2Int zero { get; }

	// Methods

	// RVA: 0x8D93254 Offset: 0x8D93254 VA: 0x8D93254
	public int get_x() { }

	// RVA: 0x8D93264 Offset: 0x8D93264 VA: 0x8D93264
	public void set_x(int value) { }

	// RVA: 0x8D93274 Offset: 0x8D93274 VA: 0x8D93274
	public int get_y() { }

	// RVA: 0x8D93284 Offset: 0x8D93284 VA: 0x8D93284
	public void set_y(int value) { }

	// RVA: 0x8D93294 Offset: 0x8D93294 VA: 0x8D93294
	public void .ctor(int x, int y) { }

	// RVA: 0x8D932A4 Offset: 0x8D932A4 VA: 0x8D932A4
	public static Vector2 op_Implicit(Vector2Int v) { }

	// RVA: 0x8D932B4 Offset: 0x8D932B4 VA: 0x8D932B4
	public static Vector2Int CeilToInt(Vector2 v) { }

	// RVA: 0x8D93398 Offset: 0x8D93398 VA: 0x8D93398
	public static bool op_Equality(Vector2Int lhs, Vector2Int rhs) { }

	// RVA: 0x8D933A4 Offset: 0x8D933A4 VA: 0x8D933A4
	public static bool op_Inequality(Vector2Int lhs, Vector2Int rhs) { }

	// RVA: 0x8D933B0 Offset: 0x8D933B0 VA: 0x8D933B0 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D93518 Offset: 0x8D93518 VA: 0x8D93518 Slot: 4
	public bool Equals(Vector2Int other) { }

	// RVA: 0x8D93568 Offset: 0x8D93568 VA: 0x8D93568 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D93610 Offset: 0x8D93610 VA: 0x8D93610 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D93634 Offset: 0x8D93634 VA: 0x8D93634 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D937EC Offset: 0x8D937EC VA: 0x8D937EC
	public static Vector2Int get_zero() { }

	// RVA: 0x8D93838 Offset: 0x8D93838 VA: 0x8D93838
	private static void .cctor() { }
}

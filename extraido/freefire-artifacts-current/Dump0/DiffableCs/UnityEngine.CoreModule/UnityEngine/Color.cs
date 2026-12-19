// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Math/Color.h")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[DefaultMember("Item")]
[NativeClass("ColorRGBAf")]
public struct Color : IEquatable<Color>, IFormattable // TypeDefIndex: 42365
{

	// Fields
	public float r; // 0x0
	public float g; // 0x4
	public float b; // 0x8
	public float a; // 0xC

	// Properties
	public static Color red { get; }
	public static Color green { get; }
	public static Color blue { get; }
	public static Color white { get; }
	public static Color black { get; }
	public static Color yellow { get; }
	public static Color cyan { get; }
	public static Color magenta { get; }
	public static Color gray { get; }
	public static Color grey { get; }
	public static Color clear { get; }
	public Color linear { get; }
	public float maxColorComponent { get; }

	// Methods

	// RVA: 0x8D87D58 Offset: 0x8D87D58 VA: 0x8D87D58
	public void .ctor(float r, float g, float b, float a) { }

	// RVA: 0x8D87D70 Offset: 0x8D87D70 VA: 0x8D87D70
	public void .ctor(float r, float g, float b) { }

	// RVA: 0x8D87D98 Offset: 0x8D87D98 VA: 0x8D87D98 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D87DBC Offset: 0x8D87DBC VA: 0x8D87DBC Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D8801C Offset: 0x8D8801C VA: 0x8D8801C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D88114 Offset: 0x8D88114 VA: 0x8D88114 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D88214 Offset: 0x8D88214 VA: 0x8D88214 Slot: 4
	public bool Equals(Color other) { }

	// RVA: 0x8D88338 Offset: 0x8D88338 VA: 0x8D88338
	public static Color op_Addition(Color a, Color b) { }

	// RVA: 0x8D8834C Offset: 0x8D8834C VA: 0x8D8834C
	public static Color op_Subtraction(Color a, Color b) { }

	// RVA: 0x8D88360 Offset: 0x8D88360 VA: 0x8D88360
	public static Color op_Multiply(Color a, Color b) { }

	// RVA: 0x8D88374 Offset: 0x8D88374 VA: 0x8D88374
	public static Color op_Multiply(Color a, float b) { }

	// RVA: 0x8D88388 Offset: 0x8D88388 VA: 0x8D88388
	public static bool op_Equality(Color lhs, Color rhs) { }

	// RVA: 0x8D883CC Offset: 0x8D883CC VA: 0x8D883CC
	public static bool op_Inequality(Color lhs, Color rhs) { }

	// RVA: 0x8D88410 Offset: 0x8D88410 VA: 0x8D88410
	public static Color Lerp(Color a, Color b, float t) { }

	// RVA: 0x8D88460 Offset: 0x8D88460 VA: 0x8D88460
	internal Color RGBMultiplied(float multiplier) { }

	// RVA: 0x8D88498 Offset: 0x8D88498 VA: 0x8D88498
	public static Color get_red() { }

	// RVA: 0x8D884AC Offset: 0x8D884AC VA: 0x8D884AC
	public static Color get_green() { }

	// RVA: 0x8D884C0 Offset: 0x8D884C0 VA: 0x8D884C0
	public static Color get_blue() { }

	// RVA: 0x8D884D4 Offset: 0x8D884D4 VA: 0x8D884D4
	public static Color get_white() { }

	// RVA: 0x8D884E8 Offset: 0x8D884E8 VA: 0x8D884E8
	public static Color get_black() { }

	// RVA: 0x8D884FC Offset: 0x8D884FC VA: 0x8D884FC
	public static Color get_yellow() { }

	// RVA: 0x8D88520 Offset: 0x8D88520 VA: 0x8D88520
	public static Color get_cyan() { }

	// RVA: 0x8D88534 Offset: 0x8D88534 VA: 0x8D88534
	public static Color get_magenta() { }

	// RVA: 0x8D88548 Offset: 0x8D88548 VA: 0x8D88548
	public static Color get_gray() { }

	// RVA: 0x8D8855C Offset: 0x8D8855C VA: 0x8D8855C
	public static Color get_grey() { }

	// RVA: 0x8D88570 Offset: 0x8D88570 VA: 0x8D88570
	public static Color get_clear() { }

	// RVA: 0x8D88584 Offset: 0x8D88584 VA: 0x8D88584
	public Color get_linear() { }

	// RVA: 0x8D887A8 Offset: 0x8D887A8 VA: 0x8D887A8
	public float get_maxColorComponent() { }

	// RVA: 0x8D887E0 Offset: 0x8D887E0 VA: 0x8D887E0
	public static Vector4 op_Implicit(Color c) { }

	// RVA: 0x8D887E4 Offset: 0x8D887E4 VA: 0x8D887E4
	public static Color op_Implicit(Vector4 v) { }

	// RVA: 0x8D887E8 Offset: 0x8D887E8 VA: 0x8D887E8
	public static Color HSVToRGB(float H, float S, float V, bool hdr) { }
}

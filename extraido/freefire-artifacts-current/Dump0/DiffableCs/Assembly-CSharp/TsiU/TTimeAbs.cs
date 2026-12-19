// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public struct TTimeAbs // TypeDefIndex: 2583
{

	// Fields
	private const ulong S_TO_MS = 1000;
	private const float MS_TO_S = 0.001;
	private ulong _time; // 0x0

	// Methods

	// RVA: 0x241BEF8 Offset: 0x241BEF8 VA: 0x241BEF8
	public void .ctor(float t) { }

	// RVA: 0x241BF50 Offset: 0x241BF50 VA: 0x241BF50
	public void .ctor(ulong t) { }

	// RVA: 0x241BF60 Offset: 0x241BF60 VA: 0x241BF60
	public void .ctor(TTimeAbs t) { }

	// RVA: 0x241BF70 Offset: 0x241BF70 VA: 0x241BF70
	public ulong ToMilliseconds() { }

	// RVA: 0x241BF80 Offset: 0x241BF80 VA: 0x241BF80
	public float ToSeconds() { }

	// RVA: 0x241BFC0 Offset: 0x241BFC0 VA: 0x241BFC0
	public static bool op_Equality(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241BFCC Offset: 0x241BFCC VA: 0x241BFCC
	public static bool op_Inequality(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241BFD8 Offset: 0x241BFD8 VA: 0x241BFD8
	public static bool op_GreaterThan(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241BFE4 Offset: 0x241BFE4 VA: 0x241BFE4
	public static bool op_LessThan(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241BFF0 Offset: 0x241BFF0 VA: 0x241BFF0
	public static bool op_GreaterThanOrEqual(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241BFFC Offset: 0x241BFFC VA: 0x241BFFC
	public static bool op_LessThanOrEqual(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241C008 Offset: 0x241C008 VA: 0x241C008
	public static bool op_Equality(TTimeAbs a, ulong b) { }

	// RVA: 0x241C014 Offset: 0x241C014 VA: 0x241C014
	public static bool op_Inequality(TTimeAbs a, ulong b) { }

	// RVA: 0x241C020 Offset: 0x241C020 VA: 0x241C020
	public static bool op_GreaterThan(TTimeAbs a, ulong b) { }

	// RVA: 0x241C02C Offset: 0x241C02C VA: 0x241C02C
	public static bool op_LessThan(TTimeAbs a, ulong b) { }

	// RVA: 0x241C038 Offset: 0x241C038 VA: 0x241C038
	public static bool op_GreaterThanOrEqual(TTimeAbs a, ulong b) { }

	// RVA: 0x241C044 Offset: 0x241C044 VA: 0x241C044
	public static bool op_LessThanOrEqual(TTimeAbs a, ulong b) { }

	// RVA: 0x241C050 Offset: 0x241C050 VA: 0x241C050
	public static bool op_Equality(ulong b, TTimeAbs a) { }

	// RVA: 0x241C05C Offset: 0x241C05C VA: 0x241C05C
	public static bool op_Inequality(ulong b, TTimeAbs a) { }

	// RVA: 0x241C068 Offset: 0x241C068 VA: 0x241C068
	public static bool op_GreaterThan(ulong b, TTimeAbs a) { }

	// RVA: 0x241C074 Offset: 0x241C074 VA: 0x241C074
	public static bool op_LessThan(ulong b, TTimeAbs a) { }

	// RVA: 0x241C080 Offset: 0x241C080 VA: 0x241C080
	public static bool op_GreaterThanOrEqual(ulong b, TTimeAbs a) { }

	// RVA: 0x241C08C Offset: 0x241C08C VA: 0x241C08C
	public static bool op_LessThanOrEqual(ulong b, TTimeAbs a) { }

	// RVA: 0x241C098 Offset: 0x241C098 VA: 0x241C098
	public static bool op_Equality(TTimeAbs a, float b) { }

	// RVA: 0x241C0BC Offset: 0x241C0BC VA: 0x241C0BC
	public static bool op_Inequality(TTimeAbs a, float b) { }

	// RVA: 0x241C0E0 Offset: 0x241C0E0 VA: 0x241C0E0
	public static bool op_GreaterThan(TTimeAbs a, float b) { }

	// RVA: 0x241C104 Offset: 0x241C104 VA: 0x241C104
	public static bool op_LessThan(TTimeAbs a, float b) { }

	// RVA: 0x241C128 Offset: 0x241C128 VA: 0x241C128
	public static bool op_GreaterThanOrEqual(TTimeAbs a, float b) { }

	// RVA: 0x241C14C Offset: 0x241C14C VA: 0x241C14C
	public static bool op_LessThanOrEqual(TTimeAbs a, float b) { }

	// RVA: 0x241C170 Offset: 0x241C170 VA: 0x241C170
	public static bool op_Equality(float b, TTimeAbs a) { }

	// RVA: 0x241C194 Offset: 0x241C194 VA: 0x241C194
	public static bool op_Inequality(float b, TTimeAbs a) { }

	// RVA: 0x241C1B8 Offset: 0x241C1B8 VA: 0x241C1B8
	public static bool op_GreaterThan(float b, TTimeAbs a) { }

	// RVA: 0x241C1DC Offset: 0x241C1DC VA: 0x241C1DC
	public static bool op_LessThan(float b, TTimeAbs a) { }

	// RVA: 0x241C200 Offset: 0x241C200 VA: 0x241C200
	public static bool op_GreaterThanOrEqual(float b, TTimeAbs a) { }

	// RVA: 0x241C224 Offset: 0x241C224 VA: 0x241C224
	public static bool op_LessThanOrEqual(float b, TTimeAbs a) { }

	// RVA: 0x241C248 Offset: 0x241C248 VA: 0x241C248
	public static TTimeAbs op_Addition(TTimeAbs a, TTimeRel b) { }

	// RVA: 0x241C250 Offset: 0x241C250 VA: 0x241C250
	public static TTimeRel op_Subtraction(TTimeAbs a, TTimeAbs b) { }

	// RVA: 0x241C25C Offset: 0x241C25C VA: 0x241C25C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x241C398 Offset: 0x241C398 VA: 0x241C398 Slot: 2
	public override int GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public struct TTimeRel // TypeDefIndex: 2584
{

	// Fields
	private const ulong S_TO_MS = 1000;
	private const float MS_TO_S = 0.001;
	private ulong _time; // 0x0

	// Methods

	// RVA: 0x241C478 Offset: 0x241C478 VA: 0x241C478
	public void .ctor(float t) { }

	// RVA: 0x241C4D0 Offset: 0x241C4D0 VA: 0x241C4D0
	public void .ctor(ulong t) { }

	// RVA: 0x241C4E0 Offset: 0x241C4E0 VA: 0x241C4E0
	public void .ctor(TTimeRel t) { }

	// RVA: 0x241C4F0 Offset: 0x241C4F0 VA: 0x241C4F0
	public ulong ToMilliseconds() { }

	// RVA: 0x241C500 Offset: 0x241C500 VA: 0x241C500
	public float ToSeconds() { }

	// RVA: 0x241C540 Offset: 0x241C540 VA: 0x241C540
	public static bool op_Equality(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C54C Offset: 0x241C54C VA: 0x241C54C
	public static bool op_Inequality(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C558 Offset: 0x241C558 VA: 0x241C558
	public static bool op_GreaterThan(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C564 Offset: 0x241C564 VA: 0x241C564
	public static bool op_LessThan(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C570 Offset: 0x241C570 VA: 0x241C570
	public static bool op_GreaterThanOrEqual(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C57C Offset: 0x241C57C VA: 0x241C57C
	public static bool op_LessThanOrEqual(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C588 Offset: 0x241C588 VA: 0x241C588
	public static bool op_Equality(TTimeRel a, ulong b) { }

	// RVA: 0x241C594 Offset: 0x241C594 VA: 0x241C594
	public static bool op_Inequality(TTimeRel a, ulong b) { }

	// RVA: 0x241C5A0 Offset: 0x241C5A0 VA: 0x241C5A0
	public static bool op_GreaterThan(TTimeRel a, ulong b) { }

	// RVA: 0x241C5AC Offset: 0x241C5AC VA: 0x241C5AC
	public static bool op_LessThan(TTimeRel a, ulong b) { }

	// RVA: 0x241C5B8 Offset: 0x241C5B8 VA: 0x241C5B8
	public static bool op_GreaterThanOrEqual(TTimeRel a, ulong b) { }

	// RVA: 0x241C5C4 Offset: 0x241C5C4 VA: 0x241C5C4
	public static bool op_LessThanOrEqual(TTimeRel a, ulong b) { }

	// RVA: 0x241C5D0 Offset: 0x241C5D0 VA: 0x241C5D0
	public static bool op_Equality(ulong b, TTimeRel a) { }

	// RVA: 0x241C5DC Offset: 0x241C5DC VA: 0x241C5DC
	public static bool op_Inequality(ulong b, TTimeRel a) { }

	// RVA: 0x241C5E8 Offset: 0x241C5E8 VA: 0x241C5E8
	public static bool op_GreaterThan(ulong b, TTimeRel a) { }

	// RVA: 0x241C5F4 Offset: 0x241C5F4 VA: 0x241C5F4
	public static bool op_LessThan(ulong b, TTimeRel a) { }

	// RVA: 0x241C600 Offset: 0x241C600 VA: 0x241C600
	public static bool op_GreaterThanOrEqual(ulong b, TTimeRel a) { }

	// RVA: 0x241C60C Offset: 0x241C60C VA: 0x241C60C
	public static bool op_LessThanOrEqual(ulong b, TTimeRel a) { }

	// RVA: 0x241C618 Offset: 0x241C618 VA: 0x241C618
	public static bool op_Equality(TTimeRel a, float b) { }

	// RVA: 0x241C63C Offset: 0x241C63C VA: 0x241C63C
	public static bool op_Inequality(TTimeRel a, float b) { }

	// RVA: 0x241C660 Offset: 0x241C660 VA: 0x241C660
	public static bool op_GreaterThan(TTimeRel a, float b) { }

	// RVA: 0x241C684 Offset: 0x241C684 VA: 0x241C684
	public static bool op_LessThan(TTimeRel a, float b) { }

	// RVA: 0x241C6A8 Offset: 0x241C6A8 VA: 0x241C6A8
	public static bool op_GreaterThanOrEqual(TTimeRel a, float b) { }

	// RVA: 0x241C6CC Offset: 0x241C6CC VA: 0x241C6CC
	public static bool op_LessThanOrEqual(TTimeRel a, float b) { }

	// RVA: 0x241C6F0 Offset: 0x241C6F0 VA: 0x241C6F0
	public static bool op_Equality(float b, TTimeRel a) { }

	// RVA: 0x241C714 Offset: 0x241C714 VA: 0x241C714
	public static bool op_Inequality(float b, TTimeRel a) { }

	// RVA: 0x241C738 Offset: 0x241C738 VA: 0x241C738
	public static bool op_GreaterThan(float b, TTimeRel a) { }

	// RVA: 0x241C75C Offset: 0x241C75C VA: 0x241C75C
	public static bool op_LessThan(float b, TTimeRel a) { }

	// RVA: 0x241C780 Offset: 0x241C780 VA: 0x241C780
	public static bool op_GreaterThanOrEqual(float b, TTimeRel a) { }

	// RVA: 0x241C7A4 Offset: 0x241C7A4 VA: 0x241C7A4
	public static bool op_LessThanOrEqual(float b, TTimeRel a) { }

	// RVA: 0x241C7C8 Offset: 0x241C7C8 VA: 0x241C7C8
	public static TTimeAbs op_Addition(TTimeRel a, TTimeAbs b) { }

	// RVA: 0x241C7D0 Offset: 0x241C7D0 VA: 0x241C7D0
	public static TTimeRel op_Addition(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C7D8 Offset: 0x241C7D8 VA: 0x241C7D8
	public static TTimeRel op_Subtraction(TTimeRel a, TTimeRel b) { }

	// RVA: 0x241C7E4 Offset: 0x241C7E4 VA: 0x241C7E4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x241C920 Offset: 0x241C920 VA: 0x241C920 Slot: 2
	public override int GetHashCode() { }
}

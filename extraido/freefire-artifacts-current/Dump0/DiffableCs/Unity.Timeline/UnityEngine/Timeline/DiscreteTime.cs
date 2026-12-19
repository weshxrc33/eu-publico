// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal struct DiscreteTime : IComparable // TypeDefIndex: 43626
{

	// Fields
	private const double k_Tick = 0.000000000001;
	public static readonly DiscreteTime kMaxTime; // 0x0
	private readonly long m_DiscreteTime; // 0x0

	// Properties
	public static double tickValue { get; }

	// Methods

	// RVA: 0x8CF7A30 Offset: 0x8CF7A30 VA: 0x8CF7A30
	public static double get_tickValue() { }

	// RVA: 0x8CF7A3C Offset: 0x8CF7A3C VA: 0x8CF7A3C
	public void .ctor(DiscreteTime time) { }

	// RVA: 0x8CF7A4C Offset: 0x8CF7A4C VA: 0x8CF7A4C
	private void .ctor(long time) { }

	// RVA: 0x8CF7A5C Offset: 0x8CF7A5C VA: 0x8CF7A5C
	public void .ctor(double time) { }

	// RVA: 0x8CF7BC8 Offset: 0x8CF7BC8 VA: 0x8CF7BC8
	public void .ctor(float time) { }

	// RVA: 0x8CE790C Offset: 0x8CE790C VA: 0x8CE790C
	public void .ctor(int time) { }

	// RVA: 0x8CF7E74 Offset: 0x8CF7E74 VA: 0x8CF7E74
	public void .ctor(int frame, double fps) { }

	// RVA: 0x8CE5524 Offset: 0x8CE5524 VA: 0x8CE5524
	public DiscreteTime OneTickBefore() { }

	// RVA: 0x8CF5D2C Offset: 0x8CF5D2C VA: 0x8CF5D2C
	public DiscreteTime OneTickAfter() { }

	// RVA: 0x8CF7F80 Offset: 0x8CF7F80 VA: 0x8CF7F80
	public long GetTick() { }

	// RVA: 0x8CF7F90 Offset: 0x8CF7F90 VA: 0x8CF7F90
	public static DiscreteTime FromTicks(long ticks) { }

	// RVA: 0x8CF7F94 Offset: 0x8CF7F94 VA: 0x8CF7F94 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x8CF8104 Offset: 0x8CF8104 VA: 0x8CF8104
	public bool Equals(DiscreteTime other) { }

	// RVA: 0x8CF8124 Offset: 0x8CF8124 VA: 0x8CF8124 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8CF7B3C Offset: 0x8CF7B3C VA: 0x8CF7B3C
	private static long DoubleToDiscreteTime(double time) { }

	// RVA: 0x8CF7CA8 Offset: 0x8CF7CA8 VA: 0x8CF7CA8
	private static long FloatToDiscreteTime(float time) { }

	// RVA: 0x8CF7D34 Offset: 0x8CF7D34 VA: 0x8CF7D34
	private static long IntToDiscreteTime(int time) { }

	// RVA: 0x8CF829C Offset: 0x8CF829C VA: 0x8CF829C
	private static double ToDouble(long time) { }

	// RVA: 0x8CF82B0 Offset: 0x8CF82B0 VA: 0x8CF82B0
	private static float ToFloat(long time) { }

	// RVA: 0x8CE5530 Offset: 0x8CE5530 VA: 0x8CE5530
	public static double op_Explicit(DiscreteTime b) { }

	// RVA: 0x8CF8320 Offset: 0x8CF8320 VA: 0x8CF8320
	public static float op_Explicit(DiscreteTime b) { }

	// RVA: 0x8CF83E8 Offset: 0x8CF83E8 VA: 0x8CF83E8
	public static long op_Explicit(DiscreteTime b) { }

	// RVA: 0x8CE573C Offset: 0x8CE573C VA: 0x8CE573C
	public static DiscreteTime op_Explicit(double time) { }

	// RVA: 0x8CF83EC Offset: 0x8CF83EC VA: 0x8CF83EC
	public static DiscreteTime op_Explicit(float time) { }

	// RVA: 0x8CE5498 Offset: 0x8CE5498 VA: 0x8CE5498
	public static DiscreteTime op_Implicit(int time) { }

	// RVA: 0x8CF8414 Offset: 0x8CF8414 VA: 0x8CF8414
	public static DiscreteTime op_Explicit(long time) { }

	// RVA: 0x8CF8418 Offset: 0x8CF8418 VA: 0x8CF8418
	public static bool op_Equality(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF8424 Offset: 0x8CF8424 VA: 0x8CF8424
	public static bool op_Inequality(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF84B0 Offset: 0x8CF84B0 VA: 0x8CF84B0
	public static bool op_GreaterThan(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF84BC Offset: 0x8CF84BC VA: 0x8CF84BC
	public static bool op_LessThan(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CE5518 Offset: 0x8CE5518 VA: 0x8CE5518
	public static bool op_LessThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF84C8 Offset: 0x8CF84C8 VA: 0x8CF84C8
	public static bool op_GreaterThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF84D4 Offset: 0x8CF84D4 VA: 0x8CF84D4
	public static DiscreteTime op_Addition(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CEAFC8 Offset: 0x8CEAFC8 VA: 0x8CEAFC8
	public static DiscreteTime op_Subtraction(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF84DC Offset: 0x8CF84DC VA: 0x8CF84DC Slot: 3
	public override string ToString() { }

	// RVA: 0x8CF8534 Offset: 0x8CF8534 VA: 0x8CF8534 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8CF858C Offset: 0x8CF858C VA: 0x8CF858C
	public static DiscreteTime Min(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CE7A54 Offset: 0x8CE7A54 VA: 0x8CE7A54
	public static DiscreteTime Max(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x8CF85F8 Offset: 0x8CF85F8 VA: 0x8CF85F8
	public static double SnapToNearestTick(double time) { }

	// RVA: 0x8CF86D0 Offset: 0x8CF86D0 VA: 0x8CF86D0
	public static float SnapToNearestTick(float time) { }

	// RVA: 0x8CF87E4 Offset: 0x8CF87E4 VA: 0x8CF87E4
	public static long GetNearestTick(double time) { }

	// RVA: 0x8CF88B4 Offset: 0x8CF88B4 VA: 0x8CF88B4
	private static void .cctor() { }
}

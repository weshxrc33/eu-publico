// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[NativeHeader("Runtime/Director/Core/FrameRate.h")]
[UsedByNativeCode("FrameRate")]
internal struct FrameRate : IEquatable<FrameRate> // TypeDefIndex: 42790
{

	// Fields
	[Ignore]
	public static readonly FrameRate k_24Fps; // 0x0
	[Ignore]
	public static readonly FrameRate k_23_976Fps; // 0x4
	[Ignore]
	public static readonly FrameRate k_25Fps; // 0x8
	[Ignore]
	public static readonly FrameRate k_30Fps; // 0xC
	[Ignore]
	public static readonly FrameRate k_29_97Fps; // 0x10
	[Ignore]
	public static readonly FrameRate k_50Fps; // 0x14
	[Ignore]
	public static readonly FrameRate k_60Fps; // 0x18
	[Ignore]
	public static readonly FrameRate k_59_94Fps; // 0x1C
	[SerializeField]
	private int m_Rate; // 0x0

	// Properties
	public bool dropFrame { get; }
	public double rate { get; }

	// Methods

	// RVA: 0x8DC1FEC Offset: 0x8DC1FEC VA: 0x8DC1FEC
	public bool get_dropFrame() { }

	// RVA: 0x8DC2004 Offset: 0x8DC2004 VA: 0x8DC2004
	public double get_rate() { }

	// RVA: 0x8DC2104 Offset: 0x8DC2104 VA: 0x8DC2104
	public void .ctor(uint frameRate = 0, bool drop = false) { }

	// RVA: 0x8DC2124 Offset: 0x8DC2124 VA: 0x8DC2124
	public bool IsValid() { }

	// RVA: 0x8DC2144 Offset: 0x8DC2144 VA: 0x8DC2144 Slot: 4
	public bool Equals(FrameRate other) { }

	// RVA: 0x8DC2164 Offset: 0x8DC2164 VA: 0x8DC2164 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8DC22DC Offset: 0x8DC22DC VA: 0x8DC22DC
	public static bool op_Equality(FrameRate a, FrameRate b) { }

	// RVA: 0x8DC2368 Offset: 0x8DC2368 VA: 0x8DC2368 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DC2378 Offset: 0x8DC2378 VA: 0x8DC2378 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DC23E0 Offset: 0x8DC23E0 VA: 0x8DC23E0
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8DC2698 Offset: 0x8DC2698 VA: 0x8DC2698
	internal static FrameRate DoubleToFrameRate(double framerate) { }

	// RVA: 0x8DC2840 Offset: 0x8DC2840 VA: 0x8DC2840
	private static void .cctor() { }
}

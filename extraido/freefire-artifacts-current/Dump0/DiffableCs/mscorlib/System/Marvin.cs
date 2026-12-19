// Dll : mscorlib.dll
// Namespace: System
internal static class Marvin // TypeDefIndex: 40025
{

	// Fields
	[CompilerGenerated]
	private static readonly ulong <DefaultSeed>k__BackingField; // 0x0

	// Properties
	public static ulong DefaultSeed { get; }

	// Methods

	// RVA: 0x8B65568 Offset: 0x8B65568 VA: 0x8B65568
	public static int ComputeHash32(ReadOnlySpan<byte> data, ulong seed) { }

	// RVA: 0x8B6561C Offset: 0x8B6561C VA: 0x8B6561C
	public static int ComputeHash32(ref byte data, int count, ulong seed) { }

	// RVA: 0x8B65B10 Offset: 0x8B65B10 VA: 0x8B65B10
	private static void Block(ref uint rp0, ref uint rp1) { }

	// RVA: 0x8B65BA4 Offset: 0x8B65BA4 VA: 0x8B65BA4
	private static uint _rotl(uint value, int shift) { }

	[CompilerGenerated]
	// RVA: 0x8B65BB0 Offset: 0x8B65BB0 VA: 0x8B65BB0
	public static ulong get_DefaultSeed() { }

	// RVA: 0x8B65C2C Offset: 0x8B65C2C VA: 0x8B65C2C
	private static ulong GenerateSeed() { }

	// RVA: 0x8B65C38 Offset: 0x8B65C38 VA: 0x8B65C38
	private static void .cctor() { }
}

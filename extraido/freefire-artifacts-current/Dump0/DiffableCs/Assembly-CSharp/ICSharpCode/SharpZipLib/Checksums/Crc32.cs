// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Checksums
public sealed class Crc32 : IChecksum // TypeDefIndex: 1251
{

	// Fields
	private const uint CrcSeed = 520165303;
	private static readonly uint[] CrcTable; // 0x0
	private uint crc; // 0x10

	// Properties
	public long Value { get; set; }

	// Methods

	// RVA: 0x1DC417C Offset: 0x1DC417C VA: 0x1DC417C
	internal static uint ComputeCrc32(uint oldCrc, byte value) { }

	// RVA: 0x1DC3708 Offset: 0x1DC3708 VA: 0x1DC3708 Slot: 4
	public long get_Value() { }

	// RVA: 0x1DC6090 Offset: 0x1DC6090 VA: 0x1DC6090
	public void set_Value(long value) { }

	// RVA: 0x1DC6098 Offset: 0x1DC6098 VA: 0x1DC6098 Slot: 5
	public void Reset() { }

	// RVA: 0x1DC362C Offset: 0x1DC362C VA: 0x1DC362C Slot: 6
	public void Update(int value) { }

	// RVA: 0x1DC60A0 Offset: 0x1DC60A0 VA: 0x1DC60A0 Slot: 7
	public void Update(byte[] buffer) { }

	// RVA: 0x1DC3068 Offset: 0x1DC3068 VA: 0x1DC3068 Slot: 8
	public void Update(byte[] buffer, int offset, int count) { }

	// RVA: 0x1DC3624 Offset: 0x1DC3624 VA: 0x1DC3624
	public void .ctor() { }

	// RVA: 0x1DC6104 Offset: 0x1DC6104 VA: 0x1DC6104
	private static void .cctor() { }
}

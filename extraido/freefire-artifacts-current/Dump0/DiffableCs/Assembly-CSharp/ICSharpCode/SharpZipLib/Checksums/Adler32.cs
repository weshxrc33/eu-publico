// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Checksums
public sealed class Adler32 : IChecksum // TypeDefIndex: 1250
{

	// Fields
	private const uint BASE = 65521;
	private uint checksum; // 0x10

	// Properties
	public long Value { get; }

	// Methods

	// RVA: 0x1DC5DB8 Offset: 0x1DC5DB8 VA: 0x1DC5DB8 Slot: 4
	public long get_Value() { }

	// RVA: 0x1DC5DC0 Offset: 0x1DC5DC0 VA: 0x1DC5DC0
	public void .ctor() { }

	// RVA: 0x1DC5DEC Offset: 0x1DC5DEC VA: 0x1DC5DEC Slot: 5
	public void Reset() { }

	// RVA: 0x1DC5DF8 Offset: 0x1DC5DF8 VA: 0x1DC5DF8 Slot: 6
	public void Update(int value) { }

	// RVA: 0x1DC5E3C Offset: 0x1DC5E3C VA: 0x1DC5E3C Slot: 7
	public void Update(byte[] buffer) { }

	// RVA: 0x1DC5EA0 Offset: 0x1DC5EA0 VA: 0x1DC5EA0 Slot: 8
	public void Update(byte[] buffer, int offset, int count) { }
}

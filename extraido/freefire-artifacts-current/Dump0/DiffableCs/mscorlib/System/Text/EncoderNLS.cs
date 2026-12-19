// Dll : mscorlib.dll
// Namespace: System.Text
internal class EncoderNLS : Encoder // TypeDefIndex: 40418
{

	// Fields
	internal char _charLeftOver; // 0x20
	private Encoding _encoding; // 0x28
	private bool _mustFlush; // 0x30
	internal bool _throwOnOverflow; // 0x31
	internal int _charsUsed; // 0x34

	// Properties
	public Encoding Encoding { get; }
	public bool MustFlush { get; }

	// Methods

	// RVA: 0x8C0EE70 Offset: 0x8C0EE70 VA: 0x8C0EE70
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x8C13438 Offset: 0x8C13438 VA: 0x8C13438 Slot: 4
	public override void Reset() { }

	// RVA: 0x8C1347C Offset: 0x8C1347C VA: 0x8C1347C Slot: 5
	public override int GetByteCount(char[] chars, int index, int count, bool flush) { }

	// RVA: 0x8C1366C Offset: 0x8C1366C VA: 0x8C1366C Slot: 6
	public override int GetByteCount(char* chars, int count, bool flush) { }

	// RVA: 0x8C13794 Offset: 0x8C13794 VA: 0x8C13794 Slot: 7
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush) { }

	// RVA: 0x8C13A3C Offset: 0x8C13A3C VA: 0x8C13A3C Slot: 8
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }

	// RVA: 0x8C13BA4 Offset: 0x8C13BA4 VA: 0x8C13BA4
	public Encoding get_Encoding() { }

	// RVA: 0x8C13BAC Offset: 0x8C13BAC VA: 0x8C13BAC
	public bool get_MustFlush() { }

	// RVA: 0x8C13BB4 Offset: 0x8C13BB4 VA: 0x8C13BB4
	internal void ClearMustFlush() { }
}

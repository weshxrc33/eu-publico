// Dll : mscorlib.dll
// Namespace: System.Text
internal class DecoderNLS : Decoder // TypeDefIndex: 40407
{

	// Fields
	private Encoding _encoding; // 0x20
	private bool _mustFlush; // 0x28
	internal bool _throwOnOverflow; // 0x29
	internal int _bytesUsed; // 0x2C

	// Properties
	public bool MustFlush { get; }
	internal virtual bool HasState { get; }

	// Methods

	// RVA: 0x8C0ED50 Offset: 0x8C0ED50 VA: 0x8C0ED50
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x8C10AC4 Offset: 0x8C10AC4 VA: 0x8C10AC4 Slot: 4
	public override void Reset() { }

	// RVA: 0x8C10B04 Offset: 0x8C10B04 VA: 0x8C10B04 Slot: 5
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x8C10B58 Offset: 0x8C10B58 VA: 0x8C10B58 Slot: 6
	public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	// RVA: 0x8C10D48 Offset: 0x8C10D48 VA: 0x8C10D48 Slot: 7
	public override int GetCharCount(byte* bytes, int count, bool flush) { }

	// RVA: 0x8C10E70 Offset: 0x8C10E70 VA: 0x8C10E70 Slot: 8
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x8C10EDC Offset: 0x8C10EDC VA: 0x8C10EDC Slot: 9
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	// RVA: 0x8C11194 Offset: 0x8C11194 VA: 0x8C11194 Slot: 10
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

	// RVA: 0x8C112FC Offset: 0x8C112FC VA: 0x8C112FC Slot: 12
	public override void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	// RVA: 0x8C114FC Offset: 0x8C114FC VA: 0x8C114FC
	public bool get_MustFlush() { }

	// RVA: 0x8C11504 Offset: 0x8C11504 VA: 0x8C11504 Slot: 13
	internal virtual bool get_HasState() { }

	// RVA: 0x8C1150C Offset: 0x8C1150C VA: 0x8C1150C
	internal void ClearMustFlush() { }
}

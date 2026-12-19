// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public abstract class Decoder // TypeDefIndex: 40399
{

	// Fields
	internal DecoderFallback _fallback; // 0x10
	internal DecoderFallbackBuffer _fallbackBuffer; // 0x18

	// Properties
	public DecoderFallback Fallback { get; }
	public DecoderFallbackBuffer FallbackBuffer { get; }
	internal bool InternalHasFallbackBuffer { get; }

	// Methods

	// RVA: 0x8C0F004 Offset: 0x8C0F004 VA: 0x8C0F004
	protected void .ctor() { }

	// RVA: 0x8C0F00C Offset: 0x8C0F00C VA: 0x8C0F00C
	public DecoderFallback get_Fallback() { }

	// RVA: 0x8C0E530 Offset: 0x8C0E530 VA: 0x8C0E530
	public DecoderFallbackBuffer get_FallbackBuffer() { }

	// RVA: 0x8C0F014 Offset: 0x8C0F014 VA: 0x8C0F014
	internal bool get_InternalHasFallbackBuffer() { }

	// RVA: 0x8C0F024 Offset: 0x8C0F024 VA: 0x8C0F024 Slot: 4
	public virtual void Reset() { }

	//  Slot: 5
	public abstract int GetCharCount(byte[] bytes, int index, int count);

	// RVA: 0x8C0F124 Offset: 0x8C0F124 VA: 0x8C0F124 Slot: 6
	public virtual int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0F174 Offset: 0x8C0F174 VA: 0x8C0F174 Slot: 7
	public virtual int GetCharCount(byte* bytes, int count, bool flush) { }

	//  Slot: 8
	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	// RVA: 0x8C0F2F4 Offset: 0x8C0F2F4 VA: 0x8C0F2F4 Slot: 9
	public virtual int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0F35C Offset: 0x8C0F35C VA: 0x8C0F35C Slot: 10
	public virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

	// RVA: 0x8C0F5DC Offset: 0x8C0F5DC VA: 0x8C0F5DC Slot: 11
	public virtual int GetChars(ReadOnlySpan<byte> bytes, Span<char> chars, bool flush) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0F734 Offset: 0x8C0F734 VA: 0x8C0F734 Slot: 12
	public virtual void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }
}

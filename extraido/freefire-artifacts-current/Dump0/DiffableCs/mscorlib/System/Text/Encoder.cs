// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public abstract class Encoder // TypeDefIndex: 40410
{

	// Fields
	internal EncoderFallback _fallback; // 0x10
	internal EncoderFallbackBuffer _fallbackBuffer; // 0x18

	// Properties
	public EncoderFallback Fallback { get; }
	public EncoderFallbackBuffer FallbackBuffer { get; }
	internal bool InternalHasFallbackBuffer { get; }

	// Methods

	// RVA: 0x8C11B1C Offset: 0x8C11B1C VA: 0x8C11B1C
	protected void .ctor() { }

	// RVA: 0x8C11B24 Offset: 0x8C11B24 VA: 0x8C11B24
	public EncoderFallback get_Fallback() { }

	// RVA: 0x8C0DB64 Offset: 0x8C0DB64 VA: 0x8C0DB64
	public EncoderFallbackBuffer get_FallbackBuffer() { }

	// RVA: 0x8C0DB54 Offset: 0x8C0DB54 VA: 0x8C0DB54
	internal bool get_InternalHasFallbackBuffer() { }

	// RVA: 0x8C11B2C Offset: 0x8C11B2C VA: 0x8C11B2C Slot: 4
	public virtual void Reset() { }

	//  Slot: 5
	public abstract int GetByteCount(char[] chars, int index, int count, bool flush);

	[CLSCompliant(false)]
	// RVA: 0x8C11C30 Offset: 0x8C11C30 VA: 0x8C11C30 Slot: 6
	public virtual int GetByteCount(char* chars, int count, bool flush) { }

	//  Slot: 7
	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush);

	[CLSCompliant(false)]
	// RVA: 0x8C11E0C Offset: 0x8C11E0C VA: 0x8C11E0C Slot: 8
	public virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }
}

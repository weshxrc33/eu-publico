// Dll : mscorlib.dll
// Namespace: System.Text
public abstract class DecoderFallbackBuffer // TypeDefIndex: 40406
{

	// Fields
	internal byte* byteStart; // 0x10
	internal char* charEnd; // 0x18

	// Properties
	public abstract int Remaining { get; }

	// Methods

	//  Slot: 4
	public abstract bool Fallback(byte[] bytesUnknown, int index);

	//  Slot: 5
	public abstract char GetNextChar();

	//  Slot: 6
	public abstract int get_Remaining();

	// RVA: 0x8C104D8 Offset: 0x8C104D8 VA: 0x8C104D8 Slot: 7
	public virtual void Reset() { }

	// RVA: 0x8C0EA38 Offset: 0x8C0EA38 VA: 0x8C0EA38
	internal void InternalReset() { }

	// RVA: 0x8C0E5A8 Offset: 0x8C0E5A8 VA: 0x8C0E5A8
	internal void InternalInitialize(byte* byteStart, char* charEnd) { }

	// RVA: 0x8C10510 Offset: 0x8C10510 VA: 0x8C10510 Slot: 8
	internal virtual bool InternalFallback(byte[] bytes, byte* pBytes, ref char* chars) { }

	// RVA: 0x8C106F4 Offset: 0x8C106F4 VA: 0x8C106F4 Slot: 9
	internal virtual int InternalFallback(byte[] bytes, byte* pBytes) { }

	// RVA: 0x8C108C8 Offset: 0x8C108C8 VA: 0x8C108C8
	internal void ThrowLastBytesRecursive(byte[] bytesUnknown) { }

	// RVA: 0x8C0FE3C Offset: 0x8C0FE3C VA: 0x8C0FE3C
	protected void .ctor() { }
}

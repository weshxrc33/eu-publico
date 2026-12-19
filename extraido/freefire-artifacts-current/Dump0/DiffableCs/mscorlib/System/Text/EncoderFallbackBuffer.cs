// Dll : mscorlib.dll
// Namespace: System.Text
public abstract class EncoderFallbackBuffer // TypeDefIndex: 40417
{

	// Fields
	internal char* charStart; // 0x10
	internal char* charEnd; // 0x18
	internal EncoderNLS encoder; // 0x20
	internal bool setEncoder; // 0x28
	internal bool bUsedEncoder; // 0x29
	internal bool bFallingBack; // 0x2A
	internal int iRecursionCount; // 0x2C
	private const int iMaxRecursion = 250;

	// Properties
	public abstract int Remaining { get; }

	// Methods

	//  Slot: 4
	public abstract bool Fallback(char charUnknown, int index);

	//  Slot: 5
	public abstract bool Fallback(char charUnknownHigh, char charUnknownLow, int index);

	//  Slot: 6
	public abstract char GetNextChar();

	//  Slot: 7
	public abstract bool MovePrevious();

	//  Slot: 8
	public abstract int get_Remaining();

	// RVA: 0x8C130A0 Offset: 0x8C130A0 VA: 0x8C130A0 Slot: 9
	public virtual void Reset() { }

	// RVA: 0x8C130D8 Offset: 0x8C130D8 VA: 0x8C130D8
	internal void InternalReset() { }

	// RVA: 0x8C0DBDC Offset: 0x8C0DBDC VA: 0x8C0DBDC
	internal void InternalInitialize(char* charStart, char* charEnd, EncoderNLS encoder, bool setEncoder) { }

	// RVA: 0x8C0DC1C Offset: 0x8C0DC1C VA: 0x8C0DC1C
	internal char InternalGetNextChar() { }

	// RVA: 0x8C13114 Offset: 0x8C13114 VA: 0x8C13114 Slot: 10
	internal virtual bool InternalFallback(char ch, ref char* chars) { }

	// RVA: 0x8C133A4 Offset: 0x8C133A4 VA: 0x8C133A4
	internal void ThrowLastCharRecursive(int charRecursive) { }

	// RVA: 0x8C1250C Offset: 0x8C1250C VA: 0x8C1250C
	protected void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: System.Text
public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 40409
{

	// Fields
	private string _strDefault; // 0x20
	private int _fallbackCount; // 0x28
	private int _fallbackIndex; // 0x2C

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x8C1192C Offset: 0x8C1192C VA: 0x8C1192C
	public void .ctor(DecoderReplacementFallback fallback) { }

	// RVA: 0x8C11A48 Offset: 0x8C11A48 VA: 0x8C11A48 Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x8C11A8C Offset: 0x8C11A8C VA: 0x8C11A8C Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x8C11AE4 Offset: 0x8C11AE4 VA: 0x8C11AE4 Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x8C11AF0 Offset: 0x8C11AF0 VA: 0x8C11AF0 Slot: 7
	public override void Reset() { }

	// RVA: 0x8C11B00 Offset: 0x8C11B00 VA: 0x8C11B00 Slot: 9
	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }
}

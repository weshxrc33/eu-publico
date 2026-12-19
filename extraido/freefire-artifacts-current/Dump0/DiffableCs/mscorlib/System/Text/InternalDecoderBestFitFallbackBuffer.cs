// Dll : mscorlib.dll
// Namespace: System.Text
internal sealed class InternalDecoderBestFitFallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 40401
{

	// Fields
	private char _cBestFit; // 0x20
	private int _iCount; // 0x24
	private int _iSize; // 0x28
	private InternalDecoderBestFitFallback _oFallback; // 0x30
	private static object s_InternalSyncObject; // 0x0

	// Properties
	private static object InternalSyncObject { get; }
	public override int Remaining { get; }

	// Methods

	// RVA: 0x8C0FD88 Offset: 0x8C0FD88 VA: 0x8C0FD88
	private static object get_InternalSyncObject() { }

	// RVA: 0x8C0FA7C Offset: 0x8C0FA7C VA: 0x8C0FA7C
	public void .ctor(InternalDecoderBestFitFallback fallback) { }

	// RVA: 0x8C0FE44 Offset: 0x8C0FE44 VA: 0x8C0FE44 Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x8C0FFF4 Offset: 0x8C0FFF4 VA: 0x8C0FFF4 Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x8C10028 Offset: 0x8C10028 VA: 0x8C10028 Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x8C10034 Offset: 0x8C10034 VA: 0x8C10034 Slot: 7
	public override void Reset() { }

	// RVA: 0x8C10044 Offset: 0x8C10044 VA: 0x8C10044 Slot: 9
	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }

	// RVA: 0x8C0FEA4 Offset: 0x8C0FEA4 VA: 0x8C0FEA4
	private char TryBestFit(byte[] bytesCheck) { }
}

// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
internal sealed class InternalDecoderBestFitFallback : DecoderFallback // TypeDefIndex: 40400
{

	// Fields
	internal Encoding _encoding; // 0x10
	internal char[] _arrayBestFit; // 0x18
	internal char _cReplacement; // 0x20

	// Properties
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x8C0F9D4 Offset: 0x8C0F9D4 VA: 0x8C0F9D4
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x8C0FA18 Offset: 0x8C0FA18 VA: 0x8C0FA18 Slot: 4
	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x8C0FC74 Offset: 0x8C0FC74 VA: 0x8C0FC74 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x8C0FC7C Offset: 0x8C0FC7C VA: 0x8C0FC7C Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8C0FD4C Offset: 0x8C0FD4C VA: 0x8C0FD4C Slot: 2
	public override int GetHashCode() { }
}

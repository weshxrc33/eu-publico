// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
internal class InternalEncoderBestFitFallback : EncoderFallback // TypeDefIndex: 40411
{

	// Fields
	internal Encoding _encoding; // 0x10
	internal char[] _arrayBestFit; // 0x18

	// Properties
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x8C12090 Offset: 0x8C12090 VA: 0x8C12090
	internal void .ctor(Encoding encoding) { }

	// RVA: 0x8C120CC Offset: 0x8C120CC VA: 0x8C120CC Slot: 4
	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x8C12328 Offset: 0x8C12328 VA: 0x8C12328 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x8C12330 Offset: 0x8C12330 VA: 0x8C12330 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8C1241C Offset: 0x8C1241C VA: 0x8C1241C Slot: 2
	public override int GetHashCode() { }
}

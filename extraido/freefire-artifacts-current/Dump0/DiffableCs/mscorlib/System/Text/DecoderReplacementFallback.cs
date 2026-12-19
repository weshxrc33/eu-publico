// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public sealed class DecoderReplacementFallback : DecoderFallback, ISerializable // TypeDefIndex: 40408
{

	// Fields
	private string _strDefault; // 0x10

	// Properties
	public string DefaultString { get; }
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x8C103D4 Offset: 0x8C103D4 VA: 0x8C103D4
	public void .ctor() { }

	// RVA: 0x8C116FC Offset: 0x8C116FC VA: 0x8C116FC
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8C11838 Offset: 0x8C11838 VA: 0x8C11838 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8C11514 Offset: 0x8C11514 VA: 0x8C11514
	public void .ctor(string replacement) { }

	// RVA: 0x8C118A0 Offset: 0x8C118A0 VA: 0x8C118A0
	public string get_DefaultString() { }

	// RVA: 0x8C118A8 Offset: 0x8C118A8 VA: 0x8C118A8 Slot: 4
	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x8C11970 Offset: 0x8C11970 VA: 0x8C11970 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x8C1198C Offset: 0x8C1198C VA: 0x8C1198C Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8C11A10 Offset: 0x8C11A10 VA: 0x8C11A10 Slot: 2
	public override int GetHashCode() { }
}

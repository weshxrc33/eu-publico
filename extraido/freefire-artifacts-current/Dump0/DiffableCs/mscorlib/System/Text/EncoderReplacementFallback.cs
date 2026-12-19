// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public sealed class EncoderReplacementFallback : EncoderFallback, ISerializable // TypeDefIndex: 40419
{

	// Fields
	private string _strDefault; // 0x10

	// Properties
	public string DefaultString { get; }
	public override int MaxCharCount { get; }

	// Methods

	// RVA: 0x8C12F90 Offset: 0x8C12F90 VA: 0x8C12F90
	public void .ctor() { }

	// RVA: 0x8C13DA4 Offset: 0x8C13DA4 VA: 0x8C13DA4
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8C13EE0 Offset: 0x8C13EE0 VA: 0x8C13EE0 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8C13BBC Offset: 0x8C13BBC VA: 0x8C13BBC
	public void .ctor(string replacement) { }

	// RVA: 0x8C13F48 Offset: 0x8C13F48 VA: 0x8C13F48
	public string get_DefaultString() { }

	// RVA: 0x8C13F50 Offset: 0x8C13F50 VA: 0x8C13F50 Slot: 4
	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	// RVA: 0x8C14038 Offset: 0x8C14038 VA: 0x8C14038 Slot: 5
	public override int get_MaxCharCount() { }

	// RVA: 0x8C14054 Offset: 0x8C14054 VA: 0x8C14054 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8C140D8 Offset: 0x8C140D8 VA: 0x8C140D8 Slot: 2
	public override int GetHashCode() { }
}

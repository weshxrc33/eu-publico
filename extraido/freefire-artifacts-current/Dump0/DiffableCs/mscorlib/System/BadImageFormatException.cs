// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class BadImageFormatException : SystemException // TypeDefIndex: 39955
{

	// Fields
	private string _fileName; // 0x90
	private string _fusionLog; // 0x98

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8AD4D18 Offset: 0x8AD4D18 VA: 0x8AD4D18
	public void .ctor() { }

	// RVA: 0x8AD4D80 Offset: 0x8AD4D80 VA: 0x8AD4D80
	public void .ctor(string message) { }

	// RVA: 0x8AD4DB0 Offset: 0x8AD4DB0 VA: 0x8AD4DB0
	public void .ctor(string message, Exception inner) { }

	// RVA: 0x8AD4DE0 Offset: 0x8AD4DE0 VA: 0x8AD4DE0
	public void .ctor(string message, string fileName) { }

	// RVA: 0x8AD4E20 Offset: 0x8AD4E20 VA: 0x8AD4E20
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD4EF0 Offset: 0x8AD4EF0 VA: 0x8AD4EF0 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD5014 Offset: 0x8AD5014 VA: 0x8AD5014 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8AD50BC Offset: 0x8AD50BC VA: 0x8AD50BC
	private void SetMessageField() { }

	// RVA: 0x8AD5160 Offset: 0x8AD5160 VA: 0x8AD5160 Slot: 3
	public override string ToString() { }
}

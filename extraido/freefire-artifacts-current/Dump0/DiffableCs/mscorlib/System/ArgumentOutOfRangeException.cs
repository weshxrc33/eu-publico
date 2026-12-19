// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class ArgumentOutOfRangeException : ArgumentException // TypeDefIndex: 39945
{

	// Fields
	private object _actualValue; // 0x98

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8AD3E7C Offset: 0x8AD3E7C VA: 0x8AD3E7C
	public void .ctor() { }

	// RVA: 0x8AD3EE4 Offset: 0x8AD3EE4 VA: 0x8AD3EE4
	public void .ctor(string paramName) { }

	// RVA: 0x8ACE9C0 Offset: 0x8ACE9C0 VA: 0x8ACE9C0
	public void .ctor(string paramName, string message) { }

	// RVA: 0x8AD00D8 Offset: 0x8AD00D8 VA: 0x8AD00D8
	public void .ctor(string paramName, object actualValue, string message) { }

	// RVA: 0x8AD3F60 Offset: 0x8AD3F60 VA: 0x8AD3F60
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD4090 Offset: 0x8AD4090 VA: 0x8AD4090 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD4174 Offset: 0x8AD4174 VA: 0x8AD4174 Slot: 5
	public override string get_Message() { }
}

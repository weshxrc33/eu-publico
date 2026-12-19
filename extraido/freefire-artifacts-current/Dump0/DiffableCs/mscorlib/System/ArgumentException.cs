// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class ArgumentException : SystemException // TypeDefIndex: 39943
{

	// Fields
	private string _paramName; // 0x90

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8AD3A2C Offset: 0x8AD3A2C VA: 0x8AD3A2C
	public void .ctor() { }

	// RVA: 0x8AD2570 Offset: 0x8AD2570 VA: 0x8AD2570
	public void .ctor(string message) { }

	// RVA: 0x8AD3A94 Offset: 0x8AD3A94 VA: 0x8AD3A94
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x8AD3AC4 Offset: 0x8AD3AC4 VA: 0x8AD3AC4
	public void .ctor(string message, string paramName, Exception innerException) { }

	// RVA: 0x8ACA924 Offset: 0x8ACA924 VA: 0x8ACA924
	public void .ctor(string message, string paramName) { }

	// RVA: 0x8AD3B0C Offset: 0x8AD3B0C VA: 0x8AD3B0C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD3BA8 Offset: 0x8AD3BA8 VA: 0x8AD3BA8 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD3C90 Offset: 0x8AD3C90 VA: 0x8AD3C90 Slot: 5
	public override string get_Message() { }
}

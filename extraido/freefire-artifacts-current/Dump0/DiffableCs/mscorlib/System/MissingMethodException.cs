// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class MissingMethodException : MissingMemberException // TypeDefIndex: 40033
{

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8B67568 Offset: 0x8B67568 VA: 0x8B67568
	public void .ctor() { }

	// RVA: 0x8B675D0 Offset: 0x8B675D0 VA: 0x8B675D0
	public void .ctor(string message) { }

	// RVA: 0x8B67600 Offset: 0x8B67600 VA: 0x8B67600
	public void .ctor(string className, string methodName) { }

	// RVA: 0x8B67650 Offset: 0x8B67650 VA: 0x8B67650
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B67658 Offset: 0x8B67658 VA: 0x8B67658 Slot: 5
	public override string get_Message() { }
}

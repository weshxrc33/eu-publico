// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class MissingFieldException : MissingMemberException, ISerializable // TypeDefIndex: 40115
{

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8B9567C Offset: 0x8B9567C VA: 0x8B9567C
	public void .ctor() { }

	// RVA: 0x8B95714 Offset: 0x8B95714 VA: 0x8B95714
	public void .ctor(string message) { }

	// RVA: 0x8B95744 Offset: 0x8B95744 VA: 0x8B95744
	public void .ctor(string className, string fieldName) { }

	// RVA: 0x8B95840 Offset: 0x8B95840 VA: 0x8B95840
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B95A54 Offset: 0x8B95A54 VA: 0x8B95A54 Slot: 5
	public override string get_Message() { }
}

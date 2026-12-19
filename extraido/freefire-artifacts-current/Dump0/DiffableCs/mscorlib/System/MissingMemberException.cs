// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class MissingMemberException : MemberAccessException // TypeDefIndex: 40116
{

	// Fields
	protected string ClassName; // 0x90
	protected string MemberName; // 0x98
	protected byte[] Signature; // 0xA0

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8B957D8 Offset: 0x8B957D8 VA: 0x8B957D8
	public void .ctor() { }

	// RVA: 0x8B956E4 Offset: 0x8B956E4 VA: 0x8B956E4
	public void .ctor(string message) { }

	// RVA: 0x8B95844 Offset: 0x8B95844 VA: 0x8B95844
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B95CB4 Offset: 0x8B95CB4 VA: 0x8B95CB4 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B95B78 Offset: 0x8B95B78 VA: 0x8B95B78 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8B95F30 Offset: 0x8B95F30 VA: 0x8B95F30
	internal static string FormatSignature(byte[] signature) { }
}

// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class TypeInitializationException : SystemException // TypeDefIndex: 40087
{

	// Fields
	private string _typeName; // 0x90

	// Properties
	public string TypeName { get; }

	// Methods

	// RVA: 0x8B8AE40 Offset: 0x8B8AE40 VA: 0x8B8AE40
	private void .ctor() { }

	// RVA: 0x8B8AF0C Offset: 0x8B8AF0C VA: 0x8B8AF0C
	public void .ctor(string fullTypeName, Exception innerException) { }

	// RVA: 0x8B8AFEC Offset: 0x8B8AFEC VA: 0x8B8AFEC
	internal void .ctor(string fullTypeName, string message, Exception innerException) { }

	// RVA: 0x8B8B094 Offset: 0x8B8B094 VA: 0x8B8B094
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B8B18C Offset: 0x8B8B18C VA: 0x8B8B18C Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B8B34C Offset: 0x8B8B34C VA: 0x8B8B34C
	public string get_TypeName() { }
}

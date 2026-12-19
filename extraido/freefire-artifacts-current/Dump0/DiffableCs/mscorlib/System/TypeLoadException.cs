// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public class TypeLoadException : SystemException, ISerializable // TypeDefIndex: 40160
{

	// Fields
	private string ClassName; // 0x90
	private string AssemblyName; // 0x98
	private string MessageArg; // 0xA0
	internal int ResourceId; // 0xA8

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x8BBE138 Offset: 0x8BBE138 VA: 0x8BBE138
	public void .ctor() { }

	// RVA: 0x8BBE1A4 Offset: 0x8BBE1A4 VA: 0x8BBE1A4
	public void .ctor(string message) { }

	// RVA: 0x8BBE1D8 Offset: 0x8BBE1D8 VA: 0x8BBE1D8 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8BBE1FC Offset: 0x8BBE1FC VA: 0x8BBE1FC
	private void SetMessageField() { }

	// RVA: 0x8BBE34C Offset: 0x8BBE34C VA: 0x8BBE34C
	private void .ctor(string className, string assemblyName) { }

	// RVA: 0x8BBE3D0 Offset: 0x8BBE3D0 VA: 0x8BBE3D0
	private void .ctor(string className, string assemblyName, string messageArg, int resourceId) { }

	// RVA: 0x8BBE464 Offset: 0x8BBE464 VA: 0x8BBE464
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BBE5D8 Offset: 0x8BBE5D8 VA: 0x8BBE5D8 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

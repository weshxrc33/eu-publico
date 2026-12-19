// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class ObjectDisposedException : InvalidOperationException // TypeDefIndex: 40045
{

	// Fields
	private string _objectName; // 0x90

	// Properties
	public override string Message { get; }
	public string ObjectName { get; }

	// Methods

	// RVA: 0x8B7673C Offset: 0x8B7673C VA: 0x8B7673C
	private void .ctor() { }

	// RVA: 0x8B767F4 Offset: 0x8B767F4 VA: 0x8B767F4
	public void .ctor(string objectName) { }

	// RVA: 0x8B767B0 Offset: 0x8B767B0 VA: 0x8B767B0
	public void .ctor(string objectName, string message) { }

	// RVA: 0x8B7686C Offset: 0x8B7686C VA: 0x8B7686C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B76908 Offset: 0x8B76908 VA: 0x8B76908 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B76BC0 Offset: 0x8B76BC0 VA: 0x8B76BC0 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8B76AC8 Offset: 0x8B76AC8 VA: 0x8B76AC8
	public string get_ObjectName() { }
}

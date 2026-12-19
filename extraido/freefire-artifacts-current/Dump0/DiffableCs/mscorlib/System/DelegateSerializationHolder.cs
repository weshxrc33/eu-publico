// Dll : mscorlib.dll
// Namespace: System
[Serializable]
internal class DelegateSerializationHolder : ISerializable, IObjectReference // TypeDefIndex: 40178
{

	// Fields
	private Delegate _delegate; // 0x10

	// Methods

	// RVA: 0x8BC7B94 Offset: 0x8BC7B94 VA: 0x8BC7B94
	private void .ctor(SerializationInfo info, StreamingContext ctx) { }

	// RVA: 0x8BC76D0 Offset: 0x8BC76D0 VA: 0x8BC76D0
	public static void GetDelegateData(Delegate instance, SerializationInfo info, StreamingContext ctx) { }

	// RVA: 0x8BC8348 Offset: 0x8BC8348 VA: 0x8BC8348 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BC8388 Offset: 0x8BC8388 VA: 0x8BC8388 Slot: 5
	public object GetRealObject(StreamingContext context) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class DelegateEntry // TypeDefIndex: 40177
{

	// Fields
	private string type; // 0x10
	private string assembly; // 0x18
	private object target; // 0x20
	private string targetTypeAssembly; // 0x28
	private string targetTypeName; // 0x30
	private string methodName; // 0x38
	public DelegateSerializationHolder.DelegateEntry delegateEntry; // 0x40

	// Methods

	// RVA: 0x8BC80F8 Offset: 0x8BC80F8 VA: 0x8BC80F8
	public void .ctor(Delegate del, string targetLabel) { }

	// RVA: 0x8BC7E2C Offset: 0x8BC7E2C VA: 0x8BC7E2C
	public Delegate DeserializeDelegate(SerializationInfo info, int index) { }
}

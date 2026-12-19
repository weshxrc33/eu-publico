// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public struct RuntimeFieldHandle : ISerializable // TypeDefIndex: 40203
{

	// Fields
	private IntPtr value; // 0x0

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0x8BCE6A8 Offset: 0x8BCE6A8 VA: 0x8BCE6A8
	internal void .ctor(IntPtr v) { }

	// RVA: 0x8BCE6B8 Offset: 0x8BCE6B8 VA: 0x8BCE6B8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BCE874 Offset: 0x8BCE874 VA: 0x8BCE874
	public IntPtr get_Value() { }

	// RVA: 0x8BCE884 Offset: 0x8BCE884 VA: 0x8BCE884 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract]
	// RVA: 0x8BCEA54 Offset: 0x8BCEA54 VA: 0x8BCEA54 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BCEB88 Offset: 0x8BCEB88 VA: 0x8BCEB88 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BCEB98 Offset: 0x8BCEB98 VA: 0x8BCEB98
	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

	// RVA: 0x8BCEB9C Offset: 0x8BCEB9C VA: 0x8BCEB9C
	internal static void SetValue(RuntimeFieldInfo field, object obj, object value, RuntimeType fieldType, FieldAttributes fieldAttr, RuntimeType declaringType, ref bool domainInitialized) { }

	// RVA: 0x8BCEBA0 Offset: 0x8BCEBA0 VA: 0x8BCEBA0
	internal static object GetValueDirect(RuntimeFieldInfo field, RuntimeType fieldType, void* pTypedRef, RuntimeType contextType) { }

	// RVA: 0x8BCEBA4 Offset: 0x8BCEBA4 VA: 0x8BCEBA4
	internal static void SetValueDirect(RuntimeFieldInfo field, RuntimeType fieldType, void* pTypedRef, object value, RuntimeType contextType) { }
}

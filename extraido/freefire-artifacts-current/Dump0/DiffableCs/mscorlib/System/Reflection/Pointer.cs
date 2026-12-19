// Dll : mscorlib.dll
// Namespace: System.Reflection
[CLSCompliant(false)]
public sealed class Pointer : ISerializable // TypeDefIndex: 41023
{

	// Fields
	private readonly void* _ptr; // 0x10
	private readonly Type _ptrType; // 0x18

	// Methods

	// RVA: 0x8A6EB5C Offset: 0x8A6EB5C VA: 0x8A6EB5C
	private void .ctor(void* ptr, Type ptrType) { }

	// RVA: 0x8A6EBA0 Offset: 0x8A6EBA0 VA: 0x8A6EBA0
	public static object Box(void* ptr, Type type) { }

	// RVA: 0x8A6ED60 Offset: 0x8A6ED60 VA: 0x8A6ED60
	public static void* Unbox(object ptr) { }

	// RVA: 0x8A6EE18 Offset: 0x8A6EE18 VA: 0x8A6EE18 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A6EE58 Offset: 0x8A6EE58 VA: 0x8A6EE58
	internal Type GetPointerType() { }

	// RVA: 0x8A6EE60 Offset: 0x8A6EE60 VA: 0x8A6EE60
	internal IntPtr GetPointerValue() { }

	// RVA: 0x8A6EE6C Offset: 0x8A6EE6C VA: 0x8A6EE6C
	internal void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: System
[CLSCompliant(false)]
[IsByRefLike]
[NonVersionable]
[ComVisible(true)]
public struct TypedReference // TypeDefIndex: 40159
{

	// Fields
	private RuntimeTypeHandle type; // 0x0
	private IntPtr Value; // 0x8
	private IntPtr Type; // 0x10

	// Properties
	internal bool IsNull { get; }

	// Methods

	[CLSCompliant(false)]
	// RVA: 0x8BBDB38 Offset: 0x8BBDB38 VA: 0x8BBDB38
	public static TypedReference MakeTypedReference(object target, FieldInfo[] flds) { }

	// RVA: 0x8BBDFC0 Offset: 0x8BBDFC0 VA: 0x8BBDFC0
	private static void InternalMakeTypedReference(void* result, object target, IntPtr[] flds, RuntimeType lastFieldType) { }

	// RVA: 0x8BBDFC4 Offset: 0x8BBDFC4 VA: 0x8BBDFC4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BBE070 Offset: 0x8BBE070 VA: 0x8BBE070 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8BBE0C4 Offset: 0x8BBE0C4 VA: 0x8BBE0C4
	internal bool get_IsNull() { }

	[CLSCompliant(false)]
	// RVA: 0x8BBE0E4 Offset: 0x8BBE0E4 VA: 0x8BBE0E4
	public static void SetTypedReference(TypedReference target, object value) { }
}

// Dll : mscorlib.dll
// Namespace: System.Reflection
public struct CustomAttributeTypedArgument // TypeDefIndex: 41061
{

	// Fields
	[CompilerGenerated]
	private readonly Type <ArgumentType>k__BackingField; // 0x0
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; // 0x8

	// Properties
	public Type ArgumentType { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x8A79968 Offset: 0x8A79968 VA: 0x8A79968
	public void .ctor(object value) { }

	// RVA: 0x8A6951C Offset: 0x8A6951C VA: 0x8A6951C
	public void .ctor(Type argumentType, object value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8A79AE4 Offset: 0x8A79AE4 VA: 0x8A79AE4
	public Type get_ArgumentType() { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8A79AF4 Offset: 0x8A79AF4 VA: 0x8A79AF4
	public object get_Value() { }

	// RVA: 0x8A79B04 Offset: 0x8A79B04 VA: 0x8A79B04 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A79BEC Offset: 0x8A79BEC VA: 0x8A79BEC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A79CCC Offset: 0x8A79CCC VA: 0x8A79CCC
	public static bool op_Equality(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right) { }

	// RVA: 0x8A79D80 Offset: 0x8A79D80 VA: 0x8A79D80
	public static bool op_Inequality(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right) { }

	// RVA: 0x8A79E34 Offset: 0x8A79E34 VA: 0x8A79E34 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A78FB8 Offset: 0x8A78FB8 VA: 0x8A78FB8
	internal string ToString(bool typed) { }

	// RVA: 0x8A79A04 Offset: 0x8A79A04 VA: 0x8A79A04
	private static object CanonicalizeValue(object value) { }
}

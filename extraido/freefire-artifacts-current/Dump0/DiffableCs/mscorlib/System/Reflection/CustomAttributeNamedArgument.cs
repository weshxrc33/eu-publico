// Dll : mscorlib.dll
// Namespace: System.Reflection
public struct CustomAttributeNamedArgument // TypeDefIndex: 41060
{

	// Fields
	[CompilerGenerated]
	private readonly CustomAttributeTypedArgument <TypedValue>k__BackingField; // 0x0
	[CompilerGenerated]
	private readonly bool <IsField>k__BackingField; // 0x10
	[CompilerGenerated]
	private readonly string <MemberName>k__BackingField; // 0x18
	private readonly Type _attributeType; // 0x20
	private MemberInfo _lazyMemberInfo; // 0x28

	// Properties
	public CustomAttributeTypedArgument TypedValue { get; }
	public bool IsField { get; }
	public string MemberName { get; }
	public MemberInfo MemberInfo { get; }

	// Methods

	// RVA: 0x8A7800C Offset: 0x8A7800C VA: 0x8A7800C
	internal void .ctor(Type attributeType, string memberName, bool isField, CustomAttributeTypedArgument typedValue) { }

	// RVA: 0x8A780F0 Offset: 0x8A780F0 VA: 0x8A780F0
	public void .ctor(MemberInfo memberInfo, object value) { }

	// RVA: 0x8A7842C Offset: 0x8A7842C VA: 0x8A7842C
	public void .ctor(MemberInfo memberInfo, CustomAttributeTypedArgument typedArgument) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8A785F0 Offset: 0x8A785F0 VA: 0x8A785F0
	public CustomAttributeTypedArgument get_TypedValue() { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8A78608 Offset: 0x8A78608 VA: 0x8A78608
	public bool get_IsField() { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8A78618 Offset: 0x8A78618 VA: 0x8A78618
	public string get_MemberName() { }

	// RVA: 0x8A78628 Offset: 0x8A78628 VA: 0x8A78628
	public MemberInfo get_MemberInfo() { }

	// RVA: 0x8A78874 Offset: 0x8A78874 VA: 0x8A78874 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A7896C Offset: 0x8A7896C VA: 0x8A7896C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A78A5C Offset: 0x8A78A5C VA: 0x8A78A5C
	public static bool op_Equality(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right) { }

	// RVA: 0x8A78B18 Offset: 0x8A78B18 VA: 0x8A78B18
	public static bool op_Inequality(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right) { }

	// RVA: 0x8A78BD4 Offset: 0x8A78BD4 VA: 0x8A78BD4 Slot: 3
	public override string ToString() { }
}

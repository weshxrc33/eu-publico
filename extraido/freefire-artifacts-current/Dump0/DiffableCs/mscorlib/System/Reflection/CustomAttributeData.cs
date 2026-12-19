// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComVisible(true)]
[Serializable]
public class CustomAttributeData // TypeDefIndex: 41075
{

	// Fields
	private ConstructorInfo ctorInfo; // 0x10
	private IList<CustomAttributeTypedArgument> ctorArgs; // 0x18
	private IList<CustomAttributeNamedArgument> namedArgs; // 0x20
	private CustomAttributeData.LazyCAttrData lazyData; // 0x28

	// Properties
	[ComVisible(true)]
	public virtual ConstructorInfo Constructor { get; }
	[ComVisible(true)]
	public virtual IList<CustomAttributeTypedArgument> ConstructorArguments { get; }
	public virtual IList<CustomAttributeNamedArgument> NamedArguments { get; }
	public Type AttributeType { get; }

	// Methods

	// RVA: 0x8A7F9C0 Offset: 0x8A7F9C0 VA: 0x8A7F9C0
	protected void .ctor() { }

	// RVA: 0x8A7F9C8 Offset: 0x8A7F9C8 VA: 0x8A7F9C8
	internal void .ctor(ConstructorInfo ctorInfo, Assembly assembly, IntPtr data, uint data_length) { }

	// RVA: 0x8A69460 Offset: 0x8A69460 VA: 0x8A69460
	internal void .ctor(ConstructorInfo ctorInfo) { }

	// RVA: 0x8A69838 Offset: 0x8A69838 VA: 0x8A69838
	internal void .ctor(ConstructorInfo ctorInfo, IList<CustomAttributeTypedArgument> ctorArgs, IList<CustomAttributeNamedArgument> namedArgs) { }

	// RVA: 0x8A7FAA4 Offset: 0x8A7FAA4 VA: 0x8A7FAA4
	private static void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, IntPtr data, uint data_length, out object[] ctorArgs, out object[] namedArgs) { }

	// RVA: 0x8A7FAA8 Offset: 0x8A7FAA8 VA: 0x8A7FAA8
	private void ResolveArguments() { }

	// RVA: 0x8A7FC00 Offset: 0x8A7FC00 VA: 0x8A7FC00 Slot: 4
	public virtual ConstructorInfo get_Constructor() { }

	// RVA: 0x8A7FC08 Offset: 0x8A7FC08 VA: 0x8A7FC08 Slot: 5
	public virtual IList<CustomAttributeTypedArgument> get_ConstructorArguments() { }

	// RVA: 0x8A7FC2C Offset: 0x8A7FC2C VA: 0x8A7FC2C Slot: 6
	public virtual IList<CustomAttributeNamedArgument> get_NamedArguments() { }

	// RVA: 0x8A7FC50 Offset: 0x8A7FC50 VA: 0x8A7FC50
	public static IList<CustomAttributeData> GetCustomAttributes(Assembly target) { }

	// RVA: 0x8A7FCB8 Offset: 0x8A7FCB8 VA: 0x8A7FCB8
	public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target) { }

	// RVA: 0x8A7FD20 Offset: 0x8A7FD20 VA: 0x8A7FD20
	internal static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target) { }

	// RVA: 0x8A7FD88 Offset: 0x8A7FD88 VA: 0x8A7FD88
	public static IList<CustomAttributeData> GetCustomAttributes(Module target) { }

	// RVA: 0x8A7FDF0 Offset: 0x8A7FDF0 VA: 0x8A7FDF0
	public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target) { }

	// RVA: 0x8A7FE58 Offset: 0x8A7FE58 VA: 0x8A7FE58
	public Type get_AttributeType() { }

	// RVA: 0x8A7FE94 Offset: 0x8A7FE94 VA: 0x8A7FE94 Slot: 3
	public override string ToString() { }

	// RVA: -1 Offset: -1
	private static T[] UnboxValues<T>(object[] values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F5D68 Offset: 0x78F5D68 VA: 0x78F5D68
	|-CustomAttributeData.UnboxValues<CustomAttributeNamedArgument>
	|
	|-RVA: 0x78F5EE8 Offset: 0x78F5EE8 VA: 0x78F5EE8
	|-CustomAttributeData.UnboxValues<CustomAttributeTypedArgument>
	|
	|-RVA: 0x78F6064 Offset: 0x78F6064 VA: 0x78F6064
	|-CustomAttributeData.UnboxValues<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A804C8 Offset: 0x8A804C8 VA: 0x8A804C8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A80D34 Offset: 0x8A80D34 VA: 0x8A80D34 Slot: 2
	public override int GetHashCode() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class LazyCAttrData // TypeDefIndex: 41074
{

	// Fields
	internal Assembly assembly; // 0x10
	internal IntPtr data; // 0x18
	internal uint data_length; // 0x20

	// Methods

	// RVA: 0x8A7FA9C Offset: 0x8A7FA9C VA: 0x8A7FA9C
	public void .ctor() { }
}

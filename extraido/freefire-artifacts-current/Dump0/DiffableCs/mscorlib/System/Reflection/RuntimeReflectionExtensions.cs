// Dll : mscorlib.dll
// Namespace: System.Reflection
[Extension]
public static class RuntimeReflectionExtensions // TypeDefIndex: 41059
{

	// Fields
	private const BindingFlags Everything = 60;

	// Methods

	[Extension]
	// RVA: 0x8A7761C Offset: 0x8A7761C VA: 0x8A7761C
	public static IEnumerable<FieldInfo> GetRuntimeFields(Type type) { }

	[Extension]
	// RVA: 0x8A77718 Offset: 0x8A77718 VA: 0x8A77718
	public static IEnumerable<MethodInfo> GetRuntimeMethods(Type type) { }

	[Extension]
	// RVA: 0x8A77814 Offset: 0x8A77814 VA: 0x8A77814
	public static IEnumerable<PropertyInfo> GetRuntimeProperties(Type type) { }

	[Extension]
	// RVA: 0x8A77910 Offset: 0x8A77910 VA: 0x8A77910
	public static IEnumerable<EventInfo> GetRuntimeEvents(Type type) { }

	[Extension]
	// RVA: 0x8A77A0C Offset: 0x8A77A0C VA: 0x8A77A0C
	public static FieldInfo GetRuntimeField(Type type, string name) { }

	[Extension]
	// RVA: 0x8A77AFC Offset: 0x8A77AFC VA: 0x8A77AFC
	public static MethodInfo GetRuntimeMethod(Type type, string name, Type[] parameters) { }

	[Extension]
	// RVA: 0x8A77BFC Offset: 0x8A77BFC VA: 0x8A77BFC
	public static PropertyInfo GetRuntimeProperty(Type type, string name) { }

	[Extension]
	// RVA: 0x8A77CEC Offset: 0x8A77CEC VA: 0x8A77CEC
	public static EventInfo GetRuntimeEvent(Type type, string name) { }

	[Extension]
	// RVA: 0x8A77DDC Offset: 0x8A77DDC VA: 0x8A77DDC
	public static MethodInfo GetRuntimeBaseDefinition(MethodInfo method) { }

	[Extension]
	// RVA: 0x8A77E60 Offset: 0x8A77E60 VA: 0x8A77E60
	public static InterfaceMapping GetRuntimeInterfaceMap(TypeInfo typeInfo, Type interfaceType) { }

	[Extension]
	// RVA: 0x8A77F70 Offset: 0x8A77F70 VA: 0x8A77F70
	public static MethodInfo GetMethodInfo(Delegate del) { }
}

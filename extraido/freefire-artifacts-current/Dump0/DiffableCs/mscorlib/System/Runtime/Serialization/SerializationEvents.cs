// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal sealed class SerializationEvents // TypeDefIndex: 40737
{

	// Fields
	private readonly List<MethodInfo> _onSerializingMethods; // 0x10
	private readonly List<MethodInfo> _onSerializedMethods; // 0x18
	private readonly List<MethodInfo> _onDeserializingMethods; // 0x20
	private readonly List<MethodInfo> _onDeserializedMethods; // 0x28

	// Properties
	internal bool HasOnSerializingEvents { get; }

	// Methods

	// RVA: 0x8A2E4B0 Offset: 0x8A2E4B0 VA: 0x8A2E4B0
	internal void .ctor(Type t) { }

	// RVA: 0x8A2E61C Offset: 0x8A2E61C VA: 0x8A2E61C
	private List<MethodInfo> GetMethodsWithAttribute(Type attribute, Type t) { }

	// RVA: 0x8A2E88C Offset: 0x8A2E88C VA: 0x8A2E88C
	internal bool get_HasOnSerializingEvents() { }

	// RVA: 0x8A2E8AC Offset: 0x8A2E8AC VA: 0x8A2E8AC
	internal void InvokeOnSerializing(object obj, StreamingContext context) { }

	// RVA: 0x8A2E958 Offset: 0x8A2E958 VA: 0x8A2E958
	internal void InvokeOnDeserializing(object obj, StreamingContext context) { }

	// RVA: 0x8A2E9B0 Offset: 0x8A2E9B0 VA: 0x8A2E9B0
	internal void InvokeOnDeserialized(object obj, StreamingContext context) { }

	// RVA: 0x8A2EA08 Offset: 0x8A2EA08 VA: 0x8A2EA08
	internal SerializationEventHandler AddOnSerialized(object obj, SerializationEventHandler handler) { }

	// RVA: 0x8A2EC60 Offset: 0x8A2EC60 VA: 0x8A2EC60
	internal SerializationEventHandler AddOnDeserialized(object obj, SerializationEventHandler handler) { }

	// RVA: 0x8A2E904 Offset: 0x8A2E904 VA: 0x8A2E904
	private static void InvokeOnDelegate(object obj, StreamingContext context, List<MethodInfo> methods) { }

	// RVA: 0x8A2EA1C Offset: 0x8A2EA1C VA: 0x8A2EA1C
	private static SerializationEventHandler AddOnDelegate(object obj, SerializationEventHandler handler, List<MethodInfo> methods) { }
}

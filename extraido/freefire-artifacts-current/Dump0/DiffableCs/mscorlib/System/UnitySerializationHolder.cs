// Dll : mscorlib.dll
// Namespace: System
[Serializable]
internal class UnitySerializationHolder : ISerializable, IObjectReference // TypeDefIndex: 40161
{

	// Fields
	private Type[] m_instantiation; // 0x10
	private int[] m_elementTypes; // 0x18
	private int m_genericParameterPosition; // 0x20
	private Type m_declaringType; // 0x28
	private MethodBase m_declaringMethod; // 0x30
	private string m_data; // 0x38
	private string m_assemblyName; // 0x40
	private int m_unityType; // 0x48

	// Methods

	// RVA: 0x8BBE7AC Offset: 0x8BBE7AC VA: 0x8BBE7AC
	internal static RuntimeType AddElementTypes(SerializationInfo info, RuntimeType type) { }

	// RVA: 0x8BBEC08 Offset: 0x8BBEC08 VA: 0x8BBEC08
	internal Type MakeElementTypes(Type type) { }

	// RVA: 0x8BBED54 Offset: 0x8BBED54 VA: 0x8BBED54
	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType) { }

	// RVA: 0x8BBEED4 Offset: 0x8BBEED4 VA: 0x8BBEED4
	internal static void GetUnitySerializationInfo(SerializationInfo info, RuntimeType type) { }

	// RVA: 0x8BBF2A4 Offset: 0x8BBF2A4 VA: 0x8BBF2A4
	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType, string data, RuntimeAssembly assembly) { }

	// RVA: 0x8BBF46C Offset: 0x8BBF46C VA: 0x8BBF46C
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BBF978 Offset: 0x8BBF978 VA: 0x8BBF978
	private void ThrowInsufficientInformation(string field) { }

	// RVA: 0x8BBFA84 Offset: 0x8BBFA84 VA: 0x8BBFA84 Slot: 6
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BBFAD8 Offset: 0x8BBFAD8 VA: 0x8BBFAD8 Slot: 7
	public virtual object GetRealObject(StreamingContext context) { }
}

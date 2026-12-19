// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
internal class MemberInfoSerializationHolder : ISerializable, IObjectReference // TypeDefIndex: 41069
{

	// Fields
	private string m_memberName; // 0x10
	private RuntimeType m_reflectedType; // 0x18
	private string m_signature; // 0x20
	private string m_signature2; // 0x28
	private MemberTypes m_memberType; // 0x30
	private SerializationInfo m_info; // 0x38

	// Methods

	// RVA: 0x8A79F20 Offset: 0x8A79F20 VA: 0x8A79F20
	public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, MemberTypes type) { }

	// RVA: 0x8A79F30 Offset: 0x8A79F30 VA: 0x8A79F30
	public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, string signature2, MemberTypes type, Type[] genericArguments) { }

	// RVA: 0x8A7A284 Offset: 0x8A7A284 VA: 0x8A7A284
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A7A654 Offset: 0x8A7A654 VA: 0x8A7A654 Slot: 6
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A7A6B0 Offset: 0x8A7A6B0 VA: 0x8A7A6B0 Slot: 7
	public virtual object GetRealObject(StreamingContext context) { }
}

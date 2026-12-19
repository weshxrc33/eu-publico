// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[Serializable]
internal class ArgumentCache : ISerializationCallbackReceiver // TypeDefIndex: 42510
{

	// Fields
	[SerializeField]
	[FormerlySerializedAs("objectArgument")]
	private Object m_ObjectArgument; // 0x10
	[FormerlySerializedAs("objectArgumentAssemblyTypeName")]
	[SerializeField]
	private string m_ObjectArgumentAssemblyTypeName; // 0x18
	[FormerlySerializedAs("intArgument")]
	[SerializeField]
	private int m_IntArgument; // 0x20
	[SerializeField]
	[FormerlySerializedAs("floatArgument")]
	private float m_FloatArgument; // 0x24
	[FormerlySerializedAs("stringArgument")]
	[SerializeField]
	private string m_StringArgument; // 0x28
	[SerializeField]
	private bool m_BoolArgument; // 0x30

	// Properties
	public Object unityObjectArgument { get; }
	public string unityObjectArgumentAssemblyTypeName { get; }
	public int intArgument { get; }
	public float floatArgument { get; }
	public string stringArgument { get; }
	public bool boolArgument { get; }

	// Methods

	// RVA: 0x8DB0B34 Offset: 0x8DB0B34 VA: 0x8DB0B34
	public Object get_unityObjectArgument() { }

	// RVA: 0x8DB0B3C Offset: 0x8DB0B3C VA: 0x8DB0B3C
	public string get_unityObjectArgumentAssemblyTypeName() { }

	// RVA: 0x8DB0B44 Offset: 0x8DB0B44 VA: 0x8DB0B44
	public int get_intArgument() { }

	// RVA: 0x8DB0B4C Offset: 0x8DB0B4C VA: 0x8DB0B4C
	public float get_floatArgument() { }

	// RVA: 0x8DB0B54 Offset: 0x8DB0B54 VA: 0x8DB0B54
	public string get_stringArgument() { }

	// RVA: 0x8DB0B5C Offset: 0x8DB0B5C VA: 0x8DB0B5C
	public bool get_boolArgument() { }

	// RVA: 0x8DB0B64 Offset: 0x8DB0B64 VA: 0x8DB0B64 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x8DB0B94 Offset: 0x8DB0B94 VA: 0x8DB0B94 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x8DB0BC4 Offset: 0x8DB0BC4 VA: 0x8DB0BC4
	public void .ctor() { }
}

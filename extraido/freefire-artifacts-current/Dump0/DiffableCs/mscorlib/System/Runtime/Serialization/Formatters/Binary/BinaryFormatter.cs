// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
[ComVisible(true)]
public sealed class BinaryFormatter // TypeDefIndex: 40804
{

	// Fields
	internal ISurrogateSelector m_surrogates; // 0x10
	internal StreamingContext m_context; // 0x18
	internal SerializationBinder m_binder; // 0x28
	internal FormatterTypeStyle m_typeFormat; // 0x30
	internal FormatterAssemblyStyle m_assemblyFormat; // 0x34
	internal TypeFilterLevel m_securityLevel; // 0x38
	internal object[] m_crossAppDomainArray; // 0x40
	private static Dictionary<Type, TypeInformation> typeNameCache; // 0x0

	// Properties
	public FormatterAssemblyStyle AssemblyFormat { set; }
	public ISurrogateSelector SurrogateSelector { set; }

	// Methods

	// RVA: 0x8A42E80 Offset: 0x8A42E80 VA: 0x8A42E80
	public void set_AssemblyFormat(FormatterAssemblyStyle value) { }

	// RVA: 0x8A42E88 Offset: 0x8A42E88 VA: 0x8A42E88 Slot: 4
	public void set_SurrogateSelector(ISurrogateSelector value) { }

	// RVA: 0x8A42E90 Offset: 0x8A42E90 VA: 0x8A42E90
	public void .ctor() { }

	// RVA: 0x8A42F08 Offset: 0x8A42F08 VA: 0x8A42F08
	public void .ctor(ISurrogateSelector selector, StreamingContext context) { }

	// RVA: 0x8A42F6C Offset: 0x8A42F6C VA: 0x8A42F6C Slot: 5
	public object Deserialize(Stream serializationStream) { }

	// RVA: 0x8A42F80 Offset: 0x8A42F80 VA: 0x8A42F80
	internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck) { }

	// RVA: 0x8A42F78 Offset: 0x8A42F78 VA: 0x8A42F78 Slot: 6
	public object Deserialize(Stream serializationStream, HeaderHandler handler) { }

	// RVA: 0x8A437EC Offset: 0x8A437EC VA: 0x8A437EC Slot: 7
	public void Serialize(Stream serializationStream, object graph) { }

	// RVA: 0x8A437F8 Offset: 0x8A437F8 VA: 0x8A437F8 Slot: 8
	public void Serialize(Stream serializationStream, object graph, Header[] headers) { }

	// RVA: 0x8A43800 Offset: 0x8A43800 VA: 0x8A43800
	internal void Serialize(Stream serializationStream, object graph, Header[] headers, bool fCheck) { }

	// RVA: 0x8A43AC4 Offset: 0x8A43AC4 VA: 0x8A43AC4
	internal static TypeInformation GetTypeInformation(Type type) { }

	// RVA: 0x8A43DA0 Offset: 0x8A43DA0 VA: 0x8A43DA0
	private static void .cctor() { }
}

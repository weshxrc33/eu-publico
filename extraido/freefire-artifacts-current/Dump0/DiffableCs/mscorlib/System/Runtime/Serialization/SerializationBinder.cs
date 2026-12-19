// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[Serializable]
public abstract class SerializationBinder // TypeDefIndex: 40736
{

	// Methods

	// RVA: 0x8A2E470 Offset: 0x8A2E470 VA: 0x8A2E470 Slot: 4
	public virtual void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	//  Slot: 5
	public abstract Type BindToType(string assemblyName, string typeName);

	// RVA: 0x8A2E4A8 Offset: 0x8A2E4A8 VA: 0x8A2E4A8
	protected void .ctor() { }
}

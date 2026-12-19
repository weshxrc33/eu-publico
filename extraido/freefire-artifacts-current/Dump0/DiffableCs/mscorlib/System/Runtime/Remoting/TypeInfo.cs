// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[Serializable]
internal class TypeInfo : IRemotingTypeInfo // TypeDefIndex: 40609
{

	// Fields
	private string serverType; // 0x10
	private string[] serverHierarchy; // 0x18
	private string[] interfacesImplemented; // 0x20

	// Properties
	public string TypeName { get; }

	// Methods

	// RVA: 0x8A083B4 Offset: 0x8A083B4 VA: 0x8A083B4
	public void .ctor(Type type) { }

	// RVA: 0x8A08864 Offset: 0x8A08864 VA: 0x8A08864 Slot: 4
	public string get_TypeName() { }

	// RVA: 0x8A0886C Offset: 0x8A0886C VA: 0x8A0886C Slot: 5
	public bool CanCastTo(Type fromType, object o) { }
}

// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public class WellKnownClientTypeEntry : TypeEntry // TypeDefIndex: 40610
{

	// Fields
	private Type obj_type; // 0x20
	private string obj_url; // 0x28
	private string app_url; // 0x30

	// Properties
	public string ApplicationUrl { get; }
	public Type ObjectType { get; }
	public string ObjectUrl { get; }

	// Methods

	// RVA: 0x8A08AF4 Offset: 0x8A08AF4 VA: 0x8A08AF4
	public void .ctor(string typeName, string assemblyName, string objectUrl) { }

	// RVA: 0x8A08C74 Offset: 0x8A08C74 VA: 0x8A08C74
	public string get_ApplicationUrl() { }

	// RVA: 0x8A08C7C Offset: 0x8A08C7C VA: 0x8A08C7C
	public Type get_ObjectType() { }

	// RVA: 0x8A08C84 Offset: 0x8A08C84 VA: 0x8A08C84
	public string get_ObjectUrl() { }

	// RVA: 0x8A08C8C Offset: 0x8A08C8C VA: 0x8A08C8C Slot: 3
	public override string ToString() { }
}

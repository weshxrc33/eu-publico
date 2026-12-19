// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public class WellKnownServiceTypeEntry : TypeEntry // TypeDefIndex: 40612
{

	// Fields
	private Type obj_type; // 0x20
	private string obj_uri; // 0x28
	private WellKnownObjectMode obj_mode; // 0x30

	// Properties
	public WellKnownObjectMode Mode { get; }
	public Type ObjectType { get; }
	public string ObjectUri { get; }

	// Methods

	// RVA: 0x8A08CAC Offset: 0x8A08CAC VA: 0x8A08CAC
	public void .ctor(string typeName, string assemblyName, string objectUri, WellKnownObjectMode mode) { }

	// RVA: 0x8A08E40 Offset: 0x8A08E40 VA: 0x8A08E40
	public WellKnownObjectMode get_Mode() { }

	// RVA: 0x8A08E48 Offset: 0x8A08E48 VA: 0x8A08E48
	public Type get_ObjectType() { }

	// RVA: 0x8A08E50 Offset: 0x8A08E50 VA: 0x8A08E50
	public string get_ObjectUri() { }

	// RVA: 0x8A08E58 Offset: 0x8A08E58 VA: 0x8A08E58 Slot: 3
	public override string ToString() { }
}

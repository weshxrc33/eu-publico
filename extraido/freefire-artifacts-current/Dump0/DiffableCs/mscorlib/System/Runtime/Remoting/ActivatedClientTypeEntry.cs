// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public class ActivatedClientTypeEntry : TypeEntry // TypeDefIndex: 40582
{

	// Fields
	private string applicationUrl; // 0x20
	private Type obj_type; // 0x28

	// Properties
	public string ApplicationUrl { get; }
	public IContextAttribute[] ContextAttributes { get; }
	public Type ObjectType { get; }

	// Methods

	// RVA: 0x89F7084 Offset: 0x89F7084 VA: 0x89F7084
	public void .ctor(string typeName, string assemblyName, string appUrl) { }

	// RVA: 0x89F7208 Offset: 0x89F7208 VA: 0x89F7208
	public string get_ApplicationUrl() { }

	// RVA: 0x89F7210 Offset: 0x89F7210 VA: 0x89F7210
	public IContextAttribute[] get_ContextAttributes() { }

	// RVA: 0x89F7218 Offset: 0x89F7218 VA: 0x89F7218
	public Type get_ObjectType() { }

	// RVA: 0x89F7220 Offset: 0x89F7220 VA: 0x89F7220 Slot: 3
	public override string ToString() { }
}

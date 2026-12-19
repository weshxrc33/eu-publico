// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[Serializable]
internal class CADMethodRef // TypeDefIndex: 40683
{

	// Fields
	private bool ctor; // 0x10
	private string typeName; // 0x18
	private string methodName; // 0x20
	private string[] param_names; // 0x28
	private string[] generic_arg_names; // 0x30

	// Methods

	// RVA: 0x8A1F808 Offset: 0x8A1F808 VA: 0x8A1F808
	private Type[] GetTypes(string[] typeArray) { }

	// RVA: 0x8A1F994 Offset: 0x8A1F994 VA: 0x8A1F994
	public MethodBase Resolve() { }

	// RVA: 0x8A1FEA8 Offset: 0x8A1FEA8 VA: 0x8A1FEA8
	public void .ctor(IMethodMessage msg) { }
}

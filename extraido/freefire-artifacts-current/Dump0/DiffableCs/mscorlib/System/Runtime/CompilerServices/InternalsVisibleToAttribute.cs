// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[Usage(Inherited = , AllowMultiple = true)]
public sealed class InternalsVisibleToAttribute : Attribute // TypeDefIndex: 40937
{

	// Fields
	private string _assemblyName; // 0x10
	private bool _allInternalsVisible; // 0x18

	// Properties
	public string AssemblyName { get; }
	public bool AllInternalsVisible { set; }

	// Methods

	// RVA: 0x8A5E494 Offset: 0x8A5E494 VA: 0x8A5E494
	public void .ctor(string assemblyName) { }

	// RVA: 0x8A5E4D0 Offset: 0x8A5E4D0 VA: 0x8A5E4D0
	public string get_AssemblyName() { }

	// RVA: 0x8A5E4D8 Offset: 0x8A5E4D8 VA: 0x8A5E4D8
	public void set_AllInternalsVisible(bool value) { }
}

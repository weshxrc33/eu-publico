// Dll : mscorlib.dll
// Namespace: System
public class ResolveEventArgs : EventArgs // TypeDefIndex: 40057
{

	// Fields
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; // 0x10
	[CompilerGenerated]
	private readonly Assembly <RequestingAssembly>k__BackingField; // 0x18

	// Properties
	public string Name { get; }

	// Methods

	// RVA: 0x8B79F04 Offset: 0x8B79F04 VA: 0x8B79F04
	public void .ctor(string name) { }

	// RVA: 0x8B79F7C Offset: 0x8B79F7C VA: 0x8B79F7C
	public void .ctor(string name, Assembly requestingAssembly) { }

	[CompilerGenerated]
	// RVA: 0x8B7A010 Offset: 0x8B7A010 VA: 0x8B7A010
	public string get_Name() { }
}

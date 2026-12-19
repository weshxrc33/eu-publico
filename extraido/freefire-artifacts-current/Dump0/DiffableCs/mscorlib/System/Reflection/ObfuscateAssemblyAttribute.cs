// Dll : mscorlib.dll
// Namespace: System.Reflection
[Usage(Inherited = , AllowMultiple = false)]
public sealed class ObfuscateAssemblyAttribute : Attribute // TypeDefIndex: 41018
{

	// Fields
	[CompilerGenerated]
	private readonly bool <AssemblyIsPrivate>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <StripAfterObfuscation>k__BackingField; // 0x11

	// Properties
	public bool AssemblyIsPrivate { get; }
	public bool StripAfterObfuscation { get; set; }

	// Methods

	// RVA: 0x8A6DBD0 Offset: 0x8A6DBD0 VA: 0x8A6DBD0
	public void .ctor(bool assemblyIsPrivate) { }

	[CompilerGenerated]
	// RVA: 0x8A6DC04 Offset: 0x8A6DC04 VA: 0x8A6DC04
	public bool get_AssemblyIsPrivate() { }

	[CompilerGenerated]
	// RVA: 0x8A6DC0C Offset: 0x8A6DC0C VA: 0x8A6DC0C
	public bool get_StripAfterObfuscation() { }

	[CompilerGenerated]
	// RVA: 0x8A6DC14 Offset: 0x8A6DC14 VA: 0x8A6DC14
	public void set_StripAfterObfuscation(bool value) { }
}

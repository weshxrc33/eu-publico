// Dll : mscorlib.dll
// Namespace: System.Reflection
[Usage(Inherited = )]
public sealed class AssemblyFlagsAttribute : Attribute // TypeDefIndex: 40976
{

	// Fields
	private AssemblyNameFlags _flags; // 0x10

	// Properties
	[Obsolete("This property has been deprecated. Please use AssemblyFlags instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	[CLSCompliant(false)]
	public uint Flags { get; }
	public int AssemblyFlags { get; }

	// Methods

	[CLSCompliant(false)]
	[Obsolete("This constructor has been deprecated. Please use AssemblyFlagsAttribute(AssemblyNameFlags) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	// RVA: 0x8A66CA4 Offset: 0x8A66CA4 VA: 0x8A66CA4
	public void .ctor(uint flags) { }

	// RVA: 0x8A66CD0 Offset: 0x8A66CD0 VA: 0x8A66CD0
	public uint get_Flags() { }

	// RVA: 0x8A66CD8 Offset: 0x8A66CD8 VA: 0x8A66CD8
	public int get_AssemblyFlags() { }

	[Obsolete("This constructor has been deprecated. Please use AssemblyFlagsAttribute(AssemblyNameFlags) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	// RVA: 0x8A66CE0 Offset: 0x8A66CE0 VA: 0x8A66CE0
	public void .ctor(int assemblyFlags) { }

	// RVA: 0x8A66D0C Offset: 0x8A66D0C VA: 0x8A66D0C
	public void .ctor(AssemblyNameFlags assemblyFlags) { }
}

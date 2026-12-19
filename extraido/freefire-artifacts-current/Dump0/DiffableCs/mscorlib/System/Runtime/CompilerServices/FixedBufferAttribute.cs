// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[Usage(IsConsole = )]
public sealed class FixedBufferAttribute : Attribute // TypeDefIndex: 40896
{

	// Fields
	[CompilerGenerated]
	private readonly Type <ElementType>k__BackingField; // 0x10
	[CompilerGenerated]
	private readonly int <Length>k__BackingField; // 0x18

	// Properties
	public Type ElementType { get; }
	public int Length { get; }

	// Methods

	// RVA: 0x8A5B728 Offset: 0x8A5B728 VA: 0x8A5B728
	public void .ctor(Type elementType, int length) { }

	[CompilerGenerated]
	// RVA: 0x8A5B770 Offset: 0x8A5B770 VA: 0x8A5B770
	public Type get_ElementType() { }

	[CompilerGenerated]
	// RVA: 0x8A5B778 Offset: 0x8A5B778 VA: 0x8A5B778
	public int get_Length() { }
}

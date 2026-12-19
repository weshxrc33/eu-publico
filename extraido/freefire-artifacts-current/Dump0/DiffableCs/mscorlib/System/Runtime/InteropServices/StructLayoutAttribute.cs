// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
[Usage(Hour = )]
public sealed class StructLayoutAttribute : Attribute // TypeDefIndex: 40856
{

	// Fields
	internal LayoutKind _val; // 0x10
	public int Pack; // 0x14
	public int Size; // 0x18
	public CharSet CharSet; // 0x1C

	// Methods

	// RVA: 0x8A58DD0 Offset: 0x8A58DD0 VA: 0x8A58DD0
	internal static StructLayoutAttribute GetCustomAttribute(RuntimeType type) { }

	// RVA: 0x8A58F20 Offset: 0x8A58F20 VA: 0x8A58F20
	internal static bool IsDefined(RuntimeType type) { }

	// RVA: 0x8A58FA0 Offset: 0x8A58FA0 VA: 0x8A58FA0
	internal void .ctor(LayoutKind layoutKind, int pack, int size, CharSet charSet) { }
}

// Dll : mscorlib.dll
// Namespace: System
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
[DefaultMember("Item")]
internal struct DTSubString // TypeDefIndex: 39992
{

	// Fields
	internal ReadOnlySpan<char> s; // 0x0
	internal int index; // 0x10
	internal int length; // 0x14
	internal DTSubStringType type; // 0x18
	internal int value; // 0x1C

	// Properties
	internal char Item { get; }

	// Methods

	// RVA: 0x8B598E8 Offset: 0x8B598E8 VA: 0x8B598E8
	internal char get_Item(int relativeIndex) { }
}

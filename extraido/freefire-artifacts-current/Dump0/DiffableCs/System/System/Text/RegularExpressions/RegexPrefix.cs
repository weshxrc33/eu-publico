// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[IsReadOnly]
internal struct RegexPrefix // TypeDefIndex: 43218
{

	// Fields
	[CompilerGenerated]
	private readonly bool <CaseInsensitive>k__BackingField; // 0x0
	[CompilerGenerated]
	private static readonly RegexPrefix <Empty>k__BackingField; // 0x0
	[CompilerGenerated]
	private readonly string <Prefix>k__BackingField; // 0x8

	// Properties
	internal bool CaseInsensitive { get; }
	internal static RegexPrefix Empty { get; }
	internal string Prefix { get; }

	// Methods

	// RVA: 0x8CA02D4 Offset: 0x8CA02D4 VA: 0x8CA02D4
	internal void .ctor(string prefix, bool ci) { }

	[CompilerGenerated]
	// RVA: 0x8CADCBC Offset: 0x8CADCBC VA: 0x8CADCBC
	internal bool get_CaseInsensitive() { }

	[CompilerGenerated]
	// RVA: 0x8CADCCC Offset: 0x8CADCCC VA: 0x8CADCCC
	internal static RegexPrefix get_Empty() { }

	[CompilerGenerated]
	// RVA: 0x8CADD48 Offset: 0x8CADD48 VA: 0x8CADD48
	internal string get_Prefix() { }

	// RVA: 0x8CADD58 Offset: 0x8CADD58 VA: 0x8CADD58
	private static void .cctor() { }
}

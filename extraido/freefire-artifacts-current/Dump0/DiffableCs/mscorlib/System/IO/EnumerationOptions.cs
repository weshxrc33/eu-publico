// Dll : mscorlib.dll
// Namespace: System.IO
public class EnumerationOptions // TypeDefIndex: 41154
{

	// Fields
	[CompilerGenerated]
	private static readonly EnumerationOptions <Compatible>k__BackingField; // 0x0
	[CompilerGenerated]
	private static readonly EnumerationOptions <CompatibleRecursive>k__BackingField; // 0x8
	[CompilerGenerated]
	private static readonly EnumerationOptions <Default>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <RecurseSubdirectories>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <IgnoreInaccessible>k__BackingField; // 0x11
	[CompilerGenerated]
	private FileAttributes <AttributesToSkip>k__BackingField; // 0x14
	[CompilerGenerated]
	private MatchType <MatchType>k__BackingField; // 0x18
	[CompilerGenerated]
	private MatchCasing <MatchCasing>k__BackingField; // 0x1C
	[CompilerGenerated]
	private bool <ReturnSpecialDirectories>k__BackingField; // 0x20

	// Properties
	internal static EnumerationOptions Compatible { get; }
	private static EnumerationOptions CompatibleRecursive { get; }
	internal static EnumerationOptions Default { get; }
	public bool RecurseSubdirectories { get; set; }
	public bool IgnoreInaccessible { get; set; }
	public FileAttributes AttributesToSkip { get; set; }
	public MatchType MatchType { get; set; }
	public MatchCasing MatchCasing { get; }
	public bool ReturnSpecialDirectories { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8AA685C Offset: 0x8AA685C VA: 0x8AA685C
	internal static EnumerationOptions get_Compatible() { }

	[CompilerGenerated]
	// RVA: 0x8AA68D8 Offset: 0x8AA68D8 VA: 0x8AA68D8
	private static EnumerationOptions get_CompatibleRecursive() { }

	[CompilerGenerated]
	// RVA: 0x8AA6954 Offset: 0x8AA6954 VA: 0x8AA6954
	internal static EnumerationOptions get_Default() { }

	// RVA: 0x8AA69D0 Offset: 0x8AA69D0 VA: 0x8AA69D0
	public void .ctor() { }

	// RVA: 0x8AA3AC8 Offset: 0x8AA3AC8 VA: 0x8AA3AC8
	internal static EnumerationOptions FromSearchOption(SearchOption searchOption) { }

	[CompilerGenerated]
	// RVA: 0x8AA6A04 Offset: 0x8AA6A04 VA: 0x8AA6A04
	public bool get_RecurseSubdirectories() { }

	[CompilerGenerated]
	// RVA: 0x8AA6A0C Offset: 0x8AA6A0C VA: 0x8AA6A0C
	public void set_RecurseSubdirectories(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8AA6A14 Offset: 0x8AA6A14 VA: 0x8AA6A14
	public bool get_IgnoreInaccessible() { }

	[CompilerGenerated]
	// RVA: 0x8AA6A1C Offset: 0x8AA6A1C VA: 0x8AA6A1C
	public void set_IgnoreInaccessible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8AA6A24 Offset: 0x8AA6A24 VA: 0x8AA6A24
	public FileAttributes get_AttributesToSkip() { }

	[CompilerGenerated]
	// RVA: 0x8AA6A2C Offset: 0x8AA6A2C VA: 0x8AA6A2C
	public void set_AttributesToSkip(FileAttributes value) { }

	[CompilerGenerated]
	// RVA: 0x8AA6A34 Offset: 0x8AA6A34 VA: 0x8AA6A34
	public MatchType get_MatchType() { }

	[CompilerGenerated]
	// RVA: 0x8AA6A3C Offset: 0x8AA6A3C VA: 0x8AA6A3C
	public void set_MatchType(MatchType value) { }

	[CompilerGenerated]
	// RVA: 0x8AA6A44 Offset: 0x8AA6A44 VA: 0x8AA6A44
	public MatchCasing get_MatchCasing() { }

	[CompilerGenerated]
	// RVA: 0x8AA6A4C Offset: 0x8AA6A4C VA: 0x8AA6A4C
	public bool get_ReturnSpecialDirectories() { }

	// RVA: 0x8AA6A54 Offset: 0x8AA6A54 VA: 0x8AA6A54
	private static void .cctor() { }
}

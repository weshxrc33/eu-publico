// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public abstract class StringComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string> // TypeDefIndex: 40066
{

	// Fields
	private static readonly CultureAwareComparer s_invariantCulture; // 0x0
	private static readonly CultureAwareComparer s_invariantCultureIgnoreCase; // 0x8
	private static readonly OrdinalCaseSensitiveComparer s_ordinal; // 0x10
	private static readonly OrdinalIgnoreCaseComparer s_ordinalIgnoreCase; // 0x18

	// Properties
	public static StringComparer InvariantCultureIgnoreCase { get; }
	public static StringComparer Ordinal { get; }
	public static StringComparer OrdinalIgnoreCase { get; }

	// Methods

	// RVA: 0x8B7FFC8 Offset: 0x8B7FFC8 VA: 0x8B7FFC8
	public static StringComparer get_InvariantCultureIgnoreCase() { }

	// RVA: 0x8B80044 Offset: 0x8B80044 VA: 0x8B80044
	public static StringComparer get_Ordinal() { }

	// RVA: 0x8B800C0 Offset: 0x8B800C0 VA: 0x8B800C0
	public static StringComparer get_OrdinalIgnoreCase() { }

	// RVA: 0x8B8013C Offset: 0x8B8013C VA: 0x8B8013C Slot: 4
	public int Compare(object x, object y) { }

	// RVA: 0x8B802F8 Offset: 0x8B802F8 VA: 0x8B802F8 Slot: 5
	public bool Equals(object x, object y) { }

	// RVA: 0x8B803D0 Offset: 0x8B803D0 VA: 0x8B803D0 Slot: 6
	public int GetHashCode(object obj) { }

	//  Slot: 10
	public abstract int Compare(string x, string y);

	//  Slot: 11
	public abstract bool Equals(string x, string y);

	//  Slot: 12
	public abstract int GetHashCode(string obj);

	// RVA: 0x8B804B4 Offset: 0x8B804B4 VA: 0x8B804B4
	protected void .ctor() { }

	// RVA: 0x8B804BC Offset: 0x8B804BC VA: 0x8B804BC
	private static void .cctor() { }
}

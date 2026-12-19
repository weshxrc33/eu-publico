// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexReplacement // TypeDefIndex: 43219
{

	// Fields
	private const int Specials = 4;
	public const int LeftPortion = -1;
	public const int RightPortion = -2;
	public const int LastGroup = -3;
	public const int WholeString = -4;
	private readonly List<string> _strings; // 0x10
	private readonly List<int> _rules; // 0x18
	[CompilerGenerated]
	private readonly string <Pattern>k__BackingField; // 0x20

	// Properties
	public string Pattern { get; }

	// Methods

	// RVA: 0x8CA7DE8 Offset: 0x8CA7DE8 VA: 0x8CA7DE8
	public void .ctor(string rep, RegexNode concat, Hashtable _caps) { }

	// RVA: 0x8CADE00 Offset: 0x8CADE00 VA: 0x8CADE00
	public static RegexReplacement GetOrCreate(WeakReference<RegexReplacement> replRef, string replacement, Hashtable caps, int capsize, Hashtable capnames, RegexOptions roptions) { }

	[CompilerGenerated]
	// RVA: 0x8CADF20 Offset: 0x8CADF20 VA: 0x8CADF20
	public string get_Pattern() { }

	// RVA: 0x8CADF28 Offset: 0x8CADF28 VA: 0x8CADF28
	private void ReplacementImpl(StringBuilder sb, Match match) { }

	// RVA: 0x8CAE0E0 Offset: 0x8CAE0E0 VA: 0x8CAE0E0
	private void ReplacementImplRTL(List<string> al, Match match) { }

	// RVA: 0x8CAE398 Offset: 0x8CAE398 VA: 0x8CAE398
	public string Replace(Regex regex, string input, int count, int startat) { }
}

// Dll : System.dll
// Namespace: System.Text.RegularExpressions
public class Regex : ISerializable // TypeDefIndex: 43203
{

	// Fields
	private const int CacheDictionarySwitchLimit = 10;
	private static int s_cacheSize; // 0x0
	private static readonly Dictionary<Regex.CachedCodeEntryKey, Regex.CachedCodeEntry> s_cache; // 0x8
	private static int s_cacheCount; // 0x10
	private static Regex.CachedCodeEntry s_cacheFirst; // 0x18
	private static Regex.CachedCodeEntry s_cacheLast; // 0x20
	private static readonly TimeSpan s_maximumMatchTimeout; // 0x28
	private const string DefaultMatchTimeout_ConfigKeyName = "REGEX_DEFAULT_MATCH_TIMEOUT";
	internal static readonly TimeSpan s_defaultMatchTimeout; // 0x30
	public static readonly TimeSpan InfiniteMatchTimeout; // 0x38
	protected internal TimeSpan internalMatchTimeout; // 0x10
	internal const int MaxOptionShift = 10;
	protected internal string pattern; // 0x18
	protected internal RegexOptions roptions; // 0x20
	protected internal RegexRunnerFactory factory; // 0x28
	protected internal Hashtable caps; // 0x30
	protected internal Hashtable capnames; // 0x38
	protected internal string[] capslist; // 0x40
	protected internal int capsize; // 0x48
	internal ExclusiveReference _runnerref; // 0x50
	internal WeakReference<RegexReplacement> _replref; // 0x58
	internal RegexCode _code; // 0x60
	internal bool _refsInitialized; // 0x68

	// Properties
	public bool RightToLeft { get; }

	// Methods

	// RVA: 0x8C91E90 Offset: 0x8C91E90 VA: 0x8C91E90
	private Regex.CachedCodeEntry GetCachedCode(Regex.CachedCodeEntryKey key, bool isToAdd) { }

	// RVA: 0x8C92058 Offset: 0x8C92058 VA: 0x8C92058
	private Regex.CachedCodeEntry GetCachedCodeEntryInternal(Regex.CachedCodeEntryKey key, bool isToAdd) { }

	// RVA: 0x8C9291C Offset: 0x8C9291C VA: 0x8C9291C
	private void FillCacheDictionary() { }

	// RVA: 0x8C92A34 Offset: 0x8C92A34 VA: 0x8C92A34
	private static bool TryGetCacheValue(Regex.CachedCodeEntryKey key, out Regex.CachedCodeEntry entry) { }

	// RVA: 0x8C92B5C Offset: 0x8C92B5C VA: 0x8C92B5C
	private static bool TryGetCacheValueSmall(Regex.CachedCodeEntryKey key, out Regex.CachedCodeEntry entry) { }

	// RVA: 0x8C925C4 Offset: 0x8C925C4 VA: 0x8C925C4
	private static Regex.CachedCodeEntry LookupCachedAndPromote(Regex.CachedCodeEntryKey key) { }

	// RVA: 0x8C92DA4 Offset: 0x8C92DA4 VA: 0x8C92DA4
	public static bool IsMatch(string input, string pattern) { }

	// RVA: 0x8C92F18 Offset: 0x8C92F18 VA: 0x8C92F18
	public static bool IsMatch(string input, string pattern, RegexOptions options) { }

	// RVA: 0x8C92E88 Offset: 0x8C92E88 VA: 0x8C92E88
	public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x8C9338C Offset: 0x8C9338C VA: 0x8C9338C
	public bool IsMatch(string input) { }

	// RVA: 0x8C93408 Offset: 0x8C93408 VA: 0x8C93408
	public bool IsMatch(string input, int startat) { }

	// RVA: 0x8C93490 Offset: 0x8C93490 VA: 0x8C93490
	public static Match Match(string input, string pattern) { }

	// RVA: 0x8C93604 Offset: 0x8C93604 VA: 0x8C93604
	public static Match Match(string input, string pattern, RegexOptions options) { }

	// RVA: 0x8C93574 Offset: 0x8C93574 VA: 0x8C93574
	public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x8C936EC Offset: 0x8C936EC VA: 0x8C936EC
	public Match Match(string input) { }

	// RVA: 0x8C9375C Offset: 0x8C9375C VA: 0x8C9375C
	public Match Match(string input, int startat) { }

	// RVA: 0x8C937D0 Offset: 0x8C937D0 VA: 0x8C937D0
	public static MatchCollection Matches(string input, string pattern) { }

	// RVA: 0x8C938B4 Offset: 0x8C938B4 VA: 0x8C938B4
	public static MatchCollection Matches(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x8C93944 Offset: 0x8C93944 VA: 0x8C93944
	public MatchCollection Matches(string input) { }

	// RVA: 0x8C939B4 Offset: 0x8C939B4 VA: 0x8C939B4
	public MatchCollection Matches(string input, int startat) { }

	// RVA: 0x8C93A88 Offset: 0x8C93A88 VA: 0x8C93A88
	public static string Replace(string input, string pattern, string replacement) { }

	// RVA: 0x8C93B74 Offset: 0x8C93B74 VA: 0x8C93B74
	public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x8C93C14 Offset: 0x8C93C14 VA: 0x8C93C14
	public string Replace(string input, string replacement) { }

	// RVA: 0x8C93D68 Offset: 0x8C93D68 VA: 0x8C93D68
	public string Replace(string input, string replacement, int count) { }

	// RVA: 0x8C93C8C Offset: 0x8C93C8C VA: 0x8C93C8C
	public string Replace(string input, string replacement, int count, int startat) { }

	// RVA: 0x8C93DD8 Offset: 0x8C93DD8 VA: 0x8C93DD8
	public static string Replace(string input, string pattern, MatchEvaluator evaluator) { }

	// RVA: 0x8C93F64 Offset: 0x8C93F64 VA: 0x8C93F64
	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options) { }

	// RVA: 0x8C93EC4 Offset: 0x8C93EC4 VA: 0x8C93EC4
	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x8C9405C Offset: 0x8C9405C VA: 0x8C9405C
	public string Replace(string input, MatchEvaluator evaluator) { }

	// RVA: 0x8C940D4 Offset: 0x8C940D4 VA: 0x8C940D4
	public string Replace(string input, MatchEvaluator evaluator, int count, int startat) { }

	// RVA: 0x8C941A8 Offset: 0x8C941A8 VA: 0x8C941A8
	private static string Replace(MatchEvaluator evaluator, Regex regex, string input, int count, int startat) { }

	// RVA: 0x8C946AC Offset: 0x8C946AC VA: 0x8C946AC
	public string[] Split(string input) { }

	// RVA: 0x8C94724 Offset: 0x8C94724 VA: 0x8C94724
	public string[] Split(string input, int count, int startat) { }

	// RVA: 0x8C947F0 Offset: 0x8C947F0 VA: 0x8C947F0
	private static string[] Split(Regex regex, string input, int count, int startat) { }

	// RVA: 0x8C94F8C Offset: 0x8C94F8C VA: 0x8C94F8C
	private static void .cctor() { }

	// RVA: 0x8C95350 Offset: 0x8C95350 VA: 0x8C95350
	protected internal static void ValidateMatchTimeout(TimeSpan matchTimeout) { }

	// RVA: 0x8C950DC Offset: 0x8C950DC VA: 0x8C950DC
	private static TimeSpan InitDefaultMatchTimeout() { }

	// RVA: 0x8C9550C Offset: 0x8C9550C VA: 0x8C9550C
	public void .ctor(string pattern) { }

	// RVA: 0x8C95588 Offset: 0x8C95588 VA: 0x8C95588
	public void .ctor(string pattern, RegexOptions options) { }

	// RVA: 0x8C95610 Offset: 0x8C95610 VA: 0x8C95610 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo si, StreamingContext context) { }

	// RVA: 0x8C93000 Offset: 0x8C93000 VA: 0x8C93000
	private void .ctor(string pattern, RegexOptions options, TimeSpan matchTimeout, bool addToCache) { }

	// RVA: 0x8C958F8 Offset: 0x8C958F8 VA: 0x8C958F8
	public static string Unescape(string str) { }

	// RVA: 0x8C946A0 Offset: 0x8C946A0 VA: 0x8C946A0
	public bool get_RightToLeft() { }

	// RVA: 0x8C959B4 Offset: 0x8C959B4 VA: 0x8C959B4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8C8EED0 Offset: 0x8C8EED0 VA: 0x8C8EED0
	public string GroupNameFromNumber(int i) { }

	// RVA: 0x8C8EA28 Offset: 0x8C8EA28 VA: 0x8C8EA28
	public int GroupNumberFromName(string name) { }

	// RVA: 0x8C957E0 Offset: 0x8C957E0 VA: 0x8C957E0
	protected void InitializeReferences() { }

	// RVA: 0x8C8FF88 Offset: 0x8C8FF88 VA: 0x8C8FF88
	internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat) { }

	// RVA: 0x8C933FC Offset: 0x8C933FC VA: 0x8C933FC
	protected internal bool UseOptionR() { }

	// RVA: 0x8C959BC Offset: 0x8C959BC VA: 0x8C959BC
	internal bool UseOptionInvariant() { }
}

// Dll : System.dll
// Namespace: 
[IsReadOnly]
internal struct CachedCodeEntryKey : IEquatable<Regex.CachedCodeEntryKey> // TypeDefIndex: 43201
{

	// Fields
	private readonly RegexOptions _options; // 0x0
	private readonly string _cultureKey; // 0x8
	private readonly string _pattern; // 0x10

	// Methods

	// RVA: 0x8C95650 Offset: 0x8C95650 VA: 0x8C95650
	public void .ctor(RegexOptions options, string cultureKey, string pattern) { }

	// RVA: 0x8C95B34 Offset: 0x8C95B34 VA: 0x8C95B34 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8C95C08 Offset: 0x8C95C08 VA: 0x8C95C08 Slot: 4
	public bool Equals(Regex.CachedCodeEntryKey other) { }

	// RVA: 0x8C91FE4 Offset: 0x8C91FE4 VA: 0x8C91FE4
	public static bool op_Equality(Regex.CachedCodeEntryKey left, Regex.CachedCodeEntryKey right) { }

	// RVA: 0x8C95CF0 Offset: 0x8C95CF0 VA: 0x8C95CF0 Slot: 2
	public override int GetHashCode() { }
}

// Dll : System.dll
// Namespace: 
internal sealed class CachedCodeEntry // TypeDefIndex: 43202
{

	// Fields
	public Regex.CachedCodeEntry Next; // 0x10
	public Regex.CachedCodeEntry Previous; // 0x18
	public readonly Regex.CachedCodeEntryKey Key; // 0x20
	public RegexCode Code; // 0x38
	public readonly Hashtable Caps; // 0x40
	public readonly Hashtable Capnames; // 0x48
	public readonly string[] Capslist; // 0x50
	public readonly int Capsize; // 0x58
	public readonly ExclusiveReference Runnerref; // 0x60
	public readonly WeakReference<RegexReplacement> ReplRef; // 0x68

	// Methods

	// RVA: 0x8C9283C Offset: 0x8C9283C VA: 0x8C9283C
	public void .ctor(Regex.CachedCodeEntryKey key, Hashtable capnames, string[] capslist, RegexCode code, Hashtable caps, int capsize, ExclusiveReference runner, WeakReference<RegexReplacement> replref) { }
}

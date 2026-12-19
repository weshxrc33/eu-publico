// Dll : mscorlib.dll
// Namespace: Mono.Security
internal class Uri // TypeDefIndex: 39883
{

	// Fields
	private bool isUnixFilePath; // 0x10
	private string source; // 0x18
	private string scheme; // 0x20
	private string host; // 0x28
	private int port; // 0x30
	private string path; // 0x38
	private string query; // 0x40
	private string fragment; // 0x48
	private string userinfo; // 0x50
	private bool isUnc; // 0x58
	private bool isOpaquePart; // 0x59
	private bool userEscaped; // 0x5A
	private string cachedToString; // 0x60
	private string cachedLocalPath; // 0x68
	private int cachedHashCode; // 0x70
	private bool reduce; // 0x74
	private static readonly string hexUpperChars; // 0x0
	public static readonly string SchemeDelimiter; // 0x8
	public static readonly string UriSchemeFile; // 0x10
	public static readonly string UriSchemeFtp; // 0x18
	public static readonly string UriSchemeGopher; // 0x20
	public static readonly string UriSchemeHttp; // 0x28
	public static readonly string UriSchemeHttps; // 0x30
	public static readonly string UriSchemeMailto; // 0x38
	public static readonly string UriSchemeNews; // 0x40
	public static readonly string UriSchemeNntp; // 0x48
	private static Uri.UriScheme[] schemes; // 0x50

	// Properties
	public string AbsolutePath { get; }
	public bool IsFile { get; }
	public bool IsUnc { get; }
	public string LocalPath { get; }

	// Methods

	// RVA: 0x898C3F4 Offset: 0x898C3F4 VA: 0x898C3F4
	public void .ctor(string uriString) { }

	// RVA: 0x898C3FC Offset: 0x898C3FC VA: 0x898C3FC
	public void .ctor(string uriString, bool dontEscape) { }

	// RVA: 0x898C628 Offset: 0x898C628 VA: 0x898C628
	public string get_AbsolutePath() { }

	// RVA: 0x898C630 Offset: 0x898C630 VA: 0x898C630
	public bool get_IsFile() { }

	// RVA: 0x898C6A4 Offset: 0x898C6A4 VA: 0x898C6A4
	public bool get_IsUnc() { }

	// RVA: 0x898C6AC Offset: 0x898C6AC VA: 0x898C6AC
	public string get_LocalPath() { }

	// RVA: 0x898CA08 Offset: 0x898CA08 VA: 0x898CA08 Slot: 0
	public override bool Equals(object comparant) { }

	// RVA: 0x898CC28 Offset: 0x898CC28 VA: 0x898CC28 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x898CD4C Offset: 0x898CD4C VA: 0x898CD4C
	public string GetLeftPart(UriPartial part) { }

	// RVA: 0x898D488 Offset: 0x898D488 VA: 0x898D488
	public static int FromHex(char digit) { }

	// RVA: 0x898D524 Offset: 0x898D524 VA: 0x898D524
	public static string HexEscape(char character) { }

	// RVA: 0x898D684 Offset: 0x898D684 VA: 0x898D684
	public static char HexUnescape(string pattern, ref int index) { }

	// RVA: 0x898DAC4 Offset: 0x898DAC4 VA: 0x898DAC4
	public static bool IsHexDigit(char digit) { }

	// RVA: 0x898DAF0 Offset: 0x898DAF0 VA: 0x898DAF0
	public static bool IsHexEncoding(string pattern, int index) { }

	// RVA: 0x898DC58 Offset: 0x898DC58 VA: 0x898DC58 Slot: 3
	public override string ToString() { }

	// RVA: 0x898DFF8 Offset: 0x898DFF8 VA: 0x898DFF8
	protected static string EscapeString(string str) { }

	// RVA: 0x898E064 Offset: 0x898E064 VA: 0x898E064
	internal static string EscapeString(string str, bool escapeReserved, bool escapeHex, bool escapeBrackets) { }

	// RVA: 0x898C51C Offset: 0x898C51C VA: 0x898C51C
	protected void Parse() { }

	// RVA: 0x898CA00 Offset: 0x898CA00 VA: 0x898CA00
	protected string Unescape(string str) { }

	// RVA: 0x898DD5C Offset: 0x898DD5C VA: 0x898DD5C
	internal string Unescape(string str, bool excludeSharp) { }

	// RVA: 0x898F1DC Offset: 0x898F1DC VA: 0x898F1DC
	private void ParseAsWindowsUNC(string uriString) { }

	// RVA: 0x898F3EC Offset: 0x898F3EC VA: 0x898F3EC
	private void ParseAsWindowsAbsoluteFilePath(string uriString) { }

	// RVA: 0x898F5A4 Offset: 0x898F5A4 VA: 0x898F5A4
	private void ParseAsUnixAbsoluteFilePath(string uriString) { }

	// RVA: 0x898E448 Offset: 0x898E448 VA: 0x898E448
	private void Parse(string uriString) { }

	// RVA: 0x898FA1C Offset: 0x898FA1C VA: 0x898FA1C
	private static string Reduce(string path) { }

	// RVA: 0x898FFBC Offset: 0x898FFBC VA: 0x898FFBC
	internal static string GetSchemeDelimiter(string scheme) { }

	// RVA: 0x898D360 Offset: 0x898D360 VA: 0x898D360
	internal static int GetDefaultPort(string scheme) { }

	// RVA: 0x898D2C4 Offset: 0x898D2C4 VA: 0x898D2C4
	private string GetOpaqueWiseSchemeDelimiter() { }

	// RVA: 0x898F76C Offset: 0x898F76C VA: 0x898F76C
	private static bool IsPredefinedScheme(string scheme) { }

	// RVA: 0x89900F4 Offset: 0x89900F4 VA: 0x89900F4
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct UriScheme // TypeDefIndex: 39882
{

	// Fields
	public string scheme; // 0x0
	public string delimiter; // 0x8
	public int defaultPort; // 0x10

	// Methods

	// RVA: 0x8990914 Offset: 0x8990914 VA: 0x8990914
	public void .ctor(string s, string d, int p) { }
}

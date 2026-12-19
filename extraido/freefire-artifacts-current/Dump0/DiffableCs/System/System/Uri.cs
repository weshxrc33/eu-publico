// Dll : System.dll
// Namespace: System
[TypeConverter]
[Serializable]
public class Uri : ISerializable // TypeDefIndex: 43165
{

	// Fields
	public static readonly string UriSchemeFile; // 0x0
	public static readonly string UriSchemeFtp; // 0x8
	public static readonly string UriSchemeGopher; // 0x10
	public static readonly string UriSchemeHttp; // 0x18
	public static readonly string UriSchemeHttps; // 0x20
	internal static readonly string UriSchemeWs; // 0x28
	internal static readonly string UriSchemeWss; // 0x30
	public static readonly string UriSchemeMailto; // 0x38
	public static readonly string UriSchemeNews; // 0x40
	public static readonly string UriSchemeNntp; // 0x48
	public static readonly string UriSchemeNetTcp; // 0x50
	public static readonly string UriSchemeNetPipe; // 0x58
	public static readonly string SchemeDelimiter; // 0x60
	private const int c_Max16BitUtf8SequenceLength = 12;
	internal const int c_MaxUriBufferSize = 65520;
	private const int c_MaxUriSchemeName = 1024;
	private string m_String; // 0x10
	private string m_originalUnicodeString; // 0x18
	private UriParser m_Syntax; // 0x20
	private string m_DnsSafeHost; // 0x28
	private Uri.Flags m_Flags; // 0x30
	private Uri.UriInfo m_Info; // 0x38
	private bool m_iriParsing; // 0x40
	private static bool s_ConfigInitialized; // 0x68
	private static bool s_ConfigInitializing; // 0x69
	private static UriIdnScope s_IdnScope; // 0x6C
	private static bool s_IriParsing; // 0x70
	private static bool useDotNetRelativeOrAbsolute; // 0x71
	private const UriKind DotNetRelativeOrAbsolute = 300;
	internal static readonly bool IsWindowsFileSystem; // 0x72
	private static object s_initLock; // 0x78
	private const UriFormat V1ToStringUnescape = 32767;
	internal const char c_DummyChar = '￿';
	internal const char c_EOL = '￾';
	internal static readonly char[] HexLowerChars; // 0x80
	private static readonly char[] _WSchars; // 0x88

	// Properties
	private bool IsImplicitFile { get; }
	private bool IsUncOrDosPath { get; }
	private bool IsDosPath { get; }
	private bool IsUncPath { get; }
	private Uri.Flags HostType { get; }
	private UriParser Syntax { get; }
	private bool IsNotAbsoluteUri { get; }
	private bool AllowIdn { get; }
	internal bool UserDrivenParsing { get; }
	private ushort SecuredPathIndex { get; }
	public string AbsolutePath { get; }
	private string PrivateAbsolutePath { get; }
	public string AbsoluteUri { get; }
	public UriHostNameType HostNameType { get; }
	public bool IsDefaultPort { get; }
	public bool IsFile { get; }
	public bool IsLoopback { get; }
	public string PathAndQuery { get; }
	public bool IsUnc { get; }
	public string Host { get; }
	private static object InitializeLock { get; }
	public int Port { get; }
	public string Query { get; }
	public string Fragment { get; }
	public string Scheme { get; }
	private bool OriginalStringSwitched { get; }
	public string OriginalString { get; }
	public string DnsSafeHost { get; }
	public string IdnHost { get; }
	public bool IsAbsoluteUri { get; }
	public bool UserEscaped { get; }
	public string UserInfo { get; }
	internal bool HasAuthority { get; }

	// Methods

	// RVA: 0x8C6F050 Offset: 0x8C6F050 VA: 0x8C6F050
	private bool get_IsImplicitFile() { }

	// RVA: 0x8C6F05C Offset: 0x8C6F05C VA: 0x8C6F05C
	private bool get_IsUncOrDosPath() { }

	// RVA: 0x8C6F06C Offset: 0x8C6F06C VA: 0x8C6F06C
	private bool get_IsDosPath() { }

	// RVA: 0x8C6F078 Offset: 0x8C6F078 VA: 0x8C6F078
	private bool get_IsUncPath() { }

	// RVA: 0x8C6F084 Offset: 0x8C6F084 VA: 0x8C6F084
	private Uri.Flags get_HostType() { }

	// RVA: 0x8C6F090 Offset: 0x8C6F090 VA: 0x8C6F090
	private UriParser get_Syntax() { }

	// RVA: 0x8C6F098 Offset: 0x8C6F098 VA: 0x8C6F098
	private bool get_IsNotAbsoluteUri() { }

	// RVA: 0x8C6F0A8 Offset: 0x8C6F0A8 VA: 0x8C6F0A8
	internal static bool IriParsingStatic(UriParser syntax) { }

	// RVA: 0x8C6F180 Offset: 0x8C6F180 VA: 0x8C6F180
	private bool get_AllowIdn() { }

	// RVA: 0x8C6F29C Offset: 0x8C6F29C VA: 0x8C6F29C
	private bool AllowIdnStatic(UriParser syntax, Uri.Flags flags) { }

	// RVA: 0x8C6F3C0 Offset: 0x8C6F3C0 VA: 0x8C6F3C0
	private bool IsIntranet(string schemeHost) { }

	// RVA: 0x8C6F3C8 Offset: 0x8C6F3C8 VA: 0x8C6F3C8
	internal bool get_UserDrivenParsing() { }

	// RVA: 0x8C6F3D4 Offset: 0x8C6F3D4 VA: 0x8C6F3D4
	private void SetUserDrivenParsing() { }

	// RVA: 0x8C6F3E8 Offset: 0x8C6F3E8 VA: 0x8C6F3E8
	private ushort get_SecuredPathIndex() { }

	// RVA: 0x8C6F28C Offset: 0x8C6F28C VA: 0x8C6F28C
	private bool NotAny(Uri.Flags flags) { }

	// RVA: 0x8C6F448 Offset: 0x8C6F448 VA: 0x8C6F448
	private bool InFact(Uri.Flags flags) { }

	// RVA: 0x8C6F3B4 Offset: 0x8C6F3B4 VA: 0x8C6F3B4
	private static bool StaticNotAny(Uri.Flags allFlags, Uri.Flags checkFlags) { }

	// RVA: 0x8C6F458 Offset: 0x8C6F458 VA: 0x8C6F458
	private static bool StaticInFact(Uri.Flags allFlags, Uri.Flags checkFlags) { }

	// RVA: 0x8C6F464 Offset: 0x8C6F464 VA: 0x8C6F464
	private Uri.UriInfo EnsureUriInfo() { }

	// RVA: 0x8C6FAD4 Offset: 0x8C6FAD4 VA: 0x8C6FAD4
	private void EnsureParseRemaining() { }

	// RVA: 0x8C70988 Offset: 0x8C70988 VA: 0x8C70988
	private void EnsureHostString(bool allowDnsOptimization) { }

	// RVA: 0x8C70E30 Offset: 0x8C70E30 VA: 0x8C70E30
	public void .ctor(string uriString) { }

	// RVA: 0x8C71080 Offset: 0x8C71080 VA: 0x8C71080
	public void .ctor(string uriString, UriKind uriKind) { }

	// RVA: 0x8C71110 Offset: 0x8C71110 VA: 0x8C71110
	public void .ctor(Uri baseUri, string relativeUri) { }

	// RVA: 0x8C71200 Offset: 0x8C71200 VA: 0x8C71200
	private void CreateUri(Uri baseUri, string relativeUri, bool dontEscape) { }

	// RVA: 0x8C71B2C Offset: 0x8C71B2C VA: 0x8C71B2C
	public void .ctor(Uri baseUri, Uri relativeUri) { }

	// RVA: 0x8C71D70 Offset: 0x8C71D70 VA: 0x8C71D70
	private static ParsingError GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result) { }

	// RVA: 0x8C72D1C Offset: 0x8C72D1C VA: 0x8C72D1C
	private static UriFormatException GetException(ParsingError err) { }

	// RVA: 0x8C72EEC Offset: 0x8C72EEC VA: 0x8C72EEC
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x8C7300C Offset: 0x8C7300C VA: 0x8C7300C Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x8C73010 Offset: 0x8C73010 VA: 0x8C73010
	protected void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x8C7316C Offset: 0x8C7316C VA: 0x8C7316C
	public string get_AbsolutePath() { }

	// RVA: 0x8C73228 Offset: 0x8C73228 VA: 0x8C73228
	private string get_PrivateAbsolutePath() { }

	// RVA: 0x8C73324 Offset: 0x8C73324 VA: 0x8C73324
	public string get_AbsoluteUri() { }

	// RVA: 0x8C73460 Offset: 0x8C73460 VA: 0x8C73460
	public UriHostNameType get_HostNameType() { }

	// RVA: 0x8C735B0 Offset: 0x8C735B0 VA: 0x8C735B0
	public bool get_IsDefaultPort() { }

	// RVA: 0x8C7368C Offset: 0x8C7368C VA: 0x8C7368C
	public bool get_IsFile() { }

	// RVA: 0x8C73750 Offset: 0x8C73750 VA: 0x8C73750
	public bool get_IsLoopback() { }

	// RVA: 0x8C7380C Offset: 0x8C7380C VA: 0x8C7380C
	public string get_PathAndQuery() { }

	// RVA: 0x8C738D0 Offset: 0x8C738D0 VA: 0x8C738D0
	public bool get_IsUnc() { }

	// RVA: 0x8C73940 Offset: 0x8C73940 VA: 0x8C73940
	public string get_Host() { }

	// RVA: 0x8C739B0 Offset: 0x8C739B0 VA: 0x8C739B0
	private static bool StaticIsFile(UriParser syntax) { }

	// RVA: 0x8C739CC Offset: 0x8C739CC VA: 0x8C739CC
	private static object get_InitializeLock() { }

	// RVA: 0x8C73AD0 Offset: 0x8C73AD0 VA: 0x8C73AD0
	private static void InitializeUriConfig() { }

	// RVA: 0x8C73CB0 Offset: 0x8C73CB0 VA: 0x8C73CB0
	public int get_Port() { }

	// RVA: 0x8C73DA8 Offset: 0x8C73DA8 VA: 0x8C73DA8
	public string get_Query() { }

	// RVA: 0x8C73EE8 Offset: 0x8C73EE8 VA: 0x8C73EE8
	public string get_Fragment() { }

	// RVA: 0x8C74028 Offset: 0x8C74028 VA: 0x8C74028
	public string get_Scheme() { }

	// RVA: 0x8C74094 Offset: 0x8C74094 VA: 0x8C74094
	private bool get_OriginalStringSwitched() { }

	// RVA: 0x8C72148 Offset: 0x8C72148 VA: 0x8C72148
	public string get_OriginalString() { }

	// RVA: 0x8C740F4 Offset: 0x8C740F4 VA: 0x8C740F4
	public string get_DnsSafeHost() { }

	// RVA: 0x8C7439C Offset: 0x8C7439C VA: 0x8C7439C
	public string get_IdnHost() { }

	// RVA: 0x8C711F0 Offset: 0x8C711F0 VA: 0x8C711F0
	public bool get_IsAbsoluteUri() { }

	// RVA: 0x8C743DC Offset: 0x8C743DC VA: 0x8C743DC
	public bool get_UserEscaped() { }

	// RVA: 0x8C743E8 Offset: 0x8C743E8 VA: 0x8C743E8
	public string get_UserInfo() { }

	// RVA: 0x8C74458 Offset: 0x8C74458 VA: 0x8C74458
	public string GetLeftPart(UriPartial part) { }

	// RVA: 0x8C74610 Offset: 0x8C74610 VA: 0x8C74610
	internal static bool IsGenDelim(char ch) { }

	// RVA: 0x8C74634 Offset: 0x8C74634 VA: 0x8C74634
	public static bool CheckSchemeName(string schemeName) { }

	// RVA: 0x8C7489C Offset: 0x8C7489C VA: 0x8C7489C
	public static bool IsHexDigit(char character) { }

	// RVA: 0x8C748C8 Offset: 0x8C748C8 VA: 0x8C748C8
	public static int FromHex(char digit) { }

	// RVA: 0x8C7495C Offset: 0x8C7495C VA: 0x8C7495C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8C74C18 Offset: 0x8C74C18 VA: 0x8C74C18 Slot: 3
	public override string ToString() { }

	// RVA: 0x8C74F98 Offset: 0x8C74F98 VA: 0x8C74F98
	public static bool op_Equality(Uri uri1, Uri uri2) { }

	// RVA: 0x8C71960 Offset: 0x8C71960 VA: 0x8C71960
	public static bool op_Inequality(Uri uri1, Uri uri2) { }

	// RVA: 0x8C74FF4 Offset: 0x8C74FF4 VA: 0x8C74FF4 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x8C75768 Offset: 0x8C75768 VA: 0x8C75768
	internal static string InternalEscapeString(string rawString) { }

	// RVA: 0x8C75858 Offset: 0x8C75858 VA: 0x8C75858
	private static ParsingError ParseScheme(string uriString, ref Uri.Flags flags, ref UriParser syntax) { }

	// RVA: 0x8C75F08 Offset: 0x8C75F08 VA: 0x8C75F08
	internal UriFormatException ParseMinimal() { }

	// RVA: 0x8C75F9C Offset: 0x8C75F9C VA: 0x8C75F9C
	private ParsingError PrivateParseMinimal() { }

	// RVA: 0x8C77670 Offset: 0x8C77670 VA: 0x8C77670
	private void PrivateParseMinimalIri(string newHost, ushort idx) { }

	// RVA: 0x8C6F494 Offset: 0x8C6F494 VA: 0x8C6F494
	private void CreateUriInfo(Uri.Flags cF) { }

	// RVA: 0x8C709E8 Offset: 0x8C709E8 VA: 0x8C709E8
	private void CreateHostString() { }

	// RVA: 0x8C77BB0 Offset: 0x8C77BB0 VA: 0x8C77BB0
	private static string CreateHostStringHelper(string str, ushort idx, ushort end, ref Uri.Flags flags, ref string scopeId) { }

	// RVA: 0x8C77770 Offset: 0x8C77770 VA: 0x8C77770
	private void GetHostViaCustomSyntax() { }

	// RVA: 0x8C73168 Offset: 0x8C73168 VA: 0x8C73168
	internal string GetParts(UriComponents uriParts, UriFormat formatAs) { }

	// RVA: 0x8C783E0 Offset: 0x8C783E0 VA: 0x8C783E0
	private string GetEscapedParts(UriComponents uriParts) { }

	// RVA: 0x8C79930 Offset: 0x8C79930 VA: 0x8C79930
	private string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs) { }

	// RVA: 0x8C78BE0 Offset: 0x8C78BE0 VA: 0x8C78BE0
	private string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs) { }

	// RVA: 0x8C784E0 Offset: 0x8C784E0 VA: 0x8C784E0
	private string GetUriPartsFromUserString(UriComponents uriParts) { }

	// RVA: 0x8C6FAE4 Offset: 0x8C6FAE4 VA: 0x8C6FAE4
	private void ParseRemaining() { }

	// RVA: 0x8C75968 Offset: 0x8C75968 VA: 0x8C75968
	private static ushort ParseSchemeCheckImplicitFile(char* uriString, ushort length, ref ParsingError err, ref Uri.Flags flags, ref UriParser syntax) { }

	// RVA: 0x8C7A3A8 Offset: 0x8C7A3A8 VA: 0x8C7A3A8
	private static bool CheckKnownSchemes(long* lptr, ushort nChars, ref UriParser syntax) { }

	// RVA: 0x8C71FE8 Offset: 0x8C71FE8 VA: 0x8C71FE8
	private static ParsingError CheckSchemeSyntax(char* ptr, ushort length, ref UriParser syntax) { }

	// RVA: 0x8C76688 Offset: 0x8C76688 VA: 0x8C76688
	private ushort CheckAuthorityHelper(char* pString, ushort idx, ushort length, ref ParsingError err, ref Uri.Flags flags, UriParser syntax, ref string newHost) { }

	// RVA: 0x8C7A8CC Offset: 0x8C7A8CC VA: 0x8C7A8CC
	private void CheckAuthorityHelperHandleDnsIri(char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, UriParser syntax, string userInfoString, ref Uri.Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err) { }

	// RVA: 0x8C7ACE8 Offset: 0x8C7ACE8 VA: 0x8C7ACE8
	private void CheckAuthorityHelperHandleAnyHostIri(char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, UriParser syntax, ref Uri.Flags flags, ref string newHost, ref ParsingError err) { }

	// RVA: 0x8C7A240 Offset: 0x8C7A240 VA: 0x8C7A240
	private void FindEndOfComponent(string input, ref ushort idx, ushort end, char delim) { }

	// RVA: 0x8C7B204 Offset: 0x8C7B204 VA: 0x8C7B204
	private void FindEndOfComponent(char* str, ref ushort idx, ushort end, char delim) { }

	// RVA: 0x8C77DF8 Offset: 0x8C77DF8 VA: 0x8C77DF8
	private Uri.Check CheckCanonical(char* str, ref ushort idx, ushort end, char delim) { }

	// RVA: 0x8C79A2C Offset: 0x8C79A2C VA: 0x8C79A2C
	private char[] GetCanonicalPath(char[] dest, ref int pos, UriFormat formatAs) { }

	// RVA: 0x8C7B2B0 Offset: 0x8C7B2B0 VA: 0x8C7B2B0
	private static void UnescapeOnly(char* pch, int start, ref int end, char ch1, char ch2, char ch3) { }

	// RVA: 0x8C7B4A8 Offset: 0x8C7B4A8 VA: 0x8C7B4A8
	private static char[] Compress(char[] dest, ushort start, ref int destLength, UriParser syntax) { }

	// RVA: 0x8C74B30 Offset: 0x8C74B30 VA: 0x8C74B30
	internal static int CalculateCaseInsensitiveHashCode(string text) { }

	// RVA: 0x8C721B0 Offset: 0x8C721B0 VA: 0x8C721B0
	private static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat) { }

	// RVA: 0x8C7BA14 Offset: 0x8C7BA14 VA: 0x8C7BA14
	internal bool get_HasAuthority() { }

	// RVA: 0x8C7666C Offset: 0x8C7666C VA: 0x8C7666C
	private static bool IsLWS(char ch) { }

	// RVA: 0x8C74814 Offset: 0x8C74814 VA: 0x8C74814
	private static bool IsAsciiLetter(char character) { }

	// RVA: 0x8C74828 Offset: 0x8C74828 VA: 0x8C74828
	internal static bool IsAsciiLetterOrDigit(char character) { }

	// RVA: 0x8C7BA20 Offset: 0x8C7BA20 VA: 0x8C7BA20
	internal static bool IsBidiControlCharacter(char ch) { }

	// RVA: 0x8C7B010 Offset: 0x8C7B010 VA: 0x8C7B010
	internal static string StripBidiControlCharacter(char* strToClean, int start, int length) { }

	// RVA: 0x8C70EB4 Offset: 0x8C70EB4 VA: 0x8C70EB4
	private void CreateThis(string uri, bool dontEscape, UriKind uriKind) { }

	// RVA: 0x8C7BA44 Offset: 0x8C7BA44 VA: 0x8C7BA44
	private void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e) { }

	// RVA: 0x8C7C144 Offset: 0x8C7C144 VA: 0x8C7C144
	private bool CheckForConfigLoad(string data) { }

	// RVA: 0x8C7C234 Offset: 0x8C7C234 VA: 0x8C7C234
	private bool CheckForUnicode(string data) { }

	// RVA: 0x8C7C370 Offset: 0x8C7C370 VA: 0x8C7C370
	private bool CheckForEscapedUnreserved(string data) { }

	// RVA: 0x8C7566C Offset: 0x8C7566C VA: 0x8C7566C
	public static bool TryCreate(string uriString, UriKind uriKind, out Uri result) { }

	// RVA: 0x8C78204 Offset: 0x8C78204 VA: 0x8C78204
	public string GetComponents(UriComponents components, UriFormat format) { }

	// RVA: 0x8C7CAC4 Offset: 0x8C7CAC4 VA: 0x8C7CAC4
	public static string UnescapeDataString(string stringToUnescape) { }

	// RVA: 0x8C7CC88 Offset: 0x8C7CC88 VA: 0x8C7CC88
	public static string EscapeUriString(string stringToEscape) { }

	// RVA: 0x8C7CDC4 Offset: 0x8C7CDC4 VA: 0x8C7CDC4
	public static string EscapeDataString(string stringToEscape) { }

	// RVA: 0x8C7A350 Offset: 0x8C7A350 VA: 0x8C7A350
	internal string EscapeUnescapeIri(string input, int start, int end, UriComponents component) { }

	// RVA: 0x8C7CF00 Offset: 0x8C7CF00 VA: 0x8C7CF00
	private void .ctor(Uri.Flags flags, UriParser uriParser, string uri) { }

	// RVA: 0x8C7C584 Offset: 0x8C7C584 VA: 0x8C7C584
	internal static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e) { }

	// RVA: 0x8C713B0 Offset: 0x8C713B0 VA: 0x8C713B0
	internal static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped, out UriFormatException e) { }

	// RVA: 0x8C7C84C Offset: 0x8C7C84C VA: 0x8C7C84C
	private string GetRelativeSerializationString(UriFormat format) { }

	// RVA: 0x8C74D20 Offset: 0x8C74D20 VA: 0x8C74D20
	internal string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat) { }

	// RVA: 0x8C719BC Offset: 0x8C719BC VA: 0x8C719BC
	private void CreateThisFromUri(Uri otherUri) { }

	// RVA: 0x8C7CF58 Offset: 0x8C7CF58 VA: 0x8C7CF58
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
[Flags]
private enum Flags // TypeDefIndex: 43160
{

	// Fields
	public ulong value__; // 0x0
	public const Uri.Flags Zero = 0;
	public const Uri.Flags SchemeNotCanonical = 1;
	public const Uri.Flags UserNotCanonical = 2;
	public const Uri.Flags HostNotCanonical = 4;
	public const Uri.Flags PortNotCanonical = 8;
	public const Uri.Flags PathNotCanonical = 16;
	public const Uri.Flags QueryNotCanonical = 32;
	public const Uri.Flags FragmentNotCanonical = 64;
	public const Uri.Flags CannotDisplayCanonical = 127;
	public const Uri.Flags E_UserNotCanonical = 128;
	public const Uri.Flags E_HostNotCanonical = 256;
	public const Uri.Flags E_PortNotCanonical = 512;
	public const Uri.Flags E_PathNotCanonical = 1024;
	public const Uri.Flags E_QueryNotCanonical = 2048;
	public const Uri.Flags E_FragmentNotCanonical = 4096;
	public const Uri.Flags E_CannotDisplayCanonical = 8064;
	public const Uri.Flags ShouldBeCompressed = 8192;
	public const Uri.Flags FirstSlashAbsent = 16384;
	public const Uri.Flags BackslashInPath = 32768;
	public const Uri.Flags IndexMask = 65535;
	public const Uri.Flags HostTypeMask = 458752;
	public const Uri.Flags HostNotParsed = 0;
	public const Uri.Flags IPv6HostType = 65536;
	public const Uri.Flags IPv4HostType = 131072;
	public const Uri.Flags DnsHostType = 196608;
	public const Uri.Flags UncHostType = 262144;
	public const Uri.Flags BasicHostType = 327680;
	public const Uri.Flags UnusedHostType = 393216;
	public const Uri.Flags UnknownHostType = 458752;
	public const Uri.Flags UserEscaped = 524288;
	public const Uri.Flags AuthorityFound = 1048576;
	public const Uri.Flags HasUserInfo = 2097152;
	public const Uri.Flags LoopbackHost = 4194304;
	public const Uri.Flags NotDefaultPort = 8388608;
	public const Uri.Flags UserDrivenParsing = 16777216;
	public const Uri.Flags CanonicalDnsHost = 33554432;
	public const Uri.Flags ErrorOrParsingRecursion = 67108864;
	public const Uri.Flags DosPath = 134217728;
	public const Uri.Flags UncPath = 268435456;
	public const Uri.Flags ImplicitFile = 536870912;
	public const Uri.Flags MinimalUriInfoSet = 1073741824;
	public const Uri.Flags AllUriInfoSet = 2147483648;
	public const Uri.Flags IdnHost = 4294967296;
	public const Uri.Flags HasUnicode = 8589934592;
	public const Uri.Flags HostUnicodeNormalized = 17179869184;
	public const Uri.Flags RestUnicodeNormalized = 34359738368;
	public const Uri.Flags UnicodeHost = 68719476736;
	public const Uri.Flags IntranetUri = 137438953472;
	public const Uri.Flags UseOrigUncdStrOffset = 274877906944;
	public const Uri.Flags UserIriCanonical = 549755813888;
	public const Uri.Flags PathIriCanonical = 1099511627776;
	public const Uri.Flags QueryIriCanonical = 2199023255552;
	public const Uri.Flags FragmentIriCanonical = 4398046511104;
	public const Uri.Flags IriCanonical = 8246337208320;
	public const Uri.Flags CompressedSlashes = 17592186044416;
}

// Dll : System.dll
// Namespace: 
private class UriInfo // TypeDefIndex: 43161
{

	// Fields
	public string Host; // 0x10
	public string ScopeId; // 0x18
	public string String; // 0x20
	public Uri.Offset Offset; // 0x28
	public string DnsSafeHost; // 0x38
	public Uri.MoreInfo MoreInfo; // 0x40

	// Methods

	// RVA: 0x8C87FD4 Offset: 0x8C87FD4 VA: 0x8C87FD4
	public void .ctor() { }
}

// Dll : System.dll
// Namespace: 
private struct Offset // TypeDefIndex: 43162
{

	// Fields
	public ushort Scheme; // 0x0
	public ushort User; // 0x2
	public ushort Host; // 0x4
	public ushort PortValue; // 0x6
	public ushort Path; // 0x8
	public ushort Query; // 0xA
	public ushort Fragment; // 0xC
	public ushort End; // 0xE
}

// Dll : System.dll
// Namespace: 
private class MoreInfo // TypeDefIndex: 43163
{

	// Fields
	public string Path; // 0x10
	public string Query; // 0x18
	public string Fragment; // 0x20
	public string AbsoluteUri; // 0x28
	public int Hash; // 0x30
	public string RemoteUrl; // 0x38

	// Methods

	// RVA: 0x8C87FDC Offset: 0x8C87FDC VA: 0x8C87FDC
	public void .ctor() { }
}

// Dll : System.dll
// Namespace: 
[Flags]
private enum Check // TypeDefIndex: 43164
{

	// Fields
	public int value__; // 0x0
	public const Uri.Check None = 0;
	public const Uri.Check EscapedCanonical = 1;
	public const Uri.Check DisplayCanonical = 2;
	public const Uri.Check DotSlashAttn = 4;
	public const Uri.Check DotSlashEscaped = 128;
	public const Uri.Check BackslashInPath = 16;
	public const Uri.Check ReservedFound = 32;
	public const Uri.Check NotIriCanonical = 64;
	public const Uri.Check FoundNonAscii = 8;
}

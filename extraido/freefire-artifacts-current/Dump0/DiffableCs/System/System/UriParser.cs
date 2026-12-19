// Dll : System.dll
// Namespace: System
public abstract class UriParser // TypeDefIndex: 43178
{

	// Fields
	private const UriSyntaxFlags SchemeOnlyFlags = 16;
	private static readonly Dictionary<string, UriParser> m_Table; // 0x0
	private static Dictionary<string, UriParser> m_TempTable; // 0x8
	private UriSyntaxFlags m_Flags; // 0x10
	private UriSyntaxFlags m_UpdatableFlags; // 0x14
	private bool m_UpdatableFlagsUsed; // 0x18
	private const UriSyntaxFlags c_UpdatableFlags = 33554432;
	private int m_Port; // 0x1C
	private string m_Scheme; // 0x20
	internal const int NoDefaultPort = -1;
	private const int c_InitialTableSize = 25;
	internal static UriParser HttpUri; // 0x10
	internal static UriParser HttpsUri; // 0x18
	internal static UriParser WsUri; // 0x20
	internal static UriParser WssUri; // 0x28
	internal static UriParser FtpUri; // 0x30
	internal static UriParser FileUri; // 0x38
	internal static UriParser GopherUri; // 0x40
	internal static UriParser NntpUri; // 0x48
	internal static UriParser NewsUri; // 0x50
	internal static UriParser MailToUri; // 0x58
	internal static UriParser UuidUri; // 0x60
	internal static UriParser TelnetUri; // 0x68
	internal static UriParser LdapUri; // 0x70
	internal static UriParser NetTcpUri; // 0x78
	internal static UriParser NetPipeUri; // 0x80
	internal static UriParser VsMacrosUri; // 0x88
	private static readonly UriParser.UriQuirksVersion s_QuirksVersion; // 0x90
	private const int c_MaxCapacity = 512;
	private const UriSyntaxFlags UnknownV1SyntaxFlags = 142479345;
	private static readonly UriSyntaxFlags HttpSyntaxFlags; // 0x94
	private const UriSyntaxFlags FtpSyntaxFlags = 140316512;
	private static readonly UriSyntaxFlags FileSyntaxFlags; // 0x98
	private const UriSyntaxFlags VsmacrosSyntaxFlags = 139538384;
	private const UriSyntaxFlags GopherSyntaxFlags = 140316448;
	private const UriSyntaxFlags NewsSyntaxFlags = 139460608;
	private const UriSyntaxFlags NntpSyntaxFlags = 140316448;
	private const UriSyntaxFlags TelnetSyntaxFlags = 140316448;
	private const UriSyntaxFlags LdapSyntaxFlags = 142413728;
	private const UriSyntaxFlags MailtoSyntaxFlags = 142364544;
	private const UriSyntaxFlags NetPipeSyntaxFlags = 141626976;
	private const UriSyntaxFlags NetTcpSyntaxFlags = 142151264;

	// Properties
	internal string SchemeName { get; }
	internal int DefaultPort { get; }
	internal static bool ShouldUseLegacyV2Quirks { get; }
	internal UriSyntaxFlags Flags { get; }
	internal bool IsSimple { get; }

	// Methods

	// RVA: 0x8C899D8 Offset: 0x8C899D8 VA: 0x8C899D8
	internal string get_SchemeName() { }

	// RVA: 0x8C899E0 Offset: 0x8C899E0 VA: 0x8C899E0
	internal int get_DefaultPort() { }

	// RVA: 0x8C899E8 Offset: 0x8C899E8 VA: 0x8C899E8 Slot: 4
	protected virtual UriParser OnNewUri() { }

	// RVA: 0x8C899EC Offset: 0x8C899EC VA: 0x8C899EC Slot: 5
	protected virtual void InitializeAndValidate(Uri uri, out UriFormatException parsingError) { }

	// RVA: 0x8C89A28 Offset: 0x8C89A28 VA: 0x8C89A28 Slot: 6
	protected virtual string Resolve(Uri baseUri, Uri relativeUri, out UriFormatException parsingError) { }

	// RVA: 0x8C89C24 Offset: 0x8C89C24 VA: 0x8C89C24 Slot: 7
	protected virtual string GetComponents(Uri uri, UriComponents components, UriFormat format) { }

	// RVA: 0x8C89808 Offset: 0x8C89808 VA: 0x8C89808
	internal static bool get_ShouldUseLegacyV2Quirks() { }

	// RVA: 0x8C89E40 Offset: 0x8C89E40 VA: 0x8C89E40
	private static void .cctor() { }

	// RVA: 0x8C8A834 Offset: 0x8C8A834 VA: 0x8C8A834
	internal UriSyntaxFlags get_Flags() { }

	// RVA: 0x8C861C8 Offset: 0x8C861C8 VA: 0x8C861C8
	internal bool NotAny(UriSyntaxFlags flags) { }

	// RVA: 0x8C8615C Offset: 0x8C8615C VA: 0x8C8615C
	internal bool InFact(UriSyntaxFlags flags) { }

	// RVA: 0x8C8A89C Offset: 0x8C8A89C VA: 0x8C8A89C
	internal bool IsAllSet(UriSyntaxFlags flags) { }

	// RVA: 0x8C8A83C Offset: 0x8C8A83C VA: 0x8C8A83C
	private bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected) { }

	// RVA: 0x8C8A908 Offset: 0x8C8A908 VA: 0x8C8A908
	internal void .ctor(UriSyntaxFlags flags) { }

	// RVA: 0x8C8A97C Offset: 0x8C8A97C VA: 0x8C8A97C
	internal static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme) { }

	// RVA: 0x8C8604C Offset: 0x8C8604C VA: 0x8C8604C
	internal static UriParser GetSyntax(string lwrCaseScheme) { }

	// RVA: 0x8C8AC9C Offset: 0x8C8AC9C VA: 0x8C8AC9C
	internal bool get_IsSimple() { }

	// RVA: 0x8C8ACA8 Offset: 0x8C8ACA8 VA: 0x8C8ACA8
	internal UriParser InternalOnNewUri() { }

	// RVA: 0x8C8AD20 Offset: 0x8C8AD20 VA: 0x8C8AD20
	internal void InternalValidate(Uri thisUri, out UriFormatException parsingError) { }

	// RVA: 0x8C8AD68 Offset: 0x8C8AD68 VA: 0x8C8AD68
	internal string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError) { }

	// RVA: 0x8C8ADB8 Offset: 0x8C8ADB8 VA: 0x8C8ADB8
	internal string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat) { }
}

// Dll : System.dll
// Namespace: 
private enum UriQuirksVersion // TypeDefIndex: 43176
{

	// Fields
	public int value__; // 0x0
	public const UriParser.UriQuirksVersion V2 = 2;
	public const UriParser.UriQuirksVersion V3 = 3;
}

// Dll : System.dll
// Namespace: 
private class BuiltInUriParser : UriParser // TypeDefIndex: 43177
{

	// Methods

	// RVA: 0x8C8A738 Offset: 0x8C8A738 VA: 0x8C8A738
	internal void .ctor(string lwrCaseScheme, int defaultPort, UriSyntaxFlags syntaxFlags) { }
}

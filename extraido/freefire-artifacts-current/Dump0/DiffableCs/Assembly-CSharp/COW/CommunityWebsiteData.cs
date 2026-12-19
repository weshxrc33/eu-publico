// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommunityWebsiteData : CSVBaseData // TypeDefIndex: 11377
{

	// Fields
	private const string REGION_DEFAULT = "default";
	private const string LANGUAGE_DEFAULT = "default";
	private static Dictionary<string, Dictionary<string, CommunityWebsiteData>> _Data; // 0x0
	[CompilerGenerated]
	private string <Region>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <LanguageAbbr>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <FacebookURL>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <OfficialURL>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <GER_TermsOfService>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <GER_HelpAndSupport>k__BackingField; // 0x38
	public string Inslwebsite; // 0x40
	[CompilerGenerated]
	private int <ID>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <ExternalForFacebook>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <ExternalForOfficial>k__BackingField; // 0x4D
	[CompilerGenerated]
	private bool <ShowFacebook>k__BackingField; // 0x4E
	[CompilerGenerated]
	private bool <ShowOfficial>k__BackingField; // 0x4F
	public bool ExternalForIns; // 0x50
	public bool ShowIns; // 0x51

	// Properties
	public string Region { get; set; }
	public string LanguageAbbr { get; set; }
	public string FacebookURL { get; set; }
	public string OfficialURL { get; set; }
	public string GER_TermsOfService { get; set; }
	public string GER_HelpAndSupport { get; set; }
	public int ID { get; set; }
	public bool ExternalForFacebook { get; set; }
	public bool ExternalForOfficial { get; set; }
	public bool ShowFacebook { get; set; }
	public bool ShowOfficial { get; set; }

	// Methods

	[IDTag(2)]
	// RVA: 0x474FE60 Offset: 0x474FE60 VA: 0x474FE60
	public static CommunityWebsiteData Get(string region, string language) { }

	// RVA: 0x47502A0 Offset: 0x47502A0 VA: 0x47502A0
	public static void Clear() { }

	[IDTag(0)]
	// RVA: 0x474FF74 Offset: 0x474FF74 VA: 0x474FF74
	private static Dictionary<string, CommunityWebsiteData> Get(string region) { }

	[IDTag(1)]
	// RVA: 0x4750164 Offset: 0x4750164 VA: 0x4750164
	private static CommunityWebsiteData Get(string language, Dictionary<string, CommunityWebsiteData> data) { }

	[CompilerGenerated]
	// RVA: 0x475034C Offset: 0x475034C VA: 0x475034C
	public string get_Region() { }

	[CompilerGenerated]
	// RVA: 0x4750354 Offset: 0x4750354 VA: 0x4750354
	private void set_Region(string value) { }

	[CompilerGenerated]
	// RVA: 0x475035C Offset: 0x475035C VA: 0x475035C
	public string get_LanguageAbbr() { }

	[CompilerGenerated]
	// RVA: 0x4750364 Offset: 0x4750364 VA: 0x4750364
	private void set_LanguageAbbr(string value) { }

	[CompilerGenerated]
	// RVA: 0x475036C Offset: 0x475036C VA: 0x475036C
	public string get_FacebookURL() { }

	[CompilerGenerated]
	// RVA: 0x4750374 Offset: 0x4750374 VA: 0x4750374
	private void set_FacebookURL(string value) { }

	[CompilerGenerated]
	// RVA: 0x475037C Offset: 0x475037C VA: 0x475037C
	public string get_OfficialURL() { }

	[CompilerGenerated]
	// RVA: 0x4750384 Offset: 0x4750384 VA: 0x4750384
	private void set_OfficialURL(string value) { }

	[CompilerGenerated]
	// RVA: 0x475038C Offset: 0x475038C VA: 0x475038C
	public string get_GER_TermsOfService() { }

	[CompilerGenerated]
	// RVA: 0x4750394 Offset: 0x4750394 VA: 0x4750394
	private void set_GER_TermsOfService(string value) { }

	[CompilerGenerated]
	// RVA: 0x475039C Offset: 0x475039C VA: 0x475039C
	public string get_GER_HelpAndSupport() { }

	[CompilerGenerated]
	// RVA: 0x47503A4 Offset: 0x47503A4 VA: 0x47503A4
	private void set_GER_HelpAndSupport(string value) { }

	[CompilerGenerated]
	// RVA: 0x47503AC Offset: 0x47503AC VA: 0x47503AC
	public int get_ID() { }

	[CompilerGenerated]
	// RVA: 0x47503B4 Offset: 0x47503B4 VA: 0x47503B4
	private void set_ID(int value) { }

	[CompilerGenerated]
	// RVA: 0x47503BC Offset: 0x47503BC VA: 0x47503BC
	public bool get_ExternalForFacebook() { }

	[CompilerGenerated]
	// RVA: 0x47503C4 Offset: 0x47503C4 VA: 0x47503C4
	private void set_ExternalForFacebook(bool value) { }

	[CompilerGenerated]
	// RVA: 0x47503CC Offset: 0x47503CC VA: 0x47503CC
	public bool get_ExternalForOfficial() { }

	[CompilerGenerated]
	// RVA: 0x47503D4 Offset: 0x47503D4 VA: 0x47503D4
	private void set_ExternalForOfficial(bool value) { }

	[CompilerGenerated]
	// RVA: 0x47503DC Offset: 0x47503DC VA: 0x47503DC
	public bool get_ShowFacebook() { }

	[CompilerGenerated]
	// RVA: 0x47503E4 Offset: 0x47503E4 VA: 0x47503E4
	private void set_ShowFacebook(bool value) { }

	[CompilerGenerated]
	// RVA: 0x47503EC Offset: 0x47503EC VA: 0x47503EC
	public bool get_ShowOfficial() { }

	[CompilerGenerated]
	// RVA: 0x47503F4 Offset: 0x47503F4 VA: 0x47503F4
	private void set_ShowOfficial(bool value) { }

	// RVA: 0x47503FC Offset: 0x47503FC VA: 0x47503FC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4750484 Offset: 0x4750484 VA: 0x4750484 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x47509EC Offset: 0x47509EC VA: 0x47509EC
	public void .ctor() { }

	// RVA: 0x4750A74 Offset: 0x4750A74 VA: 0x4750A74
	private static void .cctor() { }

	// RVA: 0x4750B08 Offset: 0x4750B08 VA: 0x4750B08
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4750B54 Offset: 0x4750B54 VA: 0x4750B54
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

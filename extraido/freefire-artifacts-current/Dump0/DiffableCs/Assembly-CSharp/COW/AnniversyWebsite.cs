// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AnniversyWebsite : CSVBaseData // TypeDefIndex: 11237
{

	// Fields
	private const string REGION_DEFAULT = "default";
	private const string LANGUAGE_DEFAULT = "default";
	private const int TYPE_DEFAULT = 1;
	private static Dictionary<string, Dictionary<string, Dictionary<int, AnniversyWebsite>>> _Data; // 0x0
	[CompilerGenerated]
	private int <ID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <TitleType>k__BackingField; // 0x14
	[CompilerGenerated]
	private string <Region>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <LanguageAbbr>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <WebUrl>k__BackingField; // 0x28

	// Properties
	public int ID { get; set; }
	public int TitleType { get; set; }
	public string Region { get; set; }
	public string LanguageAbbr { get; set; }
	public string WebUrl { get; set; }

	// Methods

	[IDTag(3)]
	// RVA: 0x43E2DCC Offset: 0x43E2DCC VA: 0x43E2DCC
	public static AnniversyWebsite Get(string region, string language, AnniversyWebsite.Type type = 1) { }

	[IDTag(0)]
	// RVA: 0x43E2EE8 Offset: 0x43E2EE8 VA: 0x43E2EE8
	private static Dictionary<string, Dictionary<int, AnniversyWebsite>> Get(string region) { }

	[IDTag(1)]
	// RVA: 0x43E30D8 Offset: 0x43E30D8 VA: 0x43E30D8
	private static Dictionary<int, AnniversyWebsite> Get(string language, Dictionary<string, Dictionary<int, AnniversyWebsite>> data) { }

	[IDTag(2)]
	// RVA: 0x43E3214 Offset: 0x43E3214 VA: 0x43E3214
	private static AnniversyWebsite Get(int type, Dictionary<int, AnniversyWebsite> data) { }

	[CompilerGenerated]
	// RVA: 0x43E3330 Offset: 0x43E3330 VA: 0x43E3330
	public int get_ID() { }

	[CompilerGenerated]
	// RVA: 0x43E3338 Offset: 0x43E3338 VA: 0x43E3338
	private void set_ID(int value) { }

	[CompilerGenerated]
	// RVA: 0x43E3340 Offset: 0x43E3340 VA: 0x43E3340
	public int get_TitleType() { }

	[CompilerGenerated]
	// RVA: 0x43E3348 Offset: 0x43E3348 VA: 0x43E3348
	private void set_TitleType(int value) { }

	[CompilerGenerated]
	// RVA: 0x43E3350 Offset: 0x43E3350 VA: 0x43E3350
	public string get_Region() { }

	[CompilerGenerated]
	// RVA: 0x43E3358 Offset: 0x43E3358 VA: 0x43E3358
	private void set_Region(string value) { }

	[CompilerGenerated]
	// RVA: 0x43E3360 Offset: 0x43E3360 VA: 0x43E3360
	public string get_LanguageAbbr() { }

	[CompilerGenerated]
	// RVA: 0x43E3368 Offset: 0x43E3368 VA: 0x43E3368
	private void set_LanguageAbbr(string value) { }

	[CompilerGenerated]
	// RVA: 0x43E3370 Offset: 0x43E3370 VA: 0x43E3370
	public string get_WebUrl() { }

	[CompilerGenerated]
	// RVA: 0x43E3378 Offset: 0x43E3378 VA: 0x43E3378
	private void set_WebUrl(string value) { }

	// RVA: 0x43E3380 Offset: 0x43E3380 VA: 0x43E3380 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E33F4 Offset: 0x43E33F4 VA: 0x43E33F4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E3840 Offset: 0x43E3840 VA: 0x43E3840
	public void .ctor() { }

	// RVA: 0x43E38C8 Offset: 0x43E38C8 VA: 0x43E38C8
	private static void .cctor() { }

	// RVA: 0x43E395C Offset: 0x43E395C VA: 0x43E395C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E39A8 Offset: 0x43E39A8 VA: 0x43E39A8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Type // TypeDefIndex: 11236
{

	// Fields
	public int value__; // 0x0
	public const AnniversyWebsite.Type None = 0;
	public const AnniversyWebsite.Type Main = 1;
	public const AnniversyWebsite.Type Invitation = 2;
}

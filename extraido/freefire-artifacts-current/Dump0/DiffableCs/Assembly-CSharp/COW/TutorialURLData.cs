// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialURLData : CSVBaseData // TypeDefIndex: 11955
{

	// Fields
	private const string DEFAULT_LANG_REGION = "default";
	private static Dictionary<string, Dictionary<string, TutorialURLData>> _Data; // 0x0
	[CompilerGenerated]
	private string <Language>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <TutorialURL>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <VideoURL>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <Region>k__BackingField; // 0x28

	// Properties
	public string Language { get; set; }
	public string TutorialURL { get; set; }
	public string VideoURL { get; set; }
	public string Region { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x50D73CC Offset: 0x50D73CC VA: 0x50D73CC
	public string get_Language() { }

	[CompilerGenerated]
	// RVA: 0x50D73D4 Offset: 0x50D73D4 VA: 0x50D73D4
	private void set_Language(string value) { }

	[CompilerGenerated]
	// RVA: 0x50D73DC Offset: 0x50D73DC VA: 0x50D73DC
	public string get_TutorialURL() { }

	[CompilerGenerated]
	// RVA: 0x50D73E4 Offset: 0x50D73E4 VA: 0x50D73E4
	private void set_TutorialURL(string value) { }

	[CompilerGenerated]
	// RVA: 0x50D73EC Offset: 0x50D73EC VA: 0x50D73EC
	public string get_VideoURL() { }

	[CompilerGenerated]
	// RVA: 0x50D73F4 Offset: 0x50D73F4 VA: 0x50D73F4
	private void set_VideoURL(string value) { }

	[CompilerGenerated]
	// RVA: 0x50D73FC Offset: 0x50D73FC VA: 0x50D73FC
	public string get_Region() { }

	[CompilerGenerated]
	// RVA: 0x50D7404 Offset: 0x50D7404 VA: 0x50D7404
	private void set_Region(string value) { }

	// RVA: 0x50D740C Offset: 0x50D740C VA: 0x50D740C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D75DC Offset: 0x50D75DC VA: 0x50D75DC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50D753C Offset: 0x50D753C VA: 0x50D753C
	public static string FormatPrimaryKey(string region, string language) { }

	[IDTag(2)]
	// RVA: 0x50D7928 Offset: 0x50D7928 VA: 0x50D7928
	public static TutorialURLData Get(string region, string language) { }

	// RVA: 0x50D7CF0 Offset: 0x50D7CF0 VA: 0x50D7CF0
	public static void Clear() { }

	[IDTag(0)]
	// RVA: 0x50D7A54 Offset: 0x50D7A54 VA: 0x50D7A54
	private static Dictionary<string, TutorialURLData> Get(string region) { }

	[IDTag(1)]
	// RVA: 0x50D7BE0 Offset: 0x50D7BE0 VA: 0x50D7BE0
	private static TutorialURLData Get(string language, Dictionary<string, TutorialURLData> data) { }

	// RVA: 0x50D7D9C Offset: 0x50D7D9C VA: 0x50D7D9C
	public void .ctor() { }

	// RVA: 0x50D7E24 Offset: 0x50D7E24 VA: 0x50D7E24
	private static void .cctor() { }

	// RVA: 0x50D7EB8 Offset: 0x50D7EB8 VA: 0x50D7EB8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D7F04 Offset: 0x50D7F04 VA: 0x50D7F04
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

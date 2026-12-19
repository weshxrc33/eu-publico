// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarWebData : CSVBaseData // TypeDefIndex: 24688
{

	// Fields
	public uint AvatarID; // 0x10
	public string WebLink; // 0x18
	private const string REGION_DEFAULT = "default";
	private const string LANGUAGE_DEFAULT = "default";
	private static Dictionary<uint, Dictionary<string, Dictionary<string, AvatarWebData>>> _Data; // 0x0
	[CompilerGenerated]
	private string <Region>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <LanguageAbbr>k__BackingField; // 0x28

	// Properties
	public string Region { get; set; }
	public string LanguageAbbr { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44AAE34 Offset: 0x44AAE34 VA: 0x44AAE34
	public string get_Region() { }

	[CompilerGenerated]
	// RVA: 0x44AAE3C Offset: 0x44AAE3C VA: 0x44AAE3C
	private void set_Region(string value) { }

	[CompilerGenerated]
	// RVA: 0x44AAE44 Offset: 0x44AAE44 VA: 0x44AAE44
	public string get_LanguageAbbr() { }

	[CompilerGenerated]
	// RVA: 0x44AAE4C Offset: 0x44AAE4C VA: 0x44AAE4C
	private void set_LanguageAbbr(string value) { }

	// RVA: 0x44AAE54 Offset: 0x44AAE54 VA: 0x44AAE54 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x44AAF20 Offset: 0x44AAF20 VA: 0x44AAF20 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x44AB370 Offset: 0x44AB370 VA: 0x44AB370
	public void .ctor() { }

	// RVA: 0x44AB3F8 Offset: 0x44AB3F8 VA: 0x44AB3F8
	private static void .cctor() { }

	// RVA: 0x44AB48C Offset: 0x44AB48C VA: 0x44AB48C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x44AB4D8 Offset: 0x44AB4D8 VA: 0x44AB4D8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

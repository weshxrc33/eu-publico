// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedLoadoutData : CSVBaseData, IGetId // TypeDefIndex: 11415
{

	// Fields
	public uint iID; // 0x10
	public int pageID; // 0x14
	public bool isSold; // 0x18
	public uint playCardID; // 0x1C
	public string playCardSprite; // 0x20
	public string br_desc; // 0x28
	public string cs_desc; // 0x30
	public uint[] tagsId; // 0x38
	public uint AdjustType; // 0x40
	public string AdjustDescKey; // 0x48
	public string iconRes; // 0x50
	public string CSGrowIngameIconRes; // 0x58
	public string tutorialsBRUrl; // 0x60
	public string tutorialsCSUrl; // 0x68
	public string CdnBRUrl; // 0x70
	public string CdnCSUrl; // 0x78
	public string SpIconBgColor; // 0x80

	// Methods

	// RVA: 0x4760478 Offset: 0x4760478 VA: 0x4760478 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x47604D4 Offset: 0x47604D4 VA: 0x47604D4 Slot: 14
	public uint GetId() { }

	// RVA: 0x476052C Offset: 0x476052C VA: 0x476052C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x47609DC Offset: 0x47609DC VA: 0x47609DC
	public void .ctor() { }

	// RVA: 0x4760A64 Offset: 0x4760A64 VA: 0x4760A64
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4760AB0 Offset: 0x4760AB0 VA: 0x4760AB0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

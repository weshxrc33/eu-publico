// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopCreateNewConfigData : CSVBaseData, IEventContext // TypeDefIndex: 12082
{

	// Fields
	public uint ID; // 0x10
	public uint Type; // 0x14
	public uint MainID; // 0x18
	public uint Template; // 0x1C
	public uint OptionID; // 0x20
	public bool ShowTutorial; // 0x24
	public bool EnableFullCustom; // 0x25
	public bool IsHot; // 0x26
	public bool IsNew; // 0x27
	public bool IsDefault; // 0x28
	public string MainKey; // 0x30
	public string ModeCDN; // 0x38
	public string ModeCDNBg; // 0x40
	public string DescKey; // 0x48
	public string TutorialURL; // 0x50
	public string SizeKey; // 0x58
	public string MapSize; // 0x60
	public string ModeLoadingCDN; // 0x68
	public uint[] ActiveMapArray; // 0x70

	// Methods

	// RVA: 0x51AA49C Offset: 0x51AA49C VA: 0x51AA49C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51AA4F8 Offset: 0x51AA4F8 VA: 0x51AA4F8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51AA964 Offset: 0x51AA964 VA: 0x51AA964
	public void .ctor() { }

	// RVA: 0x51AA9EC Offset: 0x51AA9EC VA: 0x51AA9EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51AAA38 Offset: 0x51AAA38 VA: 0x51AAA38
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

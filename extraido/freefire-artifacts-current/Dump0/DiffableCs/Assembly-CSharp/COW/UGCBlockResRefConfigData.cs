// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBlockResRefConfigData : CSVBaseData // TypeDefIndex: 14226
{

	// Fields
	public string BlockName; // 0x10
	public UGCBlockResRefConfigData.EUGCResourceSaveType ResType; // 0x18
	public string Rule; // 0x20
	public bool Enabled; // 0x28

	// Methods

	// RVA: 0x77C89E8 Offset: 0x77C89E8 VA: 0x77C89E8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x77C8C58 Offset: 0x77C8C58 VA: 0x77C8C58 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x77C8CB0 Offset: 0x77C8CB0 VA: 0x77C8CB0
	public void .ctor() { }

	// RVA: 0x77C8D38 Offset: 0x77C8D38 VA: 0x77C8D38
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x77C8D40 Offset: 0x77C8D40 VA: 0x77C8D40
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUGCResourceSaveType // TypeDefIndex: 14225
{

	// Fields
	public int value__; // 0x0
	public const UGCBlockResRefConfigData.EUGCResourceSaveType Unknown = 0;
	public const UGCBlockResRefConfigData.EUGCResourceSaveType ResourceName = 1;
	public const UGCBlockResRefConfigData.EUGCResourceSaveType ItemId = 2;
	public const UGCBlockResRefConfigData.EUGCResourceSaveType CSSahredItemId = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssetStoreReportConfig : CSVBaseData, IGetId // TypeDefIndex: 11240
{

	// Fields
	public string ReportTransifyKey; // 0x10
	public uint ReportLogParameter; // 0x18
	public uint ID; // 0x1C
	public uint ReportCategory; // 0x20
	public uint Rank; // 0x24

	// Methods

	// RVA: 0x43E4320 Offset: 0x43E4320 VA: 0x43E4320 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E437C Offset: 0x43E437C VA: 0x43E437C Slot: 14
	public uint GetId() { }

	// RVA: 0x43E43D4 Offset: 0x43E43D4 VA: 0x43E43D4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E442C Offset: 0x43E442C VA: 0x43E442C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E4484 Offset: 0x43E4484 VA: 0x43E4484 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E4590 Offset: 0x43E4590 VA: 0x43E4590
	public void .ctor() { }

	// RVA: 0x43E4618 Offset: 0x43E4618 VA: 0x43E4618
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E4664 Offset: 0x43E4664 VA: 0x43E4664
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E466C Offset: 0x43E466C VA: 0x43E466C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E4674 Offset: 0x43E4674 VA: 0x43E4674
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

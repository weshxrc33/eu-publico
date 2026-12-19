// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopReportConfig : CSVBaseData, IGetId // TypeDefIndex: 12125
{

	// Fields
	public uint ID; // 0x10
	public uint Rank; // 0x14
	public uint ReportCategory; // 0x18
	public string ReportTransifyKey; // 0x20
	public uint ReportLogParameter; // 0x28

	// Methods

	// RVA: 0x533CAAC Offset: 0x533CAAC VA: 0x533CAAC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533CB08 Offset: 0x533CB08 VA: 0x533CB08 Slot: 14
	public uint GetId() { }

	// RVA: 0x533CB60 Offset: 0x533CB60 VA: 0x533CB60 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x533CC6C Offset: 0x533CC6C VA: 0x533CC6C
	public void .ctor() { }

	// RVA: 0x533CCF4 Offset: 0x533CCF4 VA: 0x533CCF4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533CD40 Offset: 0x533CD40 VA: 0x533CD40
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

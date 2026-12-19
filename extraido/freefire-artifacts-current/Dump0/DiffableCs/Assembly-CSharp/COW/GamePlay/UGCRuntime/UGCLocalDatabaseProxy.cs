// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLocalDatabaseProxy : IUGCLocalDatabase // TypeDefIndex: 38469
{

	// Fields
	private readonly UGCLocalDatabase m_LocalDB; // 0x10
	private readonly UGCLocalDatabaseCache m_CacheDB; // 0x18

	// Methods

	// RVA: 0x6FF1584 Offset: 0x6FF1584 VA: 0x6FF1584
	public void .ctor(UGCRuntime ugcRuntime, string workshopCode) { }

	// RVA: 0x6FF1380 Offset: 0x6FF1380 VA: 0x6FF1380 Slot: 4
	public HCBIMANOOJO.NMEHPNDEGMG GetNormalTableData(GetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF143C Offset: 0x6FF143C VA: 0x6FF143C Slot: 5
	public HCBIMANOOJO.NMEHPNDEGMG SetNormalTableData(SetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF14E0 Offset: 0x6FF14E0 VA: 0x6FF14E0 Slot: 6
	public HCBIMANOOJO.NMEHPNDEGMG DeleteNormalTableData(DeleteUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF1148 Offset: 0x6FF1148 VA: 0x6FF1148 Slot: 8
	public void Close() { }

	// RVA: 0x6FF1894 Offset: 0x6FF1894 VA: 0x6FF1894 Slot: 7
	public void Commit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLocalDatabaseCache : IUGCLocalDatabase // TypeDefIndex: 38468
{

	// Fields
	protected readonly UGCRuntime m_UGCRuntime; // 0x10
	protected bool m_Dirty; // 0x18
	protected readonly string m_WorkshopCode; // 0x20
	protected Dictionary<string, Dictionary<string, HCBIMANOOJO.NMEHPNDEGMG>> m_NormalTableDatas; // 0x28

	// Methods

	// RVA: 0x6FF2CA8 Offset: 0x6FF2CA8 VA: 0x6FF2CA8
	public void .ctor(UGCRuntime ugcRuntime, string workshopCode) { }

	// RVA: 0x6FF2D64 Offset: 0x6FF2D64 VA: 0x6FF2D64 Slot: 4
	public HCBIMANOOJO.NMEHPNDEGMG GetNormalTableData(GetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF30CC Offset: 0x6FF30CC VA: 0x6FF30CC Slot: 5
	public HCBIMANOOJO.NMEHPNDEGMG SetNormalTableData(SetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF3134 Offset: 0x6FF3134 VA: 0x6FF3134 Slot: 6
	public HCBIMANOOJO.NMEHPNDEGMG DeleteNormalTableData(DeleteUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF319C Offset: 0x6FF319C VA: 0x6FF319C
	public void AddOrUpdateNormalTableDataCache(string tableName, HCBIMANOOJO.NMEHPNDEGMG data) { }

	// RVA: 0x6FF3308 Offset: 0x6FF3308 VA: 0x6FF3308
	public void DeleteNormalTableDataCache(string tableName, HCBIMANOOJO.NMEHPNDEGMG data) { }

	// RVA: 0x6FF3470 Offset: 0x6FF3470 VA: 0x6FF3470 Slot: 9
	public virtual void Commit() { }

	// RVA: 0x6FF34CC Offset: 0x6FF34CC VA: 0x6FF34CC Slot: 10
	public virtual void Close() { }

	// RVA: 0x6FF301C Offset: 0x6FF301C VA: 0x6FF301C
	private string GenerateDataKey(string accountId, string key) { }

	// RVA: 0x6FF2ECC Offset: 0x6FF2ECC VA: 0x6FF2ECC
	private Dictionary<string, HCBIMANOOJO.NMEHPNDEGMG> GetNormalTableCache(string tableName, bool createIfMissing = false) { }
}

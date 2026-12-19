// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCDatabaseServer // TypeDefIndex: 38463
{

	// Fields
	private readonly UGCRuntime m_UGCRuntime; // 0x10
	private readonly string m_WorkshopCode; // 0x18
	private readonly Dictionary<string, UGCLocalDatabaseProxy> m_DatabaseProxyMap; // 0x20
	private const uint CHECK_DATABASE_DIRTY_TIME_MS = 10000;
	private uint m_CurrentGameTimeMs; // 0x28
	public Action<uint, JIEBAOPFLAM> onGetNormalDataAction; // 0x30

	// Methods

	// RVA: 0x6FEE438 Offset: 0x6FEE438 VA: 0x6FEE438
	public void .ctor(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FEE670 Offset: 0x6FEE670 VA: 0x6FEE670
	public void Close() { }

	// RVA: 0x6FEED68 Offset: 0x6FEED68 VA: 0x6FEED68
	public void RequestGetNormalTableData(GetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FEF850 Offset: 0x6FEF850 VA: 0x6FEF850
	public void RequestSetNormalTableData(SetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FEFA44 Offset: 0x6FEFA44 VA: 0x6FEFA44
	public void RequestDeleteNormalTableData(DeleteUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF1248 Offset: 0x6FF1248 VA: 0x6FF1248
	private UGCLocalDatabaseProxy GetDatabaseProxy(string workshopCode) { }

	// RVA: 0x6FF164C Offset: 0x6FF164C VA: 0x6FF164C
	private void OnTickEventHandle() { }
}

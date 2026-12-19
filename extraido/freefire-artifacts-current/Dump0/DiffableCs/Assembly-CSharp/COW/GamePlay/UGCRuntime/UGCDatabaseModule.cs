// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCDatabaseModule : IUGCDatabaseModule, IUGCModule // TypeDefIndex: 38457
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private UniqueIDGenerator m_ReqIDGen; // 0x18
	private Dictionary<uint, UGCDatabaseOperationRequest> m_Operations; // 0x20
	private UGCObjectPool<UGCDatabaseOperationRequest> m_OperationPool; // 0x28
	private UGCDatabaseServer m_Server; // 0x30

	// Methods

	// RVA: 0x6FEE1F8 Offset: 0x6FEE1F8 VA: 0x6FEE1F8
	public IUGCModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FEE544 Offset: 0x6FEE544 VA: 0x6FEE544 Slot: 10
	public void Init(object[] args) { }

	// RVA: 0x6FEE5A8 Offset: 0x6FEE5A8 VA: 0x6FEE5A8 Slot: 11
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FEE60C Offset: 0x6FEE60C VA: 0x6FEE60C Slot: 12
	public void Destroy() { }

	// RVA: 0x6FEE864 Offset: 0x6FEE864 VA: 0x6FEE864 Slot: 4
	public bool CheckRequestFinished(UGCDatabaseOperationRequest request) { }

	// RVA: 0x6FEE8E8 Offset: 0x6FEE8E8 VA: 0x6FEE8E8 Slot: 5
	public void ReleaseOperationRequest(UGCDatabaseOperationRequest request) { }

	// RVA: 0x6FEE9CC Offset: 0x6FEE9CC VA: 0x6FEE9CC Slot: 6
	public UGCDatabaseOperationRequest GetValueRequest(string tableName, string accountId, string key, string workshopCode) { }

	// RVA: 0x6FEEEA0 Offset: 0x6FEEEA0 VA: 0x6FEEEA0 Slot: 7
	public UGCDatabaseOperationRequest SetValueRequest(string tableName, string accountId, string key, object value, string workshopCode) { }

	// RVA: 0x6FEF8CC Offset: 0x6FEF8CC VA: 0x6FEF8CC Slot: 8
	public UGCDatabaseOperationRequest DeleteValueRequest(string tableName, string accountId, string key, string workshopCode) { }

	// RVA: 0x6FEFAC0 Offset: 0x6FEFAC0 VA: 0x6FEFAC0 Slot: 9
	public UGCDatabaseOperationRequest GetValueByColumnIndexRequest(string tableName, string accountId, string key, int columnIndex, string workshopCode) { }

	// RVA: 0x6FEEC14 Offset: 0x6FEEC14 VA: 0x6FEEC14
	private UGCDatabaseOperationRequest CreateOperationRequest(uint id, EUGCDatabaseOperationType operationType) { }

	// RVA: 0x6FEFCDC Offset: 0x6FEFCDC VA: 0x6FEFCDC
	private void OnRecvNormalData(uint reqId, JIEBAOPFLAM value) { }

	// RVA: 0x6FEEB40 Offset: 0x6FEEB40 VA: 0x6FEEB40
	private string FixWorkshopCode(string workshopCode) { }

	// RVA: 0x6FEFDCC Offset: 0x6FEFDCC VA: 0x6FEFDCC
	private string CurrentWorkshopCode() { }

	// RVA: 0x6FEFE80 Offset: 0x6FEFE80 VA: 0x6FEFE80
	public void .ctor() { }
}

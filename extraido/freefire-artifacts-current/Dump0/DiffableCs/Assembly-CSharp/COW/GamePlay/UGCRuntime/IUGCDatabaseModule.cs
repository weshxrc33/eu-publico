// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCDatabaseModule : IUGCModule // TypeDefIndex: 38455
{

	// Methods

	//  Slot: 0
	public abstract bool CheckRequestFinished(UGCDatabaseOperationRequest request);

	//  Slot: 1
	public abstract void ReleaseOperationRequest(UGCDatabaseOperationRequest request);

	//  Slot: 2
	public abstract UGCDatabaseOperationRequest GetValueRequest(string tableName, string accountId, string key, string workshopCode);

	//  Slot: 3
	public abstract UGCDatabaseOperationRequest SetValueRequest(string tableName, string accountId, string key, object value, string workshopCode);

	//  Slot: 4
	public abstract UGCDatabaseOperationRequest DeleteValueRequest(string tableName, string accountId, string key, string workshopCode);

	//  Slot: 5
	public abstract UGCDatabaseOperationRequest GetValueByColumnIndexRequest(string tableName, string accountId, string key, int columnIndex, string workshopCode);
}

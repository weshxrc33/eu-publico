// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCLocalDatabase // TypeDefIndex: 38456
{

	// Methods

	//  Slot: 0
	public abstract HCBIMANOOJO.NMEHPNDEGMG GetNormalTableData(GetUGCDatabaseNormalDataRequest req);

	//  Slot: 1
	public abstract HCBIMANOOJO.NMEHPNDEGMG SetNormalTableData(SetUGCDatabaseNormalDataRequest req);

	//  Slot: 2
	public abstract HCBIMANOOJO.NMEHPNDEGMG DeleteNormalTableData(DeleteUGCDatabaseNormalDataRequest req);

	//  Slot: 3
	public abstract void Commit();

	//  Slot: 4
	public abstract void Close();
}

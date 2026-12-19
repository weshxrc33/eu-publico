// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCModuleArchTypeMgr : IUGCModule // TypeDefIndex: 38396
{

	// Methods

	//  Slot: 0
	public abstract string GetArchTypeIDByComponents(long[] typeIDs);

	//  Slot: 1
	public abstract Tuple2<string[], bool> GetArchTypesByFilter(UGCArchTypeFilter filter);

	//  Slot: 2
	public abstract long[] GetArchTypeComponents(string archTypeID);

	//  Slot: 3
	public abstract long[] GetExpandComponentsID(long[] typeIDs);

	//  Slot: 4
	public abstract bool ArchTypeHas(string archTypeID, long typeID);

	//  Slot: 5
	public abstract bool ArchTypeHas(string archTypeID, long[] typeIDs);

	//  Slot: 6
	public abstract bool ArchTypeNot(string archTypeID, long typeID);

	//  Slot: 7
	public abstract bool ArchTypeNot(string archTypeID, long[] typeIDs);

	//  Slot: 8
	public abstract bool ArchTypeAny(string archTypeID, long[] typeIDs);

	//  Slot: 9
	public abstract string ArchTypeAddComponents(string archTypeID, long[] typeIDs);

	//  Slot: 10
	public abstract string ArchTypeRemoveComponents(string archTypeID, long[] typeIDs);
}

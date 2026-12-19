// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IDirtyNotify // TypeDefIndex: 38347
{

	// Methods

	//  Slot: 0
	public abstract void AddDirtyNotify(string entityID, long propID, DirtyNotifyHandle handler);

	//  Slot: 1
	public abstract void RemoveDirtyNotify(string entityID, long propID);

	//  Slot: 2
	public abstract void CleanDirtyNotify();

	//  Slot: 3
	public abstract void NotifyDirty(object value);
}

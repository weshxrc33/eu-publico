// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCLevelObject : IBridgingEntity, IUGCTransform // TypeDefIndex: 38391
{

	// Methods

	//  Slot: 0
	public abstract uint GetID();

	//  Slot: 1
	public abstract string GetName();

	//  Slot: 2
	public abstract string GetTag();

	//  Slot: 3
	public abstract void SetItemID(int itemID);

	//  Slot: 4
	public abstract void SetCustomName(string name);

	//  Slot: 5
	public abstract void SetNavMeshStatic(bool isStatic);

	//  Slot: 6
	public abstract void SetPhysxEnable(bool enable);

	//  Slot: 7
	public abstract void RegisterCollisionEventHander();
}

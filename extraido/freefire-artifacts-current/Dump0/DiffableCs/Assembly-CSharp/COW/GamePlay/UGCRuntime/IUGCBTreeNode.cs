// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCBTreeNode : IBridgingEntity // TypeDefIndex: 38424
{

	// Methods

	//  Slot: 0
	public abstract TBTAction GetNode();

	//  Slot: 1
	public abstract void AddChild(IUGCBTreeNode child);

	//  Slot: 2
	public abstract bool Check();

	//  Slot: 3
	public abstract int Tick();

	//  Slot: 4
	public abstract void InterruptCurrent();

	//  Slot: 5
	public abstract void OnLogicEntityDestroy();

	//  Slot: 6
	public abstract object GetParam(string key);
}

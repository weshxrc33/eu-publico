// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IResourceRefCacheWithOwner // TypeDefIndex: 39273
{

	// Methods

	//  Slot: 0
	public abstract void Clear();

	//  Slot: 1
	public abstract Object TryGet(ResourceID resId);

	//  Slot: 2
	public abstract Object GetAndRegister(object owner, ResourceID resId);

	//  Slot: 3
	public abstract void Register(object owner, Object res);

	//  Slot: 4
	public abstract void UnRegisterAll(object owner);

	//  Slot: 5
	public abstract bool HasUnRefedRes();

	//  Slot: 6
	public abstract bool UnloadOneUnRefedRes();

	//  Slot: 7
	public abstract bool IsAsyncLoading();

	//  Slot: 8
	public abstract uint GetAndRegisterAsync(object owner, ResourceID resId, uint ticket, Action<uint, Object> callback);

	//  Slot: 9
	public abstract void CancelAsyncs(object owner);

	//  Slot: 10
	public abstract void CancelAllAsyncs();

	//  Slot: 11
	public abstract void RemoveOwner(object owner);
}

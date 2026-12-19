// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCBTree : IBridgingEntity // TypeDefIndex: 38423
{

	// Methods

	//  Slot: 0
	public abstract bool IsEnabled();

	//  Slot: 1
	public abstract void OnLogicEntityDestroy();

	//  Slot: 2
	public abstract bool Check();

	//  Slot: 3
	public abstract void Tick();

	//  Slot: 4
	public abstract void InterruptCurrent();

	//  Slot: 5
	public abstract void SetBlackboardValue(string key, object value);

	//  Slot: 6
	public abstract IUGCValue GetBlackboardValue(string key);
}

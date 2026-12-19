// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCEnumerator : IUGCObjectPoolItem // TypeDefIndex: 38388
{

	// Methods

	//  Slot: 0
	public abstract IUGCEnumerator InitEnumerator(IGameBridge game, uint value);

	//  Slot: 1
	public abstract EUGCFuncState State();

	//  Slot: 2
	public abstract void SetState(EUGCFuncState value);

	//  Slot: 3
	public abstract IUGCValue Value();

	//  Slot: 4
	public abstract bool Next();

	//  Slot: 5
	public abstract bool IsDone();
}

// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCPhase // TypeDefIndex: 38500
{

	// Methods

	//  Slot: 0
	public abstract string UGCEntityID();

	//  Slot: 1
	public abstract void OnStartPhase(int curTimeMs);

	//  Slot: 2
	public abstract void OnTick(int curTimeMs, out int switchPhaseIndex, out bool isKeepRun);

	//  Slot: 3
	public abstract void OnEndPhase(int curTimeMs);

	//  Slot: 4
	public abstract int GetPhaseIndex();

	//  Slot: 5
	public abstract int GetNextPhaseIndex();
}

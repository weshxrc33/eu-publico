// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCWorkflowModule : IUGCModule // TypeDefIndex: 38506
{

	// Methods

	//  Slot: 0
	public abstract void OnTickEventHandle();

	//  Slot: 1
	public abstract void OnPostTickEventHandle();

	//  Slot: 2
	public abstract void AddRoundStartEventHandler(IOnRoundStartEventHandler handler);

	//  Slot: 3
	public abstract void AddRoundEndEventHandler(IOnRoundEndEventHandler handler);

	//  Slot: 4
	public abstract void AddPhaseStartEventHandler(IOnPhaseStartEventHandler handler);

	//  Slot: 5
	public abstract void AddPhaseEndEventHandler(IOnPhaseEndEventHandler handler);

	//  Slot: 6
	public abstract IUGCPhase FindPhaseEntity(string entityID);

	//  Slot: 7
	public abstract int GetCurrPhaseIndex();

	//  Slot: 8
	public abstract void EndCurrentPhase();

	//  Slot: 9
	public abstract void SetNextPhase(int phaseIndex);

	//  Slot: 10
	public abstract void StartMatch(int curTimeMs);

	//  Slot: 11
	public abstract void EndMatch(int curTimeMs);
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
internal interface OnlineMatch // TypeDefIndex: 26682
{

	// Methods

	//  Slot: 0
	public abstract OnlineMatchEntranceState GetEntranceBtnState();

	//  Slot: 1
	public abstract void SetEntranceWarmUpState();

	//  Slot: 2
	public abstract bool AllProtocalReady();

	//  Slot: 3
	public abstract bool SetEntranceBtnState();

	//  Slot: 4
	public abstract bool CanShowEntranceCountDown();

	//  Slot: 5
	public abstract ulong GetCountDownTime();

	//  Slot: 6
	public abstract void SetLobbyEntranceWarmUpPlayerPrefs();

	//  Slot: 7
	public abstract void SetLobbyEntranceMatchOpenPlayerPrefs();

	//  Slot: 8
	public abstract DateTime MatchStartTime();

	//  Slot: 9
	public abstract int LobbyEntrancePriority();

	//  Slot: 10
	public abstract List<AdvertDesc> GetEntranceCdnDesc();
}

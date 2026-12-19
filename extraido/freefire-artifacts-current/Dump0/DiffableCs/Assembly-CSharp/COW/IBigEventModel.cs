// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IBigEventModel // TypeDefIndex: 25367
{

	// Methods

	//  Slot: 0
	public abstract void OnProcessEventOpenInfo();

	//  Slot: 1
	public abstract UIABigEventLobbyEnterWndControler GetBigEventLobbyEnterWnd();

	//  Slot: 2
	public abstract UIBigEventLobbyIconWndController GetBigEventLobbyIconWnd();

	//  Slot: 3
	public abstract Type GetLobbyEntranceType();

	//  Slot: 4
	public abstract bool IgnoreCheckOptionalDownload();

	//  Slot: 5
	public abstract bool OptionalResNeedDownload();

	//  Slot: 6
	public abstract bool CheckOpenedActivityView();

	//  Slot: 7
	public abstract void GotoBigEvent(string from, UIModelBigEvent.EBigEventEntranceID entranceId, ELimitedEvent.EventState activityState, string param, ulong subType3, object extra);

	//  Slot: 8
	public abstract bool CanGotoWhenBigEventClosed();

	//  Slot: 9
	public abstract bool CanIngoreDownloadRes(UIModelBigEvent.EBigEventEntranceID entranceId);
}

// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCModuleTimeLine : IUGCModule // TypeDefIndex: 38399
{

	// Methods

	//  Slot: 0
	public abstract UGCLogicEntity CreateTimeLine(string timeLineDataUUID);

	//  Slot: 1
	public abstract void SetTrackActor(UGCLogicEntity entity, int trackId, UGCLogicEntity actorEntity, out FDBLGEFGMIB errorCode);

	//  Slot: 2
	public abstract bool Play(string entityID);

	//  Slot: 3
	public abstract bool Pause(string entityID);

	//  Slot: 4
	public abstract bool Reset(string entityID);
}

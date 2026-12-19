// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCAnimationController // TypeDefIndex: 32854
{

	// Methods

	//  Slot: 0
	public abstract void SetAttachEntityID(string entityID);

	//  Slot: 1
	public abstract void LoadControllerByResUUID(string resUUID);

	//  Slot: 2
	public abstract void AttachAnimation(Animation ani);

	//  Slot: 3
	public abstract void SyncAnimationState(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed);

	//  Slot: 4
	public abstract void SyncClipSpeed(string stateName, string currentClipName, float currentClipProgress, float currentClipSpeed, float currentStateSpeed);

	//  Slot: 5
	public abstract void SyncClipLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed);

	//  Slot: 6
	public abstract void SyncStateLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed);

	//  Slot: 7
	public abstract void Update(float deltaTime);
}

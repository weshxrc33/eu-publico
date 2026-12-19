// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCTimeLine // TypeDefIndex: 38492
{

	// Methods

	//  Slot: 0
	public abstract void LoadResourceByUUID(string resUUID);

	//  Slot: 1
	public abstract void Play();

	//  Slot: 2
	public abstract void Pause();

	//  Slot: 3
	public abstract void Reset();

	//  Slot: 4
	public abstract bool IsPlaying();

	//  Slot: 5
	public abstract void Update(float deltaTime);

	//  Slot: 6
	public abstract float GetProgress();

	//  Slot: 7
	public abstract float GetLastPlayProgress();

	//  Slot: 8
	public abstract void GotoProgress(float progress);

	//  Slot: 9
	public abstract UGCTimeLineActorLib GetActorLib();

	//  Slot: 10
	public abstract void Destroy();
}

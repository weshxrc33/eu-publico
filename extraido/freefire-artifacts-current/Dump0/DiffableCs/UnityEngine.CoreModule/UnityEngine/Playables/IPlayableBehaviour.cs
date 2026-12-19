// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
public interface IPlayableBehaviour // TypeDefIndex: 42794
{

	// Methods

	[RequiredByNativeCode]
	//  Slot: 0
	public abstract void OnGraphStart(Playable playable);

	[RequiredByNativeCode]
	//  Slot: 1
	public abstract void OnGraphStop(Playable playable);

	[RequiredByNativeCode]
	//  Slot: 2
	public abstract void OnPlayableCreate(Playable playable);

	[RequiredByNativeCode]
	//  Slot: 3
	public abstract void OnPlayableDestroy(Playable playable);

	[RequiredByNativeCode]
	//  Slot: 4
	public abstract void OnBehaviourPlay(Playable playable, FrameData info);

	[RequiredByNativeCode]
	//  Slot: 5
	public abstract void OnBehaviourPause(Playable playable, FrameData info);

	[RequiredByNativeCode]
	//  Slot: 6
	public abstract void PrepareFrame(Playable playable, FrameData info);

	[RequiredByNativeCode]
	//  Slot: 7
	public abstract void ProcessFrame(Playable playable, FrameData info, object playerData);
}

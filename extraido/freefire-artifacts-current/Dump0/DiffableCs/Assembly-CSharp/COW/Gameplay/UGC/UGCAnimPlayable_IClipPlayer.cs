// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[DefaultMember("Item")]
public interface UGCAnimPlayable_IClipPlayer // TypeDefIndex: 32884
{

	// Properties
	public abstract string name { get; set; }
	public abstract bool isPlaying { get; }
	public abstract bool isEmpty { get; }
	public abstract bool isQueueEmpty { get; }
	public abstract float remainTime { get; }
	public abstract UGCAnimPlayable_State Item { get; }
	public abstract Playable RootPlayable { get; }
	public abstract bool IsAllDone { get; }
	public abstract int StateCount { get; }
	public abstract UGCAnimPlayable_State Item { get; }
	public abstract bool isWeightDirty { get; set; }
	public abstract float weight { get; }
	public abstract float userWeight { get; set; }

	// Methods

	//  Slot: 0
	public abstract string get_name();

	//  Slot: 1
	public abstract void set_name(string value);

	//  Slot: 2
	public abstract int AddClip(string name, AnimationClip clip, int stateMask = 0);

	//  Slot: 3
	public abstract int AddFFProxyState(Animator ffAnimator, int ffLayerIndex, int mask = 0);

	//  Slot: 4
	public abstract UGCAnimPlayable_State Play(string stateName, float duration = -1);

	//  Slot: 5
	public abstract UGCAnimPlayable_State CrossFade(string stateName, float fadeTime = 0.2, float duration = -1);

	//  Slot: 6
	public abstract UGCAnimPlayable_State PlayQueued(string stateName, float duration = -1);

	//  Slot: 7
	public abstract UGCAnimPlayable_State CrossFadeQueued(string stateName, float fadeTime = 0.2, float duration = -1);

	//  Slot: 8
	public abstract UGCAnimPlayable_State Play(int stateID, float duration = -1);

	//  Slot: 9
	public abstract UGCAnimPlayable_State CrossFade(int stateID, float fadeTime = 0.2, float duration = -1);

	//  Slot: 10
	public abstract UGCAnimPlayable_State PlayQueued(int stateID, float delayTime = 0, float duration = -1);

	//  Slot: 11
	public abstract UGCAnimPlayable_State CrossFadeQueued(int stateID, float fadeTime = 0.2, float delayTime = 0, float duration = -1);

	//  Slot: 12
	public abstract bool CaptureLayerSnap(UGCAnimPlayableSnapLayer snap);

	//  Slot: 13
	public abstract void ApplySnap(UGCAnimPlayableSnapLayer snap);

	//  Slot: 14
	public abstract bool get_isPlaying();

	//  Slot: 15
	public abstract bool get_isEmpty();

	//  Slot: 16
	public abstract bool get_isQueueEmpty();

	//  Slot: 17
	public abstract float get_remainTime();

	//  Slot: 18
	public abstract bool IsPlaying(string stateName);

	//  Slot: 19
	public abstract UGCAnimPlayable_State get_Item(string name);

	//  Slot: 20
	public abstract UGCAnimPlayable_State getStateByName(string stateName);

	//  Slot: 21
	public abstract float PlayerUpdate(double animationDeltaTime);

	//  Slot: 22
	public abstract Playable get_RootPlayable();

	//  Slot: 23
	public abstract bool get_IsAllDone();

	//  Slot: 24
	public abstract int get_StateCount();

	//  Slot: 25
	public abstract UGCAnimPlayable_State get_Item(int index);

	//  Slot: 26
	public abstract void ResotreWithGraphChanged(PlayableGraph graph);

	//  Slot: 27
	public abstract void Stop();

	//  Slot: 28
	public abstract void StopState(string stateName);

	//  Slot: 29
	public abstract void Pause();

	//  Slot: 30
	public abstract void FadeTo(float targetWeight, float inFadeTime);

	//  Slot: 31
	public abstract bool get_isWeightDirty();

	//  Slot: 32
	public abstract void set_isWeightDirty(bool value);

	//  Slot: 33
	public abstract float get_weight();

	//  Slot: 34
	public abstract float get_userWeight();

	//  Slot: 35
	public abstract void set_userWeight(float value);

	//  Slot: 36
	public abstract void Clear(bool isDestroy, int maskState = 0);

	//  Slot: 37
	public abstract void Resume();

	//  Slot: 38
	public abstract void ResetPlayingStates();
}

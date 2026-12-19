// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimationControllerComplex // TypeDefIndex: 32866
{

	// Fields
	public UGCAnimationControllerComplex.IAnimationCallback Callback; // 0x10
	public Action OnInited; // 0x18
	private Animator m_animator; // 0x20
	private UGCAnimationControllerComplex.PlayMachine m_playMachine; // 0x28
	private UGCAnimationControllerComplex.StatePlayInfo[] m_ffLayerMirrorStates; // 0x30
	private UGCAnimPlayable_Simple m_simplePlayable; // 0x38
	private UGCAnimPlayableDebugger m_debugger; // 0x40
	private UGCAnimationControllerComplex.StatePlayInfo m_lastPlayingState; // 0x48
	private bool m_isInited; // 0x50
	private int m_addClipMask; // 0x54
	private int m_frameID; // 0x58
	private string m_attachEntityID; // 0x60
	private UGCAnimationControllerComplex.CachePlayStateInfo m_cachePlayState; // 0x68
	private string m_localPlayCustomStateName; // 0x70
	private UGCResAnimationClip m_localPlayCustomClipRes; // 0x78
	private Dictionary<string, float> m_cacheBodyPartWeight; // 0x80

	// Properties
	public UGCAnimationControllerComplex.PlayMachine Machine { get; }
	public UGCAnimPlayable_Simple Playable { get; }
	private bool IsAllReady { get; }

	// Methods

	// RVA: 0x5774060 Offset: 0x5774060 VA: 0x5774060
	private UGCAnimationControllerComplex.PlayMachine buildMachine(UGCResAnimationController res) { }

	// RVA: 0x5774EAC Offset: 0x5774EAC VA: 0x5774EAC
	public static Transform FindChildRecursively(Transform parentTF, string childName) { }

	// RVA: 0x5775020 Offset: 0x5775020 VA: 0x5775020
	public UGCAnimationControllerComplex.PlayMachine get_Machine() { }

	// RVA: 0x5775080 Offset: 0x5775080 VA: 0x5775080
	public UGCAnimPlayable_Simple get_Playable() { }

	[IDTag(0)]
	// RVA: 0x57750E0 Offset: 0x57750E0 VA: 0x57750E0
	private void collectTransformAndChild(Transform boneTransform, LIDPNNHPPDM boneData, string parentPath, AvatarMask mask) { }

	[IDTag(1)]
	// RVA: 0x5775344 Offset: 0x5775344 VA: 0x5775344
	private AvatarMask collectTransformAndChild(List<LIDPNNHPPDM> rootBones) { }

	[IDTag(2)]
	// RVA: 0x5775514 Offset: 0x5775514 VA: 0x5775514
	private void collectTransformAndChild(Transform t, List<Transform> result) { }

	// RVA: 0x5775678 Offset: 0x5775678 VA: 0x5775678
	private void attachPlayable(UGCAnimPlayable_Simple simplePlayable) { }

	// RVA: 0x57760A0 Offset: 0x57760A0 VA: 0x57760A0
	private void tryInitWhenAllReady() { }

	// RVA: 0x5770234 Offset: 0x5770234 VA: 0x5770234
	public void LoadUGCResAnimationController(UGCResAnimationController resObj) { }

	// RVA: 0x5776694 Offset: 0x5776694 VA: 0x5776694
	public static bool IsNearlyEqual(float a, float b) { }

	// RVA: 0x5776708 Offset: 0x5776708 VA: 0x5776708
	private void playSubState(UGCAnimationControllerComplex.StateSubInfo subState, int startIndex = 0, bool forceQueued = false, float minFirstFadeTime = inf, bool skipFirstClipDelay = false, float overrideFirstFadeTime = -1) { }

	// RVA: 0x57763A0 Offset: 0x57763A0 VA: 0x57763A0
	public void PlayState(UGCAnimationControllerComplex.StatePlayInfo statePlayInfo, float speed, bool isStateLoop, float overrideFadeTime = -1) { }

	// RVA: 0x5776E78 Offset: 0x5776E78 VA: 0x5776E78
	private void playProxySubState(UGCAnimationControllerComplex.StatePlayInfo statePlayInfo, UGCAnimationControllerComplex.StateSubInfo subState, UGCAnimationControllerComplex.BodyPartInfo part, float overrideFadeTime = -1) { }

	// RVA: 0x577724C Offset: 0x577724C VA: 0x577724C
	private void stopState(UGCAnimationControllerComplex.StatePlayInfo statePlayInfo) { }

	// RVA: 0x577765C Offset: 0x577765C VA: 0x577765C
	public UGCAnimationControllerComplex.StatePlayInfo GetCurrentState() { }

	// RVA: 0x57776BC Offset: 0x57776BC VA: 0x57776BC
	private static void CheckStateEventWithNextTime(float nextTime, List<JNMBJONPIEC> eventList, string receiveEntityID, ref float inOutCheckEventPrevTime, ref int inOutCheckEventIdx) { }

	// RVA: 0x57779B4 Offset: 0x57779B4 VA: 0x57779B4
	private static int GetLastClipEventIndexBefore(List<JNMBJONPIEC> eventList, float timeSec) { }

	// RVA: 0x5777AE4 Offset: 0x5777AE4 VA: 0x5777AE4
	private static void CheckClipEventWithSampleTime(float sampleTime, float windowStart, float windowEnd, List<JNMBJONPIEC> eventList, string receiveEntityID, ref float inOutCheckEventPrevTime, ref int inOutCheckEventIdx) { }

	// RVA: 0x5777E24 Offset: 0x5777E24 VA: 0x5777E24
	private void checkStateEvent(float deltaTimeInput) { }

	// RVA: 0x5777EBC Offset: 0x5777EBC VA: 0x5777EBC
	private void checkClipEvent(UGCAnimationControllerComplex.ClipPlayInfo clipInfo) { }

	// RVA: 0x5778170 Offset: 0x5778170 VA: 0x5778170
	private bool get_IsAllReady() { }

	// RVA: 0x577823C Offset: 0x577823C VA: 0x577823C
	private void updateImpl(float deltaTime) { }

	// RVA: 0x5778B00 Offset: 0x5778B00 VA: 0x5778B00
	private void onSimpleAnimationPrepareFrame() { }

	// RVA: 0x57709E0 Offset: 0x57709E0 VA: 0x57709E0
	public void SetAttachEntityID(string entityID) { }

	// RVA: 0x57702C0 Offset: 0x57702C0 VA: 0x57702C0
	public void AttachAnimation(Animator ani) { }

	// RVA: 0x57717F0 Offset: 0x57717F0 VA: 0x57717F0
	public bool IsAnimationStateOriginLoop(string stateName) { }

	// RVA: 0x5771880 Offset: 0x5771880 VA: 0x5771880
	public void SyncAnimationState(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5771BE0 Offset: 0x5771BE0 VA: 0x5771BE0
	public void SyncClipSpeed(string stateName, string currentClipName, float currentClipProgress, float currentClipSpeed, float currentStateSpeed) { }

	// RVA: 0x5771E68 Offset: 0x5771E68 VA: 0x5771E68
	public void SyncClipLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x577210C Offset: 0x577210C VA: 0x577210C
	public void SyncStateLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5772280 Offset: 0x5772280 VA: 0x5772280
	public void Update(float deltaTime) { }

	// RVA: 0x57723A4 Offset: 0x57723A4 VA: 0x57723A4
	public void PlayClientCustomClip(AnimationClip clip, bool isLoop) { }

	// RVA: 0x5772998 Offset: 0x5772998 VA: 0x5772998
	public void StopClientCustomClip() { }

	// RVA: 0x5772A84 Offset: 0x5772A84 VA: 0x5772A84
	public void PauseClientCustomClip() { }

	// RVA: 0x5772C38 Offset: 0x5772C38 VA: 0x5772C38
	public void ResumeClientCustomClip() { }

	// RVA: 0x5772DEC Offset: 0x5772DEC VA: 0x5772DEC
	public void ResetClientCustomClip() { }

	// RVA: 0x5778B60 Offset: 0x5778B60 VA: 0x5778B60
	private UGCAnimationControllerComplex.StateSubInfo getClientCustomSubState() { }

	// RVA: 0x5778C40 Offset: 0x5778C40 VA: 0x5778C40
	public bool IsClientCustomClipPlaying() { }

	// RVA: 0x5772834 Offset: 0x5772834 VA: 0x5772834
	public void PlayClientCustomRes(UGCResAnimationClip resObj, bool isLoop) { }

	// RVA: 0x5773004 Offset: 0x5773004 VA: 0x5773004
	public void PauseCurrentAnimation(bool isPause) { }

	// RVA: 0x5773960 Offset: 0x5773960 VA: 0x5773960
	public void SetBodyPartWeight(string partName, float weight) { }

	// RVA: 0x5773CD0 Offset: 0x5773CD0 VA: 0x5773CD0
	public void StopAnimationState(string stateName) { }

	// RVA: 0x57773F8 Offset: 0x57773F8 VA: 0x57773F8
	private void stopRuntimeSubState(UGCAnimationControllerComplex.StateSubInfo subState) { }

	// RVA: 0x57770F4 Offset: 0x57770F4 VA: 0x57770F4
	private void stopBodyPartLayer(UGCAnimationControllerComplex.BodyPartInfo part) { }

	// RVA: 0x5778CCC Offset: 0x5778CCC VA: 0x5778CCC
	private void clearRuntimeSubStateRefs(UGCAnimationControllerComplex.StateSubInfo subState) { }

	// RVA: 0x5778DAC Offset: 0x5778DAC VA: 0x5778DAC
	private int findBodyPartIndexExact(string partName) { }

	// RVA: 0x5778F58 Offset: 0x5778F58 VA: 0x5778F58
	private static string normalizeBodyPartName(string partName) { }

	// RVA: 0x5779030 Offset: 0x5779030 VA: 0x5779030
	private List<UGCAnimationControllerComplex.BodyPartInfo> getControlBodyParts(List<int> bodyIndexes) { }

	// RVA: 0x5773108 Offset: 0x5773108 VA: 0x5773108
	public void StopAnimationLayers(List<int> bodyIndexes) { }

	// RVA: 0x5779428 Offset: 0x5779428 VA: 0x5779428
	public void PlayFFLayerMirror(string bodyPartName, int ffLayerIndex, float fadeTime) { }

	// RVA: 0x57794F4 Offset: 0x57794F4 VA: 0x57794F4
	private UGCAnimationControllerComplex.StatePlayInfo EnsureFFLayerMirror(string bodyPartName, int ffLayerIndex) { }

	// RVA: 0x5779860 Offset: 0x5779860 VA: 0x5779860
	public UGCAnimationControllerComplex.StatePlayInfo FadeOutBodyPartLayerByName(string bodyPartName, float fadeTime) { }

	// RVA: 0x5773308 Offset: 0x5773308 VA: 0x5773308
	public void PauseAnimationLayers(List<int> bodyIndexes) { }

	// RVA: 0x577351C Offset: 0x577351C VA: 0x577351C
	public void ResumeAnimationLayers(List<int> bodyIndexes) { }

	// RVA: 0x5773730 Offset: 0x5773730 VA: 0x5773730
	public void ResetAnimationLayers(List<int> bodyIndexes) { }

	// RVA: 0x5779A2C Offset: 0x5779A2C VA: 0x5779A2C
	public UGCAnimationControllerComplex.StatePlayInfo CreateDynamicState(string stateName) { }

	// RVA: 0x5779C40 Offset: 0x5779C40 VA: 0x5779C40
	public void RemoveDynamicState(string stateName) { }

	// RVA: 0x5779DB4 Offset: 0x5779DB4 VA: 0x5779DB4
	public void AddClipToDynamicState(UGCAnimationControllerComplex.StatePlayInfo state, UGCAnimationControllerComplex.DynamicClipInfo clipInfo) { }

	// RVA: 0x577A48C Offset: 0x577A48C VA: 0x577A48C
	public UGCAnimationControllerComplex.StatePlayInfo GetStateByName(string stateName) { }

	// RVA: 0x577A504 Offset: 0x577A504 VA: 0x577A504
	public void BeginPlaybackState() { }

	// RVA: 0x577A578 Offset: 0x577A578 VA: 0x577A578
	public void EndPlaybackState() { }

	[IDTag(1)]
	// RVA: 0x577A5EC Offset: 0x577A5EC VA: 0x577A5EC
	public void SetPlaybackTime(string stateName, float time, bool cacheSnap = true) { }

	[IDTag(0)]
	// RVA: 0x577A6F0 Offset: 0x577A6F0 VA: 0x577A6F0
	public void SetPlaybackTime(UGCAnimationControllerComplex.StatePlayInfo state, float time, bool cacheSnap = true) { }

	// RVA: 0x577AD20 Offset: 0x577AD20 VA: 0x577AD20
	public bool CapturePlaybackSnap(UGCAnimPlayableSnapPlayer snap) { }

	// RVA: 0x577A7C4 Offset: 0x577A7C4 VA: 0x577A7C4
	public UGCAnimPlayableSnapPlayer MakeSnap(UGCAnimationControllerComplex.StatePlayInfo state, float time, bool enableCache = true, bool autoCrossFade = false, UGCAnimPlayableSnapPlayer outSnap) { }

	// RVA: 0x577B78C Offset: 0x577B78C VA: 0x577B78C
	private static float calcAnimationTime(UGCAnimationControllerComplex.ClipPlayInfo needPlayClip, float timeInput, bool autoCrossFade) { }

	// RVA: 0x577B8B0 Offset: 0x577B8B0 VA: 0x577B8B0
	private static float calcClipLogicTime(UGCAnimationControllerComplex.ClipPlayInfo needPlayClip, float timeInput, bool autoCrossFade) { }

	// RVA: 0x577B94C Offset: 0x577B94C VA: 0x577B94C
	private static float calcSnapSpeed(UGCAnimationControllerComplex.ClipPlayInfo clip, UGCAnimationControllerComplex.StatePlayInfo state) { }

	// RVA: 0x577B9C4 Offset: 0x577B9C4 VA: 0x577B9C4
	private static float calcSnapDuration(UGCAnimationControllerComplex.ClipPlayInfo clip, UGCAnimationControllerComplex.StatePlayInfo state) { }

	// RVA: 0x577AD9C Offset: 0x577AD9C VA: 0x577AD9C
	private UGCAnimPlayableSnapLayer makeSubStateSnap(UGCAnimationControllerComplex.StatePlayInfo state, UGCAnimationControllerComplex.StateSubInfo subState, float time, bool autoCrossFade, ref int indexInState) { }

	// RVA: 0x57701C8 Offset: 0x57701C8 VA: 0x57701C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IAnimationCallback // TypeDefIndex: 32858
{

	// Methods

	//  Slot: 0
	public abstract void OnPreStatePlay(UGCAnimationControllerComplex.StatePlayInfo state);

	//  Slot: 1
	public abstract void OnPostUpdate(float deltaTime);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClipPlayInfo // TypeDefIndex: 32859
{

	// Fields
	public string UniqueName; // 0x10
	public float LocalStartTime; // 0x18
	public float DurationTime; // 0x1C
	public float OriginSpeed; // 0x20
	public bool OldVersionIsLoop; // 0x24
	public float FadeinTime; // 0x28
	public PDPJOIMEAJL WrapMode; // 0x2C
	public UGCResAnimationClip ClipRes; // 0x30
	public float FreezeAfterTime; // 0x38
	public float FreezeAnimationTime; // 0x3C
	public bool UseStateTimeToStart; // 0x40
	public bool CauseStateReplayWhenEnd; // 0x41
	public int BodyIndex; // 0x44
	public float ClipStartTime; // 0x48
	public float ClipEndTime; // 0x4C
	public UGCAnimPlayable_State RuntimeState; // 0x50
	public int RuntimeStateID; // 0x58

	// Properties
	public float EndTime { get; }

	// Methods

	// RVA: 0x577BAB8 Offset: 0x577BAB8 VA: 0x577BAB8
	public float GetStartTimeWithFadein(bool autoCrossFade) { }

	// RVA: 0x577BB34 Offset: 0x577BB34 VA: 0x577BB34
	public float get_EndTime() { }

	// RVA: 0x577BB90 Offset: 0x577BB90 VA: 0x577BB90
	public float GetClipWindowStart() { }

	// RVA: 0x577BBF4 Offset: 0x577BBF4 VA: 0x577BBF4
	public float GetClipWindowEnd() { }

	// RVA: 0x577BD20 Offset: 0x577BD20 VA: 0x577BD20
	public float GetClipWindowLength() { }

	// RVA: 0x577BDE0 Offset: 0x577BDE0 VA: 0x577BDE0
	public void ApplyClipWindowTo(UGCAnimPlayable_State state) { }

	// RVA: 0x577BEB8 Offset: 0x577BEB8 VA: 0x577BEB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StateSubInfo // TypeDefIndex: 32860
{

	// Fields
	public string BodyName; // 0x10
	public int BodyIndex; // 0x18
	public List<UGCAnimationControllerComplex.ClipPlayInfo> PlayClips; // 0x20
	public bool IsBlendTree; // 0x28
	public List<string> BlendTreeOriginalNames; // 0x30
	public List<AnimationClip> BlendTreeUGCClips; // 0x38
	public int BlendTreeRuntimeStateID; // 0x40
	public int BlendTreeFFLayerIndex; // 0x44
	public bool IsLayerMirror; // 0x48
	public int WaitPlayClipIndex; // 0x4C
	public float PendingOverrideFade; // 0x50
	public UGCAnimationControllerComplex.StatePlayInfo OwnerState; // 0x58
	public UGCAnimPlayable_IClipPlayer RuntimePlayer; // 0x60
	public int ReplayFrameID; // 0x68

	// Properties
	public UGCAnimationControllerComplex.ClipPlayInfo LastClip { get; }
	public bool IsLoop { get; }

	// Methods

	// RVA: 0x577BEC8 Offset: 0x577BEC8 VA: 0x577BEC8
	public UGCAnimationControllerComplex.ClipPlayInfo get_LastClip() { }

	// RVA: 0x577BF78 Offset: 0x577BF78 VA: 0x577BF78
	public bool get_IsLoop() { }

	// RVA: 0x577BFD8 Offset: 0x577BFD8 VA: 0x577BFD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StatePlayInfo // TypeDefIndex: 32861
{

	// Fields
	public string StateName; // 0x10
	public string OverrideFFStateName; // 0x18
	public bool IsOriginLoop; // 0x20
	public List<UGCAnimationControllerComplex.StateSubInfo> PlaySubStates; // 0x28
	public float Duration; // 0x30
	public float UserPlaySpeed; // 0x34
	public bool IsLoop; // 0x38
	public List<JNMBJONPIEC> Events; // 0x40
	public UGCAnimationControllerComplex.ClipPlayInfo LongestClip; // 0x48
	public Action FOnStatePlayCompleted; // 0x50
	public int CheckEventIdx; // 0x58
	public float PrevFramePlayTime; // 0x5C
	public float CurrentFramePlayTime; // 0x60
	public int CurrentPlayTimeFrameID; // 0x64
	public Dictionary<int, UGCAnimPlayableSnapPlayer> CacheSnapMap; // 0x68

	// Properties
	public bool IsIdle { get; }

	// Methods

	// RVA: 0x577BFF4 Offset: 0x577BFF4 VA: 0x577BFF4
	public UGCAnimationControllerComplex.StateSubInfo GetOrAddSubState(string bodyName, int bodyIndex) { }

	// RVA: 0x577C25C Offset: 0x577C25C VA: 0x577C25C
	public bool get_IsIdle() { }

	// RVA: 0x577C2E4 Offset: 0x577C2E4 VA: 0x577C2E4
	public void CorrectDurationAndStart(int version) { }

	// RVA: 0x577C6F8 Offset: 0x577C6F8 VA: 0x577C6F8
	public void onStatePlayCompleted() { }

	// RVA: 0x577C840 Offset: 0x577C840 VA: 0x577C840
	public void UpdateCurrentPlayTime(float deltaTime, int frameID) { }

	// RVA: 0x577C8D4 Offset: 0x577C8D4 VA: 0x577C8D4
	public bool IsFlyOverTime(float time, ref float needTime) { }

	// RVA: 0x577C768 Offset: 0x577C768 VA: 0x577C768
	public void ResetOnPlayed() { }

	// RVA: 0x577C9FC Offset: 0x577C9FC VA: 0x577C9FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BodyPartInfo // TypeDefIndex: 32862
{

	// Fields
	public string BodyName; // 0x10
	public int BodyIndex; // 0x18
	public NOCAFFPLBFG PartDefData; // 0x20
	public UGCAnimationControllerComplex.StateSubInfo IdleSubState; // 0x28
	public UGCAnimPlayable_IClipPlayer RuntimePlayer; // 0x30
	public UGCAnimationControllerComplex.StateSubInfo CurrentSubState; // 0x38
	public UGCAnimationControllerComplex.StateSubInfo DelayPlaySubState; // 0x40

	// Methods

	// RVA: 0x577CA98 Offset: 0x577CA98 VA: 0x577CA98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayMachine // TypeDefIndex: 32863
{

	// Fields
	public List<UGCAnimationControllerComplex.StatePlayInfo> StateList; // 0x10
	public Dictionary<string, UGCAnimationControllerComplex.StatePlayInfo> StateDictionary; // 0x18
	public List<UGCAnimationControllerComplex.BodyPartInfo> BodyPartList; // 0x20
	public int BaseWholePartIndex; // 0x28
	public UGCAnimPlayable_Simple RuntimePlay; // 0x30

	// Methods

	// RVA: 0x577CAA0 Offset: 0x577CAA0 VA: 0x577CAA0
	public int GetBodyPartIndex(string partName) { }

	// RVA: 0x577CB8C Offset: 0x577CB8C VA: 0x577CB8C
	public UGCAnimationControllerComplex.BodyPartInfo GetBodyPart(int partIndex) { }

	// RVA: 0x577CC2C Offset: 0x577CC2C VA: 0x577CC2C
	public UGCAnimationControllerComplex.StatePlayInfo GetStateByName(string stateName) { }

	// RVA: 0x577CCF0 Offset: 0x577CCF0 VA: 0x577CCF0
	public UGCAnimationControllerComplex.StatePlayInfo GetOrAddDynamicState(string stateName, UGCResAnimationClip resClip) { }

	// RVA: 0x577D120 Offset: 0x577D120 VA: 0x577D120
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CachePlayStateInfo // TypeDefIndex: 32864
{

	// Fields
	public int cacheType; // 0x10
	public string stateName; // 0x18
	public float speed; // 0x20
	public bool overrideLoop; // 0x24
	public bool isLoop; // 0x25
	public float currentStateSpeed; // 0x28
	public bool isStateLoop; // 0x2C
	public string currentClipName; // 0x30
	public float currentClipProgress; // 0x38
	public bool isClipLoop; // 0x3C
	public float currentClipSpeed; // 0x40

	// Methods

	// RVA: 0x577D128 Offset: 0x577D128 VA: 0x577D128
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DynamicClipInfo // TypeDefIndex: 32865
{

	// Fields
	public float LocalStartTime; // 0x10
	public float DurationTime; // 0x14
	public float Speed; // 0x18
	public float FadeinTime; // 0x1C
	public PDPJOIMEAJL WrapMode; // 0x20
	public UGCResAnimationClip ClipRes; // 0x28
	public float FreezeAfterTime; // 0x30
	public string BodyPartName; // 0x38

	// Methods

	// RVA: 0x577D130 Offset: 0x577D130 VA: 0x577D130
	public void .ctor() { }
}

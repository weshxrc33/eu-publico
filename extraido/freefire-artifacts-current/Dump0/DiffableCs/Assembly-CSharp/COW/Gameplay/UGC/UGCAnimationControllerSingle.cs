// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimationControllerSingle // TypeDefIndex: 32875
{

	// Fields
	private Dictionary<string, UGCAnimationControllerSingle.AnimationStateInfo> m_name2StateInfo; // 0x10
	private List<UGCAnimationControllerSingle.AnimationClipInfo> m_unityAnimationQueue; // 0x18
	private bool m_useUnityAnimation; // 0x20
	private string entityID; // 0x28
	private UGCAnimationControllerSingle.AnimationStateInfo m_currentAnimationState; // 0x30
	private UGCAnimationControllerSingle.CachePlayStateInfo m_cachePlayState; // 0x38
	private Animation m_cacheAnimation; // 0x40
	private UGCAnimPlayable_Simple m_simpleAnimation; // 0x48
	private UGCResAnimationController m_resController; // 0x50
	private string m_localStateName; // 0x58
	private UGCResAnimationClip m_localSimulateClipRes; // 0x60
	private UGCAnimationControllerSingle.PrevStateInfo m_prevInfo; // 0x68
	private object[] m_EventArgs1; // 0x80
	private object[] m_EventArgs2; // 0x88

	// Properties
	private bool IsValid { get; }
	private bool IsAllResLoaded { get; }
	public bool IsSupportAnimation { get; }
	public bool IsSupportAnimator { get; }

	// Methods

	// RVA: 0x577DDD0 Offset: 0x577DDD0 VA: 0x577DDD0
	private void CrossFadeImpl(UGCAnimationControllerSingle.AnimationClipInfo stInfo) { }

	// RVA: 0x577E138 Offset: 0x577E138 VA: 0x577E138
	private void PlayQueuedImpl(UGCAnimationControllerSingle.AnimationClipInfo stInfo) { }

	// RVA: 0x577E4DC Offset: 0x577E4DC VA: 0x577E4DC
	private void CrossFadeQueuedImpl(UGCAnimationControllerSingle.AnimationClipInfo stInfo) { }

	// RVA: 0x577E8AC Offset: 0x577E8AC VA: 0x577E8AC
	private void updateUnityAnimationQueue() { }

	// RVA: 0x577EC94 Offset: 0x577EC94 VA: 0x577EC94
	private void SetupAnimationImpl() { }

	[IDTag(0)]
	// RVA: 0x577ED88 Offset: 0x577ED88 VA: 0x577ED88
	private bool IsPlayingImpl(string stName) { }

	[IDTag(1)]
	// RVA: 0x577EF14 Offset: 0x577EF14 VA: 0x577EF14
	private bool IsPlayingImpl() { }

	// RVA: 0x577F028 Offset: 0x577F028 VA: 0x577F028
	public void SetAttachEntityID(string entityID) { }

	// RVA: 0x577F090 Offset: 0x577F090 VA: 0x577F090
	private bool get_IsValid() { }

	// RVA: 0x577F15C Offset: 0x577F15C VA: 0x577F15C
	private bool get_IsAllResLoaded() { }

	// RVA: 0x577F1D8 Offset: 0x577F1D8 VA: 0x577F1D8
	public bool InitWithAnimation(GameObject obj) { }

	// RVA: 0x577F448 Offset: 0x577F448 VA: 0x577F448
	public bool InitWithAnimator(GameObject obj) { }

	// RVA: 0x577F838 Offset: 0x577F838 VA: 0x577F838
	public void InitWithAnimatorOrAnimation(GameObject obj) { }

	// RVA: 0x577F8C0 Offset: 0x577F8C0 VA: 0x577F8C0
	public void LoadControllerByResUUID(string resUUID) { }

	// RVA: 0x577F9F4 Offset: 0x577F9F4 VA: 0x577F9F4
	public void LoadUGCResAnimationController(UGCResAnimationController controllerRes) { }

	[IDTag(0)]
	// RVA: 0x577F330 Offset: 0x577F330 VA: 0x577F330
	public void AttachAnimation(Animation ani) { }

	[IDTag(1)]
	// RVA: 0x577F5A0 Offset: 0x577F5A0 VA: 0x577F5A0
	public void AttachAnimation(Animator ani) { }

	// RVA: 0x57802E4 Offset: 0x57802E4 VA: 0x57802E4
	public bool get_IsSupportAnimation() { }

	// RVA: 0x578035C Offset: 0x578035C VA: 0x578035C
	public bool get_IsSupportAnimator() { }

	// RVA: 0x57803D4 Offset: 0x57803D4 VA: 0x57803D4
	public bool IsAnimationStateOriginLoop(string stateName) { }

	// RVA: 0x57804BC Offset: 0x57804BC VA: 0x57804BC
	public void SyncAnimationState(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5780B9C Offset: 0x5780B9C VA: 0x5780B9C
	public void SyncClipSpeed(string stateName, string currentClipName, float currentClipProgress, float currentClipSpeed, float currentStateSpeed) { }

	// RVA: 0x5780E10 Offset: 0x5780E10 VA: 0x5780E10
	public void SyncClipLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5781354 Offset: 0x5781354 VA: 0x5781354
	public void SyncStateLoop(string stateName, float currentStateSpeed, bool isStateLoop, string currentClipName, float currentClipProgress, bool isClipLoop, float currentClipSpeed) { }

	// RVA: 0x5780920 Offset: 0x5780920 VA: 0x5780920
	private bool ChangeCurrentAnimationState(string stateName, float speed, bool overrideLoop, bool isLoop) { }

	// RVA: 0x578003C Offset: 0x578003C VA: 0x578003C
	private void PlayAnimationState(string stateName, float speed, bool overrideLoop, bool isLoop) { }

	// RVA: 0x57810E4 Offset: 0x57810E4 VA: 0x57810E4
	private void RewindCurrentState(int startIndex = 0, bool forceQueued = false) { }

	// RVA: 0x5781810 Offset: 0x5781810 VA: 0x5781810
	public void Update(float deltaTime) { }

	// RVA: 0x57819F8 Offset: 0x57819F8 VA: 0x57819F8
	private void onSimpleAnimationPrepareFrame() { }

	// RVA: 0x578189C Offset: 0x578189C VA: 0x578189C
	private void updateImpl(float deltaTime) { }

	// RVA: 0x5781A60 Offset: 0x5781A60 VA: 0x5781A60
	private void UpdateAnimationState(float DeltaTime) { }

	// RVA: 0x5782294 Offset: 0x5782294 VA: 0x5782294
	public void PlayClientCustomClip(AnimationClip clip, bool isLoop) { }

	// RVA: 0x5782874 Offset: 0x5782874 VA: 0x5782874
	public void PlayClientCustomRes(UGCResAnimationClip resObj, bool isLoop) { }

	// RVA: 0x5782998 Offset: 0x5782998 VA: 0x5782998
	public void StopClientCustomClip() { }

	// RVA: 0x5782B44 Offset: 0x5782B44 VA: 0x5782B44
	public void PauseClientCustomClip() { }

	// RVA: 0x5782D24 Offset: 0x5782D24 VA: 0x5782D24
	public void ResumeClientCustomClip() { }

	// RVA: 0x5782F0C Offset: 0x5782F0C VA: 0x5782F0C
	public void ResetClientCustomClip() { }

	// RVA: 0x57830EC Offset: 0x57830EC VA: 0x57830EC
	public void PauseCurrentAnimation(bool isPause) { }

	// RVA: 0x5781C68 Offset: 0x5781C68 VA: 0x5781C68
	private void UpdateClientEvent(bool isSwitch) { }

	// RVA: 0x5783340 Offset: 0x5783340 VA: 0x5783340
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x57834E8 Offset: 0x57834E8 VA: 0x57834E8
	private void <LoadControllerByResUUID>b__28_0(bool succ, UGCResAnimationController resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AnimationStateWrap // TypeDefIndex: 32870
{

	// Fields
	public bool m_isUnityState; // 0x10
	private AnimationState m_unityState; // 0x18
	public UGCAnimPlayable_State m_selfState; // 0x20
	public WrapMode cacheWrapMode; // 0x28
	public float cacheSpeed; // 0x2C

	// Properties
	public AnimationState UnityState { get; set; }
	public UGCAnimPlayable_State SelfState { get; set; }
	public WrapMode wrapMode { get; set; }
	public float time { get; set; }
	public float normalizedTime { get; set; }
	public float speed { get; set; }
	public float length { get; }

	// Methods

	// RVA: 0x57834F8 Offset: 0x57834F8 VA: 0x57834F8
	public AnimationState get_UnityState() { }

	// RVA: 0x577E0C4 Offset: 0x577E0C4 VA: 0x577E0C4
	public void set_UnityState(AnimationState value) { }

	// RVA: 0x5783558 Offset: 0x5783558 VA: 0x5783558
	public UGCAnimPlayable_State get_SelfState() { }

	// RVA: 0x57835B8 Offset: 0x57835B8 VA: 0x57835B8
	public void set_SelfState(UGCAnimPlayable_State value) { }

	// RVA: 0x5783630 Offset: 0x5783630 VA: 0x5783630
	public WrapMode get_wrapMode() { }

	// RVA: 0x577EBDC Offset: 0x577EBDC VA: 0x577EBDC
	public void set_wrapMode(WrapMode value) { }

	// RVA: 0x57831F0 Offset: 0x57831F0 VA: 0x57831F0
	public float get_time() { }

	// RVA: 0x57836E0 Offset: 0x57836E0 VA: 0x57836E0
	public void set_time(float value) { }

	// RVA: 0x577EA68 Offset: 0x577EA68 VA: 0x577EA68
	public float get_normalizedTime() { }

	// RVA: 0x5780AD4 Offset: 0x5780AD4 VA: 0x5780AD4
	public void set_normalizedTime(float value) { }

	// RVA: 0x57837B0 Offset: 0x57837B0 VA: 0x57837B0
	public float get_speed() { }

	// RVA: 0x577EB10 Offset: 0x577EB10 VA: 0x577EB10
	public void set_speed(float value) { }

	// RVA: 0x5783298 Offset: 0x5783298 VA: 0x5783298
	public float get_length() { }

	// RVA: 0x577DF90 Offset: 0x577DF90 VA: 0x577DF90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AnimationClipInfo // TypeDefIndex: 32871
{

	// Fields
	public UGCResAnimationClip Clip; // 0x10
	public string ClipUUID; // 0x18
	public string ClipName; // 0x20
	public bool IsLoop; // 0x28
	public float PlaySpeed; // 0x2C
	public float Length; // 0x30
	public float FadeInTime; // 0x34
	public UGCAnimationControllerSingle.AnimationStateWrap PlayState; // 0x38
	public bool IsDelayQueueForUnityAnimation; // 0x40
	public bool IsDelayCrossForUnityAnimation; // 0x41
	public float PrevEventTime; // 0x44

	// Methods

	// RVA: 0x5783860 Offset: 0x5783860 VA: 0x5783860
	public void CopyTo(UGCAnimationControllerSingle.AnimationClipInfo dst) { }

	// RVA: 0x577FFD8 Offset: 0x577FFD8 VA: 0x577FFD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AnimationStateInfo // TypeDefIndex: 32872
{

	// Fields
	public string StateName; // 0x10
	public List<UGCAnimationControllerSingle.AnimationClipInfo> ClipInfos; // 0x18
	public bool IsLoop; // 0x20
	public float PlaySpeed; // 0x24
	public float CurrentClipLeftTime; // 0x28
	public bool AutoStopWhenTimeout; // 0x2C

	// Methods

	// RVA: 0x5781560 Offset: 0x5781560 VA: 0x5781560
	public void CopyTo(UGCAnimationControllerSingle.AnimationStateInfo dst) { }

	// RVA: 0x577FFC8 Offset: 0x577FFC8 VA: 0x577FFC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CachePlayStateInfo // TypeDefIndex: 32873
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

	// RVA: 0x5780918 Offset: 0x5780918 VA: 0x5780918
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct PrevStateInfo // TypeDefIndex: 32874
{

	// Fields
	public string StateName; // 0x0
	public string ClipName; // 0x8
	public float Progress; // 0x10
	public bool IsLoop; // 0x14
}

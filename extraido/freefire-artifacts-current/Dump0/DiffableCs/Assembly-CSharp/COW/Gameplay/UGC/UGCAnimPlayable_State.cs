// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimPlayable_State // TypeDefIndex: 32894
{

	// Fields
	protected int m_id; // 0x10
	public int MaskState; // 0x14
	public AnimationClipPlayable ClipPlayable; // 0x18
	private PlayableGraph m_graph; // 0x28
	public AnimationClip m_clip; // 0x38
	public WrapMode m_PlayingWrapMode; // 0x40
	private float m_clipStartTime; // 0x44
	private float m_clipEndTime; // 0x48
	public float prevCheckTime; // 0x4C
	public int prevCheckIndex; // 0x50
	public int prevCheckLoopCount; // 0x54
	private float m_cacheSpeed; // 0x58
	private float m_cacheDuration; // 0x5C
	private float m_logicDuration; // 0x60
	private float m_logicTime; // 0x64
	private bool m_isPaused; // 0x68
	public float freezeAfterTime; // 0x6C
	public float freezeAnimationTime; // 0x70
	public bool m_enableDelayTime; // 0x74
	public float delayTime; // 0x78
	public float delayTimeDeltaScale; // 0x7C
	public string name; // 0x80
	public int visitID; // 0x88
	private UGCAnimPlayable_State.EStatus m_playingStatus; // 0x8C
	private bool m_playingStatusDirty; // 0x90
	public int IndexInParentMixer; // 0x94
	public int IndexConnected; // 0x98
	private UGCAnimPlayable_State.EFadeStatus m_fadeStatus; // 0x9C
	private bool m_isFading; // 0xA0
	public bool IsWeightDirty; // 0xA1
	public float weight; // 0xA4
	public float fadeTime; // 0xA8
	private float m_fadeSpeed; // 0xAC
	public float m_targetFadeWeight; // 0xB0
	private float m_nextSimulateCompletedTime; // 0xB4
	private bool m_enableSimulateCompleted; // 0xB8
	private float m_simulateCompletedDuration; // 0xBC
	public Action onStatePlayCompleted; // 0xC0
	private bool m_isPlayingOrQueued; // 0xC8
	protected UGCAnimPlayable_State m_cloneFromState; // 0xD0
	public List<UGCAnimPlayable_State> m_cloneStatePool; // 0xD8

	// Properties
	public int ID { get; set; }
	public virtual Playable RootPlayable { get; }
	public WrapMode PlayingWrapMode { get; set; }
	public bool IsLooping { get; }
	public float ClipStartTime { get; }
	public float ClipEndTime { get; }
	public float ClipPlayLength { get; }
	public float time { get; set; }
	public float normalizedTime { get; set; }
	public float logicTime { get; }
	public int timeAsLoopCount { get; }
	public float speed { get; set; }
	public float length { get; }
	public virtual float duration { get; set; }
	public float logicDuration { get; set; }
	public bool IsPaused { get; }
	public float clampDuration { get; }
	public WrapMode wrapMode { get; set; }
	public bool IsPlaying { get; }
	public bool IsPlayingStatusDirty { get; set; }
	public bool isFading { get; }
	public bool IsPlayingOrQueued { get; set; }
	public bool IsDone { get; }
	public virtual float remainingTime { get; }

	// Methods

	// RVA: 0x5792CAC Offset: 0x5792CAC VA: 0x5792CAC
	public int get_ID() { }

	// RVA: 0x5792D04 Offset: 0x5792D04 VA: 0x5792D04
	public void set_ID(int value) { }

	// RVA: 0x5792D64 Offset: 0x5792D64 VA: 0x5792D64 Slot: 4
	public virtual Playable get_RootPlayable() { }

	// RVA: 0x5792DC8 Offset: 0x5792DC8 VA: 0x5792DC8 Slot: 5
	public virtual bool HasValidRoot() { }

	// RVA: 0x5792E54 Offset: 0x5792E54 VA: 0x5792E54 Slot: 6
	public virtual void PlayRoot() { }

	// RVA: 0x5792EE0 Offset: 0x5792EE0 VA: 0x5792EE0 Slot: 7
	public virtual void DestroyPlayables() { }

	// RVA: 0x5792F9C Offset: 0x5792F9C VA: 0x5792F9C
	public WrapMode get_PlayingWrapMode() { }

	// RVA: 0x5793020 Offset: 0x5793020 VA: 0x5793020
	public void set_PlayingWrapMode(WrapMode value) { }

	// RVA: 0x5793250 Offset: 0x5793250 VA: 0x5793250
	public bool get_IsLooping() { }

	// RVA: 0x5793380 Offset: 0x5793380 VA: 0x5793380
	public float get_ClipStartTime() { }

	// RVA: 0x57933D8 Offset: 0x57933D8 VA: 0x57933D8
	public float get_ClipEndTime() { }

	// RVA: 0x5793430 Offset: 0x5793430 VA: 0x5793430
	public float get_ClipPlayLength() { }

	// RVA: 0x579349C Offset: 0x579349C VA: 0x579349C
	private bool IsClipTrimmed() { }

	// RVA: 0x57935CC Offset: 0x57935CC VA: 0x57935CC
	public void SetClipWindow(float startSec, float endSec) { }

	// RVA: 0x579364C Offset: 0x579364C VA: 0x579364C
	private void NormalizeClipWindow() { }

	// RVA: 0x579376C Offset: 0x579376C VA: 0x579376C
	private void ApplyClipWindow() { }

	// RVA: 0x579308C Offset: 0x579308C VA: 0x579308C
	private void applyPlayableWrapDuration() { }

	// RVA: 0x57938B0 Offset: 0x57938B0 VA: 0x57938B0
	public float get_time() { }

	// RVA: 0x579393C Offset: 0x579393C VA: 0x579393C
	public void set_time(float value) { }

	// RVA: 0x57939E0 Offset: 0x57939E0 VA: 0x57939E0
	public float get_normalizedTime() { }

	// RVA: 0x5793AD8 Offset: 0x5793AD8 VA: 0x5793AD8
	public void set_normalizedTime(float value) { }

	// RVA: 0x5793BDC Offset: 0x5793BDC VA: 0x5793BDC
	public float get_logicTime() { }

	// RVA: 0x5793C34 Offset: 0x5793C34 VA: 0x5793C34
	public int get_timeAsLoopCount() { }

	// RVA: 0x5793D74 Offset: 0x5793D74 VA: 0x5793D74
	public float get_speed() { }

	// RVA: 0x5793E34 Offset: 0x5793E34 VA: 0x5793E34
	public void set_speed(float value) { }

	// RVA: 0x5793F08 Offset: 0x5793F08 VA: 0x5793F08
	public float get_length() { }

	// RVA: 0x5793F68 Offset: 0x5793F68 VA: 0x5793F68 Slot: 8
	public virtual float get_duration() { }

	// RVA: 0x5793FC8 Offset: 0x5793FC8 VA: 0x5793FC8 Slot: 9
	public virtual void set_duration(float value) { }

	// RVA: 0x5794044 Offset: 0x5794044 VA: 0x5794044
	public float get_logicDuration() { }

	// RVA: 0x57940A4 Offset: 0x57940A4 VA: 0x57940A4
	public void set_logicDuration(float value) { }

	// RVA: 0x5794118 Offset: 0x5794118 VA: 0x5794118
	public bool get_IsPaused() { }

	// RVA: 0x5794178 Offset: 0x5794178 VA: 0x5794178
	public float get_clampDuration() { }

	// RVA: 0x57941F8 Offset: 0x57941F8 VA: 0x57941F8
	public WrapMode get_wrapMode() { }

	// RVA: 0x5794284 Offset: 0x5794284 VA: 0x5794284
	public void set_wrapMode(WrapMode value) { }

	// RVA: 0x57942E8 Offset: 0x57942E8 VA: 0x57942E8
	public void ResetTempValue() { }

	// RVA: 0x5794364 Offset: 0x5794364 VA: 0x5794364
	public void SetUserDelayTime(float inDelayTime) { }

	// RVA: 0x5794408 Offset: 0x5794408 VA: 0x5794408 Slot: 10
	public virtual void ResotreWithGraphChanged(PlayableGraph graph) { }

	// RVA: 0x5794560 Offset: 0x5794560 VA: 0x5794560
	private void initClip() { }

	// RVA: 0x57945E8 Offset: 0x57945E8 VA: 0x57945E8
	public void Init(string inName, AnimationClip clip, PlayableGraph graph) { }

	// RVA: 0x57946C4 Offset: 0x57946C4 VA: 0x57946C4
	public void ReplaceAnimationClip(AnimationClip clip) { }

	// RVA: 0x5794960 Offset: 0x5794960 VA: 0x5794960
	public bool get_IsPlaying() { }

	// RVA: 0x57949C0 Offset: 0x57949C0 VA: 0x57949C0
	public bool get_IsPlayingStatusDirty() { }

	// RVA: 0x5794A20 Offset: 0x5794A20 VA: 0x5794A20
	public void set_IsPlayingStatusDirty(bool value) { }

	// RVA: 0x5794A88 Offset: 0x5794A88 VA: 0x5794A88
	public bool get_isFading() { }

	// RVA: 0x5794AE8 Offset: 0x5794AE8 VA: 0x5794AE8
	public void FadeTo(float targetWeight, float inFadeTime) { }

	// RVA: 0x5794D20 Offset: 0x5794D20 VA: 0x5794D20
	public void FadeIn(float inFadeTime) { }

	// RVA: 0x5794E54 Offset: 0x5794E54 VA: 0x5794E54
	public void FadeOut(float inFadeTime) { }

	// RVA: 0x5794CA4 Offset: 0x5794CA4 VA: 0x5794CA4
	public void SetWeight(float newWeight) { }

	// RVA: 0x5794EE0 Offset: 0x5794EE0 VA: 0x5794EE0
	private void forceWeight(float weight) { }

	// RVA: 0x5794F90 Offset: 0x5794F90 VA: 0x5794F90
	public void EnableSimulateCompleted(bool enable, float simulateDuration) { }

	// RVA: 0x579500C Offset: 0x579500C VA: 0x579500C
	private void updateSimulateCompleted(float deltaTime) { }

	// RVA: 0x57950C8 Offset: 0x57950C8 VA: 0x57950C8
	public void Stop() { }

	// RVA: 0x5795290 Offset: 0x5795290 VA: 0x5795290
	public void Enable() { }

	// RVA: 0x57951BC Offset: 0x57951BC VA: 0x57951BC
	public void Disable() { }

	// RVA: 0x579537C Offset: 0x579537C VA: 0x579537C Slot: 11
	public virtual void PausePlayback() { }

	// RVA: 0x5795448 Offset: 0x5795448 VA: 0x5795448 Slot: 12
	public virtual void ResumePlayback() { }

	// RVA: 0x5795514 Offset: 0x5795514 VA: 0x5795514 Slot: 13
	public virtual void ResetToStart(bool keepPaused) { }

	// RVA: 0x579569C Offset: 0x579569C VA: 0x579569C Slot: 14
	public virtual void StateUpdate(double animationDeltaTime) { }

	// RVA: 0x5795C7C Offset: 0x5795C7C VA: 0x5795C7C
	protected void UpdateFadeWeight(double animationDeltaTime) { }

	// RVA: 0x5795E14 Offset: 0x5795E14 VA: 0x5795E14 Slot: 15
	public virtual void Rewind(bool callPlay, bool resetLogicTime = true) { }

	// RVA: 0x5795F4C Offset: 0x5795F4C VA: 0x5795F4C
	public bool get_IsPlayingOrQueued() { }

	// RVA: 0x5794DEC Offset: 0x5794DEC VA: 0x5794DEC
	public void set_IsPlayingOrQueued(bool value) { }

	// RVA: 0x5795FAC Offset: 0x5795FAC VA: 0x5795FAC
	public bool get_IsDone() { }

	// RVA: 0x5796014 Offset: 0x5796014 VA: 0x5796014 Slot: 16
	public virtual float get_remainingTime() { }

	// RVA: 0x57960E0 Offset: 0x57960E0 VA: 0x57960E0 Slot: 17
	public virtual UGCAnimPlayable_State CloneState() { }

	// RVA: 0x57962F8 Offset: 0x57962F8 VA: 0x57962F8
	private void AddClonedToPool(UGCAnimPlayable_State state) { }

	// RVA: 0x579645C Offset: 0x579645C VA: 0x579645C
	public void Free() { }

	// RVA: 0x5796514 Offset: 0x5796514 VA: 0x5796514 Slot: 18
	public virtual void CaptureStateSnap(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x5796600 Offset: 0x5796600 VA: 0x5796600
	protected void CaptureSnapCommon(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x5796794 Offset: 0x5796794 VA: 0x5796794 Slot: 19
	public virtual void ApplySnap(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x57968C8 Offset: 0x57968C8 VA: 0x57968C8
	protected void ApplySnapCommon(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x57962C0 Offset: 0x57962C0 VA: 0x57962C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EStatus // TypeDefIndex: 32892
{

	// Fields
	public int value__; // 0x0
	public const UGCAnimPlayable_State.EStatus idle = 0;
	public const UGCAnimPlayable_State.EStatus playing = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFadeStatus // TypeDefIndex: 32893
{

	// Fields
	public int value__; // 0x0
	public const UGCAnimPlayable_State.EFadeStatus none = 0;
	public const UGCAnimPlayable_State.EFadeStatus fading = 1;
	public const UGCAnimPlayable_State.EFadeStatus fadein = 2;
	public const UGCAnimPlayable_State.EFadeStatus fadeout = 3;
}

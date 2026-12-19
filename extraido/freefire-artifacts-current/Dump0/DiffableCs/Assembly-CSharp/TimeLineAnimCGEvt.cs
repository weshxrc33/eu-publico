// Dll : Assembly-CSharp.dll
// Namespace: 
public class TimeLineAnimCGEvt : PreviewBaseComponent // TypeDefIndex: 524
{

	// Fields
	private Coroutine m_AudioDelayCoroutine; // 0x28
	[HideInInspector]
	public bool IsGachaFeature; // 0x30
	public EAnimAudioBusType AudioBus; // 0x34
	[CompilerGenerated]
	private ResourceID <AudioSource>k__BackingField; // 0x38
	public bool StopSoundOnDisable; // 0x3C
	private PlayableDirector playableDirector; // 0x40
	private double lastTime; // 0x48
	private bool m_IsPlay; // 0x50
	private bool isCallbackRegistered; // 0x51
	private bool avatarTLMuanl; // 0x52

	// Properties
	public ResourceID AudioSource { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3FA89CC Offset: 0x3FA89CC VA: 0x3FA89CC
	public ResourceID get_AudioSource() { }

	[CompilerGenerated]
	// RVA: 0x3FA89D4 Offset: 0x3FA89D4 VA: 0x3FA89D4
	public void set_AudioSource(ResourceID value) { }

	// RVA: 0x3FA89DC Offset: 0x3FA89DC VA: 0x3FA89DC
	private void OnDisable() { }

	// RVA: 0x3FA8AB8 Offset: 0x3FA8AB8 VA: 0x3FA8AB8
	private void OnDestroy() { }

	// RVA: 0x3FA8C18 Offset: 0x3FA8C18 VA: 0x3FA8C18
	public void AnimCGFinish() { }

	// RVA: 0x3FA8CB0 Offset: 0x3FA8CB0 VA: 0x3FA8CB0
	public void SubtitlePlay(string animEvtName) { }

	// RVA: 0x3FA8D5C Offset: 0x3FA8D5C VA: 0x3FA8D5C
	public void SubtitleFinish() { }

	// RVA: 0x3FA8DF4 Offset: 0x3FA8DF4 VA: 0x3FA8DF4
	public void WeaponCGFinish() { }

	// RVA: 0x3FA8F00 Offset: 0x3FA8F00 VA: 0x3FA8F00
	public void WeaponCgStart() { }

	// RVA: 0x3FA8FEC Offset: 0x3FA8FEC VA: 0x3FA8FEC
	public void ShowSpecialBg(bool show) { }

	// RVA: 0x3FA9094 Offset: 0x3FA9094 VA: 0x3FA9094
	public void DisableWeaponRotate() { }

	// RVA: 0x3FA91E4 Offset: 0x3FA91E4 VA: 0x3FA91E4
	public void EnableWeaponRotate() { }

	// RVA: 0x3FA909C Offset: 0x3FA909C VA: 0x3FA909C
	public void SetWeaponRotateState(bool flag) { }

	// RVA: 0x3FA91EC Offset: 0x3FA91EC VA: 0x3FA91EC
	public void SetSpeicalWeaponRotate() { }

	// RVA: 0x3FA9228 Offset: 0x3FA9228 VA: 0x3FA9228
	public void AnimationOver() { }

	// RVA: 0x3FA92C0 Offset: 0x3FA92C0 VA: 0x3FA92C0
	public void SetAnimRotateEnable() { }

	// RVA: 0x3FA92D8 Offset: 0x3FA92D8 VA: 0x3FA92D8
	public void EnableAvatarInputHandler() { }

	// RVA: 0x3FA936C Offset: 0x3FA936C VA: 0x3FA936C
	public void PlayVfxEffect(string vfxid) { }

	// RVA: 0x3FA95A4 Offset: 0x3FA95A4 VA: 0x3FA95A4
	public void LoopFrameAndDisableSync() { }

	// RVA: 0x3FA9684 Offset: 0x3FA9684 VA: 0x3FA9684
	public void JumpToFrame(float time) { }

	// RVA: 0x3FA97F4 Offset: 0x3FA97F4 VA: 0x3FA97F4
	public void JumpToFrameAll(float time) { }

	// RVA: 0x3FA9AA0 Offset: 0x3FA9AA0 VA: 0x3FA9AA0
	public void PlayAnimAudioBackGroundEvt(string voice_resourceid) { }

	// RVA: 0x3FA9C28 Offset: 0x3FA9C28 VA: 0x3FA9C28
	public void IIVTWGachaFullBGSound() { }

	// RVA: 0x3FA9CC0 Offset: 0x3FA9CC0 VA: 0x3FA9CC0
	public void IIVTWGachaHalfBGSound() { }

	// RVA: 0x3FA9D58 Offset: 0x3FA9D58 VA: 0x3FA9D58
	public void IIVTWGachaBGSoundEnd() { }

	// RVA: 0x3FA9DF0 Offset: 0x3FA9DF0 VA: 0x3FA9DF0
	public void IIVTWRyomenSukunaPlayIdle() { }

	// RVA: 0x3FA9E88 Offset: 0x3FA9E88 VA: 0x3FA9E88
	public void IIVTWGachaRyomenSukunaSound() { }

	// RVA: 0x3FA9F20 Offset: 0x3FA9F20 VA: 0x3FA9F20
	public void IIVTWGachaRyomenSukunaInStart() { }

	// RVA: 0x3FA9FB8 Offset: 0x3FA9FB8 VA: 0x3FA9FB8
	public void IIVTWGachaRyomenSukunaInFinish() { }

	// RVA: 0x3FAA050 Offset: 0x3FAA050 VA: 0x3FAA050
	public void IIVTWGachaRyomenSukunaUIIn() { }

	// RVA: 0x3FAA0E8 Offset: 0x3FAA0E8 VA: 0x3FAA0E8
	public void PlayAnimAudioLoopBackGroundEvt(string voice_resourceid) { }

	// RVA: 0x3FAA27C Offset: 0x3FAA27C VA: 0x3FAA27C
	public void PlayAnimOneShotEvt(string voice_resourceid) { }

	[IteratorStateMachine]
	// RVA: 0x3FAA444 Offset: 0x3FAA444 VA: 0x3FAA444
	private IEnumerator DelayOneShot(ResourceID soundID) { }

	[IteratorStateMachine]
	// RVA: 0x3FAA4F0 Offset: 0x3FAA4F0 VA: 0x3FAA4F0
	private IEnumerator Delay3DShot(ResourceID soundID) { }

	// RVA: 0x3FAA59C Offset: 0x3FAA59C VA: 0x3FAA59C
	public void PlayAnimOneShotEvtAuto3D(string voice_resourceid) { }

	// RVA: 0x3FAA974 Offset: 0x3FAA974 VA: 0x3FAA974
	public void ResumeAudioVolume() { }

	// RVA: 0x3FAAA44 Offset: 0x3FAAA44 VA: 0x3FAAA44
	public void ReduceAudioVolume(float volumerate) { }

	// RVA: 0x3FAAB30 Offset: 0x3FAAB30 VA: 0x3FAAB30
	private void OnEnable() { }

	// RVA: 0x3FAAE50 Offset: 0x3FAAE50 VA: 0x3FAAE50
	private void OnPlayableDirectorPlayed(PlayableDirector director) { }

	// RVA: 0x3FAADA0 Offset: 0x3FAADA0 VA: 0x3FAADA0
	private void PlayAudioByCsv(string name) { }

	// RVA: 0x3FA8ABC Offset: 0x3FA8ABC VA: 0x3FA8ABC
	private void ClearDirectorPlayed() { }

	// RVA: 0x3FA99CC Offset: 0x3FA99CC VA: 0x3FA99CC
	public void SkipVoice() { }

	// RVA: 0x3FAAE8C Offset: 0x3FAAE8C VA: 0x3FAAE8C
	private void Update() { }

	// RVA: 0x3FAB064 Offset: 0x3FAB064 VA: 0x3FAB064
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Delay3DShot>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 522
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TimeLineAnimCGEvt <>4__this; // 0x20
	public ResourceID soundID; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3FAA570 Offset: 0x3FAA570 VA: 0x3FAA570
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FAB074 Offset: 0x3FAB074 VA: 0x3FAB074 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FAB078 Offset: 0x3FAB078 VA: 0x3FAB078 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FAB36C Offset: 0x3FAB36C VA: 0x3FAB36C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FAB374 Offset: 0x3FAB374 VA: 0x3FAB374 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FAB3B4 Offset: 0x3FAB3B4 VA: 0x3FAB3B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayOneShot>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 523
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ResourceID soundID; // 0x20
	public TimeLineAnimCGEvt <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3FAA4C4 Offset: 0x3FAA4C4 VA: 0x3FAA4C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FAB3BC Offset: 0x3FAB3BC VA: 0x3FAB3BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FAB3C0 Offset: 0x3FAB3C0 VA: 0x3FAB3C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FAB48C Offset: 0x3FAB48C VA: 0x3FAB48C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FAB494 Offset: 0x3FAB494 VA: 0x3FAB494 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FAB4D4 Offset: 0x3FAB4D4 VA: 0x3FAB4D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

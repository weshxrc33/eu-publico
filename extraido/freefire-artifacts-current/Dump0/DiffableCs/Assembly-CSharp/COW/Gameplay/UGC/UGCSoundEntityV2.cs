// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCSoundEntityV2 : MonoBehaviour // TypeDefIndex: 33017
{

	// Fields
	private AudioResource m_2DEngineResource; // 0x20
	private GameObject m_3DEngineSource; // 0x28
	private string m_EntityID; // 0x30
	private UGCSoundEntityRepItem m_ComponentComm; // 0x38
	private UGCPlayableRepItem m_ComponentPlayable; // 0x40
	private UGCLoopableRepItem m_ComponentLoopable; // 0x48
	private UGCSoundEntityV2.LoopType m_IsLoop; // 0x50
	private string m_ResName; // 0x58
	private float m_Volume; // 0x60
	private bool m_Is3D; // 0x64
	private bool m_isLoading; // 0x65
	private int m_RepeatTimes; // 0x68
	private int m_CurrentCount; // 0x6C
	private float m_StartTime; // 0x70
	private float m_MaxDistance; // 0x74
	private float m_MinDistance; // 0x78
	private UGCSoundEntityV2.ESoundState m_SoundState; // 0x7C
	private int m_Priority; // 0x80
	private uint m_StartPlayDelayCall; // 0x84
	private float m_ElapsedTime; // 0x88
	private uint m_LoopTimes; // 0x8C
	private UGCTransformRepItem m_TransRep; // 0x90
	private AudioSource m_audioSource; // 0x98
	private Coroutine m_Coroutine; // 0xA0
	private bool m_isPlaying; // 0xA8
	private int m_PlaybackVersion; // 0xAC
	private float m_Speed; // 0xB0
	private object[] m_EventArgs; // 0xB8

	// Properties
	private bool Loop { get; }
	private bool isWaiting { get; }
	private bool playableState { get; }

	// Methods

	// RVA: 0x57F9F18 Offset: 0x57F9F18 VA: 0x57F9F18
	private bool get_Loop() { }

	// RVA: 0x57F9F80 Offset: 0x57F9F80 VA: 0x57F9F80
	private bool get_isWaiting() { }

	// RVA: 0x57F9FE0 Offset: 0x57F9FE0 VA: 0x57F9FE0
	private bool get_playableState() { }

	// RVA: 0x57FA04C Offset: 0x57FA04C VA: 0x57FA04C
	private void Update() { }

	// RVA: 0x57FA2AC Offset: 0x57FA2AC VA: 0x57FA2AC
	public void StopPlayback() { }

	// RVA: 0x57FA428 Offset: 0x57FA428 VA: 0x57FA428
	private void StopCurrentSound(RepItemModifyType modifyType = 3) { }

	// RVA: 0x57FA724 Offset: 0x57FA724 VA: 0x57FA724
	private void ClearAudioSource() { }

	// RVA: 0x57FA8D4 Offset: 0x57FA8D4 VA: 0x57FA8D4
	private void StartCurrentSound() { }

	// RVA: 0x57FA338 Offset: 0x57FA338 VA: 0x57FA338
	private void StopWaitPhase() { }

	// RVA: 0x57FAEF8 Offset: 0x57FAEF8 VA: 0x57FAEF8
	private void StartWaitPhase() { }

	// RVA: 0x57FB088 Offset: 0x57FB088 VA: 0x57FB088
	public void OnStateChangeEvent(int valueNew) { }

	[IteratorStateMachine]
	// RVA: 0x57FB1F8 Offset: 0x57FB1F8 VA: 0x57FB1F8
	private IEnumerator HandleSoundState(UGCSoundEntityV2.ESoundState state) { }

	// RVA: 0x57FB2EC Offset: 0x57FB2EC VA: 0x57FB2EC
	public static UGCSoundEntityV2 Create(string entityID) { }

	// RVA: 0x57FBF64 Offset: 0x57FBF64 VA: 0x57FBF64
	public int GetPlayedTime() { }

	// RVA: 0x57FC05C Offset: 0x57FC05C VA: 0x57FC05C
	private void OnDestroy() { }

	// RVA: 0x57FB0F4 Offset: 0x57FB0F4 VA: 0x57FB0F4
	private void UpdateState() { }

	// RVA: 0x57FC158 Offset: 0x57FC158 VA: 0x57FC158
	private void LateUpdate() { }

	// RVA: 0x57FC2F0 Offset: 0x57FC2F0 VA: 0x57FC2F0
	private void ConfigureAndPlayAudio() { }

	// RVA: 0x57FAA30 Offset: 0x57FAA30 VA: 0x57FAA30
	private void PlayLoopSound() { }

	// RVA: 0x57FAC24 Offset: 0x57FAC24 VA: 0x57FAC24
	private void PlayOneShot() { }

	// RVA: 0x57FC4EC Offset: 0x57FC4EC VA: 0x57FC4EC
	private void OnIs3DChangeEvent(bool valueNew) { }

	// RVA: 0x57FC588 Offset: 0x57FC588 VA: 0x57FC588
	private void OnPriorityChangeEvent(int priority) { }

	// RVA: 0x57FC68C Offset: 0x57FC68C VA: 0x57FC68C
	private void OnStartTimeChangeEvent(float valueNew) { }

	// RVA: 0x57FC728 Offset: 0x57FC728 VA: 0x57FC728
	private void OnRepeatTimesChangeEvent(int valueNew) { }

	// RVA: 0x57FC7BC Offset: 0x57FC7BC VA: 0x57FC7BC
	private void OnVolumeChangeEvent(int valueNew) { }

	// RVA: 0x57FC910 Offset: 0x57FC910 VA: 0x57FC910
	private void OnSoundTypeChanged(string valueNew) { }

	// RVA: 0x57FC9D8 Offset: 0x57FC9D8 VA: 0x57FC9D8
	private void OnIsLoopChangeEvent(int valueNew) { }

	// RVA: 0x57FCA74 Offset: 0x57FCA74 VA: 0x57FCA74
	private void OnMinDistanceChangeEvent(float valueNew) { }

	// RVA: 0x57FCB78 Offset: 0x57FCB78 VA: 0x57FCB78
	private void OnMaxDistanceChangeEvent(float valueNew) { }

	// RVA: 0x57FCC94 Offset: 0x57FCC94 VA: 0x57FCC94
	private void OnPlayingChange(bool value) { }

	// RVA: 0x57FCD14 Offset: 0x57FCD14 VA: 0x57FCD14
	private void OnFlagChange(int value) { }

	// RVA: 0x57FCD7C Offset: 0x57FCD7C VA: 0x57FCD7C
	private void OnLocalPosChanged(Vector3 valueNew) { }

	// RVA: 0x57FCEAC Offset: 0x57FCEAC VA: 0x57FCEAC
	private void OnRotatorChanged(Quaternion valueNew) { }

	// RVA: 0x57FCFE8 Offset: 0x57FCFE8 VA: 0x57FCFE8
	private void OnScaleVectorChanged(Vector3 valueNew) { }

	// RVA: 0x57FD118 Offset: 0x57FD118 VA: 0x57FD118
	private void OnParentChange(string parentEntityID) { }

	// RVA: 0x57FD67C Offset: 0x57FD67C VA: 0x57FD67C
	private void OnSpeedChangeEvent(float valueNew) { }

	// RVA: 0x57FD780 Offset: 0x57FD780 VA: 0x57FD780
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LoopType // TypeDefIndex: 33012
{

	// Fields
	public int value__; // 0x0
	public const UGCSoundEntityV2.LoopType DontChange = 0;
	public const UGCSoundEntityV2.LoopType Loop = 1;
	public const UGCSoundEntityV2.LoopType Once = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESoundState // TypeDefIndex: 33013
{

	// Fields
	public int value__; // 0x0
	public const UGCSoundEntityV2.ESoundState None = 0;
	public const UGCSoundEntityV2.ESoundState Pause = 1;
	public const UGCSoundEntityV2.ESoundState Replay = 2;
	public const UGCSoundEntityV2.ESoundState UnPause = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 33014
{

	// Fields
	public UGCSoundEntityV2 <>4__this; // 0x10
	public int playbackVersion; // 0x18

	// Methods

	// RVA: 0x57FC4DC Offset: 0x57FC4DC VA: 0x57FC4DC
	public void .ctor() { }

	// RVA: 0x57FD82C Offset: 0x57FD82C VA: 0x57FD82C
	internal void <PlayLoopSound>b__0(GameObject obj) { }

	// RVA: 0x57FDBA8 Offset: 0x57FDBA8 VA: 0x57FDBA8
	internal void <PlayLoopSound>b__1(AudioResource obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 33015
{

	// Fields
	public UGCSoundEntityV2 <>4__this; // 0x10
	public int playbackVersion; // 0x18

	// Methods

	// RVA: 0x57FC4E4 Offset: 0x57FC4E4 VA: 0x57FC4E4
	public void .ctor() { }

	// RVA: 0x57FDFA0 Offset: 0x57FDFA0 VA: 0x57FDFA0
	internal void <PlayOneShot>b__0(GameObject obj) { }

	// RVA: 0x57FE1E0 Offset: 0x57FE1E0 VA: 0x57FE1E0
	internal void <PlayOneShot>b__1(AudioResource obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HandleSoundState>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33016
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCSoundEntityV2 <>4__this; // 0x20
	public UGCSoundEntityV2.ESoundState state; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x57FB2C0 Offset: 0x57FB2C0 VA: 0x57FB2C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x57FE45C Offset: 0x57FE45C VA: 0x57FE45C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x57FE460 Offset: 0x57FE460 VA: 0x57FE460 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x57FE690 Offset: 0x57FE690 VA: 0x57FE690 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x57FE698 Offset: 0x57FE698 VA: 0x57FE698 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x57FE6D8 Offset: 0x57FE6D8 VA: 0x57FE6D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

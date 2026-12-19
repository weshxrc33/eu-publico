// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[Obsolete("Use UGCSoundEntityV2 instead.")]
public class UGCSoundEntity : MonoBehaviour // TypeDefIndex: 33011
{

	// Fields
	private AudioResource m_2DEngineResource; // 0x20
	private GameObject m_3DEngineSource; // 0x28
	private UGCPresentSoundRepItem m_ComponentComm; // 0x30
	private UGCPlayableRepItem m_ComponentPlayable; // 0x38
	private string m_entityID; // 0x40
	private string TrackEntityID; // 0x48
	private bool m_IsLoop; // 0x50
	private string m_ResName; // 0x58
	private float m_Volume; // 0x60
	private bool m_Is3D; // 0x64
	private int m_PlayTimes; // 0x68
	private uint m_StopSoundDelayCall; // 0x6C
	private float m_AudioDistance; // 0x70
	private UGCSoundEntity.ESoundState m_SoundState; // 0x74
	private float m_LeftTime; // 0x78
	private float m_LastPlayTime; // 0x7C
	public Transform TrackObject; // 0x80

	// Methods

	// RVA: 0x57F76C0 Offset: 0x57F76C0 VA: 0x57F76C0
	private void StopCurrentSound() { }

	// RVA: 0x57F7920 Offset: 0x57F7920 VA: 0x57F7920
	private void StartCurrentSound() { }

	// RVA: 0x57F7B38 Offset: 0x57F7B38 VA: 0x57F7B38
	private void OnFollowTargetChanged(string valueNew) { }

	// RVA: 0x57F7BA8 Offset: 0x57F7BA8 VA: 0x57F7BA8
	public void OnSoundTypeChanged(string valueNew) { }

	// RVA: 0x57F7D10 Offset: 0x57F7D10 VA: 0x57F7D10
	public void OnIsLoopChangeEvent(bool valueNew) { }

	// RVA: 0x57F7D9C Offset: 0x57F7D9C VA: 0x57F7D9C
	public void OnPlayDistanceChangeEvent(float valueNew) { }

	// RVA: 0x57F7E28 Offset: 0x57F7E28 VA: 0x57F7E28
	public void OnStateChangeEvent(int valueNew) { }

	[IteratorStateMachine]
	// RVA: 0x57F7C5C Offset: 0x57F7C5C VA: 0x57F7C5C
	private IEnumerator HandleSoundState() { }

	// RVA: 0x57F7EA4 Offset: 0x57F7EA4 VA: 0x57F7EA4
	public void OnIs3DChangeEvent(bool valueNew) { }

	// RVA: 0x57F7F30 Offset: 0x57F7F30 VA: 0x57F7F30
	public void OnPositionChangeEvent(Vector3 valueNew) { }

	// RVA: 0x57F7FEC Offset: 0x57F7FEC VA: 0x57F7FEC
	public void OnPlayTimeChangeEvent(int valueNew) { }

	// RVA: 0x57F8064 Offset: 0x57F8064 VA: 0x57F8064
	public void OnVolumeChangeEvent(int valueNew) { }

	// RVA: 0x57F8118 Offset: 0x57F8118 VA: 0x57F8118
	public static UGCSoundEntity Create(string entityID) { }

	// RVA: 0x57F8A3C Offset: 0x57F8A3C VA: 0x57F8A3C
	private void OnDestroy() { }

	// RVA: 0x57F90F4 Offset: 0x57F90F4 VA: 0x57F90F4
	private void OnPlayingChange(bool value) { }

	// RVA: 0x57F9374 Offset: 0x57F9374 VA: 0x57F9374
	private void OnFlagChange(int value) { }

	// RVA: 0x57F915C Offset: 0x57F915C VA: 0x57F915C
	private void UpdateState() { }

	// RVA: 0x57F93DC Offset: 0x57F93DC VA: 0x57F93DC
	private bool GetFlag(int offset) { }

	// RVA: 0x57F9454 Offset: 0x57F9454 VA: 0x57F9454
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESoundState // TypeDefIndex: 33008
{

	// Fields
	public int value__; // 0x0
	public const UGCSoundEntity.ESoundState None = 0;
	public const UGCSoundEntity.ESoundState Pause = 1;
	public const UGCSoundEntity.ESoundState Replay = 2;
	public const UGCSoundEntity.ESoundState UnPause = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 33009
{

	// Fields
	public UGCSoundEntity <>4__this; // 0x10
	public float OneShotTime; // 0x18

	// Methods

	// RVA: 0x57F94C0 Offset: 0x57F94C0 VA: 0x57F94C0
	public void .ctor() { }

	// RVA: 0x57F94C8 Offset: 0x57F94C8 VA: 0x57F94C8
	internal void <StartCurrentSound>b__0(GameObject obj) { }

	// RVA: 0x57F97D4 Offset: 0x57F97D4 VA: 0x57F97D4
	internal void <StartCurrentSound>b__1(AudioResource obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HandleSoundState>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33010
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCSoundEntity <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x57F9AD4 Offset: 0x57F9AD4 VA: 0x57F9AD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x57F9B00 Offset: 0x57F9B00 VA: 0x57F9B00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x57F9B04 Offset: 0x57F9B04 VA: 0x57F9B04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x57F9EC8 Offset: 0x57F9EC8 VA: 0x57F9EC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x57F9ED0 Offset: 0x57F9ED0 VA: 0x57F9ED0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x57F9F10 Offset: 0x57F9F10 VA: 0x57F9F10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

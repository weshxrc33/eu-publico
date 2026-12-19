// Dll : Assembly-CSharp.dll
// Namespace: 
public class AudioCGHalfEvt : AnimAudioEvt // TypeDefIndex: 513
{

	// Fields
	[SerializeField]
	private List<AudioCGHalfEvt.AudioCGHalfEvtData> m_eventDatas; // 0x40
	private bool m_IsMusicDucked; // 0x48

	// Methods

	// RVA: 0x3FA551C Offset: 0x3FA551C VA: 0x3FA551C Slot: 4
	protected override void OnEnable() { }

	// RVA: 0x3FA56D4 Offset: 0x3FA56D4 VA: 0x3FA56D4
	private void OnDisable() { }

	// RVA: 0x3FA5930 Offset: 0x3FA5930 VA: 0x3FA5930
	private void OnDestroy() { }

	// RVA: 0x3FA5860 Offset: 0x3FA5860 VA: 0x3FA5860
	public void ResumeMusicVolume() { }

	// RVA: 0x3FA5AC0 Offset: 0x3FA5AC0 VA: 0x3FA5AC0
	public void ReduceAudioVolume(float volumeRate) { }

	// RVA: 0x3FA5624 Offset: 0x3FA5624 VA: 0x3FA5624
	private void ToDoFunc(AudioCGHalfEvt.AudioCGHalfEvtData data) { }

	// RVA: 0x3FA5BC4 Offset: 0x3FA5BC4 VA: 0x3FA5BC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum e_PlayStep // TypeDefIndex: 510
{

	// Fields
	public int value__; // 0x0
	public const AudioCGHalfEvt.e_PlayStep start = 0;
	public const AudioCGHalfEvt.e_PlayStep end = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum e_AudioCGHalfFunc // TypeDefIndex: 511
{

	// Fields
	public int value__; // 0x0
	public const AudioCGHalfEvt.e_AudioCGHalfFunc PlayAnimAudioBackGroundEvt = 0;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc PlayAnimAudioLoopBackGroundEvt = 1;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc PlayAnimOneShotEvt = 2;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc StopEvtShot = 3;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc PlayAnimOnlyOneShotEvt = 4;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc ResumeAudioVolume = 5;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc ReduceAudioVolume = 6;
	public const AudioCGHalfEvt.e_AudioCGHalfFunc DispatchAnimEvent = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AudioCGHalfEvtData // TypeDefIndex: 512
{

	// Fields
	public AudioCGHalfEvt.e_PlayStep E_PlayStep; // 0x10
	public AudioCGHalfEvt.e_AudioCGHalfFunc E_AudioFunc; // 0x14
	public float FloatParam; // 0x18
	public string StrParam; // 0x20

	// Methods

	// RVA: 0x3FA5AB8 Offset: 0x3FA5AB8 VA: 0x3FA5AB8
	public void .ctor() { }
}

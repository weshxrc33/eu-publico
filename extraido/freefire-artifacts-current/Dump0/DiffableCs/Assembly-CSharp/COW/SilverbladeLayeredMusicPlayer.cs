// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SilverbladeLayeredMusicPlayer : MonoBehaviour // TypeDefIndex: 20529
{

	// Fields
	private const string BLACK_SOUND_NAME = "SOUND_SILVERBLADE_GACHA_MUS_BLACK";
	private const string WHITE_SOUND_NAME = "SOUND_SILVERBLADE_GACHA_MUS_WHITE";
	private const string SILVER_SOUND_NAME = "SOUND_SILVERBLADE_GACHA_MUS_SILVER";
	private const int TRACK_BLACK = 0;
	private const int TRACK_WHITE = 1;
	private const int TRACK_SILVER = 2;
	private const int TRACK_COUNT = 3;
	private const double STREAM_START_DELAY = 0.5;
	private const float FADE_IN_TIME = 1;
	private const float FADE_OUT_TIME = 0.5;
	private const float WEIGHT_SHARPNESS = 10;
	private const float LOOK_CHANGE_MIN_FADE_TIME = 0.3;
	private const float DRIFT_CHECK_INTERVAL = 0.5;
	private const int DRIFT_RESYNC_THRESHOLD = 1024;
	private const int DRIFT_CONFIRM_COUNT = 2;
	private const float RESYNC_DUCK_TIME = 0.05;
	private const int MAX_RESTART_COUNT = 5;
	private const double STABLE_PLAYBACK_TIME = 1;
	private static readonly string[] s_SoundNames; // 0x0
	private readonly AudioSource[] m_Sources; // 0x20
	private readonly float[] m_Weights; // 0x28
	private readonly float[] m_DuckTimers; // 0x30
	private readonly int[] m_DriftHits; // 0x38
	private SilverbladeIdlePresentationController m_Source; // 0x40
	private bool m_HasSampledSource; // 0x48
	private float m_TargetOutfitBlend; // 0x4C
	private float m_OutfitBlend; // 0x50
	private float m_TargetLookChange; // 0x54
	private float m_LookChange; // 0x58
	private int m_SampleLength; // 0x5C
	private int m_DriftThreshold; // 0x60
	private double m_ScheduledStartDspTime; // 0x68
	private double m_LastDspTime; // 0x70
	private float m_Fade; // 0x78
	private bool m_IsStopping; // 0x7C
	private float m_NextDriftCheckTime; // 0x80
	private int m_LastReferencePosition; // 0x84
	private int m_RestartCount; // 0x88

	// Properties
	public bool IsStopping { get; }

	// Methods

	// RVA: 0x30FB9D4 Offset: 0x30FB9D4 VA: 0x30FB9D4
	public bool get_IsStopping() { }

	// RVA: 0x30FBA34 Offset: 0x30FBA34 VA: 0x30FBA34
	public static SilverbladeLayeredMusicPlayer Play() { }

	// RVA: 0x30FCA68 Offset: 0x30FCA68 VA: 0x30FCA68
	public static void MuteFrontendMusic() { }

	// RVA: 0x30FCB88 Offset: 0x30FCB88 VA: 0x30FCB88
	public static void RestoreFrontendMusic(EFrontendBGMType bgmType) { }

	// RVA: 0x30FCD38 Offset: 0x30FCD38 VA: 0x30FCD38
	public void SetSource(SilverbladeIdlePresentationController source) { }

	// RVA: 0x30FD020 Offset: 0x30FD020 VA: 0x30FD020
	public void Stop() { }

	// RVA: 0x30FBB60 Offset: 0x30FBB60 VA: 0x30FBB60
	private static AudioClip[] LoadClips() { }

	// RVA: 0x30FC6EC Offset: 0x30FC6EC VA: 0x30FC6EC
	private void Setup(AudioClip[] clips) { }

	// RVA: 0x30FD090 Offset: 0x30FD090 VA: 0x30FD090
	private void ScheduleAll(int startSample) { }

	// RVA: 0x30FD278 Offset: 0x30FD278 VA: 0x30FD278
	private void LateUpdate() { }

	// RVA: 0x30FCE58 Offset: 0x30FCE58 VA: 0x30FCE58
	private void UpdateTargets() { }

	// RVA: 0x30FD5AC Offset: 0x30FD5AC VA: 0x30FD5AC
	private void ApplyVolumes(float deltaTime) { }

	// RVA: 0x30FE2FC Offset: 0x30FE2FC VA: 0x30FE2FC
	private static float GetMusicVolume() { }

	// RVA: 0x30FD90C Offset: 0x30FD90C VA: 0x30FD90C
	private static void StopReplayedFrontendMusic() { }

	// RVA: 0x30FE480 Offset: 0x30FE480 VA: 0x30FE480
	private int GetReferenceTrack() { }

	// RVA: 0x30FDC08 Offset: 0x30FDC08 VA: 0x30FDC08
	private bool RestartIfStopped(double dspTime) { }

	// RVA: 0x30FDA8C Offset: 0x30FDA8C VA: 0x30FDA8C
	private void Restart(int position) { }

	// RVA: 0x30FE088 Offset: 0x30FE088 VA: 0x30FE088
	private void CorrectDrift() { }

	// RVA: 0x30FE518 Offset: 0x30FE518 VA: 0x30FE518
	private int WrapOffset(int offset) { }

	// RVA: 0x30FE5A4 Offset: 0x30FE5A4 VA: 0x30FE5A4
	public void .ctor() { }

	// RVA: 0x30FE6E4 Offset: 0x30FE6E4 VA: 0x30FE6E4
	private static void .cctor() { }
}

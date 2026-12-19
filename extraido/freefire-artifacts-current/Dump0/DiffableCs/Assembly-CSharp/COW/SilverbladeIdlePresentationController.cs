// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SilverbladeIdlePresentationController : MonoBehaviour // TypeDefIndex: 20528
{

	// Fields
	[SerializeField]
	private GameObject m_OutfitRoot; // 0x20
	[SerializeField]
	private GameObject m_LookChangeRoot; // 0x28
	[SerializeField]
	private GyroVFXController m_OutfitGyro; // 0x30
	[SerializeField]
	private GyroVFXController[] m_LookChangeGyros; // 0x38
	[Range(0, 1)]
	[SerializeField]
	private float m_OutfitASample; // 0x40
	[Range(0, 1)]
	[SerializeField]
	private float m_OutfitBSample; // 0x44
	[SerializeField]
	private SilverbladeIdlePresentationController.DisplayState m_CurrentState; // 0x48
	[SerializeField]
	private Transform m_ScreenSwitchRoot; // 0x50
	[SerializeField]
	private UIPanel m_ScreenSwitchPanel; // 0x58
	[SerializeField]
	private Animation m_ScreenSwitchAnimation; // 0x60
	[SerializeField]
	private Animator m_SceneAnimator; // 0x68
	public const string DEBUG_FORCE_FALLBACK_KEY = "SilverbladeGyroFallback";
	private bool m_Initialized; // 0x70
	private bool m_PlaybackRequested; // 0x71
	private bool m_Paused; // 0x72
	private bool m_ApplicationPaused; // 0x73
	private bool m_HasFocus; // 0x74
	private bool m_UsesGyroscope; // 0x75
	private float m_OutfitSample; // 0x78
	private Coroutine m_AutoSwitchCoroutine; // 0x80
	private int m_LastSwitchFrame; // 0x88
	private GyroVFXController m_LinkedOutfitGyro; // 0x90
	private const string SCENE_SWITCH_COMMIT_FUNCTION = "OnSceneSwitchCommit";
	private static readonly int STATE_PARAM; // 0x0
	private static readonly int FIRST_FADE_IN_STATE; // 0x4
	private static readonly int AB_STATE; // 0x8
	private static readonly int AB_TO_LC_STATE; // 0xC
	private static readonly int LC_STATE; // 0x10
	private static readonly int LC_TO_AB_STATE; // 0x14
	private bool m_HasPendingState; // 0x98
	private SilverbladeIdlePresentationController.DisplayState m_PendingState; // 0x9C
	private bool m_CommitRequested; // 0xA0
	private bool m_WaitSceneSwitchEnd; // 0xA1
	private int m_SceneSwitchSoundTicket; // 0xA4
	private float m_ABtoLCCommitTime; // 0xA8
	private float m_LCtoABCommitTime; // 0xAC
	private List<AnimatorClipInfo> m_ClipInfos; // 0xB0
	private Transform m_ScreenSwitchCoverRoot; // 0xB8
	private bool m_ScreenSwitchPlaying; // 0xC0
	private float m_ScreenSwitchTime; // 0xC4
	private float m_ScreenSwitchResumeTime; // 0xC8
	[CompilerGenerated]
	private Action<SilverbladeIdlePresentationController.DisplayState> StateApplied; // 0xD0

	// Properties
	public SilverbladeIdlePresentationController.DisplayState CurrentState { get; }
	public SilverbladeIdlePresentationController.DisplayState TargetState { get; }
	public bool UsesGyroscope { get; }
	public bool IsPaused { get; }
	public float OutfitBlend { get; }
	public float LookChangeBlend { get; }

	// Methods

	// RVA: 0x30F770C Offset: 0x30F770C VA: 0x30F770C
	public SilverbladeIdlePresentationController.DisplayState get_CurrentState() { }

	// RVA: 0x30F776C Offset: 0x30F776C VA: 0x30F776C
	public SilverbladeIdlePresentationController.DisplayState get_TargetState() { }

	// RVA: 0x30F77E4 Offset: 0x30F77E4 VA: 0x30F77E4
	public bool get_UsesGyroscope() { }

	// RVA: 0x30F7844 Offset: 0x30F7844 VA: 0x30F7844
	public bool get_IsPaused() { }

	// RVA: 0x30F78A4 Offset: 0x30F78A4 VA: 0x30F78A4
	public float get_OutfitBlend() { }

	// RVA: 0x30F7AEC Offset: 0x30F7AEC VA: 0x30F7AEC
	public float get_LookChangeBlend() { }

	[CompilerGenerated]
	// RVA: 0x30F7E78 Offset: 0x30F7E78 VA: 0x30F7E78
	public void add_StateApplied(Action<SilverbladeIdlePresentationController.DisplayState> value) { }

	[CompilerGenerated]
	// RVA: 0x30F7F2C Offset: 0x30F7F2C VA: 0x30F7F2C
	public void remove_StateApplied(Action<SilverbladeIdlePresentationController.DisplayState> value) { }

	// RVA: 0x30F7FE0 Offset: 0x30F7FE0 VA: 0x30F7FE0
	public bool Initialize(SilverbladeIdlePresentationController.DisplayState state, bool playEntryAnim) { }

	// RVA: 0x30F8518 Offset: 0x30F8518 VA: 0x30F8518
	private bool ResolveGyroscopeEnabled() { }

	// RVA: 0x30F8650 Offset: 0x30F8650 VA: 0x30F8650
	private void ConfigureGyros() { }

	// RVA: 0x30F8B98 Offset: 0x30F8B98 VA: 0x30F8B98
	private void ConfigureGyro(GyroVFXController gyro) { }

	// RVA: 0x30F85C4 Offset: 0x30F85C4 VA: 0x30F85C4
	private void NormalizeStateForInputMode() { }

	// RVA: 0x30F8DCC Offset: 0x30F8DCC VA: 0x30F8DCC
	private bool RefreshInputMode() { }

	// RVA: 0x30F8ED0 Offset: 0x30F8ED0 VA: 0x30F8ED0
	private void ScheduleAutoSwitch() { }

	[IteratorStateMachine]
	// RVA: 0x30F9024 Offset: 0x30F9024 VA: 0x30F9024
	private IEnumerator AutoSwitchAfterDelay(float interval) { }

	// RVA: 0x30F8418 Offset: 0x30F8418 VA: 0x30F8418
	private void CancelAutoSwitch() { }

	// RVA: 0x30F9110 Offset: 0x30F9110 VA: 0x30F9110
	public bool NextState() { }

	// RVA: 0x30F9400 Offset: 0x30F9400 VA: 0x30F9400
	private void StartSceneSwitch(SilverbladeIdlePresentationController.DisplayState targetState) { }

	// RVA: 0x30F9590 Offset: 0x30F9590 VA: 0x30F9590
	private static int GetAnimatorStateValue(SilverbladeIdlePresentationController.DisplayState state) { }

	// RVA: 0x30F87F8 Offset: 0x30F87F8 VA: 0x30F87F8
	private void PlaySceneAnimatorState(int stateHash) { }

	// RVA: 0x30F925C Offset: 0x30F925C VA: 0x30F925C
	private bool IsSceneBusy() { }

	// RVA: 0x30F9934 Offset: 0x30F9934 VA: 0x30F9934
	private bool IsSceneSwitchPlaying() { }

	// RVA: 0x30F983C Offset: 0x30F983C VA: 0x30F983C
	private static bool IsSceneSwitchState(int stateHash) { }

	[SkipRename]
	// RVA: 0x30F9A70 Offset: 0x30F9A70 VA: 0x30F9A70
	public void OnSceneSwitchCommit() { }

	// RVA: 0x30F9ADC Offset: 0x30F9ADC VA: 0x30F9ADC
	private bool IsPendingRootShown() { }

	// RVA: 0x30F9B98 Offset: 0x30F9B98 VA: 0x30F9B98
	private void LateUpdate() { }

	// RVA: 0x30F974C Offset: 0x30F974C VA: 0x30F974C
	private void PlaySceneSwitchSound() { }

	// RVA: 0x30FA294 Offset: 0x30FA294 VA: 0x30FA294
	private void StopSceneSwitchSound() { }

	// RVA: 0x30FA338 Offset: 0x30FA338 VA: 0x30FA338
	private bool CanPlayScreenSwitch() { }

	// RVA: 0x30F95EC Offset: 0x30F95EC VA: 0x30F95EC
	private void PlayScreenSwitch(float time) { }

	// RVA: 0x30FA140 Offset: 0x30FA140 VA: 0x30FA140
	private AnimationState GetScreenSwitchAnimState() { }

	// RVA: 0x30F9ECC Offset: 0x30F9ECC VA: 0x30F9ECC
	private bool IsScreenSwitchFinished() { }

	// RVA: 0x30F9FB0 Offset: 0x30F9FB0 VA: 0x30F9FB0
	private void HideScreenSwitch() { }

	// RVA: 0x30FAA44 Offset: 0x30FAA44 VA: 0x30FAA44
	private void SuspendScreenSwitch() { }

	// RVA: 0x30FAAB4 Offset: 0x30FAAB4 VA: 0x30FAAB4
	private void ResumeScreenSwitch() { }

	// RVA: 0x30FAB44 Offset: 0x30FAB44 VA: 0x30FAB44
	private float GetSceneSwitchCommitTime(int stateHash, AnimationClip clip) { }

	// RVA: 0x30F7BB4 Offset: 0x30F7BB4 VA: 0x30F7BB4
	private float GetSceneSwitchProgress() { }

	// RVA: 0x30F79AC Offset: 0x30F79AC VA: 0x30F79AC
	private float GetOutfitSample(SilverbladeIdlePresentationController.DisplayState state) { }

	// RVA: 0x30F9DA0 Offset: 0x30F9DA0 VA: 0x30F9DA0
	private void UpdateOutfitBlend() { }

	// RVA: 0x30FACFC Offset: 0x30FACFC VA: 0x30FACFC
	private void SampleOutfit(float sample) { }

	// RVA: 0x30F9D10 Offset: 0x30F9D10 VA: 0x30F9D10
	private void CommitPendingState() { }

	// RVA: 0x30F849C Offset: 0x30F849C VA: 0x30F849C
	private void ClearSceneSwitch() { }

	// RVA: 0x30F8700 Offset: 0x30F8700 VA: 0x30F8700
	private void SetScenePaused(bool paused) { }

	// RVA: 0x30F8CE4 Offset: 0x30F8CE4 VA: 0x30F8CE4
	private static void StopGyro(GyroVFXController gyro) { }

	// RVA: 0x30FADFC Offset: 0x30FADFC VA: 0x30FADFC
	private static void ResumeGyro(GyroVFXController gyro) { }

	// RVA: 0x30FAED8 Offset: 0x30FAED8 VA: 0x30FAED8
	private void StopGyros() { }

	// RVA: 0x30F8964 Offset: 0x30F8964 VA: 0x30F8964
	private void ApplyState(bool snapOutfit = true) { }

	// RVA: 0x30FAFE0 Offset: 0x30FAFE0 VA: 0x30FAFE0
	public void SetScreenSwitchCoverRoot(Transform coverRoot) { }

	// RVA: 0x30FB050 Offset: 0x30FB050 VA: 0x30FB050
	public void SetLinkedOutfitGyro(GyroVFXController gyro) { }

	// RVA: 0x30FA560 Offset: 0x30FA560 VA: 0x30FA560
	private void SyncScreenSwitchRootToUIRoot() { }

	// RVA: 0x30FA850 Offset: 0x30FA850 VA: 0x30FA850
	private int GetScreenSwitchDepth() { }

	// RVA: 0x30FB1E4 Offset: 0x30FB1E4 VA: 0x30FB1E4
	public void Pause() { }

	// RVA: 0x30FB3F4 Offset: 0x30FB3F4 VA: 0x30FB3F4
	public void Resume() { }

	// RVA: 0x30FB240 Offset: 0x30FB240 VA: 0x30FB240
	private void RefreshPlaybackState() { }

	// RVA: 0x30FB454 Offset: 0x30FB454 VA: 0x30FB454
	private void OnEnable() { }

	// RVA: 0x30FB4D4 Offset: 0x30FB4D4 VA: 0x30FB4D4
	private void OnDisable() { }

	// RVA: 0x30FB534 Offset: 0x30FB534 VA: 0x30FB534
	private void OnApplicationPause(bool paused) { }

	// RVA: 0x30FB5A0 Offset: 0x30FB5A0 VA: 0x30FB5A0
	private void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x30FB60C Offset: 0x30FB60C VA: 0x30FB60C
	private void OnDestroy() { }

	// RVA: 0x30FB66C Offset: 0x30FB66C VA: 0x30FB66C
	public void .ctor() { }

	// RVA: 0x30FB730 Offset: 0x30FB730 VA: 0x30FB730
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DisplayState // TypeDefIndex: 20526
{

	// Fields
	public int value__; // 0x0
	public const SilverbladeIdlePresentationController.DisplayState HalfAB = 0;
	public const SilverbladeIdlePresentationController.DisplayState OutfitA = 1;
	public const SilverbladeIdlePresentationController.DisplayState OutfitB = 2;
	public const SilverbladeIdlePresentationController.DisplayState LookChange = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoSwitchAfterDelay>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20527
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float interval; // 0x20
	public SilverbladeIdlePresentationController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30F90E4 Offset: 0x30F90E4 VA: 0x30F90E4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30FB890 Offset: 0x30FB890 VA: 0x30FB890 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30FB894 Offset: 0x30FB894 VA: 0x30FB894 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30FB984 Offset: 0x30FB984 VA: 0x30FB984 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30FB98C Offset: 0x30FB98C VA: 0x30FB98C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30FB9CC Offset: 0x30FB9CC VA: 0x30FB9CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

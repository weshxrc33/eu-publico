// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UINIP26SYSStarBoardController // TypeDefIndex: 15180
{

	// Fields
	private UINIP26SYSStarBoardView m_View; // 0x10
	private readonly UINIP26SYSStarBoardSim m_Sim; // 0x18
	private readonly List<UINIP26SYSStarBoardController.PlayingFx> m_WallFxPool; // 0x20
	private readonly List<UINIP26SYSStarBoardController.PlayingFx> m_BottomFxPool; // 0x28
	private readonly List<UINIP26SYSStarBoardController.PlayingFx> m_PlayingFx; // 0x30
	private bool m_PendingHitLitSound; // 0x38
	private bool m_PendingHitMedSound; // 0x39
	private bool m_PendingHitHvySound; // 0x3A
	private bool m_PendingTurnRedSound; // 0x3B
	private bool m_PendingTopScoreSound; // 0x3C
	private bool m_PendingDebrisSound; // 0x3D
	private bool m_PendingScoreCountSound; // 0x3E
	private bool m_PendingBounceSound; // 0x3F
	private readonly Dictionary<uint, UINIP26SYSStarBoardController.BoardSound> m_PlayingSounds; // 0x40
	private readonly List<uint> m_SoundIDsToStop; // 0x48
	private float m_LastCollisionSoundTime; // 0x50
	private const float BoardSoundLoadTimeout = 5;
	private const float ImpactFxLife = 1;
	private const float PreviewMoveThreshold = 1;
	private const int StarIdleFxMaxConcurrent = 10;
	private readonly List<UINIP26SYSStarItemController> m_Items; // 0x58
	private int m_StarIdleFxCursor; // 0x60
	private Transform m_PreviewItem; // 0x68
	private readonly List<UINIP26SYSStarPickSimulator.StarPickMeteor> m_SessionMeteors; // 0x70
	private UINIP26SYSStarBoardController.ESessionState m_SessionState; // 0x78
	private bool m_InputEnabled; // 0x7C
	private bool m_Pressing; // 0x7D
	private int m_RemainingSummons; // 0x80
	private int m_NodeIndex; // 0x84
	private int m_SummonCount; // 0x88
	private int m_MeteorSerial; // 0x8C
	private int m_StarCount; // 0x90
	private int m_SelectedIndex; // 0x94
	private bool m_DraggingStar; // 0x98
	private bool m_AllowStarDrag; // 0x99
	private bool m_InputBlocked; // 0x9A
	private bool m_HoverBlocked; // 0x9B
	private bool m_SessionPaused; // 0x9C
	private bool m_WaitForPointerRelease; // 0x9D
	private bool m_AutoRelease; // 0x9E
	private bool m_HasPendingLaunch; // 0x9F
	private bool m_SilentPresentation; // 0xA0
	private bool m_SkippingPresentation; // 0xA1
	private bool m_PreserveImpactFxOnCancel; // 0xA2
	private float m_AutoLaunchCooldown; // 0xA4
	private bool m_AimingNotified; // 0xA8
	private bool m_PreviewValid; // 0xA9
	private Vector2 m_PreviewLocal; // 0xAC
	private Vector2 m_PreviewSpawn; // 0xB4
	private bool m_HasPendingAim; // 0xBC
	private Vector2 m_PendingAimLocal; // 0xC0
	private bool m_HasAutoAim; // 0xC8
	private Vector2 m_AutoAim; // 0xCC
	private Action<UINIP26SYSStarPickSimulator.StarPickRound> m_OnRoundComplete; // 0xD8
	private Action m_OnSummonChanged; // 0xE0
	private Action m_OnScoreChanged; // 0xE8
	private Action<Vector3, int, int> m_OnBottomFx; // 0xF0
	private Action<bool> m_OnAimingChanged; // 0xF8

	// Properties
	public int RemainingSummons { get; }
	public int SummonCount { get; }
	public int UsedSummons { get; }
	public bool HasPendingPresentation { get; }
	public bool IsSessionActive { get; }
	public bool IsAiming { get; }

	// Methods

	// RVA: 0x189EBF4 Offset: 0x189EBF4 VA: 0x189EBF4
	public int get_RemainingSummons() { }

	// RVA: 0x189EC4C Offset: 0x189EC4C VA: 0x189EC4C
	public int get_SummonCount() { }

	// RVA: 0x189ECA4 Offset: 0x189ECA4 VA: 0x189ECA4
	public int get_UsedSummons() { }

	// RVA: 0x189ED08 Offset: 0x189ED08 VA: 0x189ED08
	public bool get_HasPendingPresentation() { }

	// RVA: 0x189EE88 Offset: 0x189EE88 VA: 0x189EE88
	public bool get_IsSessionActive() { }

	// RVA: 0x189EEE8 Offset: 0x189EEE8 VA: 0x189EEE8
	public bool get_IsAiming() { }

	// RVA: 0x189EF48 Offset: 0x189EF48 VA: 0x189EF48
	public bool IsAnyStarPerforming() { }

	// RVA: 0x189F058 Offset: 0x189F058 VA: 0x189F058
	public bool Bind(UINIP26SYSStarBoardView view, UIModelNIP26SYS.StarStageDefinition stage) { }

	// RVA: 0x189F888 Offset: 0x189F888 VA: 0x189F888
	private void ApplyStageLayout(UIModelNIP26SYS.StarStageDefinition stage) { }

	// RVA: 0x18A0A38 Offset: 0x18A0A38 VA: 0x18A0A38
	public void SetTune(UINIP26SYSStarBoardSim.FlightTune tune) { }

	// RVA: 0x18A0E3C Offset: 0x18A0E3C VA: 0x18A0E3C
	public void SetPreviewItem(Transform previewItem) { }

	// RVA: 0x18A0EB4 Offset: 0x18A0EB4 VA: 0x18A0EB4
	public void SetAllowStarDrag(bool allow) { }

	// RVA: 0x18A1038 Offset: 0x18A1038 VA: 0x18A1038
	public void SetSummonChangedCallback(Action callback) { }

	// RVA: 0x18A10A0 Offset: 0x18A10A0 VA: 0x18A10A0
	public void SetScoreChangedCallback(Action callback) { }

	// RVA: 0x18A1108 Offset: 0x18A1108 VA: 0x18A1108
	public void SetBottomFxCallback(Action<Vector3, int, int> callback) { }

	// RVA: 0x18A1170 Offset: 0x18A1170 VA: 0x18A1170
	public void SetAimingChangedCallback(Action<bool> callback) { }

	// RVA: 0x18A11D8 Offset: 0x18A11D8 VA: 0x18A11D8
	public void ShowDemoPreview(Vector3 worldPos) { }

	// RVA: 0x18A14A4 Offset: 0x18A14A4 VA: 0x18A14A4
	public void HideDemoPreview() { }

	// RVA: 0x18A1514 Offset: 0x18A1514 VA: 0x18A1514
	public int GetSessionScore() { }

	// RVA: 0x18A1750 Offset: 0x18A1750 VA: 0x18A1750
	public int GetLandedSessionScore() { }

	// RVA: 0x18A1888 Offset: 0x18A1888 VA: 0x18A1888
	public void SetInputBlocked(bool blocked) { }

	// RVA: 0x18A19D4 Offset: 0x18A19D4 VA: 0x18A19D4
	public void SetHoverBlocked(bool blocked) { }

	// RVA: 0x18A1AD4 Offset: 0x18A1AD4 VA: 0x18A1AD4
	private void LaunchOnHoverEnter() { }

	// RVA: 0x18A1C50 Offset: 0x18A1C50 VA: 0x18A1C50
	public void SetSessionPaused(bool paused) { }

	// RVA: 0x18A1CB8 Offset: 0x18A1CB8 VA: 0x18A1CB8
	public void SetAutoRelease(bool autoRelease) { }

	// RVA: 0x18A1EA4 Offset: 0x18A1EA4 VA: 0x18A1EA4
	public bool SkipRemainingPresentations() { }

	// RVA: 0x18A2630 Offset: 0x18A2630 VA: 0x18A2630
	public void StartSession(int summonCount, int nodeIndex, Action<UINIP26SYSStarPickSimulator.StarPickRound> onComplete, bool autoRelease = false) { }

	// RVA: 0x18A2A84 Offset: 0x18A2A84 VA: 0x18A2A84
	public UINIP26SYSStarPickSimulator.StarPickRound CaptureRound() { }

	// RVA: 0x18A2E04 Offset: 0x18A2E04 VA: 0x18A2E04
	public void CancelSession() { }

	// RVA: 0x18A30F4 Offset: 0x18A30F4 VA: 0x18A30F4
	public void Destroy() { }

	// RVA: 0x18A3404 Offset: 0x18A3404 VA: 0x18A3404
	public void OnViewTick(float dt) { }

	// RVA: 0x18A3BFC Offset: 0x18A3BFC VA: 0x18A3BFC
	private void TickInput() { }

	// RVA: 0x18A4CD8 Offset: 0x18A4CD8 VA: 0x18A4CD8
	private void EndPress() { }

	// RVA: 0x18A4C68 Offset: 0x18A4C68 VA: 0x18A4C68
	private void FinishAimIfReleased() { }

	// RVA: 0x18A195C Offset: 0x18A195C VA: 0x18A195C
	private void AbortPointer(bool stopAim) { }

	// RVA: 0x18A4EC8 Offset: 0x18A4EC8 VA: 0x18A4EC8
	private void StopAimPreview() { }

	// RVA: 0x18A3B28 Offset: 0x18A3B28 VA: 0x18A3B28
	private void TickAutoLaunch() { }

	// RVA: 0x18A542C Offset: 0x18A542C VA: 0x18A542C
	private void AutoLaunch() { }

	// RVA: 0x18A1D94 Offset: 0x18A1D94 VA: 0x18A1D94
	private void ShowAutoAimPreview() { }

	// RVA: 0x18A5778 Offset: 0x18A5778 VA: 0x18A5778
	private bool TryGetAutoAim(out Vector2 aim) { }

	// RVA: 0x18A2330 Offset: 0x18A2330 VA: 0x18A2330
	private void LaunchSilentAutoShot() { }

	// RVA: 0x18A22C4 Offset: 0x18A22C4 VA: 0x18A22C4
	private void FinishSilentFlights() { }

	// RVA: 0x18A4FA4 Offset: 0x18A4FA4 VA: 0x18A4FA4
	private void BeginAim(Vector2 local) { }

	// RVA: 0x18A5304 Offset: 0x18A5304 VA: 0x18A5304
	private void UpdateAim(Vector2 local) { }

	// RVA: 0x18A5E34 Offset: 0x18A5E34 VA: 0x18A5E34
	private void FlushPendingAim() { }

	// RVA: 0x18A1B5C Offset: 0x18A1B5C VA: 0x18A1B5C
	private void CommitLaunch() { }

	// RVA: 0x18A3A50 Offset: 0x18A3A50 VA: 0x18A3A50
	private void TryConsumePendingLaunch() { }

	// RVA: 0x18A55E8 Offset: 0x18A55E8 VA: 0x18A55E8
	private void ExecuteLaunch() { }

	// RVA: 0x18A53A0 Offset: 0x18A53A0 VA: 0x18A53A0
	private bool CanLaunchMeteor() { }

	// RVA: 0x18A5EB4 Offset: 0x18A5EB4 VA: 0x18A5EB4
	private bool HasMeteorSlot() { }

	// RVA: 0x18A6200 Offset: 0x18A6200 VA: 0x18A6200
	private static float GetSummonInterval() { }

	// RVA: 0x189F56C Offset: 0x189F56C VA: 0x189F56C
	private void ApplyShotPoint() { }

	// RVA: 0x18A5558 Offset: 0x18A5558 VA: 0x18A5558
	private void ApplyAim(Vector2 local) { }

	// RVA: 0x18A1310 Offset: 0x18A1310 VA: 0x18A1310
	private void RefreshPreview(Vector2 local) { }

	// RVA: 0x18A65F8 Offset: 0x18A65F8 VA: 0x18A65F8
	private void RotatePreviewItem(Vector2 spawn, Vector2 target) { }

	// RVA: 0x189FA10 Offset: 0x189FA10 VA: 0x189FA10
	private void HidePreview() { }

	// RVA: 0x189FB34 Offset: 0x189FB34 VA: 0x189FB34
	private void SetSessionState(UINIP26SYSStarBoardController.ESessionState state) { }

	// RVA: 0x18A2930 Offset: 0x18A2930 VA: 0x18A2930
	private void PrepareAim() { }

	// RVA: 0x18A4BC4 Offset: 0x18A4BC4 VA: 0x18A4BC4
	private void SyncMeteorVisuals() { }

	// RVA: 0x18A4360 Offset: 0x18A4360 VA: 0x18A4360
	private void ApplyAllFlightHits() { }

	// RVA: 0x18A6900 Offset: 0x18A6900 VA: 0x18A6900
	private void ApplyFlightHits(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18A455C Offset: 0x18A455C VA: 0x18A455C
	private void HarvestFinishedFlights() { }

	// RVA: 0x18A6D3C Offset: 0x18A6D3C VA: 0x18A6D3C
	private bool TryPlayStarHit(int nodeIndex, UINIP26SYSStarBoardSim.EStarKind kind, out Vector2 pos) { }

	// RVA: 0x18A7460 Offset: 0x18A7460 VA: 0x18A7460
	private void OnMeteorFinished(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18A249C Offset: 0x18A249C VA: 0x18A249C
	private void TryCompleteRound() { }

	// RVA: 0x18A2A10 Offset: 0x18A2A10 VA: 0x18A2A10
	private void NotifySummonChanged() { }

	// RVA: 0x18A73EC Offset: 0x18A73EC VA: 0x18A73EC
	private void NotifyScoreChanged() { }

	// RVA: 0x18A76C4 Offset: 0x18A76C4 VA: 0x18A76C4
	private UINIP26SYSStarPickSimulator.StarPickMeteor BuildMeteorFromFlight(int meteorIndex, int nodeIndex, UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18A2BEC Offset: 0x18A2BEC VA: 0x18A2BEC
	private UINIP26SYSStarPickSimulator.StarPickRound BuildRound() { }

	// RVA: 0x18A0110 Offset: 0x18A0110 VA: 0x18A0110
	private void BindItemsFromView() { }

	// RVA: 0x18A3FA8 Offset: 0x18A3FA8 VA: 0x18A3FA8
	private void PlayWallImpacts() { }

	// RVA: 0x18A70B4 Offset: 0x18A70B4 VA: 0x18A70B4
	private Transform ImpactFxParent() { }

	// RVA: 0x18A3938 Offset: 0x18A3938 VA: 0x18A3938
	private void TickStarItems(float dt) { }

	// RVA: 0x18A7A88 Offset: 0x18A7A88 VA: 0x18A7A88
	private void ScheduleStarIdleFx() { }

	// RVA: 0x18A063C Offset: 0x18A063C VA: 0x18A063C
	private void SyncStarsToSim(bool rebuild) { }

	// RVA: 0x18A0920 Offset: 0x18A0920 VA: 0x18A0920
	private void RefreshStarVisuals() { }

	// RVA: 0x189F6D4 Offset: 0x189F6D4 VA: 0x189F6D4
	private void RebuildRandomStars(int count) { }

	// RVA: 0x18A0F30 Offset: 0x18A0F30 VA: 0x18A0F30
	private void SelectStar(int index) { }

	// RVA: 0x18A5104 Offset: 0x18A5104 VA: 0x18A5104
	private void DragSelected(Vector2 local) { }

	// RVA: 0x18A4D54 Offset: 0x18A4D54 VA: 0x18A4D54
	private int FindStarAt(Vector2 local) { }

	// RVA: 0x18A6F44 Offset: 0x18A6F44 VA: 0x18A6F44
	private static bool IsMeteorRed(UINIP26SYSStarBoardSim.MeteorFlight flight) { }

	// RVA: 0x18A6FC0 Offset: 0x18A6FC0 VA: 0x18A6FC0
	private void QueueHitSound(UINIP26SYSStarPickSimulator.EHitKind kind, bool meteorRed) { }

	// RVA: 0x18A4798 Offset: 0x18A4798 VA: 0x18A4798
	private void PlayPendingHitSounds() { }

	// RVA: 0x18A7F64 Offset: 0x18A7F64 VA: 0x18A7F64
	private void PlayPendingSound(ref bool pending, ResourceID resId, bool collision = false, bool important = false) { }

	// RVA: 0x18A5F88 Offset: 0x18A5F88 VA: 0x18A5F88
	private void PlayThrottledSound(ResourceID resId, bool collision = false, bool important = false) { }

	// RVA: 0x18A8020 Offset: 0x18A8020 VA: 0x18A8020
	private void OnBoardSoundEnded(uint playingID, bool endByCancel, ResourceID resId) { }

	// RVA: 0x18A2108 Offset: 0x18A2108 VA: 0x18A2108
	private void StopBoardSounds() { }

	// RVA: 0x18A35B0 Offset: 0x18A35B0 VA: 0x18A35B0
	private void CleanupBoardSounds() { }

	// RVA: 0x18A20B0 Offset: 0x18A20B0 VA: 0x18A20B0
	private void ClearPendingHitSounds() { }

	// RVA: 0x18A7804 Offset: 0x18A7804 VA: 0x18A7804
	private void PlayWallFx(Transform parent, float x, float y) { }

	// RVA: 0x18A71C4 Offset: 0x18A71C4 VA: 0x18A71C4
	private void PlayBottomFx(Transform parent, float x, float y, int score, int rank) { }

	// RVA: 0x18A78E8 Offset: 0x18A78E8 VA: 0x18A78E8
	private void TickImpactFx(float dt) { }

	// RVA: 0x18A2FF0 Offset: 0x18A2FF0 VA: 0x18A2FF0
	private void ClearImpactFx() { }

	// RVA: 0x18A811C Offset: 0x18A811C VA: 0x18A811C
	private void PlayImpactFx(List<UINIP26SYSStarBoardController.PlayingFx> pool, ResourceID resId, Transform parent, float x, float y) { }

	// RVA: 0x18A8990 Offset: 0x18A8990 VA: 0x18A8990
	private static Vector3 GetImpactFxPivot(GameObject effect, ParticleSystem[] systems) { }

	// RVA: 0x18A8860 Offset: 0x18A8860 VA: 0x18A8860
	private static void RestartImpactFx(UINIP26SYSStarBoardController.PlayingFx effect) { }

	// RVA: 0x18A84C0 Offset: 0x18A84C0 VA: 0x18A84C0
	private static UINIP26SYSStarBoardController.PlayingFx RentImpactFx(List<UINIP26SYSStarBoardController.PlayingFx> pool, ResourceID resId, Transform parent) { }

	// RVA: 0x18A83E0 Offset: 0x18A83E0 VA: 0x18A83E0
	private static void ReturnImpactFx(UINIP26SYSStarBoardController.PlayingFx effect) { }

	// RVA: 0x18A324C Offset: 0x18A324C VA: 0x18A324C
	private static void DestroyImpactFxPool(List<UINIP26SYSStarBoardController.PlayingFx> pool) { }

	// RVA: 0x18A8C40 Offset: 0x18A8C40 VA: 0x18A8C40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESessionState // TypeDefIndex: 15177
{

	// Fields
	public int value__; // 0x0
	public const UINIP26SYSStarBoardController.ESessionState Disabled = 0;
	public const UINIP26SYSStarBoardController.ESessionState WaitingAim = 1;
	public const UINIP26SYSStarBoardController.ESessionState Aiming = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct BoardSound // TypeDefIndex: 15178
{

	// Fields
	public float RequestedAt; // 0x0
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class PlayingFx // TypeDefIndex: 15179
{

	// Fields
	public GameObject Go; // 0x10
	public ParticleSystem[] Systems; // 0x18
	public Vector3 Pivot; // 0x20
	public float Remain; // 0x2C

	// Methods

	// RVA: 0x18A8C38 Offset: 0x18A8C38 VA: 0x18A8C38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewTeamFlightView : MonoBehaviour // TypeDefIndex: 24440
{

	// Fields
	private const string MULTI_FLIGHT_MOVE_PREVIEW_DEFAULT_PARENT_BONE_NAME = "Root";
	public Transform[] AvatarPosArray; // 0x20
	public Transform[] FemaleAvatarPosArray; // 0x28
	private HashSet<HMGPJFPFGNN> m_PlayerSet; // 0x30
	private Dictionary<HMGPJFPFGNN, int> m_PlayerSeatIndexMap; // 0x38
	public float OnBoardTransSpeed; // 0x40
	[HideInInspector]
	public Transform CachedTransForm; // 0x48
	[HideInInspector]
	public bool IsFrame; // 0x50
	[Header("SkyDiving & Parachuting")]
	public float UpOffset; // 0x54
	public float BackOffset; // 0x58
	public float FOV; // 0x5C
	[Header("OnBoard")]
	public float AirUpOffset; // 0x60
	public float AirBackOffset; // 0x64
	public float AirFOV; // 0x68
	public List<Renderer> RendererList; // 0x70
	public Animator RigTrans; // 0x78
	public Animator EffectRigTrans; // 0x80
	public List<Animator> m_AppendEffectAnimatorList; // 0x88
	public bool IsVisible; // 0x90
	public float RigScale; // 0x94
	private ResourceID resID; // 0x98
	private bool m_NeedReleaseFlightRes; // 0x9C
	private string m_lastTrigger; // 0xA0
	private float m_animStartServerTime; // 0xA8
	private int m_animStartFrame; // 0xAC
	private PreviewTeamFlightView.TeamFlightMoveAnimState m_animSyncState; // 0xB0
	public Transform[] EffectBindPosArray; // 0xB8
	public Transform OpenCameraBindPos; // 0xC0
	[Header("Multi Flight Move Preview")]
	public string MultiFlightMovePreviewParentBoneName; // 0xC8

	// Methods

	// RVA: 0x43B2D8C Offset: 0x43B2D8C VA: 0x43B2D8C
	public void SetParaByOther(PreviewTeamFlightView view) { }

	// RVA: 0x43B2E04 Offset: 0x43B2E04 VA: 0x43B2E04
	public void InitTeamFlight(ResourceID id) { }

	// RVA: 0x43B30E0 Offset: 0x43B30E0 VA: 0x43B30E0
	public Transform GetPosTrans(bool isFemale, int index) { }

	// RVA: 0x43B31A8 Offset: 0x43B31A8 VA: 0x43B31A8
	public string GetMultiFlightMovePreviewParentBoneName() { }

	// RVA: 0x43B3248 Offset: 0x43B3248 VA: 0x43B3248
	private Transform GetEffectBindTrans(int index) { }

	[IDTag(1)]
	// RVA: 0x43B32D8 Offset: 0x43B32D8 VA: 0x43B32D8
	internal void BindSeatParentConstraints(int seatIndex, Player player) { }

	[IDTag(0)]
	// RVA: 0x43B3E9C Offset: 0x43B3E9C VA: 0x43B3E9C
	internal void BindSeatParentConstraints(int seatIndex, UIMaleAvatar avatar) { }

	// RVA: 0x43B42D0 Offset: 0x43B42D0 VA: 0x43B42D0
	internal void BindMultiFlightMovePreviewDriver(UIMaleAvatar driverAvatar) { }

	// RVA: 0x43B43E0 Offset: 0x43B43E0 VA: 0x43B43E0
	internal void UnbindMultiFlightMovePreviewDriver() { }

	// RVA: 0x43B3BF8 Offset: 0x43B3BF8 VA: 0x43B3BF8
	private void BindParentConstraintToTarget(ParentConstraint constraint, Transform targetBone) { }

	// RVA: 0x43B463C Offset: 0x43B463C VA: 0x43B463C
	private void ClearParentConstraintSource(ParentConstraint constraint) { }

	[IDTag(1)]
	// RVA: 0x43B3860 Offset: 0x43B3860 VA: 0x43B3860
	private Transform ResolveTargetBone(ParentConstraint constraint, Player player) { }

	[IDTag(0)]
	// RVA: 0x43B40A4 Offset: 0x43B40A4 VA: 0x43B40A4
	private Transform ResolveTargetBone(ParentConstraint constraint, UIMaleAvatar avatar) { }

	// RVA: 0x43B4448 Offset: 0x43B4448 VA: 0x43B4448
	public void UnbindSeatParentConstraints(int seatIndex) { }

	// RVA: 0x43B3084 Offset: 0x43B3084 VA: 0x43B3084
	private void InitEffectBindPosVisible() { }

	// RVA: 0x43B4344 Offset: 0x43B4344 VA: 0x43B4344
	private void SetAllEffectBindPosVisible(bool visible) { }

	// RVA: 0x43B34E0 Offset: 0x43B34E0 VA: 0x43B34E0
	private void SetEffectBindPosVisible(int seatIndex, bool visible) { }

	// RVA: 0x43B4774 Offset: 0x43B4774 VA: 0x43B4774
	public void AddPlayer(HMGPJFPFGNN pId, int seatIndex = -1) { }

	// RVA: 0x43B49C0 Offset: 0x43B49C0 VA: 0x43B49C0
	private void RecordNeedReleaseFlightRes(HMGPJFPFGNN pId) { }

	// RVA: 0x43B4BD0 Offset: 0x43B4BD0 VA: 0x43B4BD0
	public bool RemovePlayer(HMGPJFPFGNN pId) { }

	// RVA: 0x43B516C Offset: 0x43B516C VA: 0x43B516C
	private void DetachRuntimeChildrenBeforeDestroy() { }

	// RVA: 0x43B54D0 Offset: 0x43B54D0 VA: 0x43B54D0
	public bool ContainPlayer(HMGPJFPFGNN pId) { }

	// RVA: 0x43B55A4 Offset: 0x43B55A4 VA: 0x43B55A4
	public void SetParent(Transform newParent) { }

	// RVA: 0x43B5610 Offset: 0x43B5610 VA: 0x43B5610
	public void SetVisible(bool value) { }

	// RVA: 0x43B5884 Offset: 0x43B5884 VA: 0x43B5884
	private void SetAppendEffectAnimatorEnabled(bool value) { }

	// RVA: 0x43B5AD8 Offset: 0x43B5AD8 VA: 0x43B5AD8
	private void SetSeatConstraintsActive(bool active) { }

	// RVA: 0x43B5DEC Offset: 0x43B5DEC VA: 0x43B5DEC
	public void PlayFlightLevel() { }

	// RVA: 0x43B6718 Offset: 0x43B6718 VA: 0x43B6718
	public bool IsFlightLevelAnimatorReady() { }

	// RVA: 0x43B67A0 Offset: 0x43B67A0 VA: 0x43B67A0
	private bool IsAnimatorInState(Animator anim, string stateName) { }

	// RVA: 0x43B6994 Offset: 0x43B6994 VA: 0x43B6994
	public void PlayStartSkyDriving(bool fromSkyDiving, bool needPlayCrossFacade = false) { }

	// RVA: 0x43B6C78 Offset: 0x43B6C78 VA: 0x43B6C78
	public void PlayStartFlightSkyDiving(bool fromSkySurfing) { }

	// RVA: 0x43B6E28 Offset: 0x43B6E28 VA: 0x43B6E28
	public void PlayStartFlightParachuting(bool fromSkyDiving) { }

	// RVA: 0x43B6FD8 Offset: 0x43B6FD8 VA: 0x43B6FD8
	public void PlayOpeningAnim() { }

	// RVA: 0x43B7170 Offset: 0x43B7170 VA: 0x43B7170
	public void PlayLandAnimEffect() { }

	// RVA: 0x43B5F38 Offset: 0x43B5F38 VA: 0x43B5F38
	private void ResetLastTrigger() { }

	// RVA: 0x43B6020 Offset: 0x43B6020 VA: 0x43B6020
	public void AppendAnimSetTrigger(string name, bool needReset = false, string fallbackName) { }

	// RVA: 0x43B6B94 Offset: 0x43B6B94 VA: 0x43B6B94
	private string GetSkyDrivingTriggerName(Animator anim, bool needPlayCrossFacade) { }

	// RVA: 0x43B7274 Offset: 0x43B7274 VA: 0x43B7274
	private string GetExistingTriggerName(Animator anim, string triggerName, string fallbackName) { }

	// RVA: 0x43B7330 Offset: 0x43B7330 VA: 0x43B7330
	private bool HasTrigger(Animator anim, string triggerName) { }

	// RVA: 0x43B63C4 Offset: 0x43B63C4 VA: 0x43B63C4
	private void MarkMoveAnimSyncState(PreviewTeamFlightView.TeamFlightMoveAnimState state) { }

	// RVA: 0x43B7500 Offset: 0x43B7500 VA: 0x43B7500
	public bool TryGetMoveAnimSyncInfo(out PreviewTeamFlightView.TeamFlightMoveAnimState syncState, out float elapsedServerTime, out float normalizedTime) { }

	[IDTag(1)]
	// RVA: 0x43B7C2C Offset: 0x43B7C2C VA: 0x43B7C2C
	public void SyncMoveAnimToPlayers() { }

	[IDTag(0)]
	// RVA: 0x43B7CF0 Offset: 0x43B7CF0 VA: 0x43B7CF0
	public void SyncMoveAnimToPlayers(HMGPJFPFGNN ignorePlayerId) { }

	// RVA: 0x43B855C Offset: 0x43B855C VA: 0x43B855C
	public float GetAnimStartServerTime() { }

	// RVA: 0x43B85BC Offset: 0x43B85BC VA: 0x43B85BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TeamFlightMoveAnimState // TypeDefIndex: 24439
{

	// Fields
	public int value__; // 0x0
	public const PreviewTeamFlightView.TeamFlightMoveAnimState None = 0;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState Opening = 1;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState Level = 2;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState StartSkyDrivingFromLevel = 3;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState StartSkyDrivingFromSkyDiving = 4;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState StartFlightSkyDivingFromLevel = 5;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState StartFlightSkyDivingFromSkySurfing = 6;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState StartFlightParachutingFromLevel = 7;
	public const PreviewTeamFlightView.TeamFlightMoveAnimState StartFlightParachutingFromSkyDiving = 8;
}

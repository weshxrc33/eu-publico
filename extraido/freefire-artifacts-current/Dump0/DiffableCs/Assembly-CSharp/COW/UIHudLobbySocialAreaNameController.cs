// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbySocialAreaNameController : UIHudNameBaseController, IHudNameController, IUIModelDataChangeObserver // TypeDefIndex: 21615
{

	// Fields
	private UIHudLobbySocialAreaNameView m_View; // 0x108
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x110
	private UILobbySocialAreaTitleCommonController m_LobbySocialTitleCtrl; // 0x118
	private UILeaderBoardTitleCommonController m_CommonTitleCtrl; // 0x120
	private UIHudLobbySociaAreaNameTitleSelectionController m_TitleSelectionCtrl; // 0x128
	private UIHudLobbyLWQueueStateController m_QueueStateCtrl; // 0x130
	private UIHudLobbySocialAreaTitleCarryHitController m_CarryHitTitleCtrl; // 0x138
	private UINewDownloadInfoController m_DownloadCtrl; // 0x140
	protected List<ResourceID> m_needDownLoadTeammateResList; // 0x148
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x150
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x158
	private UIModelGroup m_ModelGroup; // 0x160
	private UIModelFriends m_ModelFriends; // 0x168
	private UIModelLobbySocial m_ModelLobbySocial; // 0x170
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x178
	private UIModelWeaponPower m_ModelWeaponPower; // 0x180
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x188
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x190
	private UIModelPrime m_ModelPrime; // 0x198
	private uint m_CommonTitleDelayCallID; // 0x1A0
	private HMGPJFPFGNN m_BindPlayer; // 0x1A8
	private bool m_LastRelationshipVisible; // 0x1C0
	private bool m_LastIsTeammate; // 0x1C1
	private bool m_LastIsFriend; // 0x1C2
	private BitArrayBoolean m_IsTitleContainerVisible; // 0x1C8
	private const uint TITLE_CONTAINER_FLAG_TITLE = 1;
	private const uint TITLE_CONTAINER_FLAG_QUEUE_STATE = 2;
	private const uint TITLE_CONTAINER_FLAG_CARRY_HIT = 4;
	private const int DEFAULT_NAME_PANEL_DEPTH = 0;
	public const int LOCAL_PLAYER_NAME_PANEL_DEPTH = 1;
	private readonly Vector3 m_NameWorldOffset; // 0x1D0
	private bool m_NameLabelStyleCached; // 0x1DC
	private bool m_NameLabelApplyGradient; // 0x1DD
	private NGUIText.GradientType m_NameLabelGradientType; // 0x1E0
	private Color m_NameLabelGradientTop; // 0x1E4
	private Color m_NameLabelGradientBottom; // 0x1F4
	private UILabel.Effect m_NameLabelEffectStyle; // 0x204
	private UILabel.Effect m_NameLabelEffectStyle2; // 0x208
	private Vector2 m_NameLabelEffectDistance; // 0x20C
	private Vector2 m_NameLabelEffectDistance2; // 0x214
	private Color m_NameLabelEffectColor; // 0x21C
	private Color m_NameLabelEffectColor2; // 0x22C

	// Properties
	public ELobbyLWQueueState QueueState { get; }
	public UINewDownloadInfoController DownloadCtrl { get; }

	// Methods

	// RVA: 0x36BB618 Offset: 0x36BB618 VA: 0x36BB618 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x36BB674 Offset: 0x36BB674 VA: 0x36BB674
	public static ResourceID GetResourceID() { }

	// RVA: 0x36BB728 Offset: 0x36BB728 VA: 0x36BB728 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36BC098 Offset: 0x36BC098 VA: 0x36BC098
	private void ResetUIs() { }

	// RVA: 0x36BC7E8 Offset: 0x36BC7E8 VA: 0x36BC7E8
	private void ApplyNamePanelDepth(bool isLocalPlayer) { }

	// RVA: 0x36BBF44 Offset: 0x36BBF44 VA: 0x36BBF44
	private void CacheNameLabelOriginalStyle() { }

	// RVA: 0x36BC29C Offset: 0x36BC29C VA: 0x36BC29C
	private void RestoreNameLabelOriginalStyle() { }

	// RVA: 0x36BC85C Offset: 0x36BC85C VA: 0x36BC85C Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x36BCA38 Offset: 0x36BCA38 VA: 0x36BCA38 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x36BCCB0 Offset: 0x36BCCB0 VA: 0x36BCCB0 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x36BCBEC Offset: 0x36BCBEC VA: 0x36BCBEC
	private Vector3 GetPlayerNameWorldPosition(Player player) { }

	// RVA: 0x36BCD10 Offset: 0x36BCD10 VA: 0x36BCD10
	private float GetSocialLobbyDeformHudNameHeightOffset(Player player) { }

	// RVA: 0x36BCFD8 Offset: 0x36BCFD8 VA: 0x36BCFD8 Slot: 78
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x36BE2C4 Offset: 0x36BE2C4 VA: 0x36BE2C4 Slot: 79
	public void UnbindPlayer() { }

	// RVA: 0x36BE558 Offset: 0x36BE558 VA: 0x36BE558
	public void RefreshQueueState(byte zoneIndex, int queuePosition, bool isDefender) { }

	// RVA: 0x36BE944 Offset: 0x36BE944 VA: 0x36BE944
	public void SetTeleportingState(byte zoneIndex) { }

	// RVA: 0x36BEA68 Offset: 0x36BEA68 VA: 0x36BEA68
	public ELobbyLWQueueState get_QueueState() { }

	// RVA: 0x36BE3AC Offset: 0x36BE3AC VA: 0x36BE3AC
	public void HideQueueState() { }

	// RVA: 0x36BE6A4 Offset: 0x36BE6A4 VA: 0x36BE6A4
	private void EnsureQueueStateCtrl() { }

	// RVA: 0x36BEB38 Offset: 0x36BEB38 VA: 0x36BEB38
	private bool IsBindPlayerInCarryState() { }

	// RVA: 0x36BED94 Offset: 0x36BED94 VA: 0x36BED94
	private bool IsQueueStateClear() { }

	// RVA: 0x36BEE8C Offset: 0x36BEE8C VA: 0x36BEE8C
	private void OnCarryBattleHitNtf(uint hitPlayerID, uint hitCount) { }

	// RVA: 0x36BF0A4 Offset: 0x36BF0A4 VA: 0x36BF0A4
	private void OnCarryStateChangedNtf() { }

	// RVA: 0x36BF188 Offset: 0x36BF188 VA: 0x36BF188
	private void RefreshBindPlayerCarryHit() { }

	[IDTag(1)]
	// RVA: 0x36BE0E0 Offset: 0x36BE0E0 VA: 0x36BE0E0
	private void RefreshCarryHit(Player player) { }

	[IDTag(0)]
	// RVA: 0x36BF014 Offset: 0x36BF014 VA: 0x36BF014
	private void RefreshCarryHit(uint hitCount) { }

	// RVA: 0x36BF26C Offset: 0x36BF26C VA: 0x36BF26C
	private void ShowCarryHit(uint hitCount) { }

	// RVA: 0x36BC4B8 Offset: 0x36BC4B8 VA: 0x36BC4B8
	private void HideCarryHit() { }

	// RVA: 0x36BE838 Offset: 0x36BE838 VA: 0x36BE838
	private void SetQueueStateShowing(bool isShowing) { }

	// RVA: 0x36BC450 Offset: 0x36BC450 VA: 0x36BC450
	private void SetTitleContainerVisible(bool visible) { }

	// RVA: 0x36BF504 Offset: 0x36BF504 VA: 0x36BF504
	private void SetTitleContainerState(uint flag, bool state) { }

	// RVA: 0x36BD640 Offset: 0x36BD640 VA: 0x36BD640
	private void ApplyPlayerName(Player player) { }

	// RVA: 0x36BF5F4 Offset: 0x36BF5F4 VA: 0x36BF5F4
	private void ApplyPlayerPrimeNameStyle(Player player) { }

	// RVA: 0x36BF7E4 Offset: 0x36BF7E4 VA: 0x36BF7E4
	private void RefreshLocalPlayerPrimeNameStyle() { }

	// RVA: 0x36BF738 Offset: 0x36BF738 VA: 0x36BF738
	private void ApplyPrimeNameStyleByState(bool isPrimeNameColor) { }

	// RVA: 0x36BD3B0 Offset: 0x36BD3B0 VA: 0x36BD3B0
	private bool RefreshRelationshipContainer(Player player) { }

	// RVA: 0x36BFA30 Offset: 0x36BFA30 VA: 0x36BFA30
	private void RefreshBindPlayerRelationshipContainer() { }

	// RVA: 0x36BD7F0 Offset: 0x36BD7F0 VA: 0x36BD7F0
	private void RefreshPrivilegeIcon(Player player) { }

	// RVA: 0x36BFB40 Offset: 0x36BFB40 VA: 0x36BFB40
	private void RefreshLocalPlayerPrivilegeFromModel() { }

	// RVA: 0x36BFDC0 Offset: 0x36BFDC0 VA: 0x36BFDC0
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x36C00EC Offset: 0x36C00EC VA: 0x36C00EC
	public void RefreshPlayerName() { }

	// RVA: 0x36C030C Offset: 0x36C030C VA: 0x36C030C
	public void RefreshTitle() { }

	// RVA: 0x36C052C Offset: 0x36C052C VA: 0x36C052C
	public bool TryShowTitleAcquireGuide() { }

	// RVA: 0x36C09EC Offset: 0x36C09EC VA: 0x36C09EC
	private void FinishTitleAcquireGuide() { }

	// RVA: 0x36C0B08 Offset: 0x36C0B08 VA: 0x36C0B08
	private bool ShowTitleSelection() { }

	// RVA: 0x36C0F68 Offset: 0x36C0F68 VA: 0x36C0F68
	private void OnNameBtnClick() { }

	// RVA: 0x36C0FC8 Offset: 0x36C0FC8 VA: 0x36C0FC8
	private void OnTitleBtnClick() { }

	// RVA: 0x36BA250 Offset: 0x36BA250 VA: 0x36BA250
	public void CloseTitleSelection() { }

	// RVA: 0x36BA330 Offset: 0x36BA330 VA: 0x36BA330
	public void OnTitleSelectionChosen(ESocialHall.TitleType chosenTitleType) { }

	// RVA: 0x36C118C Offset: 0x36C118C VA: 0x36C118C
	private string GetBindUserIdString() { }

	// RVA: 0x36BF878 Offset: 0x36BF878 VA: 0x36BF878
	private bool IsLocalBindPlayer() { }

	// RVA: 0x36C1394 Offset: 0x36C1394 VA: 0x36C1394
	private void SetVoiceSpeaking(bool isSpeaking) { }

	// RVA: 0x36C14F8 Offset: 0x36C14F8 VA: 0x36C14F8
	private void OnPlayerVoiceStateChange(string text, bool isSpeaking) { }

	// RVA: 0x36C1644 Offset: 0x36C1644 VA: 0x36C1644
	private void OnOwnPlayerVoiceStateChange(bool isSpeaking) { }

	// RVA: 0x36C16C8 Offset: 0x36C16C8 VA: 0x36C16C8
	public void RefreshLocalPlayerBadgeFromModel() { }

	[IDTag(1)]
	// RVA: 0x36BD1C4 Offset: 0x36BD1C4 VA: 0x36BD1C4
	private void RefreshTitleByChosenType(Player player) { }

	[IDTag(0)]
	// RVA: 0x36C1040 Offset: 0x36C1040 VA: 0x36C1040
	private void RefreshTitleByChosenType(Player player, ESocialHall.TitleType chosenType) { }

	// RVA: 0x36C1828 Offset: 0x36C1828 VA: 0x36C1828
	private void RefreshLobbySocialTitle(ESocialHall.TitleType chosenType) { }

	// RVA: 0x36C1744 Offset: 0x36C1744 VA: 0x36C1744
	private void HideLobbySocialTitle() { }

	// RVA: 0x36C1A98 Offset: 0x36C1A98 VA: 0x36C1A98
	private LeaderBoardTitleShowingParams GetShowParamsByGroupMatchMode(LeaderboardTitleInfo titleInfos, TitleAccountParams titleAccountParams) { }

	// RVA: 0x36C1CB0 Offset: 0x36C1CB0 VA: 0x36C1CB0
	private LeaderBoardTitleShowingParams GetShowParamsByGroupMatchModeFromCachedList(List<InGameLeaderBoardTitleInfo> infos, bool isFirstRankTitleReceive, bool isFirstPeakTitleReceive, TitleAccountParams titleAccountParams) { }

	// RVA: 0x36C1E9C Offset: 0x36C1E9C VA: 0x36C1E9C
	public void RefreshDownloadButtonOnProfileChanged() { }

	// RVA: 0x36BD9C8 Offset: 0x36BD9C8 VA: 0x36BD9C8
	private void RefreshDownLoadTeammateEquipmentContainer() { }

	// RVA: 0x36BC674 Offset: 0x36BC674 VA: 0x36BC674
	private void HideDownLoadTeammateEquipmentContainer() { }

	// RVA: 0x36C2310 Offset: 0x36C2310 VA: 0x36C2310
	private void EnsureDownloadCtrl() { }

	// RVA: 0x36C1EF4 Offset: 0x36C1EF4 VA: 0x36C1EF4
	private static List<uint> GetItemIdsNeedDownLoadFromTeammate(BaseProfileInfo profile) { }

	// RVA: 0x36C26EC Offset: 0x36C26EC VA: 0x36C26EC
	public float GetNeedDownloadSize() { }

	// RVA: 0x36C2894 Offset: 0x36C2894 VA: 0x36C2894
	public UINewDownloadInfoController get_DownloadCtrl() { }

	// RVA: 0x36C28EC Offset: 0x36C28EC VA: 0x36C28EC
	public void DownLoadOneTeamateEquipment() { }

	// RVA: 0x36C2ABC Offset: 0x36C2ABC VA: 0x36C2ABC
	private void DownLoadOneTeamateEquipmentClick() { }

	// RVA: 0x36C2B84 Offset: 0x36C2B84 VA: 0x36C2B84
	private void DownLoadAllTeamateEquipmentClick() { }

	// RVA: 0x36C2CD8 Offset: 0x36C2CD8 VA: 0x36C2CD8
	private void OnClickDownloadBtn() { }

	// RVA: 0x36BEC30 Offset: 0x36BEC30 VA: 0x36BEC30
	private Player GetBindPlayer() { }

	// RVA: 0x36C2568 Offset: 0x36C2568 VA: 0x36C2568
	private static bool IsSameResList(List<ResourceID> a, List<ResourceID> b) { }

	// RVA: 0x36C358C Offset: 0x36C358C VA: 0x36C358C Slot: 80
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x36C3B54 Offset: 0x36C3B54 VA: 0x36C3B54
	private void OnGroupChangeRefreshTitle() { }

	// RVA: 0x36C3BB8 Offset: 0x36C3BB8 VA: 0x36C3BB8
	private void OnLeaderBoardTitleReadyRefreshTitle() { }

	// RVA: 0x36C3C1C Offset: 0x36C3C1C VA: 0x36C3C1C
	private void OnTitleAcquireGuide() { }

	// RVA: 0x36C394C Offset: 0x36C394C VA: 0x36C394C
	private void RefreshTitleForBoundPlayer(bool requireInGroupOrLocal) { }

	// RVA: 0x36C3C94 Offset: 0x36C3C94 VA: 0x36C3C94
	private void OnSocialHallChooseTitleNtf(uint playerId, uint chosenTitleType) { }

	// RVA: 0x36C3DF8 Offset: 0x36C3DF8 VA: 0x36C3DF8
	public void ShowCommonTitle(uint titleId) { }

	// RVA: 0x36C40B8 Offset: 0x36C40B8 VA: 0x36C40B8
	private void OnCommonTitleShowEnd() { }

	// RVA: 0x36BE4A4 Offset: 0x36BE4A4 VA: 0x36BE4A4
	private void CancelCommonTitleDelayCall() { }

	// RVA: 0x36C41B4 Offset: 0x36C41B4 VA: 0x36C41B4 Slot: 81
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x36C43C0 Offset: 0x36C43C0 VA: 0x36C43C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36C4490 Offset: 0x36C4490 VA: 0x36C4490
	private void <TryShowTitleAcquireGuide>b__85_0() { }

	[CompilerGenerated]
	// RVA: 0x36C4494 Offset: 0x36C4494 VA: 0x36C4494
	private void <SetVoiceSpeaking>b__94_0(bool _) { }

	[CompilerGenerated]
	// RVA: 0x36C44C0 Offset: 0x36C44C0 VA: 0x36C44C0
	private void <RefreshDownLoadTeammateEquipmentContainer>b__105_0(bool _) { }

	[CompilerGenerated]
	// RVA: 0x36C44EC Offset: 0x36C44EC VA: 0x36C44EC
	private void <RefreshDownLoadTeammateEquipmentContainer>b__105_1(bool _) { }

	[CompilerGenerated]
	// RVA: 0x36C4518 Offset: 0x36C4518 VA: 0x36C4518
	private void <HideDownLoadTeammateEquipmentContainer>b__106_0(bool _) { }

	// RVA: 0x36C4544 Offset: 0x36C4544 VA: 0x36C4544
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x36C45C0 Offset: 0x36C45C0 VA: 0x36C45C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36C45C8 Offset: 0x36C45C8 VA: 0x36C45C8
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x36C45D0 Offset: 0x36C45D0 VA: 0x36C45D0
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x36C45D8 Offset: 0x36C45D8 VA: 0x36C45D8
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21614
{

	// Fields
	public static readonly UIHudLobbySocialAreaNameController.<>c <>9; // 0x0
	public static Comparison<ResourceID> <>9__105_2; // 0x8

	// Methods

	// RVA: 0x36C45E0 Offset: 0x36C45E0 VA: 0x36C45E0
	private static void .cctor() { }

	// RVA: 0x36C4644 Offset: 0x36C4644 VA: 0x36C4644
	public void .ctor() { }

	// RVA: 0x36C464C Offset: 0x36C464C VA: 0x36C464C
	internal int <RefreshDownLoadTeammateEquipmentContainer>b__105_2(ResourceID a, ResourceID b) { }
}

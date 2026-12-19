// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudNameController : UIHudNameDamageController, IHudNameController // TypeDefIndex: 32212
{

	// Fields
	public const uint VISIBILITY_NAMELABEL_NORMAL = 1;
	public const uint VISIBILITY_NAMELABEL_SETTING = 2;
	private readonly float HELP_PURCHASE_MARK_TIME; // 0x174
	private readonly Vector3 EFFECF_GLOW_POS; // 0x178
	private const float OVERLOOK_Y_OFFSET = 20;
	private const string TEAM_RALLY_ANIM_ENLARGE = "UIFX_UIHudName_TeamRallyIcon_Enlarge";
	private const string TEAM_RALLY_ANIM_ZOOMOUT = "UIFX_UIHudName_TeamRallyIcon_ZoomOut";
	private UIHudNameView m_View; // 0x188
	public Transform CachedTransform; // 0x190
	private HMGPJFPFGNN m_BindPlayer; // 0x198
	private bool m_NeedShowName; // 0x1B0
	private Camera m_FollowCamera; // 0x1B8
	private FollowCamera m_FollowCameraComponent; // 0x1C0
	private Camera m_UICamera; // 0x1C8
	private bool m_IsHit; // 0x1D0
	private Vector2 m_CachedDamageOffset; // 0x1D4
	private StringBuilder m_Distance; // 0x1E0
	private int m_PrevDistance; // 0x1E8
	private int m_LastDistancePrintLength; // 0x1EC
	private UIHudTriggerEventMarkController m_triggerController; // 0x1F0
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCtrl; // 0x1F8
	private Vector3 m_IconOffset; // 0x200
	private bool m_FirstShowLeaderBoardTitle; // 0x20C
	private float viewPortBoundary; // 0x210
	private bool m_ContainerActive; // 0x214
	private bool m_ShowElectricGirlSkillFirst; // 0x215
	private bool m_IsFriend; // 0x216
	private bool m_IsShowFaction; // 0x217
	private string PumpkinIcon; // 0x218
	private string BombIcon; // 0x220
	private const string AdminAbuseKillIcon = "FF_UI_AdminAbuse_Icon_kill";
	private bool m_NameLabelStateCachedForAdminAbuse; // 0x228
	private bool m_NameUseSpriteInTextBeforeAdminAbuse; // 0x229
	private UIAtlas m_NameAtlasBeforeAdminAbuse; // 0x230
	private bool healHintEffectShow; // 0x238
	private bool m_NameClassicEnable; // 0x239
	private bool m_ShowTeammateName; // 0x23A
	private uint m_DelayCall; // 0x23C
	private uint m_TeamRallyDelayCallID; // 0x240
	private uint m_TeamRallyZoomOutDelayCallID; // 0x244
	private GDKBIHNOKBH.IMFCKJILKGK m_ObserverMode; // 0x248
	private float m_LastHPAmount; // 0x24C
	private Vector3 m_LastNamePos; // 0x250
	private UIHudNameController.EArrowDirection m_ArrowDirection; // 0x25C
	private Action<bool> m_OnTeammateDistanceActiveChanged; // 0x260
	private uint m_ShowLeaderboardTitleDelayCallID; // 0x268
	private UIModelGroup m_ModelGroup; // 0x270
	private BitArrayBoolean m_NameLabelBit; // 0x278
	private bool m_NameLabelFirstSet; // 0x280
	private UIRect.AnchorPoint m_LeftAnchorForMark; // 0x288
	private UIRect.AnchorPoint m_RightAnchorForMark; // 0x290
	private UIRect.AnchorPoint m_BottomAnchorForMark; // 0x298
	private UIRect.AnchorPoint m_TopAnchorForMark; // 0x2A0
	private UIRect.AnchorPoint m_LeftAnchorForHideNameMark; // 0x2A8
	private UIRect.AnchorPoint m_RightAnchorForHideNameMark; // 0x2B0
	private UIRect.AnchorPoint m_BottomAnchorForHideNameMark; // 0x2B8
	private UIRect.AnchorPoint m_TopAnchorForHideNameMark; // 0x2C0
	private int m_LobbyGroupIndex; // 0x2C8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x2D0
	private const float ARROW_ICON_HALF_SIZE = 21;
	private int m_CurPumpkinNum; // 0x2D8
	private UIHudNameIdentityController m_IdentityCtrl; // 0x2E0
	private UIHudNameElectricGirlSkillController m_ElectricGirlCtrl; // 0x2E8
	private uint m_AttachedVFXUniqueID; // 0x2F0
	private Transform m_AttachedVFXRoot; // 0x2F8
	private bool m_CSNameAnchorInScreen; // 0x300
	private uint m_MvpHeadSignId; // 0x304
	private MVPHeadSign3PSettings m_MVPHeadSign3PSettings; // 0x308
	private VFXCreateHelper m_LeftMVPWing; // 0x310
	private VFXCreateHelper m_RightMVPWing; // 0x318
	private bool m_ShowRank2027Wings; // 0x320
	private bool m_Rank2027WingsVisible; // 0x321
	private int m_LastMVPWingNameWidth; // 0x324
	private Vector3 m_LastMVPWingLeftAnchor; // 0x328
	private Vector3 m_LastMVPWingRightAnchor; // 0x334
	private Vector2 m_LastLeftMVPWingOffset; // 0x340
	private Vector2 m_LastRightMVPWingOffset; // 0x348
	private UIHudCSRoundMVPController m_LastMatchHeadSignCtrl; // 0x350
	private CEPHHKLOMAI m_LastPhase; // 0x358
	private uint m_DelayCallHideMVPVFXID; // 0x35C
	private const float m_DelayCallHideMVPVFXTime = 5;
	private const float m_MVPContainerPosOffset = -14;
	private const float m_PrivilegeContainerPosOffset = -15;
	private Coroutine m_RemoveCor; // 0x360

	// Properties
	internal bool HasRank2027Wings { get; }

	// Methods

	// RVA: 0x557BA64 Offset: 0x557BA64 VA: 0x557BA64
	public static ResourceID GetResourceID() { }

	// RVA: 0x557BB10 Offset: 0x557BB10 VA: 0x557BB10
	public Transform GetChatBoxFollowNode() { }

	// RVA: 0x557BB80 Offset: 0x557BB80 VA: 0x557BB80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x557D35C Offset: 0x557D35C VA: 0x557D35C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x557DFE4 Offset: 0x557DFE4 VA: 0x557DFE4
	private void OnRoomOBIsCamTypeFree(bool isFree) { }

	// RVA: 0x557E2E4 Offset: 0x557E2E4 VA: 0x557E2E4
	private void OnReplayObserverModeChange(int value) { }

	// RVA: 0x557E360 Offset: 0x557E360 VA: 0x557E360
	private void UpdateReplayNameByObserverMode() { }

	// RVA: 0x557E7B0 Offset: 0x557E7B0 VA: 0x557E7B0
	private void UpdateHP() { }

	// RVA: 0x557EAD4 Offset: 0x557EAD4 VA: 0x557EAD4
	private void UpdateEventMark() { }

	// RVA: 0x557ED6C Offset: 0x557ED6C VA: 0x557ED6C
	private void OnHelpPurchaseSuccess(AskCSPurchaseInfo ctx) { }

	// RVA: 0x557F6E4 Offset: 0x557F6E4 VA: 0x557F6E4
	private void ResetNameLabel() { }

	// RVA: 0x557F634 Offset: 0x557F634 VA: 0x557F634
	private void ResetAnchors() { }

	// RVA: 0x557C42C Offset: 0x557C42C VA: 0x557C42C
	private void InitModeSpecialInfo() { }

	// RVA: 0x557F8A8 Offset: 0x557F8A8 VA: 0x557F8A8
	private bool NeedShowPlayerIndex() { }

	// RVA: 0x557DDC4 Offset: 0x557DDC4 VA: 0x557DDC4
	private void InitCamera() { }

	// RVA: 0x557F958 Offset: 0x557F958 VA: 0x557F958 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x5580518 Offset: 0x5580518 VA: 0x5580518 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x5580598 Offset: 0x5580598 VA: 0x5580598 Slot: 62
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x5581254 Offset: 0x5581254 VA: 0x5581254
	private bool CheckLeaderBoardTitleCanAutoShow() { }

	// RVA: 0x5583228 Offset: 0x5583228 VA: 0x5583228
	private void ApplyRoomSpectatorTeamTintForPlayerId(HMGPJFPFGNN playerId, ref Color color) { }

	// RVA: 0x5582588 Offset: 0x5582588 VA: 0x5582588
	private void UpdateTeamIndex(Player player) { }

	// RVA: 0x55833A0 Offset: 0x55833A0 VA: 0x55833A0
	private void UpdateArrowDownColor(Player player) { }

	// RVA: 0x55835D0 Offset: 0x55835D0 VA: 0x55835D0
	public bool DebugIsWatingRoom() { }

	// RVA: 0x5583678 Offset: 0x5583678 VA: 0x5583678 Slot: 63
	public void UnbindPlayer() { }

	// RVA: 0x558381C Offset: 0x558381C VA: 0x558381C
	private void SetNameSpriteTextureActive(bool isActive) { }

	// RVA: 0x5581324 Offset: 0x5581324 VA: 0x5581324
	private void SetContainerActive(bool e) { }

	// RVA: 0x5583C14 Offset: 0x5583C14 VA: 0x5583C14
	public void OnSetContainerActive(bool containerVisible) { }

	// RVA: 0x5583C90 Offset: 0x5583C90 VA: 0x5583C90
	public void DestoryTeamMateHudNameWeaponPower() { }

	// RVA: 0x5583D70 Offset: 0x5583D70 VA: 0x5583D70
	private void LateUpdate() { }

	// RVA: 0x5584968 Offset: 0x5584968 VA: 0x5584968
	private void UpdateWeaponPowerIconScale(bool outOfSceen, Vector3 targetPos) { }

	// RVA: 0x5584F18 Offset: 0x5584F18 VA: 0x5584F18
	private float GetIconScaleFactorDefault() { }

	// RVA: 0x5584F70 Offset: 0x5584F70 VA: 0x5584F70
	private float GetScaleFactorDeltaChangeByMeter() { }

	// RVA: 0x55841F4 Offset: 0x55841F4 VA: 0x55841F4
	private void UpdateNameAlpha() { }

	// RVA: 0x558236C Offset: 0x558236C VA: 0x558236C
	private void UpdataViewByPlayerState(Player p) { }

	// RVA: 0x55818F8 Offset: 0x55818F8 VA: 0x55818F8
	private void UpdateContainerActive(Player p) { }

	// RVA: 0x5585234 Offset: 0x5585234 VA: 0x5585234
	private void UpdateContainerActiveDynamic(Player p) { }

	// RVA: 0x5584FD0 Offset: 0x5584FD0 VA: 0x5584FD0
	private void UpdateSpeedModeContainerActive(Player p) { }

	// RVA: 0x5581060 Offset: 0x5581060 VA: 0x5581060
	private bool NeedShowName(HMGPJFPFGNN player_id) { }

	// RVA: 0x55819EC Offset: 0x55819EC VA: 0x55819EC
	private void UpdateNamePosition(Player p, bool updateInterval = true) { }

	// RVA: 0x55864FC Offset: 0x55864FC VA: 0x55864FC
	private void UpdateHealRobotMark(bool outOfScreen, Player p) { }

	// RVA: 0x5586238 Offset: 0x5586238 VA: 0x5586238
	private void UpdateNameAndDistanceShowByDistance(bool outOfScreen, bool updateInterval, bool needShowDistance) { }

	// RVA: 0x5584DEC Offset: 0x5584DEC VA: 0x5584DEC
	public void SetLeaderBoardTitleVisibility(bool isVisible) { }

	// RVA: 0x55866E4 Offset: 0x55866E4 VA: 0x55866E4
	private void ResetPlayerIndexAndDistanceDirection(bool isRight) { }

	// RVA: 0x55867F0 Offset: 0x55867F0 VA: 0x55867F0
	private void ResetPlayerIndexTable(bool obj = false) { }

	// RVA: 0x5586878 Offset: 0x5586878 VA: 0x5586878
	private int SortPlayerIndexAndDistance(Transform x, Transform y) { }

	// RVA: 0x5586928 Offset: 0x5586928 VA: 0x5586928
	private int SortPlayerIndexAndDistanceReverse(Transform x, Transform y) { }

	// RVA: 0x5585F98 Offset: 0x5585F98 VA: 0x5585F98
	private void SetDistance(int distance) { }

	// RVA: 0x5585720 Offset: 0x5585720 VA: 0x5585720
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x55869AC Offset: 0x55869AC VA: 0x55869AC
	private Vector3 GetRefPosInPlane(Player p, AirTransporter plane) { }

	// RVA: 0x5586A40 Offset: 0x5586A40 VA: 0x5586A40
	private void SetViewActive(GameObject obj, bool active) { }

	// RVA: 0x5586B84 Offset: 0x5586B84 VA: 0x5586B84
	public void ShowEventTriggerIcon(InGameTriggerMaskData data) { }

	// RVA: 0x5586E18 Offset: 0x5586E18 VA: 0x5586E18
	public void HideEventTriggerIcon(InGameTriggerMaskData data) { }

	// RVA: 0x5586F00 Offset: 0x5586F00 VA: 0x5586F00
	public void FlashEventTriggerIcon() { }

	// RVA: 0x557C94C Offset: 0x557C94C VA: 0x557C94C
	private void ShowArrow(UIHudNameController.EArrowDirection direction) { }

	// RVA: 0x5586FD4 Offset: 0x5586FD4 VA: 0x5586FD4
	private bool NeedShowDamageLabel(Player.LJHFPAPOOIN playerHitEvt) { }

	// RVA: 0x5587060 Offset: 0x5587060 VA: 0x5587060
	private void OnGotHit(GEvent data) { }

	// RVA: 0x5587788 Offset: 0x5587788 VA: 0x5587788
	private void ShowDamage(int damage, FIDHDOHBNGM colliderT, Player p, int shieldDamage, int weaponID, float delay) { }

	// RVA: 0x558796C Offset: 0x558796C VA: 0x558796C
	private GameObject InstantDamageLabel(int damage, FIDHDOHBNGM colliderT, AttackableEntity p, int shieldDamage, int weaponDataID) { }

	// RVA: 0x5588174 Offset: 0x5588174 VA: 0x5588174
	private void SetPVPHitLabel(GameObject cloneLabelGO, FIDHDOHBNGM colliderT, int damage, int shieldDamage, int weaponDataID, ref int xOff, ref int yOff) { }

	// RVA: 0x5587F0C Offset: 0x5587F0C VA: 0x5587F0C
	private void SetPVEHitLabel(GameObject cloneLabelGO, AttackableEntity p, FIDHDOHBNGM colliderT, int damage, int shieldDamage, int weaponDataID) { }

	// RVA: 0x558872C Offset: 0x558872C VA: 0x558872C
	private void OnPumpkinNumChange(uint id, int num) { }

	// RVA: 0x5582968 Offset: 0x5582968 VA: 0x5582968
	private void UpdatePumpkinNum(int num) { }

	// RVA: 0x5582A40 Offset: 0x5582A40 VA: 0x5582A40
	private void UpdateBombIconVisibility(HMGPJFPFGNN pId) { }

	[IteratorStateMachine]
	// RVA: 0x5587E40 Offset: 0x5587E40 VA: 0x5587E40
	private IEnumerator RemoveNameInfo(float delayTime) { }

	[IteratorStateMachine]
	// RVA: 0x5587D44 Offset: 0x5587D44 VA: 0x5587D44
	private IEnumerator PlayDamageEffect(GameObject effectGO, float delay, uint UniqueID) { }

	// RVA: 0x55888B4 Offset: 0x55888B4 VA: 0x55888B4
	private void OnShowEnemy(string text_) { }

	// RVA: 0x5588918 Offset: 0x5588918 VA: 0x5588918
	private void OnTrainingZoneChanged(uint param0, uint param1) { }

	// RVA: 0x5588C7C Offset: 0x5588C7C VA: 0x5588C7C
	private void OnBombCarrierChange(uint id) { }

	// RVA: 0x55813A4 Offset: 0x55813A4 VA: 0x55813A4
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x5589638 Offset: 0x5589638 VA: 0x5589638
	private void OnSettingNoHudNotify() { }

	// RVA: 0x55896FC Offset: 0x55896FC VA: 0x55896FC
	private void OnPlayerHpChanged(GEvent data) { }

	// RVA: 0x5589C74 Offset: 0x5589C74 VA: 0x5589C74
	private void OnLocalPlayerOnHandWeaponChange() { }

	// RVA: 0x5582E2C Offset: 0x5582E2C VA: 0x5582E2C
	private void StartHealHintEffect() { }

	// RVA: 0x5582ED8 Offset: 0x5582ED8 VA: 0x5582ED8
	private void StopHealHintEffect() { }

	// RVA: 0x5589B0C Offset: 0x5589B0C VA: 0x5589B0C
	private bool CheckHpNeedShowHealHint(Player p) { }

	// RVA: 0x5582C18 Offset: 0x5582C18 VA: 0x5582C18
	private bool NeedShowHealHintWhenBindPlayer(Player p) { }

	// RVA: 0x5589FC4 Offset: 0x5589FC4 VA: 0x5589FC4
	public void ShowTutorialCSGameGuide() { }

	// RVA: 0x558A0A8 Offset: 0x558A0A8 VA: 0x558A0A8
	public void ShowTeammateLeaderboardTitle(bool isLeaderboardTitle) { }

	// RVA: 0x558A654 Offset: 0x558A654 VA: 0x558A654
	private void OnShowNameIdentity(uint id, bool flag1) { }

	// RVA: 0x5585A78 Offset: 0x5585A78 VA: 0x5585A78
	private void UpdateNameIdenityScaleByDistance(Player p) { }

	// RVA: 0x557F004 Offset: 0x557F004 VA: 0x557F004
	private void SetPlayerName(Player player) { }

	// RVA: 0x558AFD4 Offset: 0x558AFD4 VA: 0x558AFD4
	private void OnKingChanged(uint playerID, bool isKing) { }

	// RVA: 0x558B13C Offset: 0x558B13C VA: 0x558B13C
	private void OnHealRobotLockPlayer(uint data) { }

	// RVA: 0x5585CE4 Offset: 0x5585CE4 VA: 0x5585CE4
	public void SetNameLabelVisible(uint flag, bool v) { }

	// RVA: 0x558B5C0 Offset: 0x558B5C0 VA: 0x558B5C0
	private void OnElectricGirlSkillNameIconStatusChange() { }

	// RVA: 0x557E06C Offset: 0x557E06C VA: 0x557E06C
	private void ReBindElectricGirlNameCtrl() { }

	// RVA: 0x558B620 Offset: 0x558B620 VA: 0x558B620
	private void RefreshElectricGirlNameCtrl() { }

	// RVA: 0x558BDB4 Offset: 0x558BDB4 VA: 0x558BDB4
	internal bool get_HasRank2027Wings() { }

	// RVA: 0x5582F6C Offset: 0x5582F6C VA: 0x5582F6C
	private void RefreshCSLastMatchHonor() { }

	// RVA: 0x5588DD4 Offset: 0x5588DD4 VA: 0x5588DD4
	private void ShowPlayerMVP() { }

	// RVA: 0x558CA10 Offset: 0x558CA10 VA: 0x558CA10
	public bool TryGetCSHonorUIAnchorWidget(out UIWidget anchorWidget) { }

	// RVA: 0x558CC28 Offset: 0x558CC28 VA: 0x558CC28
	internal bool TryGetCSHonorLeaderboardAnchorWidget(out UIWidget background) { }

	// RVA: 0x558BE0C Offset: 0x558BE0C VA: 0x558BE0C
	private void ShowLastMatchHeadSign(Player player) { }

	// RVA: 0x558C394 Offset: 0x558C394 VA: 0x558C394
	private void RefreshCSLastHonorLabel() { }

	// RVA: 0x558CDBC Offset: 0x558CDBC VA: 0x558CDBC
	private void OnMVPVFXAttached(uint uniqueID, ResourceID resID, GameObject instance) { }

	// RVA: 0x558C2C0 Offset: 0x558C2C0 VA: 0x558C2C0
	private void RefreshMVPHeadSignIcon(uint headSignItemId) { }

	// RVA: 0x558B2D0 Offset: 0x558B2D0 VA: 0x558B2D0
	private void AdjustMVPTransformPos() { }

	// RVA: 0x558017C Offset: 0x558017C VA: 0x558017C
	private void DetachMVPVFX() { }

	// RVA: 0x558C64C Offset: 0x558C64C VA: 0x558C64C
	private void ShowRank2027Wings() { }

	// RVA: 0x558CFEC Offset: 0x558CFEC VA: 0x558CFEC
	private VFXCreateHelper CreateMVPWing(string name, ResourceID resourceID) { }

	// RVA: 0x55844B0 Offset: 0x55844B0 VA: 0x55844B0
	private void UpdateRank2027Wings() { }

	// RVA: 0x558CD24 Offset: 0x558CD24 VA: 0x558CD24
	private void HideRank2027Wings() { }

	// RVA: 0x557D04C Offset: 0x557D04C VA: 0x557D04C
	private void HideMVPContainer() { }

	// RVA: 0x558D18C Offset: 0x558D18C VA: 0x558D18C
	private void RefreshLobbyGroupIndex() { }

	// RVA: 0x5587688 Offset: 0x5587688 VA: 0x5587688
	private void HandleAccumulatedDamage(int damage, FIDHDOHBNGM colliderT, Player p, int shieldDamage, int weaponID, float delay) { }

	// RVA: 0x558D370 Offset: 0x558D370 VA: 0x558D370 Slot: 56
	protected override GameObject GetDamageGameObject(Player player, bool IsGSDamage = false) { }

	// RVA: 0x558D474 Offset: 0x558D474 VA: 0x558D474 Slot: 57
	protected override void SetupHitLabel(GameObject cloneLabelGO, AttackableEntity attackTarget, AccumulatedDamageInfo info, bool isDamageLabelType1, ref int xOff, ref int yOff) { }

	// RVA: 0x558D574 Offset: 0x558D574 VA: 0x558D574 Slot: 58
	protected override void StartDamageCoroutine(GameObject cloneLabelGO, float delay, uint uniqueID) { }

	// RVA: 0x558D620 Offset: 0x558D620 VA: 0x558D620 Slot: 59
	protected override Coroutine RemoveDamageEffectCoroutine(float delay, uint uniqueID) { }

	// RVA: 0x558D6B8 Offset: 0x558D6B8 VA: 0x558D6B8 Slot: 60
	protected override void AfterShowDamage() { }

	// RVA: 0x558AC4C Offset: 0x558AC4C VA: 0x558AC4C
	protected void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x55839A4 Offset: 0x55839A4 VA: 0x55839A4
	private void HidePrivilegeContainer() { }

	// RVA: 0x558D764 Offset: 0x558D764 VA: 0x558D764
	private void OnTeamRallyCooldownSync(uint requesterPlayerID) { }

	// RVA: 0x558DACC Offset: 0x558DACC VA: 0x558DACC
	private void HideTeamRallyIconWithAnim() { }

	// RVA: 0x558DDC8 Offset: 0x558DDC8 VA: 0x558DDC8
	private void DeactivateTeamRallyIcon() { }

	// RVA: 0x557E178 Offset: 0x557E178 VA: 0x557E178
	private void HideTeamRallyIcon() { }

	// RVA: 0x55803B0 Offset: 0x55803B0 VA: 0x55803B0
	private void CancelTeamRallyDelayCall() { }

	// RVA: 0x5580464 Offset: 0x5580464 VA: 0x5580464
	private void CancelTeamRallyZoomOutDelayCall() { }

	[IDTag(0)]
	// RVA: 0x558DEC0 Offset: 0x558DEC0 VA: 0x558DEC0
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventStartContext data) { }

	[IDTag(1)]
	// RVA: 0x558E064 Offset: 0x558E064 VA: 0x558E064
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x558A6CC Offset: 0x558A6CC VA: 0x558A6CC
	private bool IsAdminAbuseKillTarget(Player player) { }

	// RVA: 0x558A894 Offset: 0x558A894 VA: 0x558A894
	private void ApplyAdminAbuseWantedNameIcon(string nameText) { }

	// RVA: 0x558E208 Offset: 0x558E208 VA: 0x558E208
	private void CacheNameLabelStateBeforeAdminAbuse() { }

	// RVA: 0x5583AD4 Offset: 0x5583AD4 VA: 0x5583AD4
	private void RestoreNameAtlasAfterAdminAbuse() { }

	// RVA: 0x558E34C Offset: 0x558E34C VA: 0x558E34C
	public void .ctor() { }

	// RVA: 0x558E4C0 Offset: 0x558E4C0 VA: 0x558E4C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x558E4C8 Offset: 0x558E4C8 VA: 0x558E4C8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x558E4D0 Offset: 0x558E4D0 VA: 0x558E4D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x558E4D8 Offset: 0x558E4D8 VA: 0x558E4D8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x558E4E0 Offset: 0x558E4E0 VA: 0x558E4E0
	public GameObject <>iFixBaseProxy_GetDamageGameObject(Player P0, bool P1) { }

	// RVA: 0x558E4E8 Offset: 0x558E4E8 VA: 0x558E4E8
	public void <>iFixBaseProxy_SetupHitLabel(GameObject P0, AttackableEntity P1, AccumulatedDamageInfo P2, bool P3, ref int P4, ref int P5) { }

	// RVA: 0x558E4F0 Offset: 0x558E4F0 VA: 0x558E4F0
	public void <>iFixBaseProxy_StartDamageCoroutine(GameObject P0, float P1, uint P2) { }

	// RVA: 0x558E4F8 Offset: 0x558E4F8 VA: 0x558E4F8
	public Coroutine <>iFixBaseProxy_RemoveDamageEffectCoroutine(float P0, uint P1) { }

	// RVA: 0x558E500 Offset: 0x558E500 VA: 0x558E500
	public void <>iFixBaseProxy_AfterShowDamage() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EArrowDirection // TypeDefIndex: 32208
{

	// Fields
	public int value__; // 0x0
	public const UIHudNameController.EArrowDirection NONE = 0;
	public const UIHudNameController.EArrowDirection UP = 1;
	public const UIHudNameController.EArrowDirection DOWN = 2;
	public const UIHudNameController.EArrowDirection LEFT = 3;
	public const UIHudNameController.EArrowDirection RIGHT = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 32209
{

	// Fields
	public UIHudNameController <>4__this; // 0x10
	public BaseProfileInfo profile; // 0x18

	// Methods

	// RVA: 0x558E508 Offset: 0x558E508 VA: 0x558E508
	public void .ctor() { }

	// RVA: 0x558E510 Offset: 0x558E510 VA: 0x558E510
	internal void <ShowTeammateLeaderboardTitle>b__1() { }

	// RVA: 0x558E530 Offset: 0x558E530 VA: 0x558E530
	internal void <ShowTeammateLeaderboardTitle>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDamageEffect>d__126 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32210
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public GameObject effectGO; // 0x28
	public UIHudNameController <>4__this; // 0x30
	public uint UniqueID; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x558E924 Offset: 0x558E924 VA: 0x558E924
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x558E950 Offset: 0x558E950 VA: 0x558E950 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x558E954 Offset: 0x558E954 VA: 0x558E954 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x558EBD8 Offset: 0x558EBD8 VA: 0x558EBD8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x558EBE0 Offset: 0x558EBE0 VA: 0x558EBE0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x558EC20 Offset: 0x558EC20 VA: 0x558EC20 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RemoveNameInfo>d__125 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32211
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudNameController <>4__this; // 0x20
	public float delayTime; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x558EC28 Offset: 0x558EC28 VA: 0x558EC28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x558EC54 Offset: 0x558EC54 VA: 0x558EC54 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x558EC58 Offset: 0x558EC58 VA: 0x558EC58 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x558ED3C Offset: 0x558ED3C VA: 0x558ED3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x558ED44 Offset: 0x558ED44 VA: 0x558ED44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x558ED84 Offset: 0x558ED84 VA: 0x558ED84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

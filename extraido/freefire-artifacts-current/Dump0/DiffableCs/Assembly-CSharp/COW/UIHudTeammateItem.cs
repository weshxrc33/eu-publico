// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudTeammateItem : MonoBehaviour // TypeDefIndex: 24503
{

	// Fields
	protected const int KNOCK_INFO_WEAPON_OFFSET = 20;
	private const float BE_RESCURED_PROGRESS_UPDATE_INTERVAL = 0.1;
	public UIWidget ThisWidget; // 0x20
	public UILabel Name; // 0x28
	public GameObject HPBarGO; // 0x30
	public UISprite HP; // 0x38
	public UISprite SP; // 0x40
	public UIProgressBar MaxHpReducedBar; // 0x48
	public UISprite Mark; // 0x50
	private int HPBarLength; // 0x58
	public Transform PlayerMarkPos; // 0x60
	public GameObject KillerGO; // 0x68
	public UILabel TeamIndex; // 0x70
	public UISprite Knockdown; // 0x78
	public UISprite Offline; // 0x80
	public UISprite DisFlag; // 0x88
	public UISprite Vehicle; // 0x90
	public UISprite VaultKey; // 0x98
	public GameObject VoiceGO; // 0xA0
	public UISprite VoiceGOSprite; // 0xA8
	public GameObject QuickMsgGO; // 0xB0
	public GameObject MutedGO; // 0xB8
	public UISprite TeamParachuteIcon; // 0xC0
	public UISprite FollowMoveLeaderIcon; // 0xC8
	public UISprite TeamGatherIcon; // 0xD0
	public GameObject ModeRelatedContainer; // 0xD8
	public UISprite ModeIcon; // 0xE0
	public GameObject ModeIconEffect; // 0xE8
	public UILabel ModeTxt; // 0xF0
	public VFXCreateHelper ModeVFXEffect; // 0xF8
	public UIGrid m_CelebrityGrid; // 0x100
	public UISprite TrainingZoneIcon; // 0x108
	public UISprite HeadBGSprite; // 0x110
	public Transform NameTextAnchor; // 0x118
	public UIGrid IconGrid; // 0x120
	public GameObject WantedIcon; // 0x128
	public UILabel Level; // 0x130
	public UISprite ZombieLevel; // 0x138
	public GameObject HealGunLiveEffect; // 0x140
	public VFXCreateHelper VFF_Rescue; // 0x148
	public UIWidget GridLastPos; // 0x150
	public GameObject KnockInfo; // 0x158
	public Animation KnockInfoAnimation; // 0x160
	public UILabel KillStackTxt; // 0x168
	public UILabel KillStackTxtVFX; // 0x170
	public GameObject KillIconBg; // 0x178
	public UISprite KnockInfoResult; // 0x180
	public VFXCreateHelper BuySelfReviveVfx; // 0x188
	public GameObject PendingReviveRoot; // 0x190
	public UILabel PnedingReviveCountDownLabel; // 0x198
	public GameObject UsingRevivePointIcon; // 0x1A0
	public GameObject AceTeam; // 0x1A8
	public TweenAlpha AceTeamIconTweenAlp; // 0x1B0
	public TweenScale AceTeamIconTweenScale; // 0x1B8
	public TweenScale AceTeamBgTweenScale; // 0x1C0
	public VFXCreateHelper PlayerAchieveTeamAce; // 0x1C8
	public VFXCreateHelper PlayerAchieverTeamAceWithKnockDown; // 0x1D0
	public GameObject KingClown; // 0x1D8
	public GameObject FeedbackContent; // 0x1E0
	public UISprite FeedbackIcon; // 0x1E8
	public UILabel FeedbackLabel; // 0x1F0
	public GameObject RequestReviveGo; // 0x1F8
	public TweenAlpha RequestReviveTweenAlpha; // 0x200
	public TweenAlpha RequestReviveBgTweenAlpha; // 0x208
	public TweenScale RequestReviveBgTweenScale; // 0x210
	public UISprite Strop; // 0x218
	public UISprite Slide; // 0x220
	public UISprite WeRunWin; // 0x228
	public UISprite PrivilegeIcon; // 0x230
	public UISprite SFRoleplayIcon; // 0x238
	public UISprite IIVSkillIcon; // 0x240
	public UISprite IIVFloatingLandIcon; // 0x248
	public GameObject IIVFloatingLandEffectRoot; // 0x250
	public GameObject PrivilegeCon; // 0x258
	public UISprite EighthYearIconSprite; // 0x260
	public GameObject EighthYearStripEffectRoot; // 0x268
	public UISprite BeReaperIcon; // 0x270
	public UISprite InGulagIcon; // 0x278
	public UISprite AdminAbuseWantedIcon; // 0x280
	public UISprite OnWLGP25IsLandIcon; // 0x288
	public UISprite SnowOwlFlightIcon; // 0x290
	public GameObject LandingFightProtectionRoot; // 0x298
	public UISprite LandingFightProtectionProgressIcon; // 0x2A0
	public GameObject ReviveBoxInteractingProgressRoot; // 0x2A8
	public UISprite ReviveBoxInteractingProgressFg; // 0x2B0
	public Transform ReviveBoxInteractingUIFXContainer; // 0x2B8
	public GameObject ReviveBoxWaitingProgressRoot; // 0x2C0
	public Transform ReviveBoxWaitingUIFXContainer; // 0x2C8
	public UILabel ReviveBoxLimitTimes; // 0x2D0
	[HideInInspector]
	public int TeamIndexNum; // 0x2D8
	public HMGPJFPFGNN pID; // 0x2E0
	public HMGPJFPFGNN TargetPlayerId; // 0x2F8
	public ulong AccountId; // 0x310
	private ETeammateState m_CurrentState; // 0x318
	private UITimeLabelHelper m_CountDownLabel; // 0x320
	private BitArrayBoolean ModeRelatedContainerShow; // 0x328
	private const uint ADS1v1CountDown = 1;
	private const uint ADS1v1BonusCountDown = 2;
	private uint m_QuickMsgDelayHideID; // 0x330
	private uint m_KnockDownIconDelayID; // 0x334
	private uint m_AceTeamIconDelayID; // 0x338
	private uint m_PlayerAceVfxDelayID; // 0x33C
	private uint m_FeedbackDelayID; // 0x340
	private ResourceID m_CurrentShowFeedback; // 0x344
	private string m_CurrentShowFeedbackLabel; // 0x348
	private bool m_IsMute; // 0x350
	private Animation m_ModeAnimation; // 0x358
	private uint m_DelayModeIconHide; // 0x360
	private bool m_IsBombNeedAnim; // 0x364
	private bool m_UsingRevivePoint; // 0x365
	private bool m_LandingFightProtectionCountDown; // 0x366
	private bool healHintEffectShow; // 0x367
	private UITimeLabelHelper m_PendingReviveCountDownHelper; // 0x368
	private readonly Color NAME_COLOR_NORMAL; // 0x370
	private readonly Color NAME_COLOR_DEADIND; // 0x380
	private readonly Color NAME_COLOR_DEAD; // 0x390
	private readonly Color TEAMINDEX_COLOR_DEAD; // 0x3A0
	private uint m_RequestReviveDelayHideID; // 0x3B0
	private VisualInstanceHolder m_PrivilegeVFXHolder; // 0x3B8
	private DelayCallSequencer m_RescureProgressSequencer; // 0x3C0
	private EventDispatcher m_RegisteredEventDispatcher; // 0x3C8
	public GameObject kncokDownDeadVfx; // 0x3D0
	private uint m_deadMaskDelayID; // 0x3D8
	public UIWidget IconWidget; // 0x3E0
	public UISprite BeRescuredProgress; // 0x3E8
	[SerializeField]
	private UISprite SunMoon_SunIcon; // 0x3F0
	[SerializeField]
	private UISprite SunMoon_MoonIcon; // 0x3F8
	private VisualInstanceHolder m_FloatingLandEffect; // 0x400
	private UIHudPlayerMarkIcon _PlayerMark; // 0x408
	[SerializeField]
	private UISprite m_CSMvpIcon; // 0x410
	private uint m_CSMvpIconSkin; // 0x418
	private const float ReviveBoxHighlightUIFXDuration = 1;
	private VisualInstanceHolder m_UIFXReviveBox; // 0x420
	private VisualInstanceHolder m_UIFXReviveBoxWaiting; // 0x428
	private VisualInstanceHolder m_UIFXReviveBoxHighlight; // 0x430
	private uint m_UIFXReviveBoxHighlightDelayID; // 0x438
	private Animator m_UIFXReviveBoxWaitingAnimator; // 0x440
	private float m_ReviveBoxWaitingProgress; // 0x448
	private uint m_HideEighthYearStripEffectTicket; // 0x44C
	private static readonly Color KNOCKDOWN_COLOR_NORMAL; // 0x0
	private static readonly Color KNOCKDOWN_COLOR_BLEED; // 0x10
	private UIWidget[] m_KnockdownWidgetsCache; // 0x450
	private bool m_HasLastKnockdownTint; // 0x458
	private Color m_LastKnockdownTint; // 0x45C

	// Properties
	public ETeammateState CurrentState { get; }
	public UIHudPlayerMarkIcon PlayerMark { get; }

	// Methods

	// RVA: 0x4411B70 Offset: 0x4411B70 VA: 0x4411B70
	public ETeammateState get_CurrentState() { }

	// RVA: 0x4411BD0 Offset: 0x4411BD0 VA: 0x4411BD0
	public UIHudPlayerMarkIcon get_PlayerMark() { }

	// RVA: 0x4411E74 Offset: 0x4411E74 VA: 0x4411E74
	private void Awake() { }

	// RVA: 0x44125F0 Offset: 0x44125F0 VA: 0x44125F0
	private void OnDestroy() { }

	// RVA: 0x4412D54 Offset: 0x4412D54 VA: 0x4412D54
	public void RegisterEvents() { }

	// RVA: 0x4412B08 Offset: 0x4412B08 VA: 0x4412B08
	public void UnRegisterEvents() { }

	// RVA: 0x4413474 Offset: 0x4413474 VA: 0x4413474
	private void DoUnRegisterEvents(EventDispatcher dispatcher) { }

	// RVA: 0x4413B04 Offset: 0x4413B04 VA: 0x4413B04
	public void ShowPlayerAceVFX() { }

	// RVA: 0x4413D08 Offset: 0x4413D08 VA: 0x4413D08
	private void HidePlayerAceVFX() { }

	// RVA: 0x4413DE8 Offset: 0x4413DE8 VA: 0x4413DE8
	public void HidePlayerAceVFXInterrupt() { }

	// RVA: 0x4413EA4 Offset: 0x4413EA4 VA: 0x4413EA4
	private void OnRecvQuickChat(HudRecvQuickChatMessageContext ctx) { }

	// RVA: 0x4414330 Offset: 0x4414330 VA: 0x4414330
	public void Show(bool v) { }

	// RVA: 0x441249C Offset: 0x441249C VA: 0x441249C
	public void OnGridReposition() { }

	// RVA: 0x4414620 Offset: 0x4414620 VA: 0x4414620
	private void UpdateCelebrity(BadgeInfoInGame badgeInfoInGame, ulong userID) { }

	// RVA: 0x4414B24 Offset: 0x4414B24 VA: 0x4414B24
	public void UpdateKingClownAndCelebrity(Player player) { }

	// RVA: 0x4415320 Offset: 0x4415320 VA: 0x4415320
	protected void OnEnable() { }

	// RVA: 0x4415458 Offset: 0x4415458 VA: 0x4415458
	public void SetVehicleIcon(Player p) { }

	// RVA: 0x4415554 Offset: 0x4415554 VA: 0x4415554
	private void ResetTransientStateForInit() { }

	[IDTag(0)]
	// RVA: 0x4415FC4 Offset: 0x4415FC4 VA: 0x4415FC4 Slot: 4
	public virtual void InitInfo(Player p) { }

	// RVA: 0x4416D4C Offset: 0x4416D4C VA: 0x4416D4C
	private void SetPlayerIndexInfo(int playerIndex, bool isSelf, byte teamId, HMGPJFPFGNN playerId) { }

	[IDTag(1)]
	// RVA: 0x441A410 Offset: 0x441A410 VA: 0x441A410 Slot: 5
	public virtual void InitInfo(MatchTeam.FFHIKBLJNPL p) { }

	// RVA: 0x441ADA8 Offset: 0x441ADA8 VA: 0x441ADA8
	public void OnKnockDownStateChanged(bool isDown, float ratio) { }

	// RVA: 0x441AE84 Offset: 0x441AE84 VA: 0x441AE84 Slot: 6
	public virtual void InitWithPlayerInfo(FFHIKBLJNPL playerInfo) { }

	// RVA: 0x44142A4 Offset: 0x44142A4 VA: 0x44142A4
	public void ShowQuickMsg() { }

	// RVA: 0x441BE48 Offset: 0x441BE48 VA: 0x441BE48
	public void HideQuickMsg() { }

	// RVA: 0x441BEB8 Offset: 0x441BEB8 VA: 0x441BEB8
	public void ClearQuickMsg() { }

	// RVA: 0x44171B0 Offset: 0x44171B0 VA: 0x44171B0
	public void SetVoiceVisible(bool flag) { }

	// RVA: 0x441712C Offset: 0x441712C VA: 0x441712C
	public void SetMuteVisible(bool is_mute) { }

	// RVA: 0x441BFF0 Offset: 0x441BFF0 VA: 0x441BFF0 Slot: 7
	public virtual void SetReviveInfo() { }

	// RVA: 0x441C04C Offset: 0x441C04C VA: 0x441C04C Slot: 8
	public virtual void SetSkyInfo() { }

	// RVA: 0x4418578 Offset: 0x4418578 VA: 0x4418578
	public void SetMarkShow(bool show) { }

	// RVA: 0x4417968 Offset: 0x4417968 VA: 0x4417968
	public void SetTeammateState(ETeammateState nextState) { }

	// RVA: 0x441C518 Offset: 0x441C518 VA: 0x441C518
	private void SetDownOrDeadEffectWithDelay(float showSeconds, bool showDeadMaskAfterDelay) { }

	// RVA: 0x4417054 Offset: 0x4417054 VA: 0x4417054
	public void SetDisconnected(bool disconnected) { }

	// RVA: 0x441CB8C Offset: 0x441CB8C VA: 0x441CB8C
	public bool IsDisconnected() { }

	// RVA: 0x441C0A8 Offset: 0x441C0A8 VA: 0x441C0A8
	private ETeammateState AdjustTeammateState(ETeammateState next) { }

	// RVA: 0x441CBF8 Offset: 0x441CBF8 VA: 0x441CBF8 Slot: 9
	public virtual void OnHPChanged(Player p) { }

	// RVA: 0x441234C Offset: 0x441234C VA: 0x441234C
	private void RefreshMaxHpReducedBar(float ratio) { }

	// RVA: 0x441D2B4 Offset: 0x441D2B4 VA: 0x441D2B4 Slot: 10
	public virtual void OnRevivePointStateChanged(Player p) { }

	[IDTag(0)]
	// RVA: 0x441D478 Offset: 0x441D478 VA: 0x441D478 Slot: 11
	protected virtual void InitModeRelatedInfo(Player p) { }

	[IDTag(1)]
	// RVA: 0x441B96C Offset: 0x441B96C VA: 0x441B96C
	private void InitModeRelatedInfo(FFHIKBLJNPL p) { }

	[IDTag(2)]
	// RVA: 0x441ACA4 Offset: 0x441ACA4 VA: 0x441ACA4
	private void InitModeRelatedInfo(MatchTeam.FFHIKBLJNPL p) { }

	// RVA: 0x441E108 Offset: 0x441E108 VA: 0x441E108
	public void UpdateModeRelatedInfo(byte num) { }

	// RVA: 0x441DEF8 Offset: 0x441DEF8 VA: 0x441DEF8
	public void UpdateTrainingZoneIcon(byte val) { }

	// RVA: 0x441CA08 Offset: 0x441CA08 VA: 0x441CA08
	public void UpdateBombModeBomb() { }

	// RVA: 0x441DA98 Offset: 0x441DA98 VA: 0x441DA98
	public void UpdateBombModeIcon(uint dataId, uint itemCount) { }

	// RVA: 0x441E290 Offset: 0x441E290 VA: 0x441E290
	private void HideModeIcon() { }

	// RVA: 0x441E304 Offset: 0x441E304 VA: 0x441E304
	private void OnShowBombIconEffect(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x441E520 Offset: 0x441E520 VA: 0x441E520
	public void UpdateADSMode1v1Info(object[] data) { }

	// RVA: 0x441E880 Offset: 0x441E880 VA: 0x441E880
	public void ShowADS1v1Winner(bool show) { }

	// RVA: 0x441EA20 Offset: 0x441EA20 VA: 0x441EA20
	public void ShowModeRelatedEffect(bool show) { }

	// RVA: 0x441EA94 Offset: 0x441EA94 VA: 0x441EA94
	private void Update() { }

	// RVA: 0x441F360 Offset: 0x441F360 VA: 0x441F360
	private void OnDisable() { }

	// RVA: 0x4412944 Offset: 0x4412944 VA: 0x4412944
	private void ResetCSMvpIcon() { }

	// RVA: 0x441EC74 Offset: 0x441EC74 VA: 0x441EC74
	private void RefreshCSMvpIcon() { }

	// RVA: 0x441EB04 Offset: 0x441EB04 VA: 0x441EB04
	protected void BaseUpdate() { }

	// RVA: 0x44192FC Offset: 0x44192FC VA: 0x44192FC
	private void UpdateReviveBoxProgress() { }

	// RVA: 0x441F3CC Offset: 0x441F3CC VA: 0x441F3CC
	private LevelReviveBox GetReviveBox() { }

	// RVA: 0x441F764 Offset: 0x441F764 VA: 0x441F764
	private void EnsureReviveBoxWaitingUIFX() { }

	// RVA: 0x441FB60 Offset: 0x441FB60 VA: 0x441FB60
	private void OnReviveBoxWaitingUIFXAttached(GameObject instance) { }

	// RVA: 0x441F990 Offset: 0x441F990 VA: 0x441F990
	private void RefreshReviveBoxLimitTimes(LevelReviveBox reviveBox) { }

	// RVA: 0x441FCE0 Offset: 0x441FCE0 VA: 0x441FCE0
	public void PlayReviveBoxHighlightUIFX(ResourceID resID) { }

	// RVA: 0x44200D0 Offset: 0x44200D0 VA: 0x44200D0
	private void ReleaseReviveBoxHighlightUIFXByDelay() { }

	// RVA: 0x441FFBC Offset: 0x441FFBC VA: 0x441FFBC
	private void ReleaseReviveBoxHighlightUIFX() { }

	// RVA: 0x4412C14 Offset: 0x4412C14 VA: 0x4412C14
	private void ReleaseReviveBoxUIFX() { }

	// RVA: 0x442012C Offset: 0x442012C VA: 0x442012C
	private void OnWantedIconShow(UiGameMissionShowDefenderIDContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4420270 Offset: 0x4420270 VA: 0x4420270
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventStartContext data) { }

	[IDTag(1)]
	// RVA: 0x44202D8 Offset: 0x44202D8 VA: 0x44202D8
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x4418A1C Offset: 0x4418A1C VA: 0x4418A1C
	private void RefreshAdminAbuseWantedIcon() { }

	// RVA: 0x4420340 Offset: 0x4420340 VA: 0x4420340
	public void OnLocalPlayerChangeWeapon(bool isHealGun) { }

	// RVA: 0x44205D4 Offset: 0x44205D4 VA: 0x44205D4
	private void StartHealHintEffect() { }

	// RVA: 0x442076C Offset: 0x442076C VA: 0x442076C
	private void StopHealHintEffect() { }

	// RVA: 0x4420464 Offset: 0x4420464 VA: 0x4420464
	private bool CheckHpNeedShowHealHint(Player p) { }

	// RVA: 0x441D0C0 Offset: 0x441D0C0 VA: 0x441D0C0
	private void CheckHealHintOnHpChange(Player p) { }

	// RVA: 0x4420900 Offset: 0x4420900 VA: 0x4420900 Slot: 12
	public virtual void OnLevelChanged(Player p) { }

	// RVA: 0x4420AD4 Offset: 0x4420AD4 VA: 0x4420AD4
	public void OnRescue() { }

	// RVA: 0x4420B54 Offset: 0x4420B54 VA: 0x4420B54
	public void OnChangeToFootball(bool flag) { }

	// RVA: 0x4420BEC Offset: 0x4420BEC VA: 0x4420BEC
	public void CheckVaultKeyCount(uint id, bool flag1) { }

	// RVA: 0x4417760 Offset: 0x4417760 VA: 0x4417760
	public void RefreshVaultKeyFromPlayer() { }

	// RVA: 0x44175AC Offset: 0x44175AC VA: 0x44175AC
	public void CheckCanBuyRevive() { }

	// RVA: 0x4420E50 Offset: 0x4420E50 VA: 0x4420E50
	public void OnQuitRevive(uint playerId) { }

	// RVA: 0x4420FBC Offset: 0x4420FBC VA: 0x4420FBC
	private bool IsNeedShowPendingReviveCountDown() { }

	// RVA: 0x441C6CC Offset: 0x441C6CC VA: 0x441C6CC
	private void ProcessReviveCountDown(object[] data) { }

	// RVA: 0x442109C Offset: 0x442109C VA: 0x442109C
	private void DelayHideAceTeamIcon() { }

	// RVA: 0x4421538 Offset: 0x4421538 VA: 0x4421538
	public void OnKnockDownAndKill(TeammateInfoKnockdownAndKillContext ctx) { }

	// RVA: 0x4415D24 Offset: 0x4415D24 VA: 0x4415D24
	private void CloseKnockInfo() { }

	// RVA: 0x4421E18 Offset: 0x4421E18 VA: 0x4421E18
	private void OnTeammateFeedbackShow(UiHudTeamateFeedbackShowContext ctx) { }

	// RVA: 0x4421178 Offset: 0x4421178 VA: 0x4421178
	private void ShowTeammateFeedback() { }

	// RVA: 0x4421F48 Offset: 0x4421F48 VA: 0x4421F48
	private void DelayHideFeedbackIcon() { }

	// RVA: 0x4422018 Offset: 0x4422018 VA: 0x4422018
	private void OnTeammateRequestRevive(uint playerId) { }

	// RVA: 0x4422248 Offset: 0x4422248 VA: 0x4422248
	private void PlayReviveSound(bool isFemale) { }

	// RVA: 0x441C318 Offset: 0x441C318 VA: 0x441C318
	private void PlayRequestReviveEffectOnce() { }

	// RVA: 0x4422424 Offset: 0x4422424 VA: 0x4422424
	private void StopRequestReviveEffect() { }

	// RVA: 0x442254C Offset: 0x442254C VA: 0x442254C
	public void SetIIVFloatingLandIcon(bool isOnIIVFloatingLand) { }

	// RVA: 0x4422838 Offset: 0x4422838 VA: 0x4422838
	public void SetEighthIcon(MKHIJBMNFNK iconType) { }

	// RVA: 0x4418E94 Offset: 0x4418E94 VA: 0x4418E94
	public void RefreshIIVSkillIcon(uint id) { }

	// RVA: 0x4422C34 Offset: 0x4422C34 VA: 0x4422C34 Slot: 13
	public virtual void RefreshTeamParachuteIcon(OAMOOFPNMCH targetMode) { }

	[IDTag(1)]
	// RVA: 0x44184F4 Offset: 0x44184F4 VA: 0x44184F4
	private void RefreshFollowMoveIcon() { }

	[IDTag(0)]
	// RVA: 0x441BAB0 Offset: 0x441BAB0 VA: 0x441BAB0
	private void RefreshFollowMoveIcon(HMGPJFPFGNN playerID) { }

	// RVA: 0x4422D7C Offset: 0x4422D7C VA: 0x4422D7C
	public void OnBeReaper() { }

	// RVA: 0x4418CAC Offset: 0x4418CAC VA: 0x4418CAC
	private void SetReaperIconActive(bool active) { }

	// RVA: 0x4422AA8 Offset: 0x4422AA8 VA: 0x4422AA8
	private void DelayCallHideEighthYearStripEffectRoot() { }

	// RVA: 0x4418828 Offset: 0x4418828 VA: 0x4418828
	private bool GetPlayerIsWanted(HMGPJFPFGNN playerID) { }

	// RVA: 0x4412B8C Offset: 0x4412B8C VA: 0x4412B8C
	private void TryReleasePrivilegeVFXHolder() { }

	// RVA: 0x4414860 Offset: 0x4414860 VA: 0x4414860
	private void SetPrivilegeIcon(uint badgeType, uint subType) { }

	// RVA: 0x4419C6C Offset: 0x4419C6C VA: 0x4419C6C
	public void RefreshTeamgatherIcon() { }

	// RVA: 0x4415098 Offset: 0x4415098 VA: 0x4415098
	public void RefreshSFRoleplayIcon() { }

	// RVA: 0x44199F8 Offset: 0x44199F8 VA: 0x44199F8
	public void RefreshInGulagIcon() { }

	// RVA: 0x4414970 Offset: 0x4414970 VA: 0x4414970
	private void SetPrivilegeVFX(uint badgeType, uint subType) { }

	// RVA: 0x4422EC0 Offset: 0x4422EC0 VA: 0x4422EC0
	public void ReviveClearUsingRevivePoint() { }

	// RVA: 0x4417380 Offset: 0x4417380 VA: 0x4417380
	public void ClearLandingFightProtection() { }

	// RVA: 0x4422F20 Offset: 0x4422F20 VA: 0x4422F20
	public void OnPlayerOnOrOutIsland(bool isOnIsland) { }

	// RVA: 0x441A0D4 Offset: 0x441A0D4 VA: 0x441A0D4
	private void RefreshSnowOwlFlightIcon() { }

	// RVA: 0x4419DF0 Offset: 0x4419DF0 VA: 0x4419DF0
	public void OnPlayerUnderWaterChanged(bool isUnderWater) { }

	// RVA: 0x4415C14 Offset: 0x4415C14 VA: 0x4415C14
	protected void SetGameObjectsActive(GameObject go, bool flag) { }

	// RVA: 0x4422F84 Offset: 0x4422F84 VA: 0x4422F84
	public void OnLandingFightProtectionStateChanged(bool isCountdownActive, int progressPercent) { }

	// RVA: 0x44190E0 Offset: 0x44190E0 VA: 0x44190E0
	public void RestartRescuredProgressSequencer() { }

	// RVA: 0x44233C0 Offset: 0x44233C0 VA: 0x44233C0
	private void StartRescurProgressSequencer(GKABEBBCMHH status) { }

	// RVA: 0x4412CCC Offset: 0x4412CCC VA: 0x4412CCC
	private void StopRescuredProgressSequencer() { }

	// RVA: 0x442386C Offset: 0x442386C VA: 0x442386C
	private void RefreshBeRescured() { }

	// RVA: 0x44236EC Offset: 0x44236EC VA: 0x44236EC
	private void _RefreshBeRescuredProgress(float fillAmount) { }

	// RVA: 0x441C174 Offset: 0x441C174 VA: 0x441C174
	private void RefreshKnockDown(bool show) { }

	// RVA: 0x4423A24 Offset: 0x4423A24 VA: 0x4423A24
	private bool IsTargetPlayerBleedingOnKnockedDown() { }

	// RVA: 0x441B8FC Offset: 0x441B8FC VA: 0x441B8FC
	private void InvalidateKnockdownWidgetCache() { }

	// RVA: 0x4423C18 Offset: 0x4423C18 VA: 0x4423C18
	private void ApplyKnockdownTint(bool isBleed) { }

	// RVA: 0x4423ED8 Offset: 0x4423ED8 VA: 0x4423ED8
	public void .ctor() { }

	// RVA: 0x44240B4 Offset: 0x44240B4 VA: 0x44240B4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4424120 Offset: 0x4424120 VA: 0x4424120
	private void <SetDownOrDeadEffectWithDelay>b__163_0() { }

	[CompilerGenerated]
	// RVA: 0x442412C Offset: 0x442412C VA: 0x442412C
	private void <OnKnockDownAndKill>b__224_0() { }

	[CompilerGenerated]
	// RVA: 0x4424260 Offset: 0x4424260 VA: 0x4424260
	private void <DelayCallHideEighthYearStripEffectRoot>b__242_0() { }

	[CompilerGenerated]
	// RVA: 0x4424270 Offset: 0x4424270 VA: 0x4424270
	private void <StartRescurProgressSequencer>b__258_1(int step) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24502
{

	// Fields
	public static readonly UIHudTeammateItem.<>c <>9; // 0x0
	public static Func<int, float> <>9__258_0; // 0x8

	// Methods

	// RVA: 0x4424274 Offset: 0x4424274 VA: 0x4424274
	private static void .cctor() { }

	// RVA: 0x44242D8 Offset: 0x44242D8 VA: 0x44242D8
	public void .ctor() { }

	// RVA: 0x44242E0 Offset: 0x44242E0 VA: 0x44242E0
	internal float <StartRescurProgressSequencer>b__258_0(int step) { }
}

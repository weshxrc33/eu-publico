// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudActionController : UIHudButtonBaseController // TypeDefIndex: 21076
{

	// Fields
	private const string BountPriceDefaultIcon = "UI_icon_shop_Exchange";
	public const uint VISIBILITY_STATE_SNOW_OWL = 134217728;
	private UIHudActionView m_View; // 0xB8
	public static readonly string ACTIONICON_DEFAULT; // 0x0
	public static readonly string ACTIONICON_MUSHROOM; // 0x8
	public static readonly string ACTIONICON_GET_ON_STROP; // 0x10
	public static readonly string ACTIONICON_GET_OFF_STROP; // 0x18
	public static readonly string ACTIONICON_QUIT; // 0x20
	public static readonly string ACTIONICON_USE; // 0x28
	public static readonly string ACTIONICON_ENTER; // 0x30
	public static readonly string ACTIONICON_BUY; // 0x38
	public static readonly string ACTIONICON_BT_PORTAL; // 0x40
	public static readonly string ACTIONICON_PORTAL; // 0x48
	public static readonly string ACTIONICON_CANDY; // 0x50
	public static readonly string ACTIONICON_DEPOSIT; // 0x58
	public static readonly string ACTIONICON_PRAYER; // 0x60
	public static readonly string ACTIONICONBG_DEFAULT; // 0x68
	public static readonly string ACTIONICONBG_STROP; // 0x70
	public static readonly string ACTIONICONBG_OPEN; // 0x78
	public static readonly string ACTIONICONBG_OPEN_FLIGHT; // 0x80
	public static readonly string ACTIONICONBG_FALL; // 0x88
	public static readonly string ACTIONICONBG_REVIVE; // 0x90
	public static readonly string ACTIONICONBG_DRIFTBOTTLE; // 0x98
	public static readonly string ACTIONICONBG_FOLLOWEMOTE; // 0xA0
	public static readonly string ACTIONICONBG_FOLLOWMOVEMOTE; // 0xA8
	public static readonly string ACTIONICONBG_BOXING; // 0xB0
	public static readonly string ACTIONICONBG_QUEUE; // 0xB8
	public static readonly string ACTIONICONBG_FOURSYMBOLSCHANGECLOTH; // 0xC0
	public static readonly string ACTIONICONBG_CHEER_PET; // 0xC8
	public static readonly string ACTIONICONBG_CHATNPC; // 0xD0
	public static readonly string ACTIONICON_MUSIC_DANCE; // 0xD8
	public static readonly string ACTIONICON_PARTY_SHOOT; // 0xE0
	public static readonly string ACTIONICON_SNOWBALLBOX; // 0xE8
	public static readonly string ACTIONICON_TREASURY_KEY; // 0xF0
	public static readonly string ACTIONICON_TREASURY_UPGRADE; // 0xF8
	public static readonly string ACTIONICON_FAITHJUMP; // 0x100
	public static readonly string ACTIONICON_FLAGBATTLECHOKEPOINT; // 0x108
	public static readonly string ACTIONICON_FLAGBATTLEENERGYSTONEBOX; // 0x110
	public static readonly string ACTIONICON_LEVELSNOWMAN; // 0x118
	public static readonly string ACTIONICON_LEVELINSTRUMENT; // 0x120
	public static readonly string ACTIONICON_METROPOLIS_ARREST; // 0x128
	public static readonly string ACTIONICON_METROPOLIS_USEPOINT; // 0x130
	public static readonly string ACTIONICON_METROPOLIS_GYM; // 0x138
	public static readonly string ACTIONICON_ONIZONE; // 0x140
	public static readonly string ACTIONICON_HGEventTrigger; // 0x148
	public static readonly string ACTIONICON_CABININTERACTION; // 0x150
	public static readonly string ACTIONICON_UNLOCKBOUNTYVEHICLE; // 0x158
	public static readonly string ACTIONICON_USETEAMGATHERPOINT; // 0x160
	public static readonly string ACTIONICON_SquareDance; // 0x168
	public static readonly string ACTIONICON_NBScroll; // 0x170
	public static readonly string ACTIONICON_GetOnSlide; // 0x178
	public static readonly string ACTIONICON_2NBGP_TREEHOLE_TELEPORT; // 0x180
	public static readonly string ACTIONICON_UseTechBuildPoint; // 0x188
	public static readonly string ACTIONICON_UseSFRoleplayNotebook; // 0x190
	public static readonly string ACTIONICON_OpenTreasureHuntFrontDoor; // 0x198
	public static readonly string ACTIONICON_OpenTreasureHuntBackDoor; // 0x1A0
	public static readonly string ACTIONICON_USE_POCKET_REVIVE_POINT; // 0x1A8
	public static readonly string ACTIONICON_OpenTreasureHuntNormalTreasure; // 0x1B0
	public static readonly string ACTIONICON_ASTROLGATE; // 0x1B8
	public static readonly string ACTIONICON_REVIVEBOX; // 0x1C0
	public static readonly string ACTIONICON_BTFISHINGPOOL; // 0x1C8
	public static readonly string ACTIONICON_BTBUBBLE; // 0x1D0
	public static Dictionary<int, UIHudActionController.ActionRes> ActionResMap; // 0x1D8
	public static readonly Color ACTIONICONBG_COLOR_STROP; // 0x1E0
	public static readonly Vector3 LOCALPOSITION_DEFAULT; // 0x1F0
	public static readonly Vector3 DefaultLabelPos; // 0x1FC
	public static readonly Vector3 SpecialLabelPos; // 0x208
	public static readonly Vector3 BountyPostLabelPos; // 0x214
	public static readonly Vector3 ExtraLabelPos; // 0x220
	private EHudActionType m_ActType; // 0xC0
	private int m_Param; // 0xC4
	private static readonly UInt128 s_KnockDownGroup; // 0x230
	private bool m_KnockDownGroupAddedForRiftPassage; // 0xC8
	private EHudActionType m_ActTypeWithNoTrigger; // 0xCC
	private Action m_WL26_GPOccupyDanceAction; // 0xD0
	private HMGPJFPFGNN m_TargetAimPalyerID; // 0xD8
	private float m_ActionNoTriggerEndTime; // 0xF0
	private Color SpeicalBgColor; // 0xF4
	private Color DefaultBgColor; // 0x104
	private Color DefaultBountPriceIconColor; // 0x114
	private BoxCollider m_Coiilder; // 0x128
	private float m_ActionCD; // 0x130
	private float m_ActionCDEndTime; // 0x134
	private const float TeamGatherPointCooldownTipInterval = 2;
	private float m_NextTeamGatherPointCooldownTipTime; // 0x138
	private Vector3 m_DefaultPos; // 0x13C
	public bool IsNormalViewHud; // 0x148
	private uint m_CurrentPrice; // 0x14C
	private bool m_TutOpenParachuteShowed; // 0x150
	private UIHudDetectorController m_HudDetectorCtrl; // 0x158
	private bool m_ShowState; // 0x160
	private bool m_ExtraFlag; // 0x161
	private HashSet<uint> m_OverCsShopSet; // 0x168
	private HashSet<uint> m_TogetherCsShopSet; // 0x170
	private float m_TogetherXPosOffset; // 0x178
	private bool m_CsShopIsVisible; // 0x17C
	private bool m_SpeicalCD; // 0x17D
	private HashSet<uint> m_ActiveSkillAllowGroupSet; // 0x180
	private float m_JumpEndTime; // 0x188
	private GameObject m_FalconIcon; // 0x190

	// Methods

	// RVA: 0x33B0314 Offset: 0x33B0314 VA: 0x33B0314
	public static ResourceID GetResourceID() { }

	// RVA: 0x33B03C0 Offset: 0x33B03C0 VA: 0x33B03C0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x33B0420 Offset: 0x33B0420 VA: 0x33B0420
	public static bool DontDestroy() { }

	// RVA: 0x33B046C Offset: 0x33B046C VA: 0x33B046C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33B05E8 Offset: 0x33B05E8 VA: 0x33B05E8
	private void InitIsNewUI() { }

	// RVA: 0x33B0718 Offset: 0x33B0718 VA: 0x33B0718 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x33B1C50 Offset: 0x33B1C50 VA: 0x33B1C50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33B2688 Offset: 0x33B2688 VA: 0x33B2688 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33B2E60 Offset: 0x33B2E60 VA: 0x33B2E60 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x33B2EE8 Offset: 0x33B2EE8 VA: 0x33B2EE8
	private void SetIcon(EHudActionType actType, bool actionChanged, int param) { }

	// RVA: 0x33B805C Offset: 0x33B805C VA: 0x33B805C
	private void ShowTutorial(EHudActionType actType) { }

	// RVA: 0x33B8658 Offset: 0x33B8658 VA: 0x33B8658
	private void OnTutorialJumpGuideShow() { }

	// RVA: 0x33B8744 Offset: 0x33B8744 VA: 0x33B8744
	private void OnActionUpdateIcon(int param, int param2) { }

	// RVA: 0x33B87F4 Offset: 0x33B87F4 VA: 0x33B87F4
	private bool NeedRestoreBlockBtn(EHudActionType hudActionType) { }

	// RVA: 0x33B8894 Offset: 0x33B8894 VA: 0x33B8894
	private static bool IsEmoteJoinHudAction(EHudActionType actType) { }

	// RVA: 0x33B8900 Offset: 0x33B8900 VA: 0x33B8900
	public bool IsShowingEmoteJoinHudAction() { }

	// RVA: 0x33B8A1C Offset: 0x33B8A1C VA: 0x33B8A1C
	public bool IsEmoteJoinActType() { }

	// RVA: 0x33B8B10 Offset: 0x33B8B10 VA: 0x33B8B10
	private bool CanShowEmoteJoinHudAction(EHudActionType incomingActType) { }

	// RVA: 0x33B8CDC Offset: 0x33B8CDC VA: 0x33B8CDC
	private void OnFollowEmoteStateChanged() { }

	// RVA: 0x33B8E38 Offset: 0x33B8E38 VA: 0x33B8E38
	private void OnPlayerJSGhostKindChanged(int kind) { }

	// RVA: 0x33B8EB8 Offset: 0x33B8EB8 VA: 0x33B8EB8
	private void OnActionEnter(int param, int param2) { }

	// RVA: 0x33B99B8 Offset: 0x33B99B8 VA: 0x33B99B8
	public void OverrideHudPosition() { }

	// RVA: 0x33B9F8C Offset: 0x33B9F8C VA: 0x33B9F8C
	public void SetDefaultPos(Vector3 v) { }

	// RVA: 0x33B6C98 Offset: 0x33B6C98 VA: 0x33B6C98
	private void OnActionEnd() { }

	// RVA: 0x33BA074 Offset: 0x33BA074 VA: 0x33BA074 Slot: 40
	public override void Hide() { }

	// RVA: 0x33BA0D8 Offset: 0x33BA0D8 VA: 0x33BA0D8
	private void Update() { }

	// RVA: 0x33BA01C Offset: 0x33BA01C VA: 0x33BA01C
	private void ClearActionCD() { }

	// RVA: 0x33BA94C Offset: 0x33BA94C VA: 0x33BA94C
	protected void OnShow(bool param) { }

	// RVA: 0x33BAC74 Offset: 0x33BAC74 VA: 0x33BAC74
	private void OnConflictShowChange(bool flag) { }

	// RVA: 0x33BADA4 Offset: 0x33BADA4 VA: 0x33BADA4
	private void OnActiveSkillStart(OOADMBAGAPO param) { }

	// RVA: 0x33BAE80 Offset: 0x33BAE80 VA: 0x33BAE80
	private void OnActiveSkillStop(UiStopActiveSkillContext ctx) { }

	// RVA: 0x33B9C44 Offset: 0x33B9C44 VA: 0x33B9C44
	private void RefreshActiveSkillAllowFlagVisibility() { }

	// RVA: 0x33BAF64 Offset: 0x33BAF64 VA: 0x33BAF64
	public void SetActiveSkillAllowFlagVisibility(bool v) { }

	// RVA: 0x33BAFD0 Offset: 0x33BAFD0 VA: 0x33BAFD0
	private void OnCameraZoneCameraModeChanged(bool isCameraMode) { }

	// RVA: 0x33B9E4C Offset: 0x33B9E4C VA: 0x33B9E4C
	private void RefreshCameraZoneFlagVisibility() { }

	// RVA: 0x33BB038 Offset: 0x33BB038 VA: 0x33BB038
	public void SetCameraZoneFlagVisibility(bool v) { }

	// RVA: 0x33B1B14 Offset: 0x33B1B14 VA: 0x33B1B14
	private void RefreshSnowOwlReleaseVisibility() { }

	// RVA: 0x33BB0A4 Offset: 0x33BB0A4 VA: 0x33BB0A4 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x33B97E8 Offset: 0x33B97E8 VA: 0x33B97E8
	private void RefreshRiftPassageKnockDownGroup() { }

	// RVA: 0x33B6074 Offset: 0x33B6074 VA: 0x33B6074
	private void SetToDefault() { }

	// RVA: 0x33B6974 Offset: 0x33B6974 VA: 0x33B6974
	private void SetBtnIcon(string spriteName) { }

	[IDTag(1)]
	// RVA: 0x33BB134 Offset: 0x33BB134 VA: 0x33BB134
	private void OnTrainingQueueInfoChange(UiHudMinigameMarkChangedContext ctx) { }

	[IDTag(0)]
	// RVA: 0x33BB1A0 Offset: 0x33BB1A0 VA: 0x33BB1A0
	private void OnTrainingQueueInfoChange(byte queuePlayerCnt) { }

	// RVA: 0x33BB4AC Offset: 0x33BB4AC VA: 0x33BB4AC
	private void ShowTutorialForOpenParachute() { }

	// RVA: 0x33BB590 Offset: 0x33BB590 VA: 0x33BB590
	private void OnLocalPlayerParachuteReadyTime() { }

	// RVA: 0x33BA38C Offset: 0x33BA38C VA: 0x33BA38C
	private void UpdateJumpCD() { }

	// RVA: 0x33BA6C8 Offset: 0x33BA6C8 VA: 0x33BA6C8
	private void UpdateSuggestJump() { }

	// RVA: 0x33BB818 Offset: 0x33BB818 VA: 0x33BB818
	public void SetCanJumpState() { }

	// RVA: 0x33BB8B0 Offset: 0x33BB8B0 VA: 0x33BB8B0
	private void OnAddDetector(DetectorMapObjectModel ctx) { }

	// RVA: 0x33B27D0 Offset: 0x33B27D0 VA: 0x33B27D0
	private void UpdateTeamGatherCDState() { }

	// RVA: 0x33B297C Offset: 0x33B297C VA: 0x33B297C
	private void UpdateBTBubbleCDState() { }

	// RVA: 0x33B6B04 Offset: 0x33B6B04 VA: 0x33B6B04
	private void ApplyBloodmoonGPTotemMissionCD(int actionParam) { }

	// RVA: 0x33BBA64 Offset: 0x33BBA64 VA: 0x33BBA64
	private void ClearBloodmoonGPTotemMissionCDPresentation() { }

	// RVA: 0x33BBB80 Offset: 0x33BBB80 VA: 0x33BBB80
	private void OnBTBubbleInteactShow(bool show) { }

	// RVA: 0x33B2AA4 Offset: 0x33B2AA4 VA: 0x33B2AA4
	private void UpdateBTFishingPoolState() { }

	// RVA: 0x33B7004 Offset: 0x33B7004 VA: 0x33B7004
	private void UpdateBountyVehicleUnlockState() { }

	// RVA: 0x33B71EC Offset: 0x33B71EC VA: 0x33B71EC
	private void UpdateBountyBoxAvailable() { }

	// RVA: 0x33B75F8 Offset: 0x33B75F8 VA: 0x33B75F8
	private uint GetCurTriggeredEntityID() { }

	// RVA: 0x33BBC1C Offset: 0x33BBC1C VA: 0x33BBC1C
	private void OnUpdateBountyPostPrice(uint inUniqueID) { }

	// RVA: 0x33BBCAC Offset: 0x33BBCAC VA: 0x33BBCAC
	private void OnUpdateWishPoolPrice() { }

	// RVA: 0x33BBD24 Offset: 0x33BBD24 VA: 0x33BBD24
	private bool IsTriggerWishPool() { }

	// RVA: 0x33BBE84 Offset: 0x33BBE84 VA: 0x33BBE84
	private int GetPlayerWishingCoinCount() { }

	// RVA: 0x33B7498 Offset: 0x33B7498 VA: 0x33B7498
	private int GetPlayerInGameToeknCount() { }

	// RVA: 0x33BBFA4 Offset: 0x33BBFA4 VA: 0x33BBFA4
	private void OnPlayerInGameTokenChanged(int playerToken) { }

	// RVA: 0x33BC0BC Offset: 0x33BC0BC VA: 0x33BC0BC
	private void OnPlayerCurCoinChanged(int curCoin) { }

	// RVA: 0x33B7B20 Offset: 0x33B7B20 VA: 0x33B7B20
	private int GetReviveBoxTokenValue() { }

	// RVA: 0x33B7C90 Offset: 0x33B7C90 VA: 0x33B7C90
	private void RefreshReviveBoxPrice(int tokenValue) { }

	// RVA: 0x33BC1A0 Offset: 0x33BC1A0 VA: 0x33BC1A0
	private LevelReviveBox GetCurTriggeredReviveBox() { }

	// RVA: 0x33B7E88 Offset: 0x33B7E88 VA: 0x33B7E88
	private void RefreshReviveBoxTeamUsedTimes() { }

	// RVA: 0x33BC39C Offset: 0x33BC39C VA: 0x33BC39C
	private void OnReviveBoxUsedTimesChanged(uint reviveBoxObjectID) { }

	// RVA: 0x33B772C Offset: 0x33B772C VA: 0x33B772C
	private void RefreshBountyPostPrice(int playerToken) { }

	// RVA: 0x33BC500 Offset: 0x33BC500 VA: 0x33BC500
	private void OnVaultKeyStateChanged(uint id, bool flag1) { }

	// RVA: 0x33BC6C4 Offset: 0x33BC6C4 VA: 0x33BC6C4
	private void TryCancelFollowEmoteBeforeHudActionClick() { }

	// RVA: 0x33BC790 Offset: 0x33BC790 VA: 0x33BC790 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x33BCAE8 Offset: 0x33BCAE8 VA: 0x33BCAE8
	private void OnHackBtnClick() { }

	// RVA: 0x33BCBBC Offset: 0x33BCBBC VA: 0x33BCBBC
	protected void OnHackBtnRelease() { }

	// RVA: 0x33BCC9C Offset: 0x33BCC9C VA: 0x33BCC9C Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x33BCDC4 Offset: 0x33BCDC4 VA: 0x33BCDC4
	private void OnActionBlock(int actionType, bool isBlock) { }

	// RVA: 0x33BCE7C Offset: 0x33BCE7C VA: 0x33BCE7C
	private void OnCDUpdate(ActionUpdateCdContext ctx) { }

	// RVA: 0x33BD7EC Offset: 0x33BD7EC VA: 0x33BD7EC
	private void OnBooyahBountyCoinChange(uint bountyType, uint deltaCoin) { }

	// RVA: 0x33BD8C0 Offset: 0x33BD8C0 VA: 0x33BD8C0
	private void RefreshWishPoolCoin() { }

	// RVA: 0x33BD998 Offset: 0x33BD998 VA: 0x33BD998
	private void OnWishingCoinChanged() { }

	// RVA: 0x33BDA10 Offset: 0x33BDA10 VA: 0x33BDA10
	private void OnGetBountyBoxShopItem(bool b) { }

	// RVA: 0x33BDA94 Offset: 0x33BDA94 VA: 0x33BDA94
	private void OnBlockBtnClick() { }

	// RVA: 0x33BDDD0 Offset: 0x33BDDD0 VA: 0x33BDDD0
	private void OnCoolDownBtnClick() { }

	// RVA: 0x33B66A0 Offset: 0x33B66A0 VA: 0x33B66A0
	private void SetFalconIconVisible(bool visible) { }

	// RVA: 0x33BE634 Offset: 0x33BE634 VA: 0x33BE634
	public void RefreshLeaveVehicleState() { }

	// RVA: 0x33BAB48 Offset: 0x33BAB48 VA: 0x33BAB48
	public void SetWL26_GPOccupyDanceAction(Action action) { }

	// RVA: 0x33BE6AC Offset: 0x33BE6AC VA: 0x33BE6AC
	private void OnActionStartWithNoTrigger(int param1, int param2) { }

	// RVA: 0x33BC954 Offset: 0x33BC954 VA: 0x33BC954
	private void OnActionEndWithNoTrigger(float delayHideTime) { }

	// RVA: 0x33BA8D0 Offset: 0x33BA8D0 VA: 0x33BA8D0
	private void ActionWithNoTriggerHide() { }

	// RVA: 0x33B25DC Offset: 0x33B25DC VA: 0x33B25DC
	private void ResetActionWithNoTriggerData() { }

	// RVA: 0x33BE978 Offset: 0x33BE978 VA: 0x33BE978
	private void OnHippoCrisisMissionStart(GEvent data) { }

	// RVA: 0x33BEA18 Offset: 0x33BEA18 VA: 0x33BEA18
	private void OnHippoCrisisMissionEnd() { }

	// RVA: 0x33BEC14 Offset: 0x33BEC14 VA: 0x33BEC14
	private void OnVerticalCameraModeChanged(bool isVertical) { }

	// RVA: 0x33B7970 Offset: 0x33B7970 VA: 0x33B7970
	private void RefreshWishPoolPrice() { }

	// RVA: 0x33BED68 Offset: 0x33BED68 VA: 0x33BED68
	private int GetWishPoolCost() { }

	// RVA: 0x33BEEF0 Offset: 0x33BEEF0 VA: 0x33BEEF0
	private void OnAstrolGateReachFirstTime(int astrolGateID) { }

	// RVA: 0x33BF0AC Offset: 0x33BF0AC VA: 0x33BF0AC
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x33B96EC Offset: 0x33B96EC VA: 0x33B96EC
	private bool ShouldYieldEmoteJoinToMapThrower() { }

	// RVA: 0x33BF340 Offset: 0x33BF340 VA: 0x33BF340
	public void .ctor() { }

	// RVA: 0x33BF5FC Offset: 0x33BF5FC VA: 0x33BF5FC
	private static void .cctor() { }

	// RVA: 0x33C3054 Offset: 0x33C3054 VA: 0x33C3054
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x33C305C Offset: 0x33C305C VA: 0x33C305C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33C3064 Offset: 0x33C3064 VA: 0x33C3064
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x33C306C Offset: 0x33C306C VA: 0x33C306C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33C3074 Offset: 0x33C3074 VA: 0x33C3074
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x33C307C Offset: 0x33C307C VA: 0x33C307C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x33C3084 Offset: 0x33C3084 VA: 0x33C3084
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x33C308C Offset: 0x33C308C VA: 0x33C308C
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x33C3094 Offset: 0x33C3094 VA: 0x33C3094
	public void <>iFixBaseProxy_OnBtnDown() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ActionRes // TypeDefIndex: 21075
{

	// Fields
	public string Icon; // 0x10
	public string LocKey; // 0x18

	// Methods

	// RVA: 0x33C8E08 Offset: 0x33C8E08 VA: 0x33C8E08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2StartGameView : UIBaseView // TypeDefIndex: 30637
{

	// Fields
	public Transform Main; // 0x88
	public UILobbyNewSkinChangeView RightBottomView; // 0x90
	public Animation MainAnim; // 0x98
	public Transform OptionalDownloaderContainer; // 0xA0
	public GameObject ModeMask; // 0xA8
	public UILabel gameModeSelected; // 0xB0
	public UILabel BgameModeSelected; // 0xB8
	public GameObject ChampionshipBonusReward; // 0xC0
	public UILabel GoldBonusLabel; // 0xC8
	public UILabel ExpBonusLabel; // 0xD0
	public UILabel BmapModeSelected; // 0xD8
	public UIButton HelperBtn; // 0xE0
	public UIWidget RankCompetitionGuide; // 0xE8
	public UIButton teamModeBtn; // 0xF0
	public UIWidget teamModeWidget; // 0xF8
	public UISprite teamIcon; // 0x100
	public TweenPosition TweenPosPanelRightBottom; // 0x108
	public Transform LoadOutContainer; // 0x110
	public UIWidget LoadoutGuideWidget; // 0x118
	public GameObject soloPanel; // 0x120
	public GameObject GameObjectMatchMaking; // 0x128
	public UISprite UISpriteMatchMaking; // 0x130
	public UILabel SoloMatchMakingLabel; // 0x138
	public UISprite LobbyStartIcon; // 0x140
	public UILabel StartMatchLabel; // 0x148
	public Transform SoloBonusInfoAttachPoint; // 0x150
	public GameObject Guide_start_Anim; // 0x158
	public UILabel SoloBtnEnterDisLabel; // 0x160
	public Transform pveWeaponInfo; // 0x168
	public Transform groupPanel; // 0x170
	public GameObject TalentContainer; // 0x178
	public UIWidget TalentGuideWidget; // 0x180
	public UIButton TalentGuideMask; // 0x188
	public GameObject TalentTipsIcon; // 0x190
	public UIButton TalentBtn; // 0x198
	public Animation NormalVeiw; // 0x1A0
	public GameObject InRoom; // 0x1A8
	public UISprite InRoomBG; // 0x1B0
	public UIButton InRoomBtn; // 0x1B8
	public UILabel InRoomLabel; // 0x1C0
	public UIButton IncreaseBtn; // 0x1C8
	public GameObject LadderContainer; // 0x1D0
	public UIButton LadderBtn; // 0x1D8
	public Transform LadderBtnTransform; // 0x1E0
	public UIWidget LadderBtnUIWidget; // 0x1E8
	public UIButton EnterGameBtn; // 0x1F0
	public UISprite MapModeBtnBg; // 0x1F8
	public UIButton MapModeBtn; // 0x200
	public GameObject MapModeTipsAnim; // 0x208
	public GameObject mapProtectionIcon; // 0x210
	public GameObject BonusVeiw; // 0x218
	public GameObject MapModeView; // 0x220
	public GameObject MapModeViewLeftPos; // 0x228
	public GameObject MapModeViewRightPos; // 0x230
	public Transform AdsContainer; // 0x238
	public GameObject EnterGameDisable; // 0x240
	public UIWidget EnterGameGuideWidget; // 0x248
	public UIWidget CsGuideWidget; // 0x250
	public GameObject CSSpecialMatchContainer; // 0x258
	public UISprite CSSpecialMatchIcon; // 0x260
	public GameObject VeteranProtect; // 0x268
	public GameObject mapRP; // 0x270
	public GameObject BrRp; // 0x278
	public GameObject CsRp; // 0x280
	public UILabel mapModeSelectedLabel; // 0x288
	public UITable mapMode; // 0x290
	public GameObject RankProtectSheildVFX; // 0x298
	public GameObject AdsMask; // 0x2A0
	public GameObject IncreaseIcon; // 0x2A8
	public GameObject DailyFirstWin; // 0x2B0
	public GameObject mapModeDownloader; // 0x2B8
	public GameObject BonusMapModeDownloader; // 0x2C0
	public UITable BonusMapMode; // 0x2C8
	public GameObject BonusReward; // 0x2D0
	public UILabel BonusLabel; // 0x2D8
	public Transform OptionalDownloaderContainerLeftPos; // 0x2E0
	public Transform OptionalDownloaderContainerRightPos; // 0x2E8
	public GameObject mapProtectionNode; // 0x2F0
	public UILabel mapProtection; // 0x2F8
	public UILabel ClanWarGroupNotFullLabel; // 0x300
	public Transform BRRankIconContainer; // 0x308
	public Transform CSRankIconContainer; // 0x310
	public Transform LadderRedPointTrans; // 0x318
	public VFXCreateHelper SeasonYearCloseVFX; // 0x320
	public UISprite NewSeasonIcon; // 0x328
	public UILabel NewSeasonLabel; // 0x330
	public GameObject NewSeasonContainer; // 0x338
	public GameObject ClanWarNode; // 0x340
	public VFXCreateHelper SpecialMissionCloseVFX; // 0x348
	public UILabel VeteranProtectLabel; // 0x350
	public UIButton SlayDragonBuffBtn; // 0x358
	public UISprite SlayDragonBuffIcon; // 0x360
	public Transform SelectUIFXTrans; // 0x368
	public UILabel SpecialBgStartLabel; // 0x370
	public GameObject NewPlayeCon; // 0x378
	public GameObject CraftlandContainer; // 0x380
	public UISprite CraftlandIcon; // 0x388
	public UIButton CraftlandButton; // 0x390
	public GameObject teamModesPanel; // 0x398
	public UIPanel UILobbyV2StartGame; // 0x3A0
	public Transform CrossModeBannerContainer; // 0x3A8
	public Transform NewPlayerUnlockFeatureContainer; // 0x3B0
	public GameObject NewPlayerTempUnlockContainer; // 0x3B8
	public UIWidget LadderBtnGuideWidget; // 0x3C0
	public Transform LadderBtnGuideTransform; // 0x3C8
	public GameObject InHippoCrisis; // 0x3D0
	public UIButton InHippoCrisisBtn; // 0x3D8
	public UISprite InHippoCrisisBG; // 0x3E0
	public Transform GroupRankingTipsTransFrom; // 0x3E8
	public UIButton CraftLandDetailBtn; // 0x3F0
	public GameObject RightMask; // 0x3F8
	public UISprite TeamModeBG; // 0x400
	public GameObject BanMatchContainer; // 0x408
	public UILabel BanMatchLabel; // 0x410
	public Transform BanMatchTime; // 0x418
	public UIButton BanMatchBtn; // 0x420
	public Transform CSPeakTournamentRankIconContainer; // 0x428
	public UISprite DoubleWinIcon; // 0x430
	public UISprite CSPeakBg; // 0x438
	public GameObject CSPeakSquadOnly; // 0x440
	public UITable CSPeakSquadOnlyTable; // 0x448
	public UILabel CSPeakGameModeLabel; // 0x450
	public Transform NewBieMissionPromptContainer; // 0x458
	public UILabel gameModeSelectedAutoScroll; // 0x460
	public UIButton UIButtonRankRewardBtn; // 0x468
	public Animation AnimationRankRewardBtn; // 0x470
	public GameObject RankRewardTips; // 0x478
	public UILabel RankRewardTipsLabel; // 0x480
	public Transform RankRewardTipsRedPoint; // 0x488

	// Methods

	// RVA: 0x52F53A8 Offset: 0x52F53A8 VA: 0x52F53A8 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x52F6EB0 Offset: 0x52F6EB0 VA: 0x52F6EB0
	public void .ctor() { }

	// RVA: 0x52F6EB8 Offset: 0x52F6EB8 VA: 0x52F6EB8
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

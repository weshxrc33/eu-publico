// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudNormalMatchResultView : UIBaseView // TypeDefIndex: 29750
{

	// Fields
	public Animator HudNormalMatchResAni; // 0x88
	public UILabel RankNum; // 0x90
	public UILabel TotalNum; // 0x98
	public UILabel ResultDesc; // 0xA0
	public Transform BaseReward; // 0xA8
	public UILabel GameModeTxt; // 0xB0
	public UILabel GameMapTxt; // 0xB8
	public GameObject WorkShopGo; // 0xC0
	public UILabel TitleInfo1Txt; // 0xC8
	public UILabel TitleInfo2Txt; // 0xD0
	public UILabel TitleInfo3Txt; // 0xD8
	public UILabel TitleInfo4Txt; // 0xE0
	public Transform PlayerItemInfo1; // 0xE8
	public Transform PlayerItemInfo2; // 0xF0
	public Transform PlayerItemInfo3; // 0xF8
	public Transform PlayerItemInfo4; // 0x100
	public UIButton ShareBtn; // 0x108
	public UIButton NextBtn; // 0x110
	public UILabel NextBtnTime; // 0x118
	public UILabel NextBtnLable; // 0x120
	public UIButton ReplayBtn; // 0x128
	public UIGrid RewardBtnGrid; // 0x130
	public UIButton VideoGiftBtn; // 0x138
	public UIButton FastSendGiftBtn; // 0x140
	public Transform CallSignContainer; // 0x148
	public GameObject ShareInfoContainer; // 0x150
	public UILabel ShareGameModeTxt; // 0x158
	public UIButton DataBtn; // 0x160
	public GameObject NormalTitleRoot; // 0x168
	public UICustomParamUtil DataTitleCustomParamUtil; // 0x170
	public UILabel TitleDataTxt; // 0x178
	public UILabel TitleInfo5Txt; // 0x180
	public GameObject TitlePlayerTxt; // 0x188
	public UISprite DataBtnIcon; // 0x190
	public UILabel DataBtnLabel; // 0x198
	public UITable BottomLeftTable; // 0x1A0
	public GameObject RankInfo; // 0x1A8
	public Transform AvatarBoxRoot; // 0x1B0
	public UILabel ResultDescEx; // 0x1B8
	public GameObject TitleLvBg; // 0x1C0
	public GameObject ResultDescExRoot; // 0x1C8
	public GameObject icon; // 0x1D0
	public GameObject WinStreakContainer; // 0x1D8
	public UITexture BGInFrontEndScene; // 0x1E0
	public GameObject MaskBG; // 0x1E8
	public UIGrid BattleTagGird; // 0x1F0
	public UIGrid HQPageSwtichBtnGrid; // 0x1F8
	public UIButton AvatarPageBtn; // 0x200
	public UIColor AvatarPageBG; // 0x208
	public UISprite AvatarPageIcon; // 0x210
	public UIButton NormalPageBtn; // 0x218
	public UIColor NormalPageBG; // 0x220
	public UISprite NormalPageIcon; // 0x228
	public UIButton DataPageBtn; // 0x230
	public UIColor DataPageBG; // 0x238
	public UISprite DataPageIcon; // 0x240
	public UIButton SoloQuickNextBtn; // 0x248
	public UIButton ReadyBtn; // 0x250
	public GameObject ReadyLabel; // 0x258
	public GameObject CancelReadyLabel; // 0x260
	public UIButton MultQuickNextBtn; // 0x268
	public GameObject MatchMaking; // 0x270
	public UILabel MentionLabel; // 0x278
	public UIButton DisableBtn; // 0x280
	public GameObject MatchFeedbackContainer; // 0x288
	public UIButton MatchFeedbackBtn; // 0x290
	public UIButton DetailBtn; // 0x298
	public UISprite DetailBtnIcon; // 0x2A0
	public UILabel RankDesc; // 0x2A8
	public GameObject ScreenshotContainer; // 0x2B0
	public UILabel DisableBtnLabel; // 0x2B8
	public GameObject NoticeVFX; // 0x2C0
	public UIGrid GroupMedals; // 0x2C8
	public UIWidget MedalsWidget; // 0x2D0
	public UICustomParamUtil uiCustomParamUtil; // 0x2D8
	public UIButton ReportBtn; // 0x2E0
	public UIButton BlockBtn; // 0x2E8
	public TweenAlpha BlockIcon; // 0x2F0
	public GameObject BlockTips; // 0x2F8
	public Transform ReplayDisplay; // 0x300
	public Transform RankingTipsTransForm; // 0x308
	public UIButton ModeNextBtn; // 0x310
	public GameObject ModeSuccessContainer; // 0x318
	public GameObject ModeFailedContainer; // 0x320
	public UILabel TitleInfo6Txt; // 0x328
	public UILabel TitleInfo7Txt; // 0x330
	public UIButton TitleInfo2Tip; // 0x338
	public UIColor ColorBG; // 0x340
	public Transform DataPageRedTipsContainer; // 0x348
	public GameObject RankRootContainer; // 0x350
	public GameObject PosterShareIcon; // 0x358
	public GameObject NormalShareIcon; // 0x360
	public UITable ShareInfoBottom; // 0x368
	public UILabel ClanName; // 0x370
	public UISprite ClanInfoFrameIcon; // 0x378
	public UISprite ClanInfoIcon; // 0x380
	public GameObject RankRatingContainer; // 0x388
	public GameObject GoldBg; // 0x390
	public GameObject SilveryBg; // 0x398
	public UILabel RankRatingLabel; // 0x3A0
	public UILabel LeftTitleRankRatingTxt; // 0x3A8
	public UIButton BRRankRatingTip; // 0x3B0
	public UIWidget LeftTeamBRRatingGuideWidget; // 0x3B8
	public UIButton PostMatchTeamUpBtn; // 0x3C0
	public UILabel PostMatchTeamUpBtnLabel; // 0x3C8
	public UIProgressBar ProcessBar; // 0x3D0
	public UIButton PostMatchBtnSmallDrop; // 0x3D8
	public UIButton PostMatchQuickNextBigBtn; // 0x3E0
	public GameObject PostMatchTeamUpBtnPopup; // 0x3E8
	public UILabel ReasonLabel; // 0x3F0
	public UIButton PostMatchCancelBigBtn; // 0x3F8
	public VFXCreateHelper ThumbPos; // 0x400
	public UILabel RankRatingLabelSilver; // 0x408
	public GameObject CountdownContainer; // 0x410
	public UILabel CountDownLabel; // 0x418
	public UISprite CountdownIcon; // 0x420
	public GameObject PostMatchTeammateContainerPos; // 0x428
	public UILabel NewScrollLabel; // 0x430
	public UIButton InviteBtn; // 0x438
	public GameObject TryInviteIcon; // 0x440
	public GameObject FinishInviteIcon; // 0x448
	public UIButton BRMatchReviewBtn; // 0x450
	public UIWidget BRMatchReviewWidget; // 0x458
	public GameObject BRMatchReviewBubbleContainer; // 0x460
	public UILabel MatchIdAndAccountId; // 0x468
	public UIGrid MatchIdAndAccountIdIconsContainer; // 0x470
	public GameObject EmulatorIcon; // 0x478
	public UIButton CopyButton; // 0x480
	public GameObject AdminAbuseTip; // 0x488
	public GameObject AdminAbuseBubbleCon; // 0x490
	public UILabel AdminAbuseTipLabel; // 0x498
	public UILabel AdminAbuseBubbleLabel; // 0x4A0
	public Transform AdminAbuseBannerTrans; // 0x4A8
	public GameObject TrainingTip; // 0x4B0

	// Methods

	// RVA: 0x51EC0C0 Offset: 0x51EC0C0 VA: 0x51EC0C0 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x51EDDC0 Offset: 0x51EDDC0 VA: 0x51EDDC0
	public void .ctor() { }

	// RVA: 0x51EDDC8 Offset: 0x51EDDC8 VA: 0x51EDDC8
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

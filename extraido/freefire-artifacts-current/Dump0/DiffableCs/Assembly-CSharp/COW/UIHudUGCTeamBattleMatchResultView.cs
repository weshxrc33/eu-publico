// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCTeamBattleMatchResultView : UIBaseView // TypeDefIndex: 30217
{

	// Fields
	public Animator HudTeamBattleAni; // 0x88
	public GameObject Defeat; // 0x90
	public UILabel DefeatTxt; // 0x98
	public UILabel ResultDesc; // 0xA0
	public UILabel GameModeTxt; // 0xA8
	public UILabel GameMapTxt; // 0xB0
	public GameObject WorkShopGo; // 0xB8
	public GameObject Victory; // 0xC0
	public UILabel VictoryTxt; // 0xC8
	public GameObject Draw; // 0xD0
	public UILabel DrawTxt; // 0xD8
	public UISprite LeftTeamScoreBG; // 0xE0
	public UILabel LeftTeamScore; // 0xE8
	public GameObject LeftTeamDividingLine; // 0xF0
	public GameObject LeftTeamDefaultIconOB; // 0xF8
	public GameObject LeftTeamDefaultIcon; // 0x100
	public UISprite LeftTeamClanIcon; // 0x108
	public UISprite LeftTeamIcon; // 0x110
	public UILabel LeftTeamName; // 0x118
	public UISprite LeftTeamCustomIcon; // 0x120
	public UILabel LeftTitleInfo1Txt; // 0x128
	public UILabel LeftTitleInfo2Txt; // 0x130
	public UILabel LeftTitleInfo3Txt; // 0x138
	public Transform LeftTeammate1; // 0x140
	public Transform LeftTeammate2; // 0x148
	public Transform LeftTeammate3; // 0x150
	public Transform LeftTeammate4; // 0x158
	public UISprite RightTeamScoreBG; // 0x160
	public UILabel RightTeamScore; // 0x168
	public GameObject RightTeamDividingLine; // 0x170
	public GameObject RightTeamDefaultIconOB; // 0x178
	public GameObject RightTeamDefaultIcon; // 0x180
	public UISprite RightTeamClanIcon; // 0x188
	public UISprite RightTeamIcon; // 0x190
	public UILabel RightTeamName; // 0x198
	public UISprite RightTeamCustomIcon; // 0x1A0
	public UILabel RightTitleInfo1Txt; // 0x1A8
	public UILabel RightTitleInfo2Txt; // 0x1B0
	public UILabel RightTitleInfo3Txt; // 0x1B8
	public Transform RightTeammate1; // 0x1C0
	public Transform RightTeammate2; // 0x1C8
	public Transform RightTeammate3; // 0x1D0
	public Transform RightTeammate4; // 0x1D8
	public UIButton ShareBtn; // 0x1E0
	public UIButton NextBtn; // 0x1E8
	public UILabel NextBtnTime; // 0x1F0
	public UILabel NextBtnLable; // 0x1F8
	public UIButton ReplayBtn; // 0x200
	public UIGrid RewardBtnGrid; // 0x208
	public UIButton LikeBtn; // 0x210
	public Transform LikeBtnTransform; // 0x218
	public UIButton AddFriendBtn; // 0x220
	public Transform AddFriendBtnTransform; // 0x228
	public UIButton ReportBtn; // 0x230
	public Transform ReportBtnTransform; // 0x238
	public UIButton VideoGiftBtn; // 0x240
	public UIButton FastSendGiftBtn; // 0x248
	public Transform CallSignContainer; // 0x250
	public GameObject MultiDetailInfo; // 0x258
	public UIScrollView TeamInfoScrollViewLeft; // 0x260
	public UIGrid GridLeft; // 0x268
	public UIScrollView TeamInfoScrollViewRight; // 0x270
	public UIGrid GridRight; // 0x278
	public GameObject MoreKill; // 0x280
	public GameObject OppTeamMoreInfo; // 0x288
	public UILabel MyTeamMoreLabel; // 0x290
	public GameObject MyTeamMoreInfo; // 0x298
	public UILabel OppTeamMoreLabel; // 0x2A0
	public GameObject ShareInfoContainer; // 0x2A8
	public UILabel ShareGameModeTxt; // 0x2B0
	public UIButton DataBtn; // 0x2B8
	public GameObject LeftNormalTitleRoot; // 0x2C0
	public UILabel LeftTitleDataTxt; // 0x2C8
	public GameObject RightNormalTitleRoot; // 0x2D0
	public UILabel RightTitleDataTxt; // 0x2D8
	public GameObject LeftTitlePlayerTxt; // 0x2E0
	public GameObject RightTitlePlayerTxt; // 0x2E8
	public UISprite DataBtnIcon; // 0x2F0
	public UILabel DataBtnLabel; // 0x2F8
	public UITable BottomLeftTable; // 0x300
	public GameObject WinStreakContainer; // 0x308
	public UITexture BGInFrontEndScene; // 0x310
	public GameObject MaskBG; // 0x318
	public GameObject icon; // 0x320
	public UIGrid BattleTagGrid; // 0x328
	public UIGrid HQPageSwtichBtnGrid; // 0x330
	public UIButton AvatarPageBtn; // 0x338
	public UIButton NormalPageBtn; // 0x340
	public UIButton DataPageBtn; // 0x348
	public UIColor AvatarPageBG; // 0x350
	public UIColor NormalPageBG; // 0x358
	public UIColor DataPageBG; // 0x360
	public UISprite AvatarPageIcon; // 0x368
	public UISprite NormalPageIcon; // 0x370
	public UISprite DataPageIcon; // 0x378
	public UIButton SoloQuickNextBtn; // 0x380
	public UIButton ReadyBtn; // 0x388
	public GameObject ReadyLabel; // 0x390
	public GameObject CancelReadyLabel; // 0x398
	public UIButton MultQuickNextBtn; // 0x3A0
	public GameObject MatchMaking; // 0x3A8
	public UIButton DisableBtn; // 0x3B0
	public UILabel MentionLabel; // 0x3B8
	public GameObject MatchFeedbackContainer; // 0x3C0
	public UIButton MatchFeedbackBtn; // 0x3C8
	public UIButton DetailBtn; // 0x3D0
	public UISprite DetailBtnIcon; // 0x3D8
	public GameObject ScreenshotContainer; // 0x3E0
	public UILabel DisableBtnLabel; // 0x3E8
	public UILabel MatchIdAndAccountId; // 0x3F0
	public GameObject NoticeVFX; // 0x3F8
	public UISprite LeftTeamCSIcon; // 0x400
	public UIButton LeftTeamRankBtn; // 0x408
	public UISprite RightTeamCSIcon; // 0x410
	public UIButton RightTeamRankBtn; // 0x418
	public Transform LeftTeamIconNewStyle; // 0x420
	public Transform RightTeamIconNewStyle; // 0x428
	public GameObject Invalid; // 0x430
	public UIGrid GroupMedals; // 0x438
	public UIWidget MedalsWidget; // 0x440
	public GameObject PopContainer; // 0x448
	public UIButton BlockBtn; // 0x450
	public Transform BlockBtnTransform; // 0x458
	public GameObject DefeatMVP; // 0x460
	public UISprite SpecialLabelIcon; // 0x468
	public UILabel SpecialLabel; // 0x470
	public TweenAlpha BlockIcon; // 0x478
	public GameObject BlockTips; // 0x480
	public Transform ReplayDisplay; // 0x488
	public GameObject LeftClanInfo; // 0x490
	public UISprite LeftClanIconFrame; // 0x498
	public UISprite LeftClanIcon; // 0x4A0
	public UINetworkTexture LeftClanCDNIcon; // 0x4A8
	public GameObject RightClanInfo; // 0x4B0
	public UINetworkTexture RightClanCDNIcon; // 0x4B8
	public UISprite RightClanIcon; // 0x4C0
	public UISprite RightClanFrame; // 0x4C8
	public Transform RankingTipsTransForm; // 0x4D0
	public UIButton InviteBtn; // 0x4D8
	public GameObject TryInviteIcon; // 0x4E0
	public GameObject FinishInviteIcon; // 0x4E8

	// Methods

	// RVA: 0x5260930 Offset: 0x5260930 VA: 0x5260930 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x5262710 Offset: 0x5262710 VA: 0x5262710
	public void .ctor() { }

	// RVA: 0x5262718 Offset: 0x5262718 VA: 0x5262718
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

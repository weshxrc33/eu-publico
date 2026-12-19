// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudObserverProfileView : UIBaseView // TypeDefIndex: 29759
{

	// Fields
	public GameObject normalContainer; // 0x88
	public UILabel name; // 0x90
	public GameObject profileContainer; // 0x98
	public UIButton BtnDrop; // 0xA0
	public UIButton BtnRevive; // 0xA8
	public UICountDownLabel ReviveCountDown; // 0xB0
	public UILabel ReviveLabel; // 0xB8
	public GameObject ReviveCoin; // 0xC0
	public UILabel ReviveCoinCount; // 0xC8
	public GameObject UIHudTimer_Ani; // 0xD0
	public Animator TimerAni; // 0xD8
	public AudioSource TimerAud; // 0xE0
	public GameObject SoloMatchContainer; // 0xE8
	public GameObject GroupMatchContainer; // 0xF0
	public UIButton SoloQuickNextBtn; // 0xF8
	public UIButton ReadyBtn; // 0x100
	public GameObject ReadyLabel; // 0x108
	public GameObject CancelReadyLabel; // 0x110
	public UIButton MultQuickNextBtn; // 0x118
	public GameObject MatchMaking; // 0x120
	public Transform QuickBtnClosePosition; // 0x128
	public UIButton DisableBtn; // 0x130
	public Transform TopContent; // 0x138
	public UILabel DisableBtnLabel; // 0x140
	public GameObject NoticeVFX; // 0x148
	public GameObject CommonReviveRoot; // 0x150
	public GameObject CustomReviveRoot; // 0x158
	public GameObject BriefMatchResult; // 0x160
	public UIAnchor BriefMatchResultAnchor; // 0x168
	public UILabel LabelRankNum; // 0x170
	public UILabel LabelAmount; // 0x178
	public UILabel OldScoreLabel; // 0x180
	public UILabel DeltaScoreLabel; // 0x188
	public UILabel LabelKillNum; // 0x190
	public UIButton BtnLikeList_01; // 0x198
	public Transform WishListNode; // 0x1A0
	public UIButton BtnSmallDrop; // 0x1A8
	public UIButton DisableBigBtn; // 0x1B0
	public UILabel DisableBtnBigLabel; // 0x1B8
	public GameObject SoloMatchBigContainer; // 0x1C0
	public UIButton SoloQuickNextBigBtn; // 0x1C8
	public UIButton MultQuickNextBigBtn; // 0x1D0
	public GameObject GroupMatchBigContainer; // 0x1D8
	public UIButton ReadyBigBtn; // 0x1E0
	public GameObject ReadyBigLabel; // 0x1E8
	public GameObject CancelReadyBigLabel; // 0x1F0
	public GameObject NoticeBigVFX; // 0x1F8
	public GameObject BigMatchMaking; // 0x200
	public UIButton BtnBigRevive; // 0x208
	public UICountDownLabel ReviveBigCountDown; // 0x210
	public UILabel ReviveBigLabel; // 0x218
	public GameObject BigReviveCoin; // 0x220
	public UILabel BigReviveCoinCount; // 0x228
	public UITable ReviveTable; // 0x230
	public UITable BigReviveTable; // 0x238
	public GameObject revivebg; // 0x240
	public GameObject reviveBigbg; // 0x248
	public GameObject QuickMatchContainer; // 0x250
	public GameObject QuickMatchBigContainer; // 0x258
	public Transform InteractionHorizantol; // 0x260
	public Transform InteractionVertical; // 0x268
	public Transform RankingTipsTransForm; // 0x270
	public GameObject ReplacementProfileInfo; // 0x278
	public UISprite ReplacementHeadPic; // 0x280
	public UISprite ReplacementBanner; // 0x288
	public UILabel ReplacementName; // 0x290
	public GameObject SeasonCertification; // 0x298
	public UITable BriefMatchResultGrid; // 0x2A0
	public UIAnchor TopContainer; // 0x2A8
	public GameObject AskReviveSmallContainer; // 0x2B0
	public GameObject AskReviveBigContainer; // 0x2B8
	public UIButton BtnAskRevive; // 0x2C0
	public UIButton AskReviveDisableBtn; // 0x2C8
	public UITable AskReviveDisableTable; // 0x2D0
	public UICountDownLabel AskReviveDisableCountDown; // 0x2D8
	public UIButton BtnBigAskRevive; // 0x2E0
	public UIButton AskReviveBigDisableBtn; // 0x2E8
	public UITable AskReviveBigDisableTable; // 0x2F0
	public UICountDownLabel AskReviveBigDisableCountDown; // 0x2F8
	public UIButton PostMatchTeamUpBigBtn; // 0x300
	public UIProgressBar BigProcessBar; // 0x308
	public UILabel PostMatchTeamUpBigBtnLabel; // 0x310
	public UIButton PostMatchBigBtnSmallDrop; // 0x318
	public UIButton PostMatchQuickNextBigBtn; // 0x320
	public GameObject PostMatchBigContainer; // 0x328
	public UICheckboxButton TrainingGameAutoReviveBtn; // 0x330
	public UIWidget TrainingGameAutoReviveBtnWidget; // 0x338
	public UIButton PostMatchTeamUpBtn; // 0x340
	public UILabel PostMatchTeamUpBtnLabel; // 0x348
	public UIProgressBar ProcessBar; // 0x350
	public UIButton PostMatchBtnSmallDrop; // 0x358
	public UIButton PostMatchQuickNextBtn; // 0x360
	public GameObject PostMatchContainer; // 0x368
	public GameObject PostMatchTeamUpBtnPopup; // 0x370
	public UILabel ReasonLabel; // 0x378
	public GameObject PostMatchTeamUpBigBtnPopup; // 0x380
	public UILabel BigReasonLabel; // 0x388
	public GameObject RatingMedalContainer; // 0x390
	public UILabel RatingNumMedal_Normal; // 0x398
	public UISprite RatingMedalBG; // 0x3A0
	public GameObject ColorBG_Normal; // 0x3A8
	public GameObject ColorBG_Silvery; // 0x3B0
	public GameObject ColorBG_Golden; // 0x3B8
	public UILabel RatingNumMedal_Golden; // 0x3C0
	public UILabel RatingNumMedall_Silvery; // 0x3C8
	public UIColor ColorBG; // 0x3D0
	public UIButton PostMatchCancelBtn; // 0x3D8
	public UIButton PostMatchCancelBigBtn; // 0x3E0
	public VFXCreateHelper ThumbPos; // 0x3E8
	public VFXCreateHelper BigThumbPos; // 0x3F0
	public GameObject BigCountdownContainer; // 0x3F8
	public UILabel BigCountDownLabel; // 0x400
	public UISprite BigCountdownIcon; // 0x408
	public GameObject CountdownContainer; // 0x410
	public UILabel CountDownLabel; // 0x418
	public UISprite CountdownIcon; // 0x420
	public GameObject PostMatchTeammateContainerPos; // 0x428
	public GameObject BigPostMatchTeammateContainerPos; // 0x430
	public UILabel NewScrollLabel; // 0x438
	public UILabel NewBigScrollLabel; // 0x440
	public Transform SeasonCertificationPointsContainerPos; // 0x448

	// Methods

	// RVA: 0x51F0A84 Offset: 0x51F0A84 VA: 0x51F0A84 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x51F2518 Offset: 0x51F2518 VA: 0x51F2518
	public void .ctor() { }

	// RVA: 0x51F2520 Offset: 0x51F2520 VA: 0x51F2520
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

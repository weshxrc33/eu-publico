// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchEndShowTime_NewView : UIBaseView // TypeDefIndex: 29655
{

	// Fields
	public Animation Animator; // 0x88
	public GameObject ScoreContainer; // 0x90
	public UISprite LeftTeamScoreBG; // 0x98
	public UILabel LeftTeamScore; // 0xA0
	public GameObject LeftTeamIconOB; // 0xA8
	public UISprite LeftTeamIcon; // 0xB0
	public UISprite LeftTeamClanIcon; // 0xB8
	public UISprite RightTeamScoreBG; // 0xC0
	public UILabel RightTeamScore; // 0xC8
	public UISprite RightTeamClanIcon; // 0xD0
	public GameObject RightTeamIconOB; // 0xD8
	public UISprite RightTeamIcon; // 0xE0
	public GameObject BooyahContainer; // 0xE8
	public TweenPosition BoooyahTweenP; // 0xF0
	public TweenScale BoooyahTweenS; // 0xF8
	public GameObject BOOYAHSprite; // 0x100
	public GameObject DefeatedContainer; // 0x108
	public GameObject Lose; // 0x110
	public UIButton ShowResultBtn; // 0x118
	public UILabel ShowResultLabel; // 0x120
	public UILabel Time; // 0x128
	public UILabel LoseLabel; // 0x130
	public GameObject TieContainer; // 0x138
	public GameObject SingleTeamContainer; // 0x140
	public UILabel TeamScore; // 0x148
	public GameObject TeamIconOB; // 0x150
	public UISprite bg_icon; // 0x158
	public UISprite bg_icon_1; // 0x160
	public GameObject SoloMatchContainer; // 0x168
	public GameObject GroupMatchContainer; // 0x170
	public UIButton SoloQuickNextBtn; // 0x178
	public UIButton MultQuickNextBtn; // 0x180
	public UIButton ReadyBtn; // 0x188
	public GameObject MatchMaking; // 0x190
	public GameObject ReadyLabel; // 0x198
	public GameObject CancelReadyLabel; // 0x1A0
	public UILabel MentionLabel; // 0x1A8
	public UIButton DisableBtn; // 0x1B0
	public UILabel DisableBtnLabel; // 0x1B8
	public GameObject QuickMatchContainer; // 0x1C0
	public GameObject NoticeVFX; // 0x1C8
	public GameObject BriefMatchResult; // 0x1D0
	public UIAnchor BriefMatchResultAnchor; // 0x1D8
	public UILabel LabelRankNum; // 0x1E0
	public UILabel LabelAmount; // 0x1E8
	public UILabel OldScoreLabel; // 0x1F0
	public UILabel DeltaScoreLabel; // 0x1F8
	public UILabel LabelKillNum; // 0x200
	public Animation Main; // 0x208
	public GameObject GroupMedals; // 0x210
	public UIGridAnimPopAsideHelper AnimQueueHelper; // 0x218
	public Transform TeambattlePos; // 0x220
	public GameObject BOOYAH_New; // 0x228
	public GameObject Defeate_BG_Middle; // 0x230
	public UILabel Label; // 0x238
	public GameObject Name_Feedback; // 0x240
	public VFXCreateHelper UIFX; // 0x248
	public GameObject LeftClanInfo; // 0x250
	public UISprite LeftClanFrame; // 0x258
	public UISprite LeftClanIcon; // 0x260
	public UINetworkTexture LeftClanCdnIcon; // 0x268
	public GameObject RightClanInfo; // 0x270
	public UISprite RightClanFrame; // 0x278
	public UISprite RightClanIcon; // 0x280
	public UINetworkTexture RightClanCDNIcon; // 0x288
	public Transform RankingTipsTransFrom; // 0x290
	public UILabel LeftClanName; // 0x298
	public UILabel RightClanName; // 0x2A0
	public GameObject EasterEggTelescopeRoot; // 0x2A8
	public GameObject CSPeakMatchResult; // 0x2B0
	public UIAnchor CSPeakResultAnchor; // 0x2B8
	public UILabel CSPeakTitle; // 0x2C0
	public UILabel CSPeakOldScoreLabel; // 0x2C8
	public UILabel CSPeakDeltaScoreLabel; // 0x2D0
	public UISprite LeftTeamInfoBGNew; // 0x2D8
	public UISprite RightTeamInfoBGNew; // 0x2E0
	public UISprite LeftTeamLine01; // 0x2E8
	public UISprite LeftTeamLine02; // 0x2F0
	public UISprite RightTeamLine01; // 0x2F8
	public UISprite RightTeamLine02; // 0x300
	public GameObject CSPeakBooyahVFX; // 0x308
	public UIColor ColorBG; // 0x310
	public GameObject Rating; // 0x318
	public UILabel RatingNum; // 0x320
	public UITable BriefMatchResultGrid; // 0x328
	public UIButton InviteDuelBtn; // 0x330
	public GameObject WaitingDuelWidget; // 0x338
	public UIButton AcceptDuelBtn; // 0x340
	public GameObject RefuseDuelWidget; // 0x348
	public GameObject PostMatchBigContainer; // 0x350
	public UIButton PostMatchTeamUpBtn; // 0x358
	public UILabel PostMatchTeamUpBtnLabel; // 0x360
	public UIProgressBar ProcessBar; // 0x368
	public UIButton PostMatchBtnSmallDrop; // 0x370
	public UIButton PostMatchQuickNextBigBtn; // 0x378
	public GameObject PostMatchTeamUpBtnPopup; // 0x380
	public UILabel ReasonLabel; // 0x388
	public UIButton PostMatchCancelBigBtn; // 0x390
	public VFXCreateHelper ThumbPos; // 0x398
	public GameObject ColorBGGold; // 0x3A0
	public GameObject ColorBGSilver; // 0x3A8
	public GameObject MedalContainer; // 0x3B0
	public UILabel RatiingNumGold; // 0x3B8
	public UILabel RatiingNumSilver; // 0x3C0
	public UILabel RatiingNumNormal; // 0x3C8
	public GameObject RatingGoldVFX; // 0x3D0
	public GameObject RatingSilverVFX; // 0x3D8
	public UISprite RatingMedalBG; // 0x3E0
	public GameObject CountdownContainer; // 0x3E8
	public UILabel CountDownLabel; // 0x3F0
	public UISprite CountdownIcon; // 0x3F8
	public GameObject PostMatchTeammateContainerPos; // 0x400
	public UILabel NewScrollLabel; // 0x408
	public GameObject SeasonCertification; // 0x410
	public Transform SeasonCertificationPointsContainerPos; // 0x418

	// Methods

	// RVA: 0x51D0DA0 Offset: 0x51D0DA0 VA: 0x51D0DA0 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x51D273C Offset: 0x51D273C VA: 0x51D273C
	public void .ctor() { }

	// RVA: 0x51D2744 Offset: 0x51D2744 VA: 0x51D2744
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

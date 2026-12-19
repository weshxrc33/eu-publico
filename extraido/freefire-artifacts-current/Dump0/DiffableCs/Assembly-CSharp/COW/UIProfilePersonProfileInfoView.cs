// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfilePersonProfileInfoView : UIBaseView // TypeDefIndex: 31166
{

	// Fields
	public GameObject PersonalCard; // 0x88
	public UISprite PersonProfileInfobg; // 0x90
	public UISprite PersonfakeBg; // 0x98
	public UISprite PersonProfileInfobgLow; // 0xA0
	public UISprite PersonfakeLow; // 0xA8
	public GameObject PersonFavorSprite; // 0xB0
	public UIEffectSprite PersonHeadSprite; // 0xB8
	public GameObject PersonFakeSprite; // 0xC0
	public UIButton epbtn; // 0xC8
	public GameObject EPTipsContainer; // 0xD0
	public UIButton EPHelperMaskBtn; // 0xD8
	public UIButton likebtn; // 0xE0
	public GameObject LikeTipsContainer; // 0xE8
	public UIButton LikeHelperMaskBtn; // 0xF0
	public GameObject PersoninfoContainer; // 0xF8
	public UISprite Personvip; // 0x100
	public UILabel PersonvipLv; // 0x108
	public UILabel UILabelPersonlevel; // 0x110
	public UICustomHoverButton UICustomHoverButtonPersonlevel; // 0x118
	public UILabel PersonclanName; // 0x120
	public UILabel PersonLagr; // 0x128
	public UISprite PlayerSex; // 0x130
	public UISprite LanguageSprite; // 0x138
	public Transform PersonnicknameTr; // 0x140
	public UILabel Personnickname; // 0x148
	public UIButton BtnChangeName; // 0x150
	public UILabel IDLabel; // 0x158
	public UIButton copybtn; // 0x160
	public UILabel likeslabel; // 0x168
	public UISprite UISpritePinIcon; // 0x170
	public UIButton UIButtonGuildbtn; // 0x178
	public UICustomHoverButton UICustomHoverButtonOnLineTime; // 0x180
	public UISprite UISpriteOnLineTime; // 0x188
	public UICustomHoverButton UICustomHoverButtonActiveTime; // 0x190
	public UISprite UISpriteActiveTime; // 0x198
	public UICustomHoverButton UICustomHoverButtonModePrefer; // 0x1A0
	public UISprite UISpriteModePrefer; // 0x1A8
	public GameObject SeaSonCsCoontainer; // 0x1B0
	public UILabel CSSEASON_S; // 0x1B8
	public UILabel CSeason_L; // 0x1C0
	public Transform PersonHeroicMarkCSRoot; // 0x1C8
	public UILabel HeroicMarkLabel; // 0x1D0
	public Transform TransformCSNotObtainedIcon; // 0x1D8
	public UIButton UIButtonCSNotObtainedIcon; // 0x1E0
	public UILabel UILabelHeroicMarkCSIcon; // 0x1E8
	public UIButton UIButtonHeroicMarkCSIcon; // 0x1F0
	public Transform HeroicCSEffect; // 0x1F8
	public UILabel PersonSeaSonDesNowCS; // 0x200
	public UILabel PersonSeaSonRankNameCS; // 0x208
	public UICustomHoverButton UICustomHoverButtonPersonRankIconCS; // 0x210
	public GameObject SeaSonBrCootainer; // 0x218
	public UILabel BRSEASON_S; // 0x220
	public UILabel BRSeason_L; // 0x228
	public Transform PersonBRHeroicMarkRoot; // 0x230
	public Transform TransformBRNotObtainedIcon; // 0x238
	public UIButton UIButtonBRNotObtainedIcon; // 0x240
	public UILabel UILabelHeroicMarkBRIcon; // 0x248
	public UIButton UIButtonHeroicMarkBRIcon; // 0x250
	public Transform HeroicBREffect; // 0x258
	public UILabel PersonSeaSonDesNow; // 0x260
	public UILabel PersonSeaSonRankName; // 0x268
	public UICustomHoverButton UICustomHoverButtonPersonRankIcon; // 0x270
	public UILabel PersonSeaSonHistoryRankPoint; // 0x278
	public UIButton PersonBtnSetting; // 0x280
	public UISprite SpriteRedDotSetting; // 0x288
	public UIButton Personheadbtn; // 0x290
	public Animation main; // 0x298
	public UIWidget HeadpicGuideWidget; // 0x2A0
	public UILabel NewLikesLabel; // 0x2A8
	public TweenPosition NewLikesLableTweenPosition; // 0x2B0
	public UIButton NoLikeIcon; // 0x2B8
	public GameObject LikedIcon; // 0x2C0
	public UISprite LikedIconSprite; // 0x2C8
	public UIWidget Likesicon; // 0x2D0
	public GameObject LikeContainer; // 0x2D8
	public UIWidget LikeGuideWidget; // 0x2E0
	public UIButton LikeGuideButton; // 0x2E8
	public BoxCollider LikeGuideButtonBoxCollider; // 0x2F0
	public UIWidget LikeGuideButtonWidget; // 0x2F8
	public GameObject LikeFX; // 0x300
	public Transform BRRankIconContainer; // 0x308
	public Transform CSRankIconContainer; // 0x310
	public GameObject PersonalClanInfo; // 0x318
	public UIButton ClanPopupBtn; // 0x320
	public UILabel SwitchLabel; // 0x328
	public UISprite ClanIcon; // 0x330
	public UISprite ClanFrame; // 0x338
	public UINetworkTexture ClanCDN; // 0x340
	public GameObject PersonShowNodeRight; // 0x348
	public GameObject PersonProfileInfo; // 0x350
	public BoxCollider RightCollider; // 0x358
	public UIButton LevelGiftButton; // 0x360
	public GameObject LevelGift; // 0x368
	public GameObject LevelGiftBubblePviot; // 0x370
	public GameObject OccupationCootainer; // 0x378
	public UISprite OccupationRoleIcon; // 0x380
	public UILabel OccupationLevel; // 0x388
	public UISprite OccupationBG; // 0x390
	public UILabel OccupationTitlle; // 0x398
	public Transform OccupationExistPos; // 0x3A0
	public Transform OccupationNotExistPos; // 0x3A8
	public GameObject DisableMask; // 0x3B0
	public UILabel SeaSonBRCSLabel; // 0x3B8
	public UILabel SeaSonSeasonLabel; // 0x3C0
	public UIButton SeasonSwitchBtn; // 0x3C8
	public UISprite CustomProfileButtomLine; // 0x3D0
	public UISprite CustomProfileUpLine; // 0x3D8
	public UISprite HeroicMarkBgCSIcon; // 0x3E0
	public UISprite HeroicMarkBgBRIcon; // 0x3E8
	public UISprite HeroicMarkSIcon; // 0x3F0
	public GameObject UIFX_Scale_Occupation; // 0x3F8
	public GameObject NetworkBlock; // 0x400
	public GameObject Loading; // 0x408
	public GameObject NormalBg; // 0x410
	public GameObject VipBg; // 0x418
	public GameObject PrivilegeIcon; // 0x420
	public Transform AvatarFramePos; // 0x428
	public UIButton CSPeakTournamentRankContainer; // 0x430
	public UILabel CSPeakTournamentRankName; // 0x438
	public UIAnchorPositionCtrl AnchorPosition; // 0x440
	public Transform CSPeakIconContainer; // 0x448
	public UILabel PersonSeaSonName; // 0x450
	public UILabel CSPeakOccupationLevel; // 0x458
	public UISprite CSPeakOccupationBG; // 0x460
	public Transform HistoryMarks; // 0x468
	public UIButton HistoryMarksButton; // 0x470
	public Transform HistoryRankContainerAnchor; // 0x478
	public UIWidget HistoryMarksBounds; // 0x480
	public UISprite HistoryMarksDivider; // 0x488
	public BoxCollider HistoryMarksClickArea; // 0x490
	public GameObject HistoryMarksStatus; // 0x498
	public UIHeroicMarkHistoryItemCtrl HistoryHeroicMark; // 0x4A0
	public UIHeroicMarkHistoryItemCtrl HistoryMasterMark; // 0x4A8
	public UIHeroicMarkHistoryItemCtrl HistoryGrandmasterMark; // 0x4B0
	public UISprite HistoryMarksBackplate; // 0x4B8
	public UILabel SeasonCertificationDesc; // 0x4C0
	public GameObject SeasonCertificationContainer; // 0x4C8
	public UICustomHoverButton SeasonCertificationHoverBtn; // 0x4D0
	public UILabel HistoryMarksTitle; // 0x4D8

	// Methods

	// RVA: 0x53A88D4 Offset: 0x53A88D4 VA: 0x53A88D4 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x53AA67C Offset: 0x53AA67C VA: 0x53AA67C
	public void .ctor() { }

	// RVA: 0x53AA684 Offset: 0x53AA684 VA: 0x53AA684
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

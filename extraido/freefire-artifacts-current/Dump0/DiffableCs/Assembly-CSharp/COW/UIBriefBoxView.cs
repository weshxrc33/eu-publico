// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBriefBoxView : UIBaseView // TypeDefIndex: 28183
{

	// Fields
	public UIPanel UIBriefBox; // 0x88
	public UIWidget Container; // 0x90
	public Transform ProfileContainer; // 0x98
	public UIGrid ItemGrid; // 0xA0
	public UIWidget ItemGridWidget; // 0xA8
	public UISprite BGBorderVip; // 0xB0
	public Transform ProfilePivot; // 0xB8
	public UIScrollView ScrollView; // 0xC0
	public Transform Rank; // 0xC8
	public GameObject SeaSonBrContainer; // 0xD0
	public GameObject SeaSonCsContainer; // 0xD8
	public GameObject SeaSonCsCoontainer; // 0xE0
	public GameObject PersonHeroicMarkCSRoot; // 0xE8
	public UIButton CSNotObtainedIconBth; // 0xF0
	public UILabel UILabelHeroicMarkCSIconBtn; // 0xF8
	public UIButton UIButtonHeroicMarkCSIconBtn; // 0x100
	public Transform HeroicCSEffect; // 0x108
	public UILabel PersonSeaSonRankNameCS; // 0x110
	public GameObject SeaSonBrCootainer; // 0x118
	public GameObject PersonHeroicMarkBRRoot; // 0x120
	public UIButton BRNotObtainedIconBth; // 0x128
	public UILabel UILabelHeroicMarkBRIconBtn; // 0x130
	public UIButton UIButtonHeroicMarkBRIconBtn; // 0x138
	public Transform HeroicBREffect; // 0x140
	public UILabel PersonSeaSonRankPoint; // 0x148
	public UILabel PersonSeaSonHistoryRankPoint; // 0x150
	public Transform Center; // 0x158
	public UILabel LikeLabel; // 0x160
	public UIWidget Mask; // 0x168
	public GameObject LikedIcon; // 0x170
	public UIButton NoLikeIcon; // 0x178
	public UILabel NewLikeLabel; // 0x180
	public GameObject LikeFX; // 0x188
	public Transform CSRankIconContainer; // 0x190
	public Transform BRRankIconContainer; // 0x198
	public UIButton ClanInfoBtn; // 0x1A0
	public UIWidget ClanInfoBtnWidget; // 0x1A8
	public GameObject SeasonOccupationContainer; // 0x1B0
	public UILabel OccupationLevel; // 0x1B8
	public UISprite OccupationSprite; // 0x1C0
	public UILabel OccupationTitle; // 0x1C8
	public Transform HideRolePos; // 0x1D0
	public Transform ShowRolePos; // 0x1D8
	public Transform SocialHighLightPos; // 0x1E0
	public Transform LeaderboardTitlePos; // 0x1E8
	public GameObject HonorContainer; // 0x1F0
	public GameObject SocialItem; // 0x1F8
	public GameObject LeaderboardTitleItem; // 0x200
	public GameObject SwitchBtnContainer; // 0x208
	public UISprite OccupationRank; // 0x210
	public UIGrid SideButtonGrid; // 0x218
	public UIButton OccupationGoposBtn; // 0x220
	public UIWidget ScrollableWidget; // 0x228
	public GameObject CustomProfileNode; // 0x230
	public UISprite HeroicMarkBgBRIcon; // 0x238
	public UISprite HeroicMarkBgCSIcon; // 0x240
	public UISprite HeroicMarkSIcon; // 0x248
	public GameObject UIFX_ScaleAll; // 0x250
	public GameObject Line1; // 0x258
	public GameObject Line2; // 0x260
	public VFXCreateHelper InVFX; // 0x268
	public VFXCreateHelper UpLoopVFX; // 0x270
	public VFXCreateHelper DownLoopVFX; // 0x278
	public UISprite BGBorderNormal; // 0x280
	public GameObject ProfileBtnBg; // 0x288
	public GameObject ProfilePrimeBtnBg; // 0x290
	public Transform PrimeIcon; // 0x298
	public UITable BtnTable; // 0x2A0
	public GameObject RTop; // 0x2A8
	public UIButton CSPeakTournamentRankContainer; // 0x2B0
	public UILabel CSPeakTournamentRankName; // 0x2B8
	public UIAnchorPositionCtrl AnchorPosition; // 0x2C0
	public Transform CSPeakIconContainer; // 0x2C8
	public GameObject SeaSonInfoToogleGroup; // 0x2D0
	public UILabel PersonSeaSonName; // 0x2D8
	public UISprite BGBorderBanned; // 0x2E0
	public UILabel BannedReason; // 0x2E8
	public GameObject MinWidget; // 0x2F0
	public GameObject MinWidget2; // 0x2F8
	public UILabel BannedTime; // 0x300
	public Transform SparkpetPos; // 0x308
	public GameObject SparkpetContainer; // 0x310
	public Transform BannedDeleteFriend; // 0x318
	public UIButton SimulatorIcon; // 0x320
	public GameObject GotoSocialLobby; // 0x328
	public UIButton GotoSocialLobbyBtn; // 0x330
	public UIWidget GotoSocialLobbyBtnWidget; // 0x338
	public UIButton PhotoWallBtn; // 0x340
	public Transform DownloadContainer; // 0x348
	public GameObject PhotoWallContainer; // 0x350
	public GameObject HonorChallengeContainer; // 0x358
	public GameObject HonorChallengePos; // 0x360
	public UILabel HistoryMarksTitle; // 0x368
	public Transform HistoryMarks; // 0x370
	public UIButton HistoryMarksButton; // 0x378
	public Transform HistoryRankContainerAnchor; // 0x380
	public UIWidget HistoryMarksBounds; // 0x388
	public UISprite HistoryMarksDivider; // 0x390
	public BoxCollider HistoryMarksClickArea; // 0x398
	public GameObject HistoryMarksStatus; // 0x3A0
	public UIHeroicMarkHistoryItemCtrl HistoryHeroicMark; // 0x3A8
	public UIHeroicMarkHistoryItemCtrl HistoryMasterMark; // 0x3B0
	public UIHeroicMarkHistoryItemCtrl HistoryGrandmasterMark; // 0x3B8
	public UISprite HistoryMarksBackplate; // 0x3C0
	public GameObject SeasonCertificationContainer; // 0x3C8
	public UILabel SeasonCertificationDesc; // 0x3D0

	// Methods

	// RVA: 0x5026D34 Offset: 0x5026D34 VA: 0x5026D34 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x50283D8 Offset: 0x50283D8 VA: 0x50283D8
	public void .ctor() { }

	// RVA: 0x50283E0 Offset: 0x50283E0 VA: 0x50283E0
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

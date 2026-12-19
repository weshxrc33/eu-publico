// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDrawShopUnlimitedTokenTowerContentViewSetting : MonoBehaviour // TypeDefIndex: 16570
{

	// Fields
	[Header("Title & Countdown")]
	public UINetworkTexture CDNTitle; // 0x20
	public UICountDownLabel FreeCountdownLabel; // 0x28
	public GameObject PrimeTimeCountDown; // 0x30
	public GameObject LocalTitle; // 0x38
	public UIButton TitleBtn; // 0x40
	public GameObject TimeContains; // 0x48
	[Header("Main Containers")]
	public GameObject VFXContainer; // 0x50
	public Transform ChestContainer; // 0x58
	public Transform DrawShopBuyContainer; // 0x60
	public GameObject GuaranteedDrop; // 0x68
	public GameObject NotPrimeLimitBuyTipsTr; // 0x70
	public GameObject ItemPanel; // 0x78
	public GameObject ShopObject; // 0x80
	[Header("Token")]
	public UISprite TokenIcon; // 0x88
	public UILabel TokenLabel; // 0x90
	public UIButton TokenIconButton; // 0x98
	public GameObject BigAwardProgressContainer; // 0xA0
	public GameObject TokenProgress; // 0xA8
	public UIButton progressBar; // 0xB0
	[Header("Spot Positions")]
	public Transform Spot1Pos; // 0xB8
	public Transform Spot1; // 0xC0
	public Transform Spot2Pos; // 0xC8
	public Transform Spot2; // 0xD0
	public Transform Spot3Pos; // 0xD8
	public Transform Spot3; // 0xE0
	public Transform Spot4Pos; // 0xE8
	public Transform Spot4; // 0xF0
	public Transform Spot5Pos; // 0xF8
	public Transform Spot5; // 0x100
	[Header("Progress Bar")]
	public UIProgressBar LuckyProgressBar; // 0x108
	public UISprite LuckyProgressBarBG; // 0x110
	public UITexture LuckyProgressBarFront; // 0x118
	[Header("Background")]
	public UISprite Bg; // 0x120
	public UISprite Bg1; // 0x128
	[Header("Spot Sprites")]
	public GameObject SpotSprites; // 0x130
	public Transform Spot1Sprite; // 0x138
	public Transform Spot2Sprite; // 0x140
	public Transform Spot3Sprite; // 0x148
	public Transform Spot4Sprite; // 0x150
	public Transform Spot5Sprite; // 0x158
	[Header("Spot Sprite Backgrounds")]
	public Transform Spot1SpriteBG; // 0x160
	public Transform Spot2SpriteBG; // 0x168
	public Transform Spot3SpriteBG; // 0x170
	public Transform Spot4SpriteBG; // 0x178
	public Transform Spot5SpriteBG; // 0x180
	[Header("VFX")]
	public Transform VFX; // 0x188
	public GameObject UIFX_DrawShopWheel_ProgressBar; // 0x190
	public ParticleSystem Flash; // 0x198
	public GameObject UIFX_DrawShopWheel_Burst_Pos; // 0x1A0
	[Header("CDN Progress Bar")]
	public UIWidget CDNProgressBar; // 0x1A8
	public UINetworkTexture CDNProgressBarBg; // 0x1B0
	public UINetworkTexture CDNSegment1; // 0x1B8
	public UINetworkTexture CDNSegment2; // 0x1C0
	public UINetworkTexture CDNSegment3; // 0x1C8
	public UINetworkTexture CDNSegment4; // 0x1D0
	public UINetworkTexture CDNSegment5; // 0x1D8
	[Header("CDN Token Progress Skin")]
	public UINetworkTexture LuckyProgressBarFrontCDN; // 0x1E0
	public UINetworkTexture Spot1CDNNode; // 0x1E8
	public UINetworkTexture Spot2CDNNode; // 0x1F0
	public UINetworkTexture Spot3CDNNode; // 0x1F8
	public UINetworkTexture Spot4CDNNode; // 0x200
	public UINetworkTexture Spot5CDNNode; // 0x208
	public VFXCreateHelper TokenProgressVFXHelper; // 0x210
	public VFXCreateHelper TopRightVFXHelper; // 0x218
	[Header("Token Fly VFX Skin")]
	public VFXCreateHelper TokenFlyLoopVFXHelper; // 0x220
	public VFXCreateHelper TokenFlyTrailingVFXHelper; // 0x228
	public VFXCreateHelper TokenFlyHighlightVFXHelper; // 0x230
	[Header("Token VFX")]
	public GameObject TokenVFXContainer; // 0x238
	public Animation TokenVFXAnimation; // 0x240
	public GameObject TokenVfxPos; // 0x248
	public UISprite TokenVFXIcon; // 0x250
	public Transform TokenVFXStartPos; // 0x258
	public Transform TokenVFXEndPos; // 0x260
	[Header("Guide Widgets")]
	public UIWidget GuideWidget1; // 0x268
	public UIWidget GuideWidget2; // 0x270
	public UIWidget GuideWidget3; // 0x278
	public UIWidget GuideWidget4; // 0x280
	[Header("Guaranteed Drop")]
	public UILabel GuaranteedDropOriginalLabel; // 0x288
	public GameObject GuaranteedDropHighlightContainer; // 0x290
	public UINetworkTexture CDNGuaranteeBG; // 0x298
	[Header("Privilege & Shop")]
	public Transform Privilege_Pos; // 0x2A0
	public UIButton ShopButton; // 0x2A8
	[Header("Time Background")]
	public GameObject TimeBg; // 0x2B0
	public GameObject CDNTimeBg; // 0x2B8
	public UINetworkTexture CDNTimeBgNetworkTexture; // 0x2C0
	public UISprite TimeIcon; // 0x2C8
	[Header("Animation")]
	public GameObject AniReplayBtnNode; // 0x2D0
	public UIButton PlayButton; // 0x2D8
	public Transform AnimDownloadCtrlPos; // 0x2E0
	[Header("Change Skin")]
	public GameObject LocalTokenBG; // 0x2E8
	public UINetworkTexture CDNTokenBG; // 0x2F0
	public GameObject LocalTableUpBG; // 0x2F8
	public UINetworkTexture CDNTableUpBG; // 0x300
	public GameObject LocalSubTitle; // 0x308
	public UINetworkTexture CDNSubTitle; // 0x310
	public GameObject Shop_bg; // 0x318
	public UINetworkTexture Shop_CDNbg; // 0x320
	[Header("Entrance VFX")]
	public Transform EntranceVFXContainer; // 0x328
	public Transform EntranceBottomRightVFXContainer; // 0x330
	public Transform EntranceTopRightVFXContainer; // 0x338
	public Transform SpecialLeftPos; // 0x340
	public Transform SpecialLaunchTag; // 0x348

	// Methods

	// RVA: 0x1E36940 Offset: 0x1E36940 VA: 0x1E36940
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIImageSharePreviewWindowView : UIBaseView // TypeDefIndex: 30429
{

	// Fields
	public UIButton BtnClose; // 0x88
	public UIButton BtnClosePortrait; // 0x90
	public Transform ShareBtnGroupContainer; // 0x98
	public Transform LandscapeGroup; // 0xA0
	public UIButton BtnDownloadToAlbum; // 0xA8
	public UIButton CopyShareLink; // 0xB0
	public UIGrid Grid; // 0xB8
	public UILabel ShareHint; // 0xC0
	public UIButton BtnLineShare; // 0xC8
	public UIButton BtnFBShare; // 0xD0
	public UIButton BtnVKShare; // 0xD8
	public UIButton BtnGarenaShare; // 0xE0
	public UIButton BtnOtherShare; // 0xE8
	public Transform PortraitGroup; // 0xF0
	public UIButton CopyShareLink_P; // 0xF8
	public UIButton BtnDownloadToAlbum_P; // 0x100
	public UIGrid Grid_P; // 0x108
	public UIButton BtnLineShare_P; // 0x110
	public UIButton BtnFBShare_P; // 0x118
	public UIButton BtnVKShare_P; // 0x120
	public UIButton BtnGarenaShare_P; // 0x128
	public UIButton BtnOtherShare_P; // 0x130
	public UITexture SharePreview; // 0x138
	public UIPanel TipsPanel; // 0x140
	public TweenAlpha TipsTween; // 0x148
	public UILabel TipTxt; // 0x150
	public GameObject FBMessageIcon; // 0x158
	public GameObject FaceBookIcon; // 0x160
	public UIButton BtnWorldChannelShare; // 0x168
	public UIButton BtnGuildChannelShare; // 0x170
	public GameObject Line; // 0x178
	public UISprite SpriteWorldChannelShare; // 0x180
	public UITable TableAppShare; // 0x188
	public UIGrid Grid_New; // 0x190
	public UIAnchor AppShare; // 0x198
	public UIButton BtnWhatsAppShare; // 0x1A0
	public UIButton BtnInstgramShare; // 0x1A8
	public UIButton BtnWhatsAppShare_P; // 0x1B0
	public UIButton BtnInstagramShare_P; // 0x1B8
	public UILabel PageTitle; // 0x1C0
	public UIButton FrameBtn; // 0x1C8
	public GameObject FrameContainer; // 0x1D0
	public GameObject EmojiContainer; // 0x1D8
	public UIButton EmojiBtn; // 0x1E0
	public GameObject FrameContainer_P; // 0x1E8
	public GameObject EmojiContainer_P; // 0x1F0
	public UIButton FrameBtn_P; // 0x1F8
	public UIButton EmojiBtn_P; // 0x200
	public Transform EmojiItemContainer; // 0x208
	public UIPanel EmojiItemScrollView; // 0x210
	public Transform FrameWindowPos_P; // 0x218
	public Transform StickerWindowPos_P; // 0x220
	public Transform FrameWindowPos; // 0x228
	public Transform StickerWindowPos; // 0x230
	public UITexture FrameCDN; // 0x238
	public UINetworkTexture FrameCDNNetworkTexture; // 0x240
	public Transform BarContainer; // 0x248
	public UIButton HelpBtn; // 0x250
	public UISprite HelpBtnSprite; // 0x258
	public UITexture FrameCDN_P; // 0x260
	public UINetworkTexture FrameCDNNetworkTexture_P; // 0x268
	public UITexture FrameCDN_IOS; // 0x270
	public UINetworkTexture FrameCDNNetworkTexture_IOS; // 0x278
	public UITexture FrameCDN_P_IOS; // 0x280
	public UINetworkTexture FrameCDNNetworkTexture_P_IOS; // 0x288
	public Transform StickerRedTip; // 0x290
	public Transform StickerRedTip_P; // 0x298
	public GameObject FFlogoLandScapeView; // 0x2A0
	public UISprite FFLogo; // 0x2A8
	public UISprite FFLogoMax; // 0x2B0
	public GameObject SeasonInfo; // 0x2B8
	public UILabel SeasonIdLabel; // 0x2C0
	public UILabel TimeSpanLabel; // 0x2C8
	public GameObject FFlogoPortraitView; // 0x2D0
	public UISprite FFLogo_P; // 0x2D8
	public UISprite FFLogoMax_P; // 0x2E0
	public UISprite CobrandedLogo; // 0x2E8
	public UISprite CobrandedLogo_P; // 0x2F0
	public UISprite CobrandedDesc_P; // 0x2F8
	public UISprite CobrandedDesc; // 0x300
	public Transform SharePreviewLeftTop; // 0x308
	public Transform SharePreviewLeftBottom; // 0x310
	public Transform SharePreviewRightTop; // 0x318
	public Transform SharePreviewRightBottom; // 0x320
	public UIWidget FrameAndStickerGuideWidget; // 0x328
	public GameObject ImageChangeContainer; // 0x330
	public GameObject PosterPageContainer; // 0x338
	public GameObject OriginPageContainer; // 0x340
	public UIButton PosterPageBtn; // 0x348
	public UIButton OriginPageBtn; // 0x350
	public UIButton RightArrowBtn; // 0x358
	public UIButton LeftArrowBtn; // 0x360
	public GameObject PosterPageUnSelected; // 0x368
	public GameObject PosterPageSelected; // 0x370
	public GameObject OriginPageUnSelected; // 0x378
	public GameObject OriginPageSelected; // 0x380
	public Transform PhotoFrameNewTip; // 0x388
	public Transform PhotoFrameNewTip_P; // 0x390
	public UIButton LeftArrowBtn_Vertical; // 0x398
	public UIButton RightArrowBtn_Vertical; // 0x3A0
	public UIButton UnSelectStickerBtn; // 0x3A8
	public Transform HighlightPhotoContainer; // 0x3B0
	public Transform QRCodeContainer; // 0x3B8
	public UIPanel InfoContainer; // 0x3C0
	public UIButton BtnShowQRCode; // 0x3C8
	public UIWidget BtnShowQRCodeWidget; // 0x3D0
	public UIToggle ShowQRCodeToggle; // 0x3D8
	public GameObject Checkmark; // 0x3E0
	public UIAnchor EditContainer; // 0x3E8
	public UIGrid LeftGrid; // 0x3F0
	public GameObject FunResultPageContainer; // 0x3F8
	public UIPanel FramePanel; // 0x400
	public Transform RoomQRCodeRoot; // 0x408
	public Transform PresetQRCodeRoot; // 0x410
	public Transform RoomQRCodeTransform; // 0x418
	public UIPanel RoomQRCodeBGPanel; // 0x420
	public UISprite RoomQRCodeBottomBG; // 0x428
	public Transform PresetQRCodeTransform; // 0x430
	public UIPanel PresetQRCodeBGPanel; // 0x438
	public UISprite PresetQRCodeBottomBG; // 0x440
	public UILabel RoomNumLable; // 0x448

	// Methods

	// RVA: 0x52B3C0C Offset: 0x52B3C0C VA: 0x52B3C0C Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x52B5594 Offset: 0x52B5594 VA: 0x52B5594
	public void .ctor() { }

	// RVA: 0x52B559C Offset: 0x52B559C VA: 0x52B559C
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}

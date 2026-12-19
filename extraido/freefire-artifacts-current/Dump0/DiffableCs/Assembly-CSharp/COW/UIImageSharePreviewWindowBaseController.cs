// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIImageSharePreviewWindowBaseController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22353
{

	// Fields
	protected Vector2 ScreenShotForEditorOffset; // 0xF0
	public Action OnClose; // 0xF8
	public bool IsShareGridBtnClick; // 0x100
	protected ShareSettingDesc m_ShareSetting; // 0x108
	protected UIBaseController m_Target; // 0x110
	protected const uint HEIGHTOFFSETINPORTRAIT = 24;
	protected const uint HELPBTNOFFSET = 30;
	protected UIModelChat m_ModelChat; // 0x118
	protected UIModelTakePhoto m_ModelTakePhoto; // 0x120
	protected uint m_ShareWeaponSkinId; // 0x128
	protected uint m_SharActivityId; // 0x12C
	protected uint m_AwardItemID; // 0x130
	protected bool m_HasTopBar; // 0x134
	protected bool m_HasLeftBar; // 0x135
	protected bool m_IsProfileInfo; // 0x136
	protected bool m_IsShowIPLogo; // 0x137
	protected uint m_IPType; // 0x138
	protected EShareLadderIconType m_IconType; // 0x13C
	protected EventLogger.EventShareExtraInfoBase m_EventLogExtraInfo; // 0x140
	protected ImageSharePreviewSourceType m_SourceType; // 0x148
	protected uint m_EventLogMatchResultPosterCommentsId; // 0x14C
	private Camera m_CameraForShareEditor; // 0x150
	private GameObject m_SharePreviewForEditor; // 0x158
	protected UIImageShareCaptureWidgetController ImageShareCaptureWidgetCtrl; // 0x160
	protected GameObject LeftTopBarBg; // 0x168
	protected GameObject LeftBottomBg; // 0x170
	private UICommonGuideController m_CommonGuidController; // 0x178
	protected Dictionary<uint, List<UIEditableIconBaseController>> m_EditableIconDict; // 0x180
	protected Dictionary<uint, uint> m_EditableIconNumDict; // 0x188
	protected List<UIEditableIconBaseController> m_EditableIconForDepthList; // 0x190
	private Dictionary<int, int> m_FrameClickUseCnt; // 0x198
	private Dictionary<int, int> m_StickerClickUseCnt; // 0x1A0
	public bool HasEditPhotoAfterLastSave; // 0x1A8
	private Vector2 m_StickerRandomOffset; // 0x1AC
	protected float CallSignSizeX; // 0x1B4
	protected UIImageShareEmojiSelectPopController m_ImageShareEmojiSelectPopCtrl; // 0x1B8
	protected UIImageShareFrameSelectPopController m_ImageShareFrameSelectPopCtrl; // 0x1C0
	protected string CurFilePath; // 0x1C8
	private TextureIconCDNResource m_NowCDNRes; // 0x1D0
	private Material m_PrimeBadgeMaterial; // 0x1D8
	private ResourceID m_CurFrameRes; // 0x1E0
	private uint m_CurFrameID; // 0x1E4
	private UIClickMask m_StickerUnSelectMask; // 0x1E8
	private UIImageSharePreviewWindowBaseController.TakeScreenShotForEditorShareContext m_ShareContext; // 0x1F0
	protected UIButton BtnClose; // 0x1F8
	protected UIButton BtnClosePortrait; // 0x200
	protected Transform ShareBtnGroupContainer; // 0x208
	protected Transform LandscapeGroup; // 0x210
	protected UIButton BtnDownloadToAlbum; // 0x218
	protected UIButton CopyShareLink; // 0x220
	protected UIGrid Grid; // 0x228
	protected UILabel ShareHint; // 0x230
	protected UIButton BtnLineShare; // 0x238
	protected UIButton BtnFBShare; // 0x240
	protected UIButton BtnVKShare; // 0x248
	protected UIButton BtnGarenaShare; // 0x250
	protected UIButton BtnOtherShare; // 0x258
	protected Transform PortraitGroup; // 0x260
	protected UIButton CopyShareLink_P; // 0x268
	protected UIButton BtnDownloadToAlbum_P; // 0x270
	protected UIGrid Grid_P; // 0x278
	protected UIButton BtnLineShare_P; // 0x280
	protected UIButton BtnFBShare_P; // 0x288
	protected UIButton BtnVKShare_P; // 0x290
	protected UIButton BtnGarenaShare_P; // 0x298
	protected UIButton BtnOtherShare_P; // 0x2A0
	protected UIPanel TipsPanel; // 0x2A8
	protected TweenAlpha TipsTween; // 0x2B0
	protected UILabel TipTxt; // 0x2B8
	protected GameObject FBMessageIcon; // 0x2C0
	protected GameObject FaceBookIcon; // 0x2C8
	protected UIButton BtnWorldChannelShare; // 0x2D0
	protected UIButton BtnGuildChannelShare; // 0x2D8
	protected GameObject Line; // 0x2E0
	protected UISprite SpriteWorldChannelShare; // 0x2E8
	protected UITable TableAppShare; // 0x2F0
	protected UIGrid Grid_New; // 0x2F8
	protected UIAnchor AppShare; // 0x300
	protected UIButton BtnWhatsAppShare; // 0x308
	protected UIButton BtnInstgramShare; // 0x310
	protected UIButton BtnWhatsAppShare_P; // 0x318
	protected UIButton BtnInstagramShare_P; // 0x320
	protected UILabel PageTitle; // 0x328
	protected UITexture SharePreviewTexture; // 0x330
	protected Transform EmojiItemContainer; // 0x338
	protected UIButton BtnFrame; // 0x340
	protected UIButton BtnFrame_P; // 0x348
	protected UIButton BtnEmoji; // 0x350
	protected UIButton BtnEmoji_P; // 0x358
	protected Transform FrameSelectPopTransform; // 0x360
	protected Transform FrameSelectPopTransform_P; // 0x368
	protected Transform EmojiSelectPopTransform; // 0x370
	protected Transform EmojiSelectPopTransform_P; // 0x378
	protected UITexture CurFrameCDN; // 0x380
	protected UITexture FrameCDN; // 0x388
	protected UITexture FrameCDN_P; // 0x390
	protected UITexture FrameCDN_IOS; // 0x398
	protected UITexture FrameCDN_P_IOS; // 0x3A0
	protected UINetworkTexture CurFrameCDNNetworkTexture; // 0x3A8
	protected UINetworkTexture FrameCDNNetworkTexture; // 0x3B0
	protected UINetworkTexture FrameCDNNetworkTexture_P; // 0x3B8
	protected UINetworkTexture FrameCDNNetworkTexture_IOS; // 0x3C0
	protected UINetworkTexture FrameCDNNetworkTexture_P_IOS; // 0x3C8
	protected UIButton BtnHelp; // 0x3D0
	protected UISprite BtnHelpSprite; // 0x3D8
	protected UIPanel EmojiItemScrollViewPanel; // 0x3E0
	protected GameObject FrameContainer; // 0x3E8
	protected GameObject EmojiContainer; // 0x3F0
	protected GameObject FrameContainer_P; // 0x3F8
	protected GameObject EmojiContainer_P; // 0x400
	protected GameObject FFlogoLandScapeView; // 0x408
	protected UISprite FFLogo; // 0x410
	protected UISprite FFLogoMax; // 0x418
	protected GameObject FFLogoPortraitView; // 0x420
	protected UISprite FFLogo_P; // 0x428
	protected UISprite FFLogoMax_P; // 0x430
	protected GameObject SeasonInfo; // 0x438
	protected UILabel SeasonIdLabel; // 0x440
	protected UILabel TimeSpanLabel; // 0x448
	protected UISprite CobrandedLogo; // 0x450
	protected UISprite CobrandedLogo_P; // 0x458
	protected UISprite CobrandedDesc; // 0x460
	protected UISprite CobrandedDesc_P; // 0x468
	protected Transform SharePreviewLeftTop; // 0x470
	protected Transform SharePreviewLeftBottom; // 0x478
	protected Transform SharePreviewRightTop; // 0x480
	protected Transform SharePreviewRightBottom; // 0x488
	protected UIWidget FrameAndStickerGuideWidget; // 0x490
	protected UIButton PosterPageBtn; // 0x498
	protected UIButton OriginPageBtn; // 0x4A0
	protected GameObject ImageChangeContainer; // 0x4A8
	protected UIButton StickerUnSelectBtn; // 0x4B0
	protected byte[] m_OriginPageImage; // 0x4B8
	protected byte[] m_PosterPageImage; // 0x4C0
	protected Transform QRCodeContainer; // 0x4C8
	protected UIToggle ShowQRCodeToggle; // 0x4D0
	protected UIButton ShowQRCodeBtn; // 0x4D8
	protected UIWidget ShowQRCodeBtnWidget; // 0x4E0
	protected UIAnchor EditContainer; // 0x4E8
	protected UIGrid LeftGrid; // 0x4F0
	protected int m_TextureHeight; // 0x4F8
	protected int m_TextureWidth; // 0x4FC
	protected Vector2 m_EditContainerOffset; // 0x500
	protected bool m_IsUseQRCode; // 0x508
	protected ShareImageData m_Data; // 0x510
	protected bool m_ShareUrl; // 0x518
	private Thread _Thread_SaveImageToAlbum; // 0x520
	private const uint IIVHorizontalFrameID = 282179377;
	private const uint NB2HorizontalFrameID = 285063217;

	// Properties
	protected UICommonGuideController CommonGuidController { get; }

	// Methods

	// RVA: 0x3A4AE10 Offset: 0x3A4AE10 VA: 0x3A4AE10
	protected UICommonGuideController get_CommonGuidController() { }

	// RVA: 0x3A4AF6C Offset: 0x3A4AF6C VA: 0x3A4AF6C Slot: 80
	protected virtual void BeforeShareEditorScreenshot() { }

	// RVA: 0x3A4AFC0 Offset: 0x3A4AFC0 VA: 0x3A4AFC0 Slot: 81
	protected virtual void AfterShareEditorScreenshot() { }

	// RVA: 0x3A4B014 Offset: 0x3A4B014 VA: 0x3A4B014 Slot: 82
	protected virtual bool ShouldTakeScreenShotForEditorByPreviewRegion() { }

	[IteratorStateMachine]
	// RVA: 0x3A4B068 Offset: 0x3A4B068 VA: 0x3A4B068
	private IEnumerator ReplayMysteryShopEntranceAnimation() { }

	// RVA: 0x3A4B13C Offset: 0x3A4B13C VA: 0x3A4B13C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A4CD4C Offset: 0x3A4CD4C VA: 0x3A4CD4C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A4D324 Offset: 0x3A4D324 VA: 0x3A4D324
	public void OnCloseClick() { }

	// RVA: 0x3A4D390 Offset: 0x3A4D390 VA: 0x3A4D390
	private void TryShowMysteryShopMainAfterLuckySharePreview() { }

	// RVA: 0x3A4D504 Offset: 0x3A4D504 VA: 0x3A4D504
	public void ShareImage(UIBaseController target, ShareImageData data, bool shareUrl = false, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint sharActivityId = 0, string pageTile, uint awardItemID = 0, bool hasLeftBar = false, EShareLadderIconType iconType = 0, EventLogger.EventShareExtraInfoBase eventLogExtraInfo, uint brSeasonId = 0, uint csSeasonId = 0, bool showIPLogo = false, uint IPType = 0, bool isProfileInfo = false, ImageSharePreviewSourceType sourceType = 0) { }

	//  Slot: 83
	protected abstract void UpdateShareImage();

	// RVA: 0x3A4E9D4 Offset: 0x3A4E9D4 VA: 0x3A4E9D4 Slot: 84
	protected virtual int GetCurrentShareLogPageId() { }

	// RVA: 0x3A4C168 Offset: 0x3A4C168 VA: 0x3A4C168
	private void UpdateUI() { }

	// RVA: 0x3A4ECC4 Offset: 0x3A4ECC4 VA: 0x3A4ECC4
	private void RefreshWeaponChannelShareGuid(uint weaponSkinID) { }

	// RVA: 0x3A4EEA8 Offset: 0x3A4EEA8 VA: 0x3A4EEA8
	private void RefreshHelpBtn() { }

	// RVA: 0x3A4F108 Offset: 0x3A4F108 VA: 0x3A4F108
	private void ShowGuidWithWidgetAndTime(UIWidget widget, float time, UIAnchor.Side side, int depth) { }

	// RVA: 0x3A4F2B4 Offset: 0x3A4F2B4 VA: 0x3A4F2B4
	private void OnShareClick(EventLogger.SharePlatform platform) { }

	// RVA: 0x3A4F8D8 Offset: 0x3A4F8D8 VA: 0x3A4F8D8
	private void Share(EventLogger.SharePlatform platform) { }

	// RVA: 0x3A51948 Offset: 0x3A51948 VA: 0x3A51948
	private void SendBigEventShareLog(bool success, uint platform) { }

	// RVA: 0x3A520E8 Offset: 0x3A520E8 VA: 0x3A520E8
	private void SendLimitedEventShareLog(uint id, uint platform, uint pageId, uint type, bool success) { }

	// RVA: 0x3A51A28 Offset: 0x3A51A28 VA: 0x3A51A28
	private void SendPortraitCloseupShareLog(uint platform) { }

	// RVA: 0x3A4FB08 Offset: 0x3A4FB08 VA: 0x3A4FB08
	private bool OnShareLineBtnClick() { }

	// RVA: 0x3A504D4 Offset: 0x3A504D4 VA: 0x3A504D4
	private bool OnShareVKBtnClick() { }

	// RVA: 0x3A5151C Offset: 0x3A5151C VA: 0x3A5151C
	private bool OnOtherShareBtnClick() { }

	// RVA: 0x3A4FEA4 Offset: 0x3A4FEA4 VA: 0x3A4FEA4
	private bool OnShareFBBtnClick() { }

	// RVA: 0x3A5090C Offset: 0x3A5090C VA: 0x3A5090C
	private bool OnShareWhatsAppBtnClick() { }

	// RVA: 0x3A50E0C Offset: 0x3A50E0C VA: 0x3A50E0C
	private bool OnShareInstagramBtnClick() { }

	// RVA: 0x3A5130C Offset: 0x3A5130C VA: 0x3A5130C
	private bool OnShareWorldChannelBtnClick() { }

	// RVA: 0x3A51414 Offset: 0x3A51414 VA: 0x3A51414
	private bool OnShareGuildChannelBtnClick() { }

	// RVA: 0x3A5245C Offset: 0x3A5245C VA: 0x3A5245C
	public void OnDownloadToAlbumBtnClick() { }

	// RVA: 0x3A527D4 Offset: 0x3A527D4 VA: 0x3A527D4
	private void _SaveImageToAlbum(object param) { }

	// RVA: 0x3A524F4 Offset: 0x3A524F4 VA: 0x3A524F4
	private void DownloadToAlbum() { }

	// RVA: 0x3A52AF0 Offset: 0x3A52AF0 VA: 0x3A52AF0
	private void OnImageSaveToAlbumDone(string originalFilePath, string nativeId, string error) { }

	// RVA: 0x3A5308C Offset: 0x3A5308C VA: 0x3A5308C
	private void OnCopyLink() { }

	// RVA: 0x3A534C4 Offset: 0x3A534C4 VA: 0x3A534C4
	private void OnBtnHelpClick() { }

	// RVA: 0x3A53688 Offset: 0x3A53688 VA: 0x3A53688
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x3A53704 Offset: 0x3A53704 VA: 0x3A53704 Slot: 85
	protected virtual void OnPosterPageBtnClick() { }

	// RVA: 0x3A53AF4 Offset: 0x3A53AF4 VA: 0x3A53AF4 Slot: 86
	protected virtual void OnOriginPageBtnClick() { }

	// RVA: 0x3A537A4 Offset: 0x3A537A4 VA: 0x3A537A4
	private void ChangeShareImage() { }

	// RVA: 0x3A53B9C Offset: 0x3A53B9C VA: 0x3A53B9C
	public void ClearCurStickerAndFrame() { }

	// RVA: 0x3A51B80 Offset: 0x3A51B80 VA: 0x3A51B80
	private void DoneShare(bool success, EventLogger.SharePlatform sharePlatform) { }

	// RVA: 0x3A541A0 Offset: 0x3A541A0 VA: 0x3A541A0
	private EChannel.ChannelType GetChatType(EventLogger.SharePlatform sharePlatform) { }

	// RVA: 0x3A4F34C Offset: 0x3A4F34C VA: 0x3A4F34C
	protected void TakeScreenShotForEditor() { }

	[IteratorStateMachine]
	// RVA: 0x3A54524 Offset: 0x3A54524 VA: 0x3A54524
	private IEnumerator TakeScreenShotForWebView() { }

	// RVA: 0x3A545F8 Offset: 0x3A545F8 VA: 0x3A545F8
	private void AfterShareEditorScreenShot() { }

	// RVA: 0x3A547D4 Offset: 0x3A547D4 VA: 0x3A547D4 Slot: 87
	protected virtual void CreateEditableSticker(UiImageshareCreateStickerContext data) { }

	// RVA: 0x3A55E74 Offset: 0x3A55E74 VA: 0x3A55E74
	public Vector3 GetWorldPosByDefaultShow(float[] defaultShowPos) { }

	// RVA: 0x3A55DE0 Offset: 0x3A55DE0 VA: 0x3A55DE0
	private Vector3 GetRandomCreatePosition() { }

	// RVA: 0x3A55CA4 Offset: 0x3A55CA4 VA: 0x3A55CA4
	private void CheckDepthLimitAndResetDepth() { }

	// RVA: 0x3A56288 Offset: 0x3A56288 VA: 0x3A56288
	public void SetStickerToMaxDepth(int hashCode) { }

	// RVA: 0x3A55998 Offset: 0x3A55998 VA: 0x3A55998
	private bool CheckItemIsUponOrangeQuailty(uint itemID) { }

	// RVA: 0x3A557C4 Offset: 0x3A557C4 VA: 0x3A557C4
	private void ChangeEditableIconNum(uint key, bool isPlus) { }

	// RVA: 0x3A565FC Offset: 0x3A565FC VA: 0x3A565FC Slot: 88
	protected virtual void DeleteEditableSticker(uint groupID, int hashCode) { }

	// RVA: 0x3A554A8 Offset: 0x3A554A8 VA: 0x3A554A8
	private bool CheckStickerIsNumLimit(StickerConfigDesc stickerConfig) { }

	// RVA: 0x3A56848 Offset: 0x3A56848 VA: 0x3A56848
	private uint GetCurStickerExistNum(StickerConfigDesc stickerConfig) { }

	// RVA: 0x3A5612C Offset: 0x3A5612C VA: 0x3A5612C
	private Vector3 TransDefaultShowPosToWorldPos(Vector2 defaultPos) { }

	// RVA: 0x3A4DC18 Offset: 0x3A4DC18 VA: 0x3A4DC18
	private void CheckAndCreateDefaultSticker() { }

	// RVA: 0x3A56928 Offset: 0x3A56928 VA: 0x3A56928
	private void CreateProfileInfoSticker() { }

	// RVA: 0x3A54214 Offset: 0x3A54214 VA: 0x3A54214
	public void UnselectAllCurSticker() { }

	// RVA: 0x3A4EBD8 Offset: 0x3A4EBD8 VA: 0x3A4EBD8
	public void SetStickerUnSelectBtn(bool enable) { }

	// RVA: 0x3A53E2C Offset: 0x3A53E2C VA: 0x3A53E2C
	private void ChangeCurFrame(FrameSelectItemData ctx) { }

	[IDTag(0)]
	// RVA: 0x3A5712C Offset: 0x3A5712C VA: 0x3A5712C
	public void SetPrimeBadge(ResourceID res) { }

	[IDTag(1)]
	// RVA: 0x3A575DC Offset: 0x3A575DC VA: 0x3A575DC
	public void SetPrimeBadge(string cdnUrl) { }

	// RVA: 0x3A577F4 Offset: 0x3A577F4 VA: 0x3A577F4 Slot: 89
	protected virtual void SetCobrandedView(FrameSelectItemData frameData) { }

	// RVA: 0x3A57CB0 Offset: 0x3A57CB0 VA: 0x3A57CB0
	protected void HideCobrandedView() { }

	// RVA: 0x3A4D04C Offset: 0x3A4D04C VA: 0x3A4D04C
	private void UnRegisterCDNUrl() { }

	// RVA: 0x3A4D144 Offset: 0x3A4D144 VA: 0x3A4D144
	private void ReleasePrimeBadgeMaterial() { }

	// RVA: 0x3A57EEC Offset: 0x3A57EEC VA: 0x3A57EEC
	private void OnClickFrameBtn(bool isVertical) { }

	// RVA: 0x3A583C4 Offset: 0x3A583C4 VA: 0x3A583C4
	private void OnClickEmojiBtn(bool isVertical) { }

	// RVA: 0x3A58810 Offset: 0x3A58810 VA: 0x3A58810
	private void SetEditFlag() { }

	// RVA: 0x3A4DE18 Offset: 0x3A4DE18 VA: 0x3A4DE18
	private List<uint> GetCurStickerList() { }

	// RVA: 0x3A4E6EC Offset: 0x3A4E6EC VA: 0x3A4E6EC
	private void TryShowIPCobrandLogo() { }

	// RVA: 0x3A58874 Offset: 0x3A58874 VA: 0x3A58874
	private uint GetIPLogoHorizontalFrameID(uint ipType) { }

	// RVA: 0x3A588EC Offset: 0x3A588EC VA: 0x3A588EC
	private void ShowCobrandLogo(uint frameID) { }

	// RVA: 0x3A4E1F0 Offset: 0x3A4E1F0 VA: 0x3A4E1F0
	private void UpdateSeasonInfo(uint brSeasonId = 0, uint csSeasonId = 0) { }

	// RVA: 0x3A4E7D0 Offset: 0x3A4E7D0 VA: 0x3A4E7D0
	private void RefreshFrameAndStickerGuide() { }

	// RVA: 0x3A4EA64 Offset: 0x3A4EA64 VA: 0x3A4EA64
	private void CheckAndSetEventLogMatchResultPosterCommentsId() { }

	// RVA: 0x3A55384 Offset: 0x3A55384 VA: 0x3A55384
	private void RecordStickerClick(int stickerID) { }

	// RVA: 0x3A57008 Offset: 0x3A57008 VA: 0x3A57008
	private void RecordFrameClick(int frameID) { }

	// RVA: 0x3A4E0C8 Offset: 0x3A4E0C8 VA: 0x3A4E0C8
	private void SendShareFrameStickerUseLog(int platform, int pageId, bool share_out) { }

	// RVA: 0x3A58ACC Offset: 0x3A58ACC VA: 0x3A58ACC
	private List<EventLogger.EventTypeShareStickerClickInfo> GetCurStickerClickInfo() { }

	// RVA: 0x3A58EAC Offset: 0x3A58EAC VA: 0x3A58EAC
	private List<EventLogger.EventTypeShareFrameClickInfo> GetCurFrameClickInfo() { }

	// RVA: 0x3A5923C Offset: 0x3A5923C VA: 0x3A5923C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3A592C8 Offset: 0x3A592C8 VA: 0x3A592C8
	public bool ShouldCloseBeforeGoToBigEvent(uint goPos) { }

	// RVA: 0x3A59358 Offset: 0x3A59358 VA: 0x3A59358 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] data) { }

	// RVA: 0x3A59450 Offset: 0x3A59450 VA: 0x3A59450 Slot: 90
	public virtual bool IsUGCPreviewWindow() { }

	// RVA: 0x3A594A4 Offset: 0x3A594A4 VA: 0x3A594A4
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A5976C Offset: 0x3A5976C VA: 0x3A5976C
	private void <OnUIInit>b__151_0() { }

	[CompilerGenerated]
	// RVA: 0x3A59798 Offset: 0x3A59798 VA: 0x3A59798
	private void <OnUIInit>b__151_1() { }

	[CompilerGenerated]
	// RVA: 0x3A597C4 Offset: 0x3A597C4 VA: 0x3A597C4
	private void <OnUIInit>b__151_2() { }

	[CompilerGenerated]
	// RVA: 0x3A597F0 Offset: 0x3A597F0 VA: 0x3A597F0
	private void <OnUIInit>b__151_3() { }

	[CompilerGenerated]
	// RVA: 0x3A5981C Offset: 0x3A5981C VA: 0x3A5981C
	private void <OnUIInit>b__151_4() { }

	[CompilerGenerated]
	// RVA: 0x3A59848 Offset: 0x3A59848 VA: 0x3A59848
	private void <OnUIInit>b__151_5() { }

	[CompilerGenerated]
	// RVA: 0x3A59850 Offset: 0x3A59850 VA: 0x3A59850
	private void <OnUIInit>b__151_6() { }

	[CompilerGenerated]
	// RVA: 0x3A59858 Offset: 0x3A59858 VA: 0x3A59858
	private void <OnUIInit>b__151_7() { }

	[CompilerGenerated]
	// RVA: 0x3A59884 Offset: 0x3A59884 VA: 0x3A59884
	private void <OnUIInit>b__151_8() { }

	[CompilerGenerated]
	// RVA: 0x3A5988C Offset: 0x3A5988C VA: 0x3A5988C
	private void <OnUIInit>b__151_9() { }

	[CompilerGenerated]
	// RVA: 0x3A59894 Offset: 0x3A59894 VA: 0x3A59894
	private void <OnUIInit>b__151_10() { }

	[CompilerGenerated]
	// RVA: 0x3A5989C Offset: 0x3A5989C VA: 0x3A5989C
	private void <OnUIInit>b__151_11() { }

	[CompilerGenerated]
	// RVA: 0x3A598A4 Offset: 0x3A598A4 VA: 0x3A598A4
	private void <OnUIInit>b__151_12() { }

	[CompilerGenerated]
	// RVA: 0x3A598AC Offset: 0x3A598AC VA: 0x3A598AC
	private void <OnUIInit>b__151_13() { }

	[CompilerGenerated]
	// RVA: 0x3A598B4 Offset: 0x3A598B4 VA: 0x3A598B4
	private void <OnUIInit>b__151_14() { }

	[CompilerGenerated]
	// RVA: 0x3A598BC Offset: 0x3A598BC VA: 0x3A598BC
	private void <OnUIInit>b__151_15() { }

	[CompilerGenerated]
	// RVA: 0x3A598C4 Offset: 0x3A598C4 VA: 0x3A598C4
	private void <OnUIInit>b__151_16() { }

	[CompilerGenerated]
	// RVA: 0x3A598CC Offset: 0x3A598CC VA: 0x3A598CC
	private void <OnUIInit>b__151_17() { }

	[CompilerGenerated]
	// RVA: 0x3A598D4 Offset: 0x3A598D4 VA: 0x3A598D4
	private void <_SaveImageToAlbum>b__179_0(string _filePath, string nativeId, string saveError) { }

	[CompilerGenerated]
	// RVA: 0x3A59A34 Offset: 0x3A59A34 VA: 0x3A59A34
	private void <DownloadToAlbum>b__180_0(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus auth, string error) { }

	// RVA: 0x3A59E7C Offset: 0x3A59E7C VA: 0x3A59E7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A59E84 Offset: 0x3A59E84 VA: 0x3A59E84
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TakeScreenShotForEditorShareContext // TypeDefIndex: 22347
{

	// Fields
	public UIImageSharePreviewWindowBaseController.TakeScreenShotForEditorShareContext.ContextType EContextType; // 0x10
	public EventLogger.SharePlatform SharePlatform; // 0x14

	// Methods

	// RVA: 0x3A59764 Offset: 0x3A59764 VA: 0x3A59764
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ContextType // TypeDefIndex: 22346
{

	// Fields
	public int value__; // 0x0
	public const UIImageSharePreviewWindowBaseController.TakeScreenShotForEditorShareContext.ContextType None = 0;
	public const UIImageSharePreviewWindowBaseController.TakeScreenShotForEditorShareContext.ContextType Download = 1;
	public const UIImageSharePreviewWindowBaseController.TakeScreenShotForEditorShareContext.ContextType Share = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22348
{

	// Fields
	public static readonly UIImageSharePreviewWindowBaseController.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__189_0; // 0x8
	public static Converter<BundleShowData, uint> <>9__199_0; // 0x10

	// Methods

	// RVA: 0x3A59E8C Offset: 0x3A59E8C VA: 0x3A59E8C
	private static void .cctor() { }

	// RVA: 0x3A59EF0 Offset: 0x3A59EF0 VA: 0x3A59EF0
	public void .ctor() { }

	// RVA: 0x3A59EF8 Offset: 0x3A59EF8 VA: 0x3A59EF8
	internal void <DoneShare>b__189_0(HttpErrorCode errCode, object obj) { }

	// RVA: 0x3A59EFC Offset: 0x3A59EFC VA: 0x3A59EFC
	internal uint <CheckItemIsUponOrangeQuailty>b__199_0(BundleShowData i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass201_0 // TypeDefIndex: 22349
{

	// Fields
	public int hashCode; // 0x10

	// Methods

	// RVA: 0x3A56840 Offset: 0x3A56840 VA: 0x3A56840
	public void .ctor() { }

	// RVA: 0x3A59F14 Offset: 0x3A59F14 VA: 0x3A59F14
	internal bool <DeleteEditableSticker>b__0(UIEditableIconBaseController e) { }

	// RVA: 0x3A59F38 Offset: 0x3A59F38 VA: 0x3A59F38
	internal bool <DeleteEditableSticker>b__1(UIEditableIconBaseController e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass210_0 // TypeDefIndex: 22350
{

	// Fields
	public UIImageSharePreviewWindowBaseController <>4__this; // 0x10
	public ResourceID res; // 0x18
	public TextureIconCDNResource cdnRes; // 0x20
	public Material targetMaterial; // 0x28

	// Methods

	// RVA: 0x3A577EC Offset: 0x3A577EC VA: 0x3A577EC
	public void .ctor() { }

	// RVA: 0x3A59F5C Offset: 0x3A59F5C VA: 0x3A59F5C
	internal void <SetPrimeBadge>b__0(bool result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReplayMysteryShopEntranceAnimation>d__150 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22351
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIImageSharePreviewWindowBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A4B110 Offset: 0x3A4B110 VA: 0x3A4B110
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A5A19C Offset: 0x3A5A19C VA: 0x3A5A19C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A5A1A0 Offset: 0x3A5A1A0 VA: 0x3A5A1A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A5A324 Offset: 0x3A5A324 VA: 0x3A5A324 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A5A32C Offset: 0x3A5A32C VA: 0x3A5A32C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A5A36C Offset: 0x3A5A36C VA: 0x3A5A36C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TakeScreenShotForWebView>d__192 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22352
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIImageSharePreviewWindowBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A545CC Offset: 0x3A545CC VA: 0x3A545CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A5A374 Offset: 0x3A5A374 VA: 0x3A5A374 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A5A378 Offset: 0x3A5A378 VA: 0x3A5A378 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A5A65C Offset: 0x3A5A65C VA: 0x3A5A65C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A5A664 Offset: 0x3A5A664 VA: 0x3A5A664 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A5A6A4 Offset: 0x3A5A6A4 VA: 0x3A5A6A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

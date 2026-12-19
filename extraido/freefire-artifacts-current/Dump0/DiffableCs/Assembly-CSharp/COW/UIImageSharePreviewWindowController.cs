// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIImageSharePreviewWindowController : UIImageSharePreviewWindowBaseController // TypeDefIndex: 22345
{

	// Fields
	private Vector3 InitalLandScapeFFlogoPos; // 0x528
	private Vector3 InitalPortraitFFlogoPos; // 0x534
	protected Vector3 InitalSharePreviewPos; // 0x540
	protected UIImageSharePreviewWindowView m_View; // 0x550
	private UITipsNormalController m_StickerBtnTipCtrl; // 0x558
	private UITipsNormalController m_StickerBtnTipCtrl_P; // 0x560
	private UITipsNormalController m_PhotoFrameBtnTipCtrl; // 0x568
	private UITipsNormalController m_PhotoFrameBtnTipCtrl_P; // 0x570
	private UIHudHighlightPhotoDescController m_HudHighlightPhotoDescCtrl; // 0x578
	private UIImageShareQRCodeController m_QRCodeCtrl; // 0x580
	private Vector3 m_RoomQRCodeOffset; // 0x588
	private Vector3 m_PresetQRCodeOffset; // 0x594
	private UIQRCodeController m_RoomQRCodeCtrl; // 0x5A0
	private UIRoomBattleShareWinController m_RoomBattleShareWinCtrl; // 0x5A8
	private bool m_IsFunResultPageVisible; // 0x5B0
	private bool m_IsFunResultPageScreenshoting; // 0x5B1
	private const string Share_Preview_QRCode_SWITCH_KEY = "share_preview_qrcode_switch";

	// Methods

	// RVA: 0x3A45CE8 Offset: 0x3A45CE8 VA: 0x3A45CE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A45D94 Offset: 0x3A45D94 VA: 0x3A45D94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A46F58 Offset: 0x3A46F58 VA: 0x3A46F58 Slot: 83
	protected override void UpdateShareImage() { }

	// RVA: 0x3A48F2C Offset: 0x3A48F2C VA: 0x3A48F2C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A49198 Offset: 0x3A49198 VA: 0x3A49198 Slot: 91
	protected virtual void OnLeftClick() { }

	// RVA: 0x3A49398 Offset: 0x3A49398 VA: 0x3A49398 Slot: 92
	protected virtual void OnRightClick() { }

	// RVA: 0x3A49598 Offset: 0x3A49598 VA: 0x3A49598 Slot: 93
	protected virtual void OnShowQRCodeBtnClick() { }

	// RVA: 0x3A49940 Offset: 0x3A49940 VA: 0x3A49940
	public void RrefreshLeftAndRightArrow(bool isLeftShow, bool isRightShow) { }

	// RVA: 0x3A49BD0 Offset: 0x3A49BD0 VA: 0x3A49BD0
	public void LoadTextureFromBytes(byte[] imageData) { }

	// RVA: 0x3A49DB4 Offset: 0x3A49DB4 VA: 0x3A49DB4
	public void SetHighlightShareView(bool showPhoto = false, AlbumPhotoInfo photoInfo, bool showCloseBtn = false) { }

	// RVA: 0x3A4A1AC Offset: 0x3A4A1AC VA: 0x3A4A1AC
	public void EstimateLandscapeSharePreviewSize() { }

	// RVA: 0x3A48964 Offset: 0x3A48964 VA: 0x3A48964
	public void SetFunResultPageVisible(bool visible, MatchStats matchStats) { }

	// RVA: 0x3A4A620 Offset: 0x3A4A620 VA: 0x3A4A620
	private void SetFunResultEditFlag() { }

	// RVA: 0x3A4A684 Offset: 0x3A4A684 VA: 0x3A4A684
	private bool IsFunResultPageVisible() { }

	// RVA: 0x3A4A6E4 Offset: 0x3A4A6E4 VA: 0x3A4A6E4 Slot: 84
	protected override int GetCurrentShareLogPageId() { }

	// RVA: 0x3A4A7B8 Offset: 0x3A4A7B8 VA: 0x3A4A7B8 Slot: 80
	protected override void BeforeShareEditorScreenshot() { }

	// RVA: 0x3A4A8E0 Offset: 0x3A4A8E0 VA: 0x3A4A8E0 Slot: 81
	protected override void AfterShareEditorScreenshot() { }

	// RVA: 0x3A4A9D0 Offset: 0x3A4A9D0 VA: 0x3A4A9D0 Slot: 82
	protected override bool ShouldTakeScreenShotForEditorByPreviewRegion() { }

	// RVA: 0x3A4AA58 Offset: 0x3A4AA58 VA: 0x3A4AA58 Slot: 85
	protected override void OnPosterPageBtnClick() { }

	// RVA: 0x3A4AADC Offset: 0x3A4AADC VA: 0x3A4AADC Slot: 86
	protected override void OnOriginPageBtnClick() { }

	// RVA: 0x3A4AB60 Offset: 0x3A4AB60 VA: 0x3A4AB60 Slot: 94
	protected virtual void RefreshImageChangeView(bool isPosterPage) { }

	// RVA: 0x3A4AC30 Offset: 0x3A4AC30 VA: 0x3A4AC30
	public void FixFFLogoPos() { }

	// RVA: 0x3A4ADB8 Offset: 0x3A4ADB8 VA: 0x3A4ADB8
	public void .ctor() { }

	// RVA: 0x3A4ADD0 Offset: 0x3A4ADD0 VA: 0x3A4ADD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A4ADD8 Offset: 0x3A4ADD8 VA: 0x3A4ADD8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A4ADE0 Offset: 0x3A4ADE0 VA: 0x3A4ADE0
	public int <>iFixBaseProxy_GetCurrentShareLogPageId() { }

	// RVA: 0x3A4ADE8 Offset: 0x3A4ADE8 VA: 0x3A4ADE8
	public void <>iFixBaseProxy_BeforeShareEditorScreenshot() { }

	// RVA: 0x3A4ADF0 Offset: 0x3A4ADF0 VA: 0x3A4ADF0
	public void <>iFixBaseProxy_AfterShareEditorScreenshot() { }

	// RVA: 0x3A4ADF8 Offset: 0x3A4ADF8 VA: 0x3A4ADF8
	public bool <>iFixBaseProxy_ShouldTakeScreenShotForEditorByPreviewRegion() { }

	// RVA: 0x3A4AE00 Offset: 0x3A4AE00 VA: 0x3A4AE00
	public void <>iFixBaseProxy_OnPosterPageBtnClick() { }

	// RVA: 0x3A4AE08 Offset: 0x3A4AE08 VA: 0x3A4AE08
	public void <>iFixBaseProxy_OnOriginPageBtnClick() { }
}

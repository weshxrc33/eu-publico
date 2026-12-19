// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UICOWBaseScene : UIBaseScene // TypeDefIndex: 27638
{

	// Fields
	public SceneRootFinder RootFinder; // 0xA0
	private UIModelClan m_ModelClan; // 0xA8
	private UIModelInvitation m_ModelInvitation; // 0xB0
	private UIWaitingForRequestController m_WaitingForRequestController; // 0xB8
	private UIWaitingForRequestCircleController m_WaitingForRequestCircleController; // 0xC0
	private UIMatchResultWaitingController m_MatchResultWaitingController; // 0xC8
	private UIPopupMessageBoxController m_PopupMessageController; // 0xD0
	public UIImageSharePreviewWindowController m_ImageSharePreviewWindowController; // 0xD8
	public UIImageCombineSharePreviewWindowController m_ImageCombineSharePreviewWindowController; // 0xE0
	public UIHighlightShareWindowController m_HighlightShareWindowController; // 0xE8
	private UIImageCoverPreviewWindowController m_ImageCoverPreviewWindowController; // 0xF0
	protected UIMaskController m_MaskController; // 0xF8
	protected UIMaskController m_MaskBelowUICtrl; // 0x100
	protected UIInvitationTipsBoxController m_CurInviteTipsController; // 0x108
	private UIScreenShotShareMessageWindowController UIScreenShotMessageWindow; // 0x110
	private Dictionary<int, UICOWBaseScene.Wait> _Waits; // 0x118
	private const int TOP_LAYER_PREVIEW_MIN_DEPTH = 3;

	// Properties
	protected UIModelClan ModelClan { get; }
	protected UIModelInvitation ModelInvitation { get; }
	public bool ShowingShareImageFileMessageBox { get; }
	private bool IsScreenshotNeededInAlbum { get; }

	// Methods

	// RVA: 0x4E7B964 Offset: 0x4E7B964 VA: 0x4E7B964
	protected UIModelClan get_ModelClan() { }

	// RVA: 0x4E7BA30 Offset: 0x4E7BA30 VA: 0x4E7BA30
	protected UIModelInvitation get_ModelInvitation() { }

	// RVA: 0x4E7BAFC Offset: 0x4E7BAFC VA: 0x4E7BAFC
	public void .ctor() { }

	// RVA: 0x4E7BC00 Offset: 0x4E7BC00 VA: 0x4E7BC00 Slot: 12
	protected override void OnInit() { }

	// RVA: 0x4E7BC5C Offset: 0x4E7BC5C VA: 0x4E7BC5C Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E7BD38 Offset: 0x4E7BD38 VA: 0x4E7BD38
	public void ShowStandardMessageBox(string info, UIPopupMessageBoxController.EStandardMessageBoxType mbType, Action onOK, Action onCancel, UIPopupMessageBoxController.EButtonStyle buttonStyle = 1, string note = "", string okTextKey = "", Func<bool> confirmDelayCallFunc, Action onBeforeForceClose, string cancelTextKey = "", Action onClose) { }

	// RVA: 0x4E7BFE0 Offset: 0x4E7BFE0 VA: 0x4E7BFE0
	public bool get_ShowingShareImageFileMessageBox() { }

	// RVA: 0x4E7C0E0 Offset: 0x4E7C0E0 VA: 0x4E7C0E0
	public void ShowMatchResultShareFileMessageBox(MatchResultHighlightWindowInfo highlightWindowInfo, bool hasHighlightVideo, MatchStats matchStats) { }

	// RVA: 0x4E7C39C Offset: 0x4E7C39C VA: 0x4E7C39C
	public void ShowShareImageFileMessageBox(UIBaseController target, ShareImageData data, Action onClose, uint changedepth = 0, bool shareUrl = false, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, string pageTile, bool autoSave = false, uint awardItemID = 0, bool hasLeftBar = false, EShareLadderIconType iconType = 0, EventLogger.EventShareExtraInfoBase eventLogExtraInfo, uint brSeasonId = 0, uint csSeasonId = 0, bool showIPLogo = false, uint IPType = 0, bool isProfileInfo = false, ImageSharePreviewSourceType sourceType = 0) { }

	// RVA: 0x4E7C988 Offset: 0x4E7C988 VA: 0x4E7C988
	public void ShowUGCShareImageFileMessageBox(UIBaseController target, ShareImageData data, EventLogger.EventUGCShareTakePhotoExtraInfo extraInfo) { }

	// RVA: 0x4E7CC60 Offset: 0x4E7CC60 VA: 0x4E7CC60
	public void ShowCoverImageFileMessageBox(string filePath, Action onClose, uint changedepth = 0, Action onShare, Action<byte[]> onSave) { }

	// RVA: 0x4E7D018 Offset: 0x4E7D018 VA: 0x4E7D018
	public void ShowNetworkErrorMessageBox(string detailErrorMessage = "") { }

	// RVA: 0x4E7D160 Offset: 0x4E7D160 VA: 0x4E7D160
	public int GetWaitingCout() { }

	// RVA: 0x4E7D1E8 Offset: 0x4E7D1E8 VA: 0x4E7D1E8
	public void ShowWaiting(UICOWBaseScene.WaitFor reason, UICOWBaseScene.Wait wait, LoadingType loadingType = 0, string waitRemind = "") { }

	// RVA: 0x4E7DD18 Offset: 0x4E7DD18 VA: 0x4E7DD18
	public void HideWaiting(UICOWBaseScene.WaitFor reason) { }

	// RVA: 0x4E7DDC0 Offset: 0x4E7DDC0 VA: 0x4E7DDC0
	private static bool IsTopLayerPreviewOnScreen() { }

	// RVA: 0x4E7D28C Offset: 0x4E7D28C VA: 0x4E7D28C
	private void _SetWaitingUI(bool value, UICOWBaseScene.WaitFor reason, UICOWBaseScene.Wait wait, LoadingType loadingType = 0, string waitRemind = "") { }

	// RVA: 0x4E7DF20 Offset: 0x4E7DF20 VA: 0x4E7DF20
	private void AdjustWaitingCircleDepth(UIWaitingForRequestCircleController circle) { }

	// RVA: 0x4E7E07C Offset: 0x4E7E07C VA: 0x4E7E07C
	public void ClosePopupBox() { }

	// RVA: 0x4E7E15C Offset: 0x4E7E15C VA: 0x4E7E15C
	public void SetMask(bool mask, Color color) { }

	// RVA: 0x4E7E37C Offset: 0x4E7E37C VA: 0x4E7E37C Slot: 5
	public override UIBaseNavigationController PushNavigation(Type type, UINavigationData navigationData, bool isRoot = false, UIControllerContext context) { }

	// RVA: 0x4E7E814 Offset: 0x4E7E814 VA: 0x4E7E814
	public void TakeScreenshot(string filePath, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar = true, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, float logoScale = 1, bool hideUserID = false, bool shareUrl = false, EShareLadderIconType iconType = 0, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, int width = 0, int height = 0, bool isHideFFlogo = false, bool autoSave = false, bool isIgnoreUI = false, bool waitForOneFrame = false, uint awardItemID = 0, EventLogger.EventShareExtraInfoBase eventLogExtraInfo, bool optReadTexture = false, string extraFilePath, bool needWaitMoreOneFrame = false) { }

	[IteratorStateMachine]
	// RVA: 0x4E7EA84 Offset: 0x4E7EA84 VA: 0x4E7EA84
	private IEnumerator _TakeScreenshot(string filePath, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, float logoScale = 1, bool hideUserID = false, bool shareUrl = false, EShareLadderIconType iconType = 0, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, int width = 0, int height = 0, bool isHideFFlogo = false, bool autoSave = false, bool isIgnoreUI = false, bool waitForOneFrame = false, uint awardItemID = 0, EventLogger.EventShareExtraInfoBase eventLogExtraInfo, bool optReadTexture = false, string extraFilePath, bool needWaitMoreOneFrame = false) { }

	// RVA: 0x4E7ED50 Offset: 0x4E7ED50 VA: 0x4E7ED50
	public void TakeScreenshotForShareEditor(string filePath, Camera camera, Action afterScreenShot, bool needRotationResultPic) { }

	[IteratorStateMachine]
	// RVA: 0x4E7EE6C Offset: 0x4E7EE6C VA: 0x4E7EE6C
	private IEnumerator _TakeScreenshotForShareEditor(string filePath, Camera camera, Action afterScreenShot, bool needRotationResultPic) { }

	// RVA: 0x4E7EF84 Offset: 0x4E7EF84 VA: 0x4E7EF84
	public void UGCTakeScreenshot(string filePath, UIBaseController target, bool isIgnoreUI = false) { }

	[IteratorStateMachine]
	// RVA: 0x4E7F09C Offset: 0x4E7F09C VA: 0x4E7F09C
	private IEnumerator _UGCTakeScreenshot(string filePath, UIBaseController target, bool isIgnoreUI = false) { }

	// RVA: 0x4E7F1A4 Offset: 0x4E7F1A4 VA: 0x4E7F1A4
	private bool CheckMyProfilePicDownloadFinished() { }

	// RVA: 0x4E7F528 Offset: 0x4E7F528 VA: 0x4E7F528
	public void TakeScreenshotForCoverWithAction(string filePath, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar = true, Action onClose, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, bool hideUserID = false, bool shareUrl = false, Action<byte[]> onSave) { }

	[IteratorStateMachine]
	// RVA: 0x4E7F6B4 Offset: 0x4E7F6B4 VA: 0x4E7F6B4
	private IEnumerator _TakeScreenshotForCoverWithAction(string filePath, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar, Action onClose, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, bool hideUserID = false, bool shareUrl = false, Action<byte[]> onSave) { }

	// RVA: 0x4E7F84C Offset: 0x4E7F84C VA: 0x4E7F84C
	public void TakeScreenshotWithAction(string filePath, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar = true, Action onClose, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, bool hideUserID = false, bool shareUrl = false, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, string pageTile, bool isHideFFlogo = false, int frameCount = 1, uint awardItemID = 0, uint brSeasonId = 0, uint csSeasonId = 0, EventLogger.EventShareExtraInfoBase eventLogExtraInfo, EShareLadderIconType iconType = 0, bool showIPLogo = false, uint IPType = 0, bool isProfileInfo = false, string extraFilePath, Camera[] cameras, ImageSharePreviewSourceType sourceType = 0) { }

	[IteratorStateMachine]
	// RVA: 0x4E7FAD4 Offset: 0x4E7FAD4 VA: 0x4E7FAD4
	private IEnumerator _TakeScreenshotAction(string filePath, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar, Action onClose, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, bool hideUserID = false, bool shareUrl = false, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, string pageTile, bool isHideFFlogo = false, int frameCount = 1, uint awardItemID = 0, uint brSeasonId = 0, uint csSeasonId = 0, EventLogger.EventShareExtraInfoBase eventLogExtraInfo, EShareLadderIconType iconType = 0, bool showIPLogo = false, uint IPType = 0, bool isProfileInfo = false, string extraFilePath, Camera[] cameras, ImageSharePreviewSourceType sourceType = 0) { }

	// RVA: 0x4E7FDCC Offset: 0x4E7FDCC VA: 0x4E7FDCC
	public void ShowRectTweenTipsByKey(string key) { }

	// RVA: 0x4E7FEB0 Offset: 0x4E7FEB0 VA: 0x4E7FEB0
	public void ShowRectTweenTips(string tips) { }

	// RVA: 0x4E80068 Offset: 0x4E80068 VA: 0x4E80068
	public void SaveHighlightScreenshotInGame(string filePath, AlbumPhotoInfo highlightAlbumPhotoInfo, RenderTexture rt) { }

	// RVA: 0x4E80244 Offset: 0x4E80244 VA: 0x4E80244
	private bool get_IsScreenshotNeededInAlbum() { }

	// RVA: 0x4E802F8 Offset: 0x4E802F8 VA: 0x4E802F8
	public void TakeScreenshotInSystem(string filePath, bool isShowScreenShotMessageWindow) { }

	// RVA: 0x4E806A4 Offset: 0x4E806A4 VA: 0x4E806A4
	public void TakeScreenShotWithoutSave(UIUtils.ScreenshotType screenshotType, UIBaseController target, Action<Texture2D> onScreenShotFinish, bool hasTopBar = true, bool hasLeftBar = true, UIUtils.EShareScreenType screenType = 0, bool hideUserID = false, bool shareUrl = false) { }

	[IteratorStateMachine]
	// RVA: 0x4E8081C Offset: 0x4E8081C VA: 0x4E8081C
	private IEnumerator _TakeScreenShotWithoutSave(UIUtils.ScreenshotType screenshotType, UIBaseController target, Action<Texture2D> onScreenShotFinish, bool hasTopBar, bool hasLeftBar, UIUtils.EShareScreenType screenType, bool hideUserID, bool shareUrl) { }

	// RVA: 0x4E80974 Offset: 0x4E80974 VA: 0x4E80974 Slot: 16
	protected virtual bool OnCheckGroupNtf() { }

	[IDTag(3)]
	// RVA: 0x4E809C8 Offset: 0x4E809C8 VA: 0x4E809C8
	protected void OnInviteNtf(ClanwarInviteNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4E80C20 Offset: 0x4E80C20 VA: 0x4E80C20
	protected void OnInviteNtf(GroupInviteNtfContext ctx) { }

	[IDTag(1)]
	// RVA: 0x4E80DF0 Offset: 0x4E80DF0 VA: 0x4E80DF0
	protected void OnInviteNtf(RoomInviteNtfContext ctx) { }

	[IDTag(2)]
	// RVA: 0x4E80EF4 Offset: 0x4E80EF4 VA: 0x4E80EF4
	protected void OnInviteNtf(RoomJoinReqNtfContext ctx) { }

	// RVA: 0x4E80ACC Offset: 0x4E80ACC VA: 0x4E80ACC
	protected void ProcessInviteNtf(object[] data) { }

	// RVA: 0x4E81140 Offset: 0x4E81140 VA: 0x4E81140
	protected void OnJoinRequestNtf(JoinRequestNtfContext ctx) { }

	// RVA: 0x4E8135C Offset: 0x4E8135C VA: 0x4E8135C
	protected void OnAcceptJoinNtf(GroupAcceptjoinNtfContext ctx) { }

	[IDTag(1)]
	// RVA: 0x4E815A4 Offset: 0x4E815A4 VA: 0x4E815A4
	protected void ProcessInviteTip(InviteTipContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4E80FF8 Offset: 0x4E80FF8 VA: 0x4E80FF8
	protected void ProcessInviteTip(object[] data) { }

	// RVA: 0x4E816A4 Offset: 0x4E816A4 VA: 0x4E816A4 Slot: 17
	protected virtual void ProcessInviteTipImmediately(ProcessInviteTipImmediatelyContext ctx) { }

	// RVA: 0x4E82370 Offset: 0x4E82370 VA: 0x4E82370
	protected void OpenInvitationTipsBox(UiOpeninvitationtipsboxContext ctx) { }

	// RVA: 0x4E8282C Offset: 0x4E8282C VA: 0x4E8282C
	protected void OnInvitationTipsClose() { }

	// RVA: 0x4E8288C Offset: 0x4E8288C VA: 0x4E8288C
	public bool HasInvitationTipsBoxData() { }

	// RVA: 0x4E829C0 Offset: 0x4E829C0 VA: 0x4E829C0
	public void CacheAndCloseInvitationTipsBox() { }

	// RVA: 0x4E82B0C Offset: 0x4E82B0C VA: 0x4E82B0C
	public void RestoreInvitationTipsBox() { }

	// RVA: 0x4E821D4 Offset: 0x4E821D4 VA: 0x4E821D4
	protected bool CheckUGCAcceptFriendInvite(ulong account_id) { }

	// RVA: 0x4E82D14 Offset: 0x4E82D14 VA: 0x4E82D14 Slot: 6
	public override bool NavigationCanAccess(string navigationName) { }

	// RVA: -1 Offset: -1
	public void ShowDynamicLayoutDetailTips<T>(Vector3 worldPosition, object contentViewData, bool screenClippingCheck = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CE45C Offset: 0x79CE45C VA: 0x79CE45C
	|-UICOWBaseScene.ShowDynamicLayoutDetailTips<object>
	*/

	// RVA: 0x4E82DC0 Offset: 0x4E82DC0 VA: 0x4E82DC0
	public void TakeCombineScreenshotWithAction(string filePath, int count, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar = true, Action onClose, bool hasLeftBar = true, bool hideUserID = false, bool shareUrl = false, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, string pageTile, bool isHideFFlogo = false) { }

	[IteratorStateMachine]
	// RVA: 0x4E83050 Offset: 0x4E83050 VA: 0x4E83050
	private IEnumerator _TakeCombineScreenshotAction(string filePath, int count, UIUtils.ScreenshotType screenshotType, UIBaseController target, bool hasTopBar, Action onClose, bool hasLeftBar = true, bool hideUserID = false, bool shareUrl = false, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, string pageTile, bool isHideFFlogo = false) { }

	// RVA: 0x4E83244 Offset: 0x4E83244 VA: 0x4E83244
	public void ShowCombineShareImageFileMessageBox(UIBaseController target, ShareImageData data, Action onClose, uint changedepth = 0, bool shareUrl = false, ShareSettingDesc shareSetting, uint shareWeaponSkinId = 0, uint shareActivityId = 0, string pageTile, bool autoSave = false) { }

	// RVA: 0x4E83694 Offset: 0x4E83694 VA: 0x4E83694 Slot: 18
	public virtual UIUGCBridgingGameScene GetUIUGCScene() { }

	// RVA: 0x4E836EC Offset: 0x4E836EC VA: 0x4E836EC Slot: 19
	public virtual bool TryAcceptInGameTip(string key) { }

	// RVA: 0x4E8374C Offset: 0x4E8374C VA: 0x4E8374C
	public void ShowPopupMessageByKey(string key, float duration = 2, bool forceShow = false, object[] formatArgs, bool recordBroadcastLog = false) { }

	// RVA: 0x4E838B8 Offset: 0x4E838B8 VA: 0x4E838B8 Slot: 20
	protected virtual void ShowPopupMessageWithBroadcastKey(string message, float duration, bool forceShow, string broadcastKey) { }

	// RVA: 0x4E83968 Offset: 0x4E83968 VA: 0x4E83968
	public void ShowTweenTipsByKey(string key, object[] formatArgs, bool recordBroadcastLog = false) { }

	// RVA: 0x4E83B48 Offset: 0x4E83B48 VA: 0x4E83B48
	public void ShowTweenTipsWithIconByKey(string key, float duration, ResourceID icon, object[] formatArgs, bool forcePlay = false, bool recordBroadcastLog = false) { }

	// RVA: 0x4E83D08 Offset: 0x4E83D08 VA: 0x4E83D08 Slot: 21
	protected virtual void DispatchTweenTipsWithIcon(UiOpentweentipsWithIconContext context, bool forcePlay) { }

	// RVA: 0x4E83E10 Offset: 0x4E83E10 VA: 0x4E83E10 Slot: 22
	public virtual void ShowPopupMessage(string message, float duration = 2, bool forceShow = false) { }

	// RVA: 0x4E83E94 Offset: 0x4E83E94 VA: 0x4E83E94
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4E83E9C Offset: 0x4E83E9C VA: 0x4E83E9C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4E83EA4 Offset: 0x4E83EA4 VA: 0x4E83EA4
	public UIBaseNavigationController <>iFixBaseProxy_PushNavigation(Type P0, UINavigationData P1, bool P2, UIControllerContext P3) { }

	// RVA: 0x4E83EAC Offset: 0x4E83EAC VA: 0x4E83EAC
	public bool <>iFixBaseProxy_NavigationCanAccess(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum WaitFor // TypeDefIndex: 27617
{

	// Fields
	public int value__; // 0x0
	public const UICOWBaseScene.WaitFor Default = 0;
	public const UICOWBaseScene.WaitFor GMSDK = 1;
	public const UICOWBaseScene.WaitFor IAP = 2;
	public const UICOWBaseScene.WaitFor HTTP = 3;
	public const UICOWBaseScene.WaitFor MatchRequest = 4;
	public const UICOWBaseScene.WaitFor MatchResult = 5;
	public const UICOWBaseScene.WaitFor CreateRoom = 6;
	public const UICOWBaseScene.WaitFor TraceRoute = 7;
	public const UICOWBaseScene.WaitFor GoogleEngagementRewards = 8;
	public const UICOWBaseScene.WaitFor LoginLoading = 9;
	public const UICOWBaseScene.WaitFor UGCCDNLoading = 10;
	public const UICOWBaseScene.WaitFor RoomMatchReques = 11;
	public const UICOWBaseScene.WaitFor UGCModeRuleLoading = 12;
	public const UICOWBaseScene.WaitFor UGCHodini = 13;
	public const UICOWBaseScene.WaitFor PhotoWallUpload = 14;
	public const UICOWBaseScene.WaitFor MatchResultPoster = 15;
	public const UICOWBaseScene.WaitFor MsdkRegForm = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Wait // TypeDefIndex: 27618
{

	// Fields
	public string Log; // 0x10
	public bool Block; // 0x18

	// Methods

	// RVA: 0x4EB4B18 Offset: 0x4EB4B18 VA: 0x4EB4B18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 27619
{

	// Fields
	public Action onClose; // 0x10
	public UICOWBaseScene <>4__this; // 0x18
	public UIBaseController target; // 0x20

	// Methods

	// RVA: 0x4EB4B20 Offset: 0x4EB4B20 VA: 0x4EB4B20
	public void .ctor() { }

	// RVA: 0x4EB4B28 Offset: 0x4EB4B28 VA: 0x4EB4B28
	internal void <ShowShareImageFileMessageBox>b__0() { }

	// RVA: 0x4EB4B94 Offset: 0x4EB4B94 VA: 0x4EB4B94
	internal void <ShowShareImageFileMessageBox>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 27620
{

	// Fields
	public UICOWBaseScene <>4__this; // 0x10
	public Action onClose; // 0x18

	// Methods

	// RVA: 0x4EB4C40 Offset: 0x4EB4C40 VA: 0x4EB4C40
	public void .ctor() { }

	// RVA: 0x4EB4C48 Offset: 0x4EB4C48 VA: 0x4EB4C48
	internal void <ShowCoverImageFileMessageBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 27621
{

	// Fields
	public UICOWBaseScene <>4__this; // 0x10
	public UIImageShareCaptureWidgetController shareCaptureWidget; // 0x18
	public UIBaseController target; // 0x20
	public UIUtils.ScreenshotType screenshotType; // 0x28
	public bool hideUserID; // 0x2C
	public string filePath; // 0x30
	public UIUtils.EShareScreenType screenType; // 0x38
	public string extraFilePath; // 0x40
	public bool shareUrl; // 0x48
	public ShareSettingDesc shareSetting; // 0x50
	public uint shareWeaponSkinId; // 0x58
	public uint shareActivityId; // 0x5C
	public bool autoSave; // 0x60
	public uint awardItemID; // 0x64
	public bool hasLeftBar; // 0x68
	public EShareLadderIconType iconType; // 0x6C
	public EventLogger.EventShareExtraInfoBase eventLogExtraInfo; // 0x70

	// Methods

	// RVA: 0x4EB4C9C Offset: 0x4EB4C9C VA: 0x4EB4C9C
	public void .ctor() { }

	// RVA: 0x4EB4CA4 Offset: 0x4EB4CA4 VA: 0x4EB4CA4
	internal void <_TakeScreenshot>b__0(Texture2D screenshot) { }

	// RVA: 0x4EB4F54 Offset: 0x4EB4F54 VA: 0x4EB4F54
	internal void <_TakeScreenshot>b__1(bool saved, Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 27622
{

	// Fields
	public Action afterScreenShot; // 0x10

	// Methods

	// RVA: 0x4EB51E8 Offset: 0x4EB51E8 VA: 0x4EB51E8
	public void .ctor() { }

	// RVA: 0x4EB51F0 Offset: 0x4EB51F0 VA: 0x4EB51F0
	internal void <_TakeScreenshotForShareEditor>b__0(bool saved, Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 27623
{

	// Fields
	public Camera gameCamera; // 0x10
	public int savedCullingMask; // 0x18
	public UIBaseController ugcShareCaptureWidget; // 0x20
	public UIImageShareCaptureWidgetController ffShareCaptureWidget; // 0x28
	public UIBaseController target; // 0x30
	public UICOWBaseScene <>4__this; // 0x38
	public string filePath; // 0x40

	// Methods

	// RVA: 0x4EB5350 Offset: 0x4EB5350 VA: 0x4EB5350
	public void .ctor() { }

	// RVA: 0x4EB5358 Offset: 0x4EB5358 VA: 0x4EB5358
	internal void <_UGCTakeScreenshot>b__0(Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 27624
{

	// Fields
	public UICOWBaseScene <>4__this; // 0x10
	public string filePath; // 0x18
	public UIUtils.ScreenshotType screenshotType; // 0x20
	public UIBaseController target; // 0x28
	public bool hasTopBar; // 0x30
	public Action onClose; // 0x38
	public bool hasLeftBar; // 0x40
	public UIUtils.EShareScreenType screenType; // 0x44
	public bool hideUserID; // 0x48
	public bool shareUrl; // 0x49

	// Methods

	// RVA: 0x4EB5788 Offset: 0x4EB5788 VA: 0x4EB5788
	public void .ctor() { }

	// RVA: 0x4EB5790 Offset: 0x4EB5790 VA: 0x4EB5790
	internal void <_TakeScreenshotForCoverWithAction>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 27625
{

	// Fields
	public UICOWBaseScene <>4__this; // 0x10
	public UIImageShareCaptureWidgetController shareCaptureWidget; // 0x18
	public UIBaseController target; // 0x20
	public UIUtils.ScreenshotType screenshotType; // 0x28
	public bool hideUserID; // 0x2C
	public string filePath; // 0x30
	public UIUtils.EShareScreenType screenType; // 0x38
	public string extraFilePath; // 0x40
	public Action onClose; // 0x48
	public bool shareUrl; // 0x50
	public ShareSettingDesc shareSetting; // 0x58
	public uint shareWeaponSkinId; // 0x60
	public uint shareActivityId; // 0x64
	public string pageTile; // 0x68
	public uint awardItemID; // 0x70
	public bool hasLeftBar; // 0x74
	public EventLogger.EventShareExtraInfoBase eventLogExtraInfo; // 0x78
	public uint brSeasonId; // 0x80
	public uint csSeasonId; // 0x84
	public bool showIPLogo; // 0x88
	public uint IPType; // 0x8C
	public bool isProfileInfo; // 0x90
	public ImageSharePreviewSourceType sourceType; // 0x94

	// Methods

	// RVA: 0x4EB5820 Offset: 0x4EB5820 VA: 0x4EB5820
	public void .ctor() { }

	// RVA: 0x4EB5828 Offset: 0x4EB5828 VA: 0x4EB5828
	internal void <_TakeScreenshotAction>b__0(bool saved, Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 27626
{

	// Fields
	public string filePath; // 0x10
	public AlbumPhotoInfo highlightAlbumPhotoInfo; // 0x18

	// Methods

	// RVA: 0x4EB5BAC Offset: 0x4EB5BAC VA: 0x4EB5BAC
	public void .ctor() { }

	// RVA: 0x4EB5BB4 Offset: 0x4EB5BB4 VA: 0x4EB5BB4
	internal void <SaveHighlightScreenshotInGame>b__0(bool saved, Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 27627
{

	// Fields
	public UICOWBaseScene <>4__this; // 0x10
	public string filePath; // 0x18
	public bool isShowScreenShotMessageWindow; // 0x20

	// Methods

	// RVA: 0x4EB5D8C Offset: 0x4EB5D8C VA: 0x4EB5D8C
	public void .ctor() { }

	// RVA: 0x4EB5D94 Offset: 0x4EB5D94 VA: 0x4EB5D94
	internal void <TakeScreenshotInSystem>b__0(bool saved, Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 27628
{

	// Fields
	public RenderTexture renderTexture; // 0x10
	public bool NeedRotationResultPic; // 0x18
	public Action<Texture2D> onScreenShotFinish; // 0x20
	public UICOWBaseScene <>4__this; // 0x28
	public UIImageShareCaptureWidgetController shareCaptureWidget; // 0x30
	public UIBaseController target; // 0x38
	public UIUtils.ScreenshotType screenshotType; // 0x40
	public bool hideUserID; // 0x44

	// Methods

	// RVA: 0x4EB6440 Offset: 0x4EB6440 VA: 0x4EB6440
	public void .ctor() { }

	// RVA: 0x4EB6448 Offset: 0x4EB6448 VA: 0x4EB6448
	internal void <_TakeScreenShotWithoutSave>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 27629
{

	// Fields
	public RenderTexture renderTexture; // 0x10
	public Texture2D screenshot; // 0x18
	public int count; // 0x20
	public int height; // 0x24
	public UIImageShareCaptureWidgetController shareCaptureWidget; // 0x28
	public ICombineShare combine_share; // 0x30
	public int i; // 0x38
	public Action <>9__0; // 0x40

	// Methods

	// RVA: 0x4EB6A4C Offset: 0x4EB6A4C VA: 0x4EB6A4C
	public void .ctor() { }

	// RVA: 0x4EB6A54 Offset: 0x4EB6A54 VA: 0x4EB6A54
	internal void <_TakeCombineScreenshotAction>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 27630
{

	// Fields
	public Action onClose; // 0x10
	public UICOWBaseScene <>4__this; // 0x18
	public UIBaseController target; // 0x20

	// Methods

	// RVA: 0x4EB6BD4 Offset: 0x4EB6BD4 VA: 0x4EB6BD4
	public void .ctor() { }

	// RVA: 0x4EB6BDC Offset: 0x4EB6BDC VA: 0x4EB6BDC
	internal void <ShowCombineShareImageFileMessageBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_TakeCombineScreenshotAction>d__82 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27631
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int count; // 0x20
	public UIBaseController target; // 0x28
	public UICOWBaseScene <>4__this; // 0x30
	private UICOWBaseScene.<>c__DisplayClass82_0 <>8__1; // 0x38
	public UIUtils.ScreenshotType screenshotType; // 0x40
	public bool hideUserID; // 0x44
	public string filePath; // 0x48
	public Action onClose; // 0x50
	public bool shareUrl; // 0x58
	public ShareSettingDesc shareSetting; // 0x60
	public uint shareWeaponSkinId; // 0x68
	public uint shareActivityId; // 0x6C
	public string pageTile; // 0x70
	private UICombineScreenshotLoadingController <screenShotLoadingCtrl>5__2; // 0x78

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB6C48 Offset: 0x4EB6C48 VA: 0x4EB6C48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB6C74 Offset: 0x4EB6C74 VA: 0x4EB6C74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB6C78 Offset: 0x4EB6C78 VA: 0x4EB6C78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB7900 Offset: 0x4EB7900 VA: 0x4EB7900 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB7908 Offset: 0x4EB7908 VA: 0x4EB7908 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB7948 Offset: 0x4EB7948 VA: 0x4EB7948 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_TakeScreenShotWithoutSave>d__61 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27632
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action<Texture2D> onScreenShotFinish; // 0x20
	public UICOWBaseScene <>4__this; // 0x28
	public UIBaseController target; // 0x30
	public UIUtils.ScreenshotType screenshotType; // 0x38
	public bool hideUserID; // 0x3C
	public bool hasTopBar; // 0x3D
	public bool hasLeftBar; // 0x3E
	public UIUtils.EShareScreenType screenType; // 0x40
	private UICOWBaseScene.<>c__DisplayClass61_0 <>8__1; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB7950 Offset: 0x4EB7950 VA: 0x4EB7950
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB797C Offset: 0x4EB797C VA: 0x4EB797C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB7980 Offset: 0x4EB7980 VA: 0x4EB7980 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB7EAC Offset: 0x4EB7EAC VA: 0x4EB7EAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB7EB4 Offset: 0x4EB7EB4 VA: 0x4EB7EB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB7EF4 Offset: 0x4EB7EF4 VA: 0x4EB7EF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_TakeScreenshot>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27633
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICOWBaseScene <>4__this; // 0x20
	public UIBaseController target; // 0x28
	public UIUtils.ScreenshotType screenshotType; // 0x30
	public bool hideUserID; // 0x34
	public string filePath; // 0x38
	public UIUtils.EShareScreenType screenType; // 0x40
	public string extraFilePath; // 0x48
	public bool shareUrl; // 0x50
	public ShareSettingDesc shareSetting; // 0x58
	public uint shareWeaponSkinId; // 0x60
	public uint shareActivityId; // 0x64
	public bool autoSave; // 0x68
	public uint awardItemID; // 0x6C
	public bool hasLeftBar; // 0x70
	public EShareLadderIconType iconType; // 0x74
	public EventLogger.EventShareExtraInfoBase eventLogExtraInfo; // 0x78
	public bool hasTopBar; // 0x80
	public float logoScale; // 0x84
	public EShareFFLogoAnchorPos ffLogoAnchorPos; // 0x88
	public bool isHideFFlogo; // 0x8C
	public bool needWaitMoreOneFrame; // 0x8D
	public bool optReadTexture; // 0x8E
	private UICOWBaseScene.<>c__DisplayClass44_0 <>8__1; // 0x90
	public int width; // 0x98
	public int height; // 0x9C
	public bool isIgnoreUI; // 0xA0
	public bool waitForOneFrame; // 0xA1
	private bool <NeedRotationResultPic>5__2; // 0xA2
	private int <cycleWaitTimes>5__3; // 0xA4

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB7EFC Offset: 0x4EB7EFC VA: 0x4EB7EFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB7F28 Offset: 0x4EB7F28 VA: 0x4EB7F28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB7F2C Offset: 0x4EB7F2C VA: 0x4EB7F2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB864C Offset: 0x4EB864C VA: 0x4EB864C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB8654 Offset: 0x4EB8654 VA: 0x4EB8654 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB8694 Offset: 0x4EB8694 VA: 0x4EB8694 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_TakeScreenshotAction>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27634
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICOWBaseScene <>4__this; // 0x20
	public UIBaseController target; // 0x28
	public UIUtils.ScreenshotType screenshotType; // 0x30
	public bool hideUserID; // 0x34
	public string filePath; // 0x38
	public UIUtils.EShareScreenType screenType; // 0x40
	public string extraFilePath; // 0x48
	public Action onClose; // 0x50
	public bool shareUrl; // 0x58
	public ShareSettingDesc shareSetting; // 0x60
	public uint shareWeaponSkinId; // 0x68
	public uint shareActivityId; // 0x6C
	public string pageTile; // 0x70
	public uint awardItemID; // 0x78
	public bool hasLeftBar; // 0x7C
	public EventLogger.EventShareExtraInfoBase eventLogExtraInfo; // 0x80
	public uint brSeasonId; // 0x88
	public uint csSeasonId; // 0x8C
	public bool showIPLogo; // 0x90
	public uint IPType; // 0x94
	public bool isProfileInfo; // 0x98
	public ImageSharePreviewSourceType sourceType; // 0x9C
	public bool hasTopBar; // 0xA0
	public EShareLadderIconType iconType; // 0xA4
	public EShareFFLogoAnchorPos ffLogoAnchorPos; // 0xA8
	public bool isHideFFlogo; // 0xAC
	public int frameCount; // 0xB0
	private UICOWBaseScene.<>c__DisplayClass53_0 <>8__1; // 0xB8
	public Camera[] cameras; // 0xC0
	private bool <NeedRotationResultPic>5__2; // 0xC8
	private int <i>5__3; // 0xCC

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB869C Offset: 0x4EB869C VA: 0x4EB869C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB86C8 Offset: 0x4EB86C8 VA: 0x4EB86C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB86CC Offset: 0x4EB86CC VA: 0x4EB86CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB8C28 Offset: 0x4EB8C28 VA: 0x4EB8C28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB8C30 Offset: 0x4EB8C30 VA: 0x4EB8C30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB8C70 Offset: 0x4EB8C70 VA: 0x4EB8C70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_TakeScreenshotForCoverWithAction>d__51 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27635
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICOWBaseScene <>4__this; // 0x20
	public string filePath; // 0x28
	public UIUtils.ScreenshotType screenshotType; // 0x30
	public UIBaseController target; // 0x38
	public bool hasTopBar; // 0x40
	public Action onClose; // 0x48
	public bool hasLeftBar; // 0x50
	public UIUtils.EShareScreenType screenType; // 0x54
	public bool hideUserID; // 0x58
	public bool shareUrl; // 0x59
	private UICOWBaseScene.<>c__DisplayClass51_0 <>8__1; // 0x60
	public Action<byte[]> onSave; // 0x68

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB8C78 Offset: 0x4EB8C78 VA: 0x4EB8C78
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB8CA4 Offset: 0x4EB8CA4 VA: 0x4EB8CA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB8CA8 Offset: 0x4EB8CA8 VA: 0x4EB8CA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB9044 Offset: 0x4EB9044 VA: 0x4EB9044 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB904C Offset: 0x4EB904C VA: 0x4EB904C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB908C Offset: 0x4EB908C VA: 0x4EB908C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_TakeScreenshotForShareEditor>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27636
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action afterScreenShot; // 0x20
	public UICOWBaseScene <>4__this; // 0x28
	public string filePath; // 0x30
	private UICOWBaseScene.<>c__DisplayClass46_0 <>8__1; // 0x38
	public bool needRotationResultPic; // 0x40
	public Camera camera; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB9094 Offset: 0x4EB9094 VA: 0x4EB9094
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB90C0 Offset: 0x4EB90C0 VA: 0x4EB90C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB90C4 Offset: 0x4EB90C4 VA: 0x4EB90C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB9380 Offset: 0x4EB9380 VA: 0x4EB9380 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB9388 Offset: 0x4EB9388 VA: 0x4EB9388 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB93C8 Offset: 0x4EB93C8 VA: 0x4EB93C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <_UGCTakeScreenshot>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27637
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBaseController target; // 0x20
	public UICOWBaseScene <>4__this; // 0x28
	public string filePath; // 0x30
	private UICOWBaseScene.<>c__DisplayClass48_0 <>8__1; // 0x38
	public bool isIgnoreUI; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EB93D0 Offset: 0x4EB93D0 VA: 0x4EB93D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EB93FC Offset: 0x4EB93FC VA: 0x4EB93FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EB9400 Offset: 0x4EB9400 VA: 0x4EB9400 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EB9A28 Offset: 0x4EB9A28 VA: 0x4EB9A28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EB9A30 Offset: 0x4EB9A30 VA: 0x4EB9A30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EB9A70 Offset: 0x4EB9A70 VA: 0x4EB9A70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

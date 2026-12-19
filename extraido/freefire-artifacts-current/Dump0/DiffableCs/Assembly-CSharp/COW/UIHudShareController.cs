// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudShareController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22018
{

	// Fields
	protected UIHudShareView m_View; // 0xF0
	private UIQRCodeController m_QRCodeCtrl; // 0xF8
	private UIPopupWindowTopBtnController m_CloseBtn; // 0x100
	private UIModelShare m_ModelShare; // 0x108
	private UIModelFriends m_ModelFriends; // 0x110
	private UIModelQRCode m_ModelQRCode; // 0x118
	private UIModelUser m_ModelUser; // 0x120
	private UIModelAvatar m_ModelAvatar; // 0x128
	private const UIUtils.ShareUrlType m_ShareUrlType = 1202;
	private string m_ShareCode; // 0x130
	private string m_PlayerName; // 0x138
	private Texture2D m_HudScreenshot; // 0x140
	private byte[] m_HudSettingsBytes; // 0x148
	private UIKolHudFastPreviewController m_HudPreviewController; // 0x150
	private UIMaleAvatar m_ShareAvatar; // 0x158
	private GameObject m_AvatarCamera; // 0x160
	private RuntimeAnimatorController m_MatchResultAnimatorController; // 0x168
	private uint m_AsyncLoadCameraTicket; // 0x170
	private uint m_AsyncLoadLightTicket; // 0x174
	private uint m_AsyncLoadAnimCtrlTicket; // 0x178
	private uint m_AsyncLoadAvatarFrameTicket; // 0x17C
	private Coroutine m_AvatarFrameLoadCoroutine; // 0x180
	private List<FriendAccountInfo> m_CachedFriends; // 0x188
	private List<object> m_CachedShareInfos; // 0x190
	private bool m_HasSearch; // 0x198
	private uint m_WinkCall; // 0x19C
	private bool m_HasLoadShareBg; // 0x1A0
	private Coroutine m_CaptureAvatarCoroutine; // 0x1A8
	private Coroutine m_SetAvatarTextureCoroutine; // 0x1B0
	private Coroutine m_CaptureNGUIWidgetCoroutine; // 0x1B8
	private Coroutine m_RefreshAvatarPreviewCoroutine; // 0x1C0
	private RenderTexture m_CaptureAvatarRenderTexture; // 0x1C8
	private Texture2D m_CaptureNGUIWidgetTexture; // 0x1D0
	private GameObject m_CallSignAvatarFrame; // 0x1D8
	private ResourceID m_CallSignAvatarFrameRes; // 0x1E0
	private UIPrivilegeIconController m_CallSignPrivilegeIconController; // 0x1E8
	private const string LOG_TAG = "[UIHudShareController]";
	private static readonly Vector3 SCREENSHOT_QRCODE_POSITION; // 0x0
	private static readonly Vector3 SCREENSHOT_HUDCONTAINER_POSITION; // 0xC
	private static readonly Vector3 SCREENSHOT_HUDCONTAINER_SCALE; // 0x18
	private static readonly Vector3 SCREENSHOT_INFOCONTAINER_POSITION; // 0x24
	private static readonly Vector3 SCREENSHOT_AVATAR_TEXTURE_POSITION; // 0x30
	private static readonly Vector3 AVATAR_CAMERA_POSITION; // 0x3C
	private static readonly Vector3 AVATAR_CAMERA_ROTATION; // 0x48
	private static readonly Vector3 AVATAR_SCALE; // 0x54
	private const int AVATAR_CAMERA_DEPTH = 1;
	private const int DESIGN_HEIGHT = 750;

	// Methods

	// RVA: 0x38C1C5C Offset: 0x38C1C5C VA: 0x38C1C5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38C1D10 Offset: 0x38C1D10 VA: 0x38C1D10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38C2C6C Offset: 0x38C2C6C VA: 0x38C2C6C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38C3288 Offset: 0x38C3288 VA: 0x38C3288 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38C2380 Offset: 0x38C2380 VA: 0x38C2380
	private void InitSocialButtons() { }

	// RVA: 0x38C25C0 Offset: 0x38C25C0 VA: 0x38C25C0
	private void InitSearchUI() { }

	// RVA: 0x38C2814 Offset: 0x38C2814 VA: 0x38C2814
	private void InitImages() { }

	// RVA: 0x38C3C20 Offset: 0x38C3C20 VA: 0x38C3C20
	public void SetViewData(string shareCode) { }

	// RVA: 0x38C3E94 Offset: 0x38C3E94 VA: 0x38C3E94
	private byte[] GetCurrentHudConfigBytes() { }

	// RVA: 0x38C51E8 Offset: 0x38C51E8 VA: 0x38C51E8
	private void AdjustCameraFOV(Camera camera) { }

	// RVA: 0x38C2BD8 Offset: 0x38C2BD8 VA: 0x38C2BD8
	private void StartRefreshAvatarPreview() { }

	[IteratorStateMachine]
	// RVA: 0x38C53F4 Offset: 0x38C53F4 VA: 0x38C53F4
	private IEnumerator RefreshAvatarPreviewCoroutine() { }

	// RVA: 0x38C54D0 Offset: 0x38C54D0 VA: 0x38C54D0
	private void OnAvatarReady(UIStatedAvatar s) { }

	// RVA: 0x38C5538 Offset: 0x38C5538 VA: 0x38C5538
	private void SetMatchResultAnimatorAndPlayMVPIdle() { }

	// RVA: 0x38C5930 Offset: 0x38C5930 VA: 0x38C5930
	private void OnMatchResultAnimCtrlLoaded(uint ticket, bool success, Object resObj) { }

	// RVA: 0x38C5DBC Offset: 0x38C5DBC VA: 0x38C5DBC
	private void CaptureAvatar() { }

	[IteratorStateMachine]
	// RVA: 0x38C5FF4 Offset: 0x38C5FF4 VA: 0x38C5FF4
	private IEnumerator CaptureAvatarToTextureCoroutine(int width, int height, Action<Texture2D> callback) { }

	// RVA: 0x38C44BC Offset: 0x38C44BC VA: 0x38C44BC
	private void RefreshHudPreview() { }

	// RVA: 0x38C47A4 Offset: 0x38C47A4 VA: 0x38C47A4
	private void RefreshQRCode() { }

	// RVA: 0x38C6114 Offset: 0x38C6114 VA: 0x38C6114
	private void CopyShareCodeToClipBoard() { }

	// RVA: 0x38C6344 Offset: 0x38C6344 VA: 0x38C6344
	private void OnSaveToAlbum() { }

	// RVA: 0x38C66F4 Offset: 0x38C66F4 VA: 0x38C66F4
	private void RequestSaveToAlbum(byte[] pngBytes) { }

	// RVA: 0x38C6844 Offset: 0x38C6844 VA: 0x38C6844
	private void OnSaveToAlbumDone(string nativeId, string saveError) { }

	[IteratorStateMachine]
	// RVA: 0x38C6608 Offset: 0x38C6608 VA: 0x38C6608
	public IEnumerator CaptureNGUIWidget(UIWidget widget, Action<byte[]> callback) { }

	// RVA: 0x38C6CC0 Offset: 0x38C6CC0 VA: 0x38C6CC0
	private void UpdateCallSignInfo() { }

	// RVA: 0x38C7164 Offset: 0x38C7164 VA: 0x38C7164
	private void RefreshCallSignAvatarFrame(BaseProfileInfo profile, Transform parent) { }

	// RVA: 0x38C78B8 Offset: 0x38C78B8 VA: 0x38C78B8
	private void LoadCallSignAvatarFrameAsync(ResourceID resId, Transform parent) { }

	[IteratorStateMachine]
	// RVA: 0x38C7980 Offset: 0x38C7980 VA: 0x38C7980
	private IEnumerator LoadCallSignAvatarFrameRoutine(ResourceID resId, Transform parent) { }

	// RVA: 0x38C7508 Offset: 0x38C7508 VA: 0x38C7508
	private void RefreshCallSignBadge(Transform parent) { }

	// RVA: 0x38C7A8C Offset: 0x38C7A8C VA: 0x38C7A8C
	private void SetCallSignPrivilegeIcon(uint mainType, uint subType, Transform parent) { }

	[IDTag(1)]
	// RVA: 0x38C77AC Offset: 0x38C77AC VA: 0x38C77AC
	private void UpdateCallSignBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x38C7DA0 Offset: 0x38C7DA0 VA: 0x38C7DA0
	private void UpdateCallSignBanner(BannerData bannerdata) { }

	// RVA: 0x38C3BAC Offset: 0x38C3BAC VA: 0x38C3BAC
	private void HideCallSign() { }

	// RVA: 0x38C7F48 Offset: 0x38C7F48 VA: 0x38C7F48
	private void OnLineClick() { }

	// RVA: 0x38C82EC Offset: 0x38C82EC VA: 0x38C82EC
	private void OnWhatsAppClick() { }

	// RVA: 0x38C8448 Offset: 0x38C8448 VA: 0x38C8448
	private void OnInstagramClick() { }

	// RVA: 0x38C85A4 Offset: 0x38C85A4 VA: 0x38C85A4
	private void OnBindInviteClick() { }

	// RVA: 0x38C8700 Offset: 0x38C8700 VA: 0x38C8700
	private void OnOtherClick() { }

	// RVA: 0x38C885C Offset: 0x38C885C VA: 0x38C885C
	private void OnCopyLink() { }

	// RVA: 0x38C80A4 Offset: 0x38C80A4 VA: 0x38C80A4
	private void DoneShare(bool success, string platform) { }

	// RVA: 0x38C4C64 Offset: 0x38C4C64 VA: 0x38C4C64
	private void RefreshFriendListData() { }

	// RVA: 0x38C8C80 Offset: 0x38C8C80 VA: 0x38C8C80
	private void OnSearchBtnClick() { }

	// RVA: 0x38C9178 Offset: 0x38C9178 VA: 0x38C9178
	private void OnSearchInputChange() { }

	// RVA: 0x38C922C Offset: 0x38C922C VA: 0x38C922C
	private void ResetSearchInput() { }

	// RVA: 0x38C966C Offset: 0x38C966C VA: 0x38C966C
	private void OnSearchInputGetFocus() { }

	// RVA: 0x38C2D04 Offset: 0x38C2D04 VA: 0x38C2D04
	private void RefreshFriendState() { }

	// RVA: 0x38C8994 Offset: 0x38C8994 VA: 0x38C8994
	private List<object> GetShareChannelInfos() { }

	// RVA: 0x38C9724 Offset: 0x38C9724 VA: 0x38C9724 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x38C97B0 Offset: 0x38C97B0 VA: 0x38C97B0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x38C3AF0 Offset: 0x38C3AF0 VA: 0x38C3AF0
	private void CancelAsyncLoadTicket(ref uint ticket) { }

	// RVA: 0x38C987C Offset: 0x38C987C VA: 0x38C987C Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x38C997C Offset: 0x38C997C VA: 0x38C997C Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x38C99EC Offset: 0x38C99EC VA: 0x38C99EC
	public void .ctor() { }

	// RVA: 0x38C9ACC Offset: 0x38C9ACC VA: 0x38C9ACC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x38C9B50 Offset: 0x38C9B50 VA: 0x38C9B50
	private void <InitImages>b__53_0() { }

	[CompilerGenerated]
	// RVA: 0x38C9B5C Offset: 0x38C9B5C VA: 0x38C9B5C
	private void <OnSaveToAlbum>b__67_0(byte[] pngBytes) { }

	// RVA: 0x38C9C7C Offset: 0x38C9C7C VA: 0x38C9C7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38C9C84 Offset: 0x38C9C84 VA: 0x38C9C84
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38C9C8C Offset: 0x38C9C8C VA: 0x38C9C8C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 22007
{

	// Fields
	public Object cameraResObj; // 0x10
	public bool cameraLoadDone; // 0x18

	// Methods

	// RVA: 0x38C9C94 Offset: 0x38C9C94 VA: 0x38C9C94
	public void .ctor() { }

	// RVA: 0x38C9C9C Offset: 0x38C9C9C VA: 0x38C9C9C
	internal void <RefreshAvatarPreviewCoroutine>b__0(uint ticket, bool success, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_1 // TypeDefIndex: 22008
{

	// Fields
	public Object lightResObj; // 0x10
	public bool lightLoadDone; // 0x18

	// Methods

	// RVA: 0x38C9CD0 Offset: 0x38C9CD0 VA: 0x38C9CD0
	public void .ctor() { }

	// RVA: 0x38C9CD8 Offset: 0x38C9CD8 VA: 0x38C9CD8
	internal void <RefreshAvatarPreviewCoroutine>b__1(uint ticket, bool success, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 22009
{

	// Fields
	public UIHudShareController <>4__this; // 0x10
	public int width; // 0x18
	public int height; // 0x1C

	// Methods

	// RVA: 0x38C5FEC Offset: 0x38C5FEC VA: 0x38C5FEC
	public void .ctor() { }

	// RVA: 0x38C9D0C Offset: 0x38C9D0C VA: 0x38C9D0C
	internal void <CaptureAvatar>b__0(Texture2D texture2D) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 22010
{

	// Fields
	public byte[] pngBytes; // 0x10
	public UIHudShareController <>4__this; // 0x18
	public Action<byte[], string, string> <>9__1; // 0x20

	// Methods

	// RVA: 0x38C683C Offset: 0x38C683C VA: 0x38C683C
	public void .ctor() { }

	// RVA: 0x38CA1E8 Offset: 0x38CA1E8 VA: 0x38CA1E8
	internal void <RequestSaveToAlbum>b__0(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus auth, string error) { }

	// RVA: 0x38CA6AC Offset: 0x38CA6AC VA: 0x38CA6AC
	internal void <RequestSaveToAlbum>b__1(byte[] data, string nativeId, string saveError) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_1 // TypeDefIndex: 22011
{

	// Fields
	public string nativeId; // 0x10
	public string saveError; // 0x18
	public UIHudShareController.<>c__DisplayClass68_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x38CA7CC Offset: 0x38CA7CC VA: 0x38CA7CC
	public void .ctor() { }

	// RVA: 0x38CA7D4 Offset: 0x38CA7D4 VA: 0x38CA7D4
	internal void <RequestSaveToAlbum>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 22012
{

	// Fields
	public Transform parent; // 0x10
	public UIHudShareController <>4__this; // 0x18
	public bool done; // 0x20

	// Methods

	// RVA: 0x38CA800 Offset: 0x38CA800 VA: 0x38CA800
	public void .ctor() { }

	// RVA: 0x38CA808 Offset: 0x38CA808 VA: 0x38CA808
	internal void <LoadCallSignAvatarFrameRoutine>b__0(uint ticket, bool success, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 22013
{

	// Fields
	public UIHudShareController <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x38C9170 Offset: 0x38C9170 VA: 0x38C9170
	public void .ctor() { }

	// RVA: 0x38CA97C Offset: 0x38CA97C VA: 0x38CA97C
	internal void <OnSearchBtnClick>b__0() { }

	// RVA: 0x38CA9B0 Offset: 0x38CA9B0 VA: 0x38CA9B0
	internal bool <OnSearchBtnClick>b__1(FriendAccountInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureAvatarToTextureCoroutine>d__63 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22014
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudShareController <>4__this; // 0x20
	public Action<Texture2D> callback; // 0x28
	public int width; // 0x30
	public int height; // 0x34
	private Camera <avatarCamera>5__2; // 0x38
	private RenderTexture <renderTexture>5__3; // 0x40
	private bool <useTemporary>5__4; // 0x48
	private RenderTexture <originalTargetTexture>5__5; // 0x50
	private RenderTexture <currentRT>5__6; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38C60E8 Offset: 0x38C60E8 VA: 0x38C60E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38CA9EC Offset: 0x38CA9EC VA: 0x38CA9EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38CA9F0 Offset: 0x38CA9F0 VA: 0x38CA9F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38CB064 Offset: 0x38CB064 VA: 0x38CB064 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38CB06C Offset: 0x38CB06C VA: 0x38CB06C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38CB0AC Offset: 0x38CB0AC VA: 0x38CB0AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureNGUIWidget>d__70 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22015
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudShareController <>4__this; // 0x20
	public Action<byte[]> callback; // 0x28
	public UIWidget widget; // 0x30
	private Vector3 <originalQRCodeLocalPosition>5__2; // 0x38
	private Vector3 <originalHUDContainerLocalPosition>5__3; // 0x44
	private Vector3 <originalInfoContainerLocalPosition>5__4; // 0x50
	private Vector3 <originalHUDContainerLocalScale>5__5; // 0x5C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38C6C94 Offset: 0x38C6C94 VA: 0x38C6C94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38CB0B4 Offset: 0x38CB0B4 VA: 0x38CB0B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38CB0B8 Offset: 0x38CB0B8 VA: 0x38CB0B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38CBA50 Offset: 0x38CBA50 VA: 0x38CBA50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38CBA58 Offset: 0x38CBA58 VA: 0x38CBA58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38CBA98 Offset: 0x38CBA98 VA: 0x38CBA98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadCallSignAvatarFrameRoutine>d__74 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22016
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Transform parent; // 0x20
	public UIHudShareController <>4__this; // 0x28
	public ResourceID resId; // 0x30
	private UIHudShareController.<>c__DisplayClass74_0 <>8__1; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38C7A60 Offset: 0x38C7A60 VA: 0x38C7A60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38CBAA0 Offset: 0x38CBAA0 VA: 0x38CBAA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38CBAA4 Offset: 0x38CBAA4 VA: 0x38CBAA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38CBCC0 Offset: 0x38CBCC0 VA: 0x38CBCC0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38CBCC8 Offset: 0x38CBCC8 VA: 0x38CBCC8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38CBD08 Offset: 0x38CBD08 VA: 0x38CBD08 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshAvatarPreviewCoroutine>d__58 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22017
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudShareController <>4__this; // 0x20
	private UIHudShareController.<>c__DisplayClass58_0 <>8__1; // 0x28
	private UIHudShareController.<>c__DisplayClass58_1 <>8__2; // 0x30
	private uint <avatarId>5__2; // 0x38
	private List<uint> <clothList>5__3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38C54A4 Offset: 0x38C54A4 VA: 0x38C54A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38CBD10 Offset: 0x38CBD10 VA: 0x38CBD10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38CBD14 Offset: 0x38CBD14 VA: 0x38CBD14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38CCC90 Offset: 0x38CCC90 VA: 0x38CCC90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38CCC98 Offset: 0x38CCC98 VA: 0x38CCC98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38CCCD8 Offset: 0x38CCCD8 VA: 0x38CCCD8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

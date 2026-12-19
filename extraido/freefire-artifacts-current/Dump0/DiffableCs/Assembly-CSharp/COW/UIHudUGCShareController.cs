// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCShareController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18826
{

	// Fields
	protected UIHudUGCShareView m_View; // 0xF0
	private UIWorkshopMapItemController m_MapItemCtrl; // 0xF8
	private UIQRCodeController m_QRCodeCtrl; // 0x100
	private List<UIWorkshopModeTagController> m_Tags; // 0x108
	private UIUtils.ShareUrlType m_ShareUrlType; // 0x110
	private UIModelShare m_ModelShare; // 0x118
	private UIModelFriends m_ModelFriends; // 0x120
	private UIModelSceneEdit m_ModelEidt; // 0x128
	private UIModelQRCode m_ModelQRCode; // 0x130
	private SceneEditSlotInfo m_Info; // 0x138
	private UIUGCHotIndicatorController m_ShareHotCtrl; // 0x140
	private string m_Code; // 0x148
	private string m_LongCode; // 0x150
	private bool m_HasSearch; // 0x158
	private uint m_WinkCall; // 0x15C
	private List<FriendAccountInfo> m_CachedFriends; // 0x160
	private bool m_HasLoadShareBg; // 0x168
	private bool m_HasQRCode; // 0x169
	public bool TriggerShareActivity; // 0x16A

	// Properties
	public string ShareCode { get; }

	// Methods

	// RVA: 0x29034F8 Offset: 0x29034F8 VA: 0x29034F8
	public string get_ShareCode() { }

	// RVA: 0x2903558 Offset: 0x2903558 VA: 0x2903558
	public static ResourceID GetResourceID() { }

	// RVA: 0x2903604 Offset: 0x2903604 VA: 0x2903604 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2904208 Offset: 0x2904208 VA: 0x2904208 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x29042A0 Offset: 0x29042A0 VA: 0x29042A0
	public void SetViewData(SceneEditSlotInfo info) { }

	// RVA: 0x2905C60 Offset: 0x2905C60 VA: 0x2905C60
	private EventLogger.EventShare CreateShareLog(EventLogger.SharePlatform platform, bool isUseQRCode = false) { }

	// RVA: 0x2905DB4 Offset: 0x2905DB4 VA: 0x2905DB4
	private void LogShare(EventLogger.SharePlatform platform, bool success) { }

	// RVA: 0x2905EA0 Offset: 0x2905EA0 VA: 0x2905EA0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x29062F4 Offset: 0x29062F4 VA: 0x29062F4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2906368 Offset: 0x2906368 VA: 0x2906368 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29063CC Offset: 0x29063CC VA: 0x29063CC
	private void CopyToClipBoard() { }

	// RVA: 0x2906620 Offset: 0x2906620 VA: 0x2906620
	private void OnSaveMapQRCode() { }

	// RVA: 0x2906964 Offset: 0x2906964 VA: 0x2906964
	private void OnSaveMapQRCodeDone(string nativeId, string saveError, EventLogger.EventShare shareLog) { }

	[IteratorStateMachine]
	// RVA: 0x2906874 Offset: 0x2906874 VA: 0x2906874
	public IEnumerator CaptureNGUIWidget(UIWidget widget, Action<byte[]> callback) { }

	// RVA: 0x2904D6C Offset: 0x2904D6C VA: 0x2904D6C
	private void RefreshCodeLabel() { }

	// RVA: 0x2904ED0 Offset: 0x2904ED0 VA: 0x2904ED0
	private void RefreshCreatorLevelIcon(bool hasKolIcon) { }

	// RVA: 0x29051EC Offset: 0x29051EC VA: 0x29051EC
	private void RefreshCDNMap() { }

	// RVA: 0x2906C9C Offset: 0x2906C9C VA: 0x2906C9C
	private bool NeedSkipTag(string tagKey) { }

	// RVA: 0x29053E0 Offset: 0x29053E0 VA: 0x29053E0
	private void RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x2906DC0 Offset: 0x2906DC0 VA: 0x2906DC0
	private void OnLineClick() { }

	// RVA: 0x290701C Offset: 0x290701C VA: 0x290701C
	private void OnWhatsAppClick() { }

	// RVA: 0x29071F4 Offset: 0x29071F4 VA: 0x29071F4
	private void OnInstagramClick() { }

	// RVA: 0x29073CC Offset: 0x29073CC VA: 0x29073CC
	private void OnBindInviteClick() { }

	// RVA: 0x29075F0 Offset: 0x29075F0 VA: 0x29075F0
	private void OnOtherClick() { }

	// RVA: 0x29077C8 Offset: 0x29077C8 VA: 0x29077C8
	private void OnCopyLink() { }

	// RVA: 0x2906F98 Offset: 0x2906F98 VA: 0x2906F98
	private void DoneShare(bool success) { }

	// RVA: 0x290796C Offset: 0x290796C VA: 0x290796C
	private void SendShareEvent() { }

	// RVA: 0x2907A64 Offset: 0x2907A64 VA: 0x2907A64
	private void OnSearchBtnClick() { }

	// RVA: 0x2907F54 Offset: 0x2907F54 VA: 0x2907F54
	private void OnSearchInputChange() { }

	// RVA: 0x2908008 Offset: 0x2908008 VA: 0x2908008
	private void ResetSearchInput() { }

	// RVA: 0x2908248 Offset: 0x2908248 VA: 0x2908248
	private void OnSearchInputGetFocus() { }

	// RVA: 0x2905F38 Offset: 0x2905F38 VA: 0x2905F38
	private void RefreshFriendState() { }

	// RVA: 0x2908300 Offset: 0x2908300 VA: 0x2908300 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x290838C Offset: 0x290838C VA: 0x290838C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2908458 Offset: 0x2908458 VA: 0x2908458 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x290860C Offset: 0x290860C VA: 0x290860C Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x290867C Offset: 0x290867C VA: 0x290867C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2908708 Offset: 0x2908708 VA: 0x2908708
	private void <OnUIInit>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x2908714 Offset: 0x2908714 VA: 0x2908714
	private void <OpenItemController>b__54_0(bool success) { }

	// RVA: 0x2908720 Offset: 0x2908720 VA: 0x2908720
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2908728 Offset: 0x2908728 VA: 0x2908728
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2908730 Offset: 0x2908730 VA: 0x2908730
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2908738 Offset: 0x2908738 VA: 0x2908738
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2908740 Offset: 0x2908740 VA: 0x2908740
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 18821
{

	// Fields
	public UIHudUGCShareController <>4__this; // 0x10
	public EventLogger.EventShare shareLog; // 0x18
	public Action<byte[], string, string> <>9__2; // 0x20

	// Methods

	// RVA: 0x290686C Offset: 0x290686C VA: 0x290686C
	public void .ctor() { }

	// RVA: 0x2908748 Offset: 0x2908748 VA: 0x2908748
	internal void <OnSaveMapQRCode>b__0(byte[] pngBytes) { }

	// RVA: 0x29088B8 Offset: 0x29088B8 VA: 0x29088B8
	internal void <OnSaveMapQRCode>b__2(byte[] data, string nativeId, string saveError) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_1 // TypeDefIndex: 18822
{

	// Fields
	public byte[] pngBytes; // 0x10
	public UIHudUGCShareController.<>c__DisplayClass31_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x29088B0 Offset: 0x29088B0 VA: 0x29088B0
	public void .ctor() { }

	// RVA: 0x29089D8 Offset: 0x29089D8 VA: 0x29089D8
	internal void <OnSaveMapQRCode>b__1(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus auth, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_2 // TypeDefIndex: 18823
{

	// Fields
	public string nativeId; // 0x10
	public string saveError; // 0x18
	public UIHudUGCShareController.<>c__DisplayClass31_0 CS$<>8__locals2; // 0x20

	// Methods

	// RVA: 0x2908E58 Offset: 0x2908E58 VA: 0x2908E58
	public void .ctor() { }

	// RVA: 0x2908E60 Offset: 0x2908E60 VA: 0x2908E60
	internal void <OnSaveMapQRCode>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 18824
{

	// Fields
	public UIHudUGCShareController <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x2908E94 Offset: 0x2908E94 VA: 0x2908E94
	public void .ctor() { }

	// RVA: 0x2908E9C Offset: 0x2908E9C VA: 0x2908E9C
	internal void <OnSearchBtnClick>b__0() { }

	// RVA: 0x2908ED0 Offset: 0x2908ED0 VA: 0x2908ED0
	internal bool <OnSearchBtnClick>b__1(FriendAccountInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureNGUIWidget>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18825
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUGCShareController <>4__this; // 0x20
	public UIWidget widget; // 0x28
	public Action<byte[]> callback; // 0x30
	private Vector3 <originalLocalPosition>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2908F0C Offset: 0x2908F0C VA: 0x2908F0C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2908F38 Offset: 0x2908F38 VA: 0x2908F38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2908F3C Offset: 0x2908F3C VA: 0x2908F3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2909328 Offset: 0x2909328 VA: 0x2909328 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2909330 Offset: 0x2909330 VA: 0x2909330 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2909370 Offset: 0x2909370 VA: 0x2909370 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

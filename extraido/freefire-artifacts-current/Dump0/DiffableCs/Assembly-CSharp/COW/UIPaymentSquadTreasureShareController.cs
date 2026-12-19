// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureShareController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16818
{

	// Fields
	private UIPaymentSquadTreasureShareView m_View; // 0xF0
	private UIQRCodeController m_QRCodeCtrl; // 0xF8
	private UIUtils.ShareUrlType m_ShareUrlType; // 0x100
	private UIModelShare m_ModelShare; // 0x108
	private UIModelFriends m_ModelFriends; // 0x110
	private UIModelQRCode m_ModelQRCode; // 0x118
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0x120
	private TopUpTeam m_Info; // 0x128
	private string m_Code; // 0x130
	private bool m_HasSearch; // 0x138
	private uint m_WinkCall; // 0x13C
	private List<FriendAccountInfo> m_CachedFriends; // 0x140
	private List<object> m_CachedShareInfos; // 0x148
	public bool TriggerShareActivity; // 0x150
	private ulong m_GroupId; // 0x158
	private uint m_SettingSquadNumber; // 0x160
	private bool m_HasLoadShareBg; // 0x164
	private List<UIPaymentSquadTreasureTeammateItemController> m_MemberItemList; // 0x168
	private UIPaymentSquadTreasureShareController.PendingShareType m_PendingShareType; // 0x170
	private bool m_Shared; // 0x174

	// Properties
	public string ShareCode { get; }
	public ulong GroupId { get; }

	// Methods

	// RVA: 0x1F4AE74 Offset: 0x1F4AE74 VA: 0x1F4AE74
	public string get_ShareCode() { }

	// RVA: 0x1F4AED4 Offset: 0x1F4AED4 VA: 0x1F4AED4
	public ulong get_GroupId() { }

	// RVA: 0x1F4AF34 Offset: 0x1F4AF34 VA: 0x1F4AF34
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F4AFE8 Offset: 0x1F4AFE8 VA: 0x1F4AFE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F4BA54 Offset: 0x1F4BA54 VA: 0x1F4BA54 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1F4C0FC Offset: 0x1F4C0FC VA: 0x1F4C0FC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F4C170 Offset: 0x1F4C170 VA: 0x1F4C170 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F4C1D4 Offset: 0x1F4C1D4 VA: 0x1F4C1D4
	public void SetViewData(TopUpTeam info) { }

	// RVA: 0x1F4CCD8 Offset: 0x1F4CCD8 VA: 0x1F4CCD8
	private void RefreshQRCode() { }

	// RVA: 0x1F4C36C Offset: 0x1F4C36C VA: 0x1F4C36C
	private void CheckAndRequestInTeamAccountIds() { }

	// RVA: 0x1F4CE9C Offset: 0x1F4CE9C VA: 0x1F4CE9C
	private void RefreshShareInfoList() { }

	// RVA: 0x1F4CFDC Offset: 0x1F4CFDC VA: 0x1F4CFDC
	private void CopyToClipBoard() { }

	// RVA: 0x1F4D1B4 Offset: 0x1F4D1B4 VA: 0x1F4D1B4
	private void OnSaveMapQRCode() { }

	// RVA: 0x1F4D490 Offset: 0x1F4D490 VA: 0x1F4D490
	private void SaveToAlbum(byte[] pngBytes) { }

	// RVA: 0x1F4D5E0 Offset: 0x1F4D5E0 VA: 0x1F4D5E0
	private void ShareToPlatform(byte[] pngBytes) { }

	// RVA: 0x1F4D954 Offset: 0x1F4D954 VA: 0x1F4D954
	private void OnSaveMapQRCodeDone(string nativeId, string saveError) { }

	[IteratorStateMachine]
	// RVA: 0x1F4D3A4 Offset: 0x1F4D3A4 VA: 0x1F4D3A4
	public IEnumerator CaptureNGUIWidget(UIWidget widget, Action<byte[]> callback) { }

	[IDTag(1)]
	// RVA: 0x1F4C694 Offset: 0x1F4C694 VA: 0x1F4C694
	private void RefreshTeamInfo() { }

	// RVA: 0x1F4DBF4 Offset: 0x1F4DBF4 VA: 0x1F4DBF4
	private void RefreshTeamName() { }

	// RVA: 0x1F4CA94 Offset: 0x1F4CA94 VA: 0x1F4CA94
	private void RefreshTeamStateView() { }

	// RVA: 0x1F4DD9C Offset: 0x1F4DD9C VA: 0x1F4DD9C
	private void InitTeammateItem(uint teammateNum) { }

	[IDTag(0)]
	// RVA: 0x1F4DFAC Offset: 0x1F4DFAC VA: 0x1F4DFAC
	private void RefreshTeamInfo(TopUpTeam topUpTeam) { }

	// RVA: 0x1F4D870 Offset: 0x1F4D870 VA: 0x1F4D870
	private void OnShareClick(UIPaymentSquadTreasureShareController.PendingShareType type) { }

	// RVA: 0x1F4E43C Offset: 0x1F4E43C VA: 0x1F4E43C
	private void OnLineClick() { }

	// RVA: 0x1F4E734 Offset: 0x1F4E734 VA: 0x1F4E734
	private void OnWhatsAppClick() { }

	// RVA: 0x1F4EA2C Offset: 0x1F4EA2C VA: 0x1F4EA2C
	private void OnInstagramClick() { }

	// RVA: 0x1F4ED24 Offset: 0x1F4ED24 VA: 0x1F4ED24
	private void OnBindInviteClick() { }

	// RVA: 0x1F4EDD0 Offset: 0x1F4EDD0 VA: 0x1F4EDD0
	private void OnOtherClick() { }

	// RVA: 0x1F4F7A4 Offset: 0x1F4F7A4 VA: 0x1F4F7A4
	private void OnCopyLink() { }

	// RVA: 0x1F4F108 Offset: 0x1F4F108 VA: 0x1F4F108
	private void DoneShare(bool success, EventLogger.SharePlatform sharePlatform) { }

	// RVA: 0x1F4F9C0 Offset: 0x1F4F9C0 VA: 0x1F4F9C0
	private void SendShareEvent() { }

	// RVA: 0x1F4FCAC Offset: 0x1F4FCAC VA: 0x1F4FCAC
	private void OnSearchBtnClick() { }

	// RVA: 0x1F501A4 Offset: 0x1F501A4 VA: 0x1F501A4
	private void OnSearchInputChange() { }

	// RVA: 0x1F50258 Offset: 0x1F50258 VA: 0x1F50258
	private void ResetSearchInput() { }

	// RVA: 0x1F50498 Offset: 0x1F50498 VA: 0x1F50498
	private void OnSearchInputGetFocus() { }

	// RVA: 0x1F4BAEC Offset: 0x1F4BAEC VA: 0x1F4BAEC
	private void RefreshFriendState() { }

	// RVA: 0x1F50550 Offset: 0x1F50550 VA: 0x1F50550
	private List<object> GetShareChannelInfos() { }

	// RVA: 0x1F507F8 Offset: 0x1F507F8 VA: 0x1F507F8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F508B8 Offset: 0x1F508B8 VA: 0x1F508B8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F50AE0 Offset: 0x1F50AE0 VA: 0x1F50AE0 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F50C30 Offset: 0x1F50C30 VA: 0x1F50C30 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F4F238 Offset: 0x1F4F238 VA: 0x1F4F238
	private void ShareBindInviteWithPlatformType(ShareSettingDesc share) { }

	// RVA: 0x1F4F858 Offset: 0x1F4F858 VA: 0x1F4F858
	private object[] GetSharePayload() { }

	// RVA: 0x1F50CA0 Offset: 0x1F50CA0 VA: 0x1F50CA0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F50DD4 Offset: 0x1F50DD4 VA: 0x1F50DD4
	private void <OnUIInit>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x1F50E38 Offset: 0x1F50E38 VA: 0x1F50E38
	private void <OnUIInit>b__26_1() { }

	[CompilerGenerated]
	// RVA: 0x1F50E9C Offset: 0x1F50E9C VA: 0x1F50E9C
	private void <OnUIInit>b__26_2() { }

	[CompilerGenerated]
	// RVA: 0x1F50F00 Offset: 0x1F50F00 VA: 0x1F50F00
	private void <OnUIInit>b__26_3() { }

	[CompilerGenerated]
	// RVA: 0x1F50F64 Offset: 0x1F50F64 VA: 0x1F50F64
	private void <OnUIInit>b__26_4() { }

	[CompilerGenerated]
	// RVA: 0x1F50FC8 Offset: 0x1F50FC8 VA: 0x1F50FC8
	private void <OnSaveMapQRCode>b__35_0(byte[] pngBytes) { }

	// RVA: 0x1F50FE0 Offset: 0x1F50FE0 VA: 0x1F50FE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F50FE8 Offset: 0x1F50FE8 VA: 0x1F50FE8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1F50FF0 Offset: 0x1F50FF0 VA: 0x1F50FF0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F50FF8 Offset: 0x1F50FF8 VA: 0x1F50FF8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PendingShareType // TypeDefIndex: 16811
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentSquadTreasureShareController.PendingShareType None = 0;
	public const UIPaymentSquadTreasureShareController.PendingShareType Line = 1;
	public const UIPaymentSquadTreasureShareController.PendingShareType WhatsApp = 2;
	public const UIPaymentSquadTreasureShareController.PendingShareType Instagram = 3;
	public const UIPaymentSquadTreasureShareController.PendingShareType BindInvite = 4;
	public const UIPaymentSquadTreasureShareController.PendingShareType Other = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16812
{

	// Fields
	public static readonly UIPaymentSquadTreasureShareController.<>c <>9; // 0x0
	public static Comparison<TopUpMember> <>9__44_0; // 0x8
	public static Action<HttpErrorCode, object> <>9__53_0; // 0x10

	// Methods

	// RVA: 0x1F51000 Offset: 0x1F51000 VA: 0x1F51000
	private static void .cctor() { }

	// RVA: 0x1F51064 Offset: 0x1F51064 VA: 0x1F51064
	public void .ctor() { }

	// RVA: 0x1F5106C Offset: 0x1F5106C VA: 0x1F5106C
	internal int <RefreshTeamInfo>b__44_0(TopUpMember a, TopUpMember b) { }

	// RVA: 0x1F51098 Offset: 0x1F51098 VA: 0x1F51098
	internal void <SendShareEvent>b__53_0(HttpErrorCode errCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 16813
{

	// Fields
	public byte[] pngBytes; // 0x10
	public UIPaymentSquadTreasureShareController <>4__this; // 0x18
	public Action<byte[], string, string> <>9__1; // 0x20

	// Methods

	// RVA: 0x1F4D5D8 Offset: 0x1F4D5D8 VA: 0x1F4D5D8
	public void .ctor() { }

	// RVA: 0x1F5109C Offset: 0x1F5109C VA: 0x1F5109C
	internal void <SaveToAlbum>b__0(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus auth, string error) { }

	// RVA: 0x1F51500 Offset: 0x1F51500 VA: 0x1F51500
	internal void <SaveToAlbum>b__1(byte[] data, string nativeId, string saveError) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_1 // TypeDefIndex: 16814
{

	// Fields
	public string nativeId; // 0x10
	public string saveError; // 0x18
	public UIPaymentSquadTreasureShareController.<>c__DisplayClass36_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x1F51620 Offset: 0x1F51620 VA: 0x1F51620
	public void .ctor() { }

	// RVA: 0x1F51628 Offset: 0x1F51628 VA: 0x1F51628
	internal void <SaveToAlbum>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 16815
{

	// Fields
	public bool isTitleDownloaded; // 0x10
	public UIPaymentSquadTreasureShareController <>4__this; // 0x18
	public bool isShareDownloaded; // 0x20

	// Methods

	// RVA: 0x1F4DBEC Offset: 0x1F4DBEC VA: 0x1F4DBEC
	public void .ctor() { }

	// RVA: 0x1F51654 Offset: 0x1F51654 VA: 0x1F51654
	internal void <RefreshTeamInfo>b__0() { }

	// RVA: 0x1F5167C Offset: 0x1F5167C VA: 0x1F5167C
	internal void <RefreshTeamInfo>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 16816
{

	// Fields
	public UIPaymentSquadTreasureShareController <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x1F5019C Offset: 0x1F5019C VA: 0x1F5019C
	public void .ctor() { }

	// RVA: 0x1F516A4 Offset: 0x1F516A4 VA: 0x1F516A4
	internal void <OnSearchBtnClick>b__0() { }

	// RVA: 0x1F516D8 Offset: 0x1F516D8 VA: 0x1F516D8
	internal bool <OnSearchBtnClick>b__1(FriendAccountInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureNGUIWidget>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16817
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentSquadTreasureShareController <>4__this; // 0x20
	public UIWidget widget; // 0x28
	public Action<byte[]> callback; // 0x30
	private Vector3 <originalLocalPosition>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F4DBC0 Offset: 0x1F4DBC0 VA: 0x1F4DBC0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F51714 Offset: 0x1F51714 VA: 0x1F51714 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F51718 Offset: 0x1F51718 VA: 0x1F51718 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F51B20 Offset: 0x1F51B20 VA: 0x1F51B20 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F51B28 Offset: 0x1F51B28 VA: 0x1F51B28 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F51B68 Offset: 0x1F51B68 VA: 0x1F51B68 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

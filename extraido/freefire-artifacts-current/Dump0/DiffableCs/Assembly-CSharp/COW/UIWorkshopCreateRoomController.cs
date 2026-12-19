// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWorkshopCreateRoomController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23907
{

	// Fields
	protected UIWorkshopCreateRoomView m_View; // 0xF0
	protected UIModelCustomRoom m_CustomRoomModel; // 0xF8
	protected UIModelSceneEdit m_SceneEditModel; // 0x100
	protected UIModelUGCPremium m_UGCPremium; // 0x108
	protected uint m_MapConfigId; // 0x110
	protected string m_Name; // 0x118
	protected string m_Code; // 0x120
	protected uint m_MemberNum; // 0x128
	protected uint m_RoomSetting; // 0x12C
	protected uint m_RoomSetting2; // 0x130
	protected uint m_RoomSetting3; // 0x134
	protected UIUGCStandardDrawerTabController m_TabCtrl; // 0x138
	protected UIRoomCardListController m_RoomCardCtrl; // 0x140
	protected UIPopMenuSmallControler m_SelectWorkshopCtrl; // 0x148
	protected UIWorkshopCreateRoomSettingCSAdController m_CSAdController; // 0x150
	protected UIWorkShopMapInfoDetailController m_WorkshopMapInfoCtrl; // 0x158
	protected UIUGCHotIndicatorController m_HotCtrl; // 0x160
	protected UIRoomParamsMainController m_RoomParamsCtrl; // 0x168
	protected UIUGCLikeIndicatorController m_LikeIndicatorCtrl; // 0x170
	protected uint m_RoomType; // 0x178
	protected bool m_IsDetermined; // 0x17C
	protected const int ROOM_CODE_MAX_LENGTH = 10;
	protected List<PopMenuData> m_PopMenuData; // 0x180
	private List<UIWorkshopModeTagController> m_Tags; // 0x188
	protected SceneEditSlotInfo m_CurWorkShopInfo; // 0x190
	protected UIModelSceneEdit.EWorkShopCreateRoomSrc m_CurrentSrc; // 0x198
	private int m_CurrentSrcIndex; // 0x19C
	protected bool m_NeedDefaultSelect; // 0x1A0
	protected bool m_NeedCode; // 0x1A1
	protected EUGCScene m_UGCScene; // 0x1A4
	protected Dictionary<int, int> m_RoomSrcIndexDic; // 0x1A8
	protected bool m_IsRoomSetting; // 0x1B0
	protected Dictionary<string, IKKNEDGDNIN> m_RoomCustomParamsDict; // 0x1B8
	protected IKKNEDGDNIN m_RoomCustomParamsSettingData; // 0x1C0
	private Dictionary<string, string> m_RoomCustomParamLocDict; // 0x1C8
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x1D0
	private UnityWebRequestAsyncOperation m_UnityWebRequest; // 0x1D8
	protected UGCSimpleDownloadTask m_ResDownloadTask; // 0x1E0
	private bool m_IsSmallSizeResAutoDownloadStarted; // 0x1E8
	public bool NeedSetDefaultUI; // 0x1E9

	// Methods

	// RVA: 0x4196114 Offset: 0x4196114 VA: 0x4196114
	public static ResourceID GetResourceID() { }

	// RVA: 0x41961C0 Offset: 0x41961C0 VA: 0x41961C0 Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x4197994 Offset: 0x4197994 VA: 0x4197994
	private IEnumerator InitDefaultUI() { }

	// RVA: 0x4197A70 Offset: 0x4197A70 VA: 0x4197A70 Slot: 82
	protected virtual void OnInit() { }

	// RVA: 0x4197C8C Offset: 0x4197C8C VA: 0x4197C8C Slot: 83
	protected virtual void SetDefaultUI() { }

	// RVA: 0x4198C58 Offset: 0x4198C58 VA: 0x4198C58 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x41973F0 Offset: 0x41973F0 VA: 0x41973F0
	private void InitUGCStandardTabs() { }

	// RVA: 0x4197B48 Offset: 0x4197B48 VA: 0x4197B48
	private void InitDefaultGameSettings() { }

	// RVA: 0x419715C Offset: 0x419715C VA: 0x419715C
	private void RefreshRoomCard() { }

	// RVA: 0x41971FC Offset: 0x41971FC VA: 0x41971FC
	private void InitPopMenus() { }

	// RVA: 0x4197E34 Offset: 0x4197E34 VA: 0x4197E34
	protected void GenerateWorkshopMenuData() { }

	// RVA: 0x41989A4 Offset: 0x41989A4 VA: 0x41989A4
	protected void OnSrcTypeSelected(object obj) { }

	// RVA: 0x4198F48 Offset: 0x4198F48 VA: 0x4198F48
	protected void RefreshWorkShopList(List<SceneEditSlotInfo> mapdata) { }

	// RVA: 0x419926C Offset: 0x419926C VA: 0x419926C
	protected List<SceneEditSlotInfo> FilterWorkShopList(List<SceneEditSlotInfo> data) { }

	// RVA: 0x41996C0 Offset: 0x41996C0 VA: 0x41996C0
	private void RefreshConfirmBtn() { }

	// RVA: 0x4199BA8 Offset: 0x4199BA8 VA: 0x4199BA8 Slot: 84
	protected virtual string GetConfirmBtnLabel() { }

	// RVA: 0x4199B40 Offset: 0x4199B40 VA: 0x4199B40
	private EInventory.ItemSubType GetCurrentRoomCardType() { }

	// RVA: 0x4199C54 Offset: 0x4199C54 VA: 0x4199C54
	protected bool RoomTypeRelatedCheck() { }

	// RVA: 0x4199E4C Offset: 0x4199E4C VA: 0x4199E4C Slot: 85
	protected virtual void CalMapConfig() { }

	// RVA: 0x4199F6C Offset: 0x4199F6C VA: 0x4199F6C
	protected uint CalWorkshopMap() { }

	// RVA: 0x4199FE0 Offset: 0x4199FE0 VA: 0x4199FE0
	protected uint CalWorkshopGameMode() { }

	// RVA: 0x419A064 Offset: 0x419A064 VA: 0x419A064
	private void RefreshMapInfo() { }

	[IteratorStateMachine]
	// RVA: 0x419A868 Offset: 0x419A868 VA: 0x419A868
	private IEnumerator InfoTableReposition() { }

	// RVA: 0x419A944 Offset: 0x419A944 VA: 0x419A944
	private bool NeedSkipTag(string tagKey) { }

	[IteratorStateMachine]
	// RVA: 0x419A77C Offset: 0x419A77C VA: 0x419A77C
	private IEnumerator RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x4198E08 Offset: 0x4198E08 VA: 0x4198E08
	private void OnRoomSettingClick() { }

	// RVA: 0x419AAD0 Offset: 0x419AAD0 VA: 0x419AAD0
	private void OnCSAdSettingClick() { }

	// RVA: 0x419ACE8 Offset: 0x419ACE8 VA: 0x419ACE8
	private void OnCustomRoomParamsClick() { }

	// RVA: 0x419AA5C Offset: 0x419AA5C VA: 0x419AA5C
	private void RepositionAllSettings() { }

	// RVA: 0x419B000 Offset: 0x419B000 VA: 0x419B000
	private void SetGameModeSpecificUI() { }

	// RVA: 0x419AE28 Offset: 0x419AE28 VA: 0x419AE28
	private void UpdateBtnGrid() { }

	// RVA: 0x419B388 Offset: 0x419B388 VA: 0x419B388
	public void SetWorkShopViewData(SceneEditSlotInfo info, EUGCScene scene) { }

	// RVA: 0x419B5CC Offset: 0x419B5CC VA: 0x419B5CC
	public void SetUGCScene(EUGCScene scene) { }

	// RVA: 0x41994A8 Offset: 0x41994A8 VA: 0x41994A8
	protected void OnWorkshopSelected(UiWorkshopCreateRoomItemSelectedContext ctx) { }

	// RVA: 0x419AC78 Offset: 0x419AC78 VA: 0x419AC78
	protected bool IsCSMode() { }

	// RVA: 0x419BEA0 Offset: 0x419BEA0 VA: 0x419BEA0
	protected void OnBtnConfirm() { }

	// RVA: 0x419C494 Offset: 0x419C494 VA: 0x419C494
	private void CreateRoom() { }

	// RVA: 0x419C788 Offset: 0x419C788 VA: 0x419C788
	protected void CheckAndRecordSelect() { }

	// RVA: 0x419B634 Offset: 0x419B634 VA: 0x419B634
	protected bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x419C818 Offset: 0x419C818 VA: 0x419C818
	private void OnUGCResDownloaderClick() { }

	// RVA: 0x419C8B0 Offset: 0x419C8B0 VA: 0x419C8B0
	private void CloseUI() { }

	// RVA: 0x419C914 Offset: 0x419C914 VA: 0x419C914
	private void OnBtnFullPreview() { }

	// RVA: 0x419CB54 Offset: 0x419CB54 VA: 0x419CB54
	private void OnBtnAuthor() { }

	// RVA: 0x419CBB0 Offset: 0x419CBB0 VA: 0x419CBB0
	private void OnBtnClose() { }

	// RVA: 0x419CC14 Offset: 0x419CC14 VA: 0x419CC14
	private void OnBtnReset() { }

	// RVA: 0x419CDA0 Offset: 0x419CDA0 VA: 0x419CDA0
	protected void OnOFFBtnClick() { }

	// RVA: 0x419CE24 Offset: 0x419CE24 VA: 0x419CE24
	protected void OnONBtnClick() { }

	// RVA: 0x419CEAC Offset: 0x419CEAC VA: 0x419CEAC
	protected void OnDisclaimBtnClick() { }

	// RVA: 0x419D0D8 Offset: 0x419D0D8 VA: 0x419D0D8
	private void OnClickVipIcon() { }

	// RVA: 0x419D204 Offset: 0x419D204 VA: 0x419D204 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x419DB70 Offset: 0x419DB70 VA: 0x419DB70 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x419DCC0 Offset: 0x419DCC0 VA: 0x419DCC0 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x419DDA0 Offset: 0x419DDA0 VA: 0x419DDA0 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x419DE10 Offset: 0x419DE10 VA: 0x419DE10
	private void Update() { }

	// RVA: 0x419D9F0 Offset: 0x419D9F0 VA: 0x419D9F0
	public void DownLoadOneFile(string url, string workshopCode) { }

	// RVA: 0x4198D7C Offset: 0x4198D7C VA: 0x4198D7C
	private void DisposeUnityWebRequest() { }

	// RVA: 0x419D968 Offset: 0x419D968 VA: 0x419D968
	private bool IsCurrentWorkShopRoom(string workshopCode) { }

	// RVA: 0x419DFC0 Offset: 0x419DFC0 VA: 0x419DFC0
	public void RefreshCurrentRoomParamsLoc(byte[] data) { }

	// RVA: 0x419E274 Offset: 0x419E274 VA: 0x419E274
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x419E40C Offset: 0x419E40C VA: 0x419E40C
	private bool <OnSrcTypeSelected>b__53_0(SceneEditSlotInfo slotinfo) { }

	[CompilerGenerated]
	// RVA: 0x419E490 Offset: 0x419E490 VA: 0x419E490
	private void <OnBtnReset>b__86_0() { }

	// RVA: 0x419E59C Offset: 0x419E59C VA: 0x419E59C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x419E5A4 Offset: 0x419E5A4 VA: 0x419E5A4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UGCTab // TypeDefIndex: 23900
{

	// Fields
	public int value__; // 0x0
	public const UIWorkshopCreateRoomController.UGCTab None = 0;
	public const UIWorkshopCreateRoomController.UGCTab Rooms = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UGCSubTab // TypeDefIndex: 23901
{

	// Fields
	public int value__; // 0x0
	public const UIWorkshopCreateRoomController.UGCSubTab None = 0;
	public const UIWorkshopCreateRoomController.UGCSubTab AdvanceSetting = 1;
	public const UIWorkshopCreateRoomController.UGCSubTab CustomParams = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23902
{

	// Fields
	public static readonly UIWorkshopCreateRoomController.<>c <>9; // 0x0
	public static Predicate<SceneEditSlotInfo> <>9__91_0; // 0x8

	// Methods

	// RVA: 0x419E5AC Offset: 0x419E5AC VA: 0x419E5AC
	private static void .cctor() { }

	// RVA: 0x419E610 Offset: 0x419E610 VA: 0x419E610
	public void .ctor() { }

	// RVA: 0x419E618 Offset: 0x419E618 VA: 0x419E618
	internal bool <OnDataChanged>b__91_0(SceneEditSlotInfo slotinfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 23903
{

	// Fields
	public string wscode; // 0x10

	// Methods

	// RVA: 0x41996B8 Offset: 0x41996B8 VA: 0x41996B8
	public void .ctor() { }

	// RVA: 0x419E674 Offset: 0x419E674 VA: 0x419E674
	internal bool <RefreshWorkShopList>b__0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InfoTableReposition>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23904
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWorkshopCreateRoomController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x419A918 Offset: 0x419A918 VA: 0x419A918
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x419E698 Offset: 0x419E698 VA: 0x419E698 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x419E69C Offset: 0x419E69C VA: 0x419E69C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x419E788 Offset: 0x419E788 VA: 0x419E788 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x419E790 Offset: 0x419E790 VA: 0x419E790 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x419E7D0 Offset: 0x419E7D0 VA: 0x419E7D0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDefaultUI>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23905
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWorkshopCreateRoomController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4197A44 Offset: 0x4197A44 VA: 0x4197A44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x419E7D8 Offset: 0x419E7D8 VA: 0x419E7D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x419E7DC Offset: 0x419E7DC VA: 0x419E7DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x419E87C Offset: 0x419E87C VA: 0x419E87C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x419E884 Offset: 0x419E884 VA: 0x419E884 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x419E8C4 Offset: 0x419E8C4 VA: 0x419E8C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTags>d__66 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23906
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWorkshopCreateRoomController <>4__this; // 0x20
	public uint[] limitTagsInfo; // 0x28
	public uint[] tagsInfo; // 0x30
	private int <MaxTagNum>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x419AA30 Offset: 0x419AA30 VA: 0x419AA30
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x419E8CC Offset: 0x419E8CC VA: 0x419E8CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x419E8D0 Offset: 0x419E8D0 VA: 0x419E8D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x419F034 Offset: 0x419F034 VA: 0x419F034 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x419F03C Offset: 0x419F03C VA: 0x419F03C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x419F07C Offset: 0x419F07C VA: 0x419F07C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

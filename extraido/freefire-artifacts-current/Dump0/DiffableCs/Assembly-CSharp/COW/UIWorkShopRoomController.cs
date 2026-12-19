// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkShopRoomController : UIRoomBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23940
{

	// Fields
	private List<CommonPopMenuData> m_PopMenuDataList; // 0x218
	private UIModelSceneEdit m_ModelSceneEdit; // 0x220
	private List<UIRoomParamsInRoomItemController> m_ParamsCtrls; // 0x228
	private bool hasOpenChildMapInfo; // 0x230
	private List<UIWorkshopModeTagController> m_Tags; // 0x238
	private static readonly string UGCAutoMathSwitch; // 0x0
	private UIWorkShopMapInfoDetailController m_WorkshopMapInfoCtrl; // 0x240
	private UnityWebRequestAsyncOperation m_UnityWebRequest; // 0x248
	private Vector2 m_WorkshopDesc1DefaultPos; // 0x250
	private Vector2 m_WorkShopInfoTableDefaultPos; // 0x258
	private Vector2 m_CustomParamsDefaultPos; // 0x260
	private Vector2 m_CustomPanelDefaultSize; // 0x268

	// Methods

	// RVA: 0x41E9180 Offset: 0x41E9180 VA: 0x41E9180
	public static ResourceID GetResourceID() { }

	// RVA: 0x41E922C Offset: 0x41E922C VA: 0x41E922C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41EA23C Offset: 0x41EA23C VA: 0x41EA23C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x41EAD30 Offset: 0x41EAD30 VA: 0x41EAD30 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x41EAF9C Offset: 0x41EAF9C VA: 0x41EAF9C Slot: 95
	protected override void MatchMaking() { }

	// RVA: 0x41EC268 Offset: 0x41EC268 VA: 0x41EC268
	public void MatchMakingWithOutPreCheck() { }

	// RVA: 0x41EC9EC Offset: 0x41EC9EC VA: 0x41EC9EC
	private void OnAutoMatchClick() { }

	// RVA: 0x41E9EAC Offset: 0x41E9EAC VA: 0x41E9EAC
	private void InitPopMenuDataList() { }

	// RVA: 0x41ECBCC Offset: 0x41ECBCC VA: 0x41ECBCC Slot: 87
	protected override bool IsShowInviteBtn() { }

	// RVA: 0x41ECC2C Offset: 0x41ECC2C VA: 0x41ECC2C Slot: 88
	protected override bool IsShowOB() { }

	// RVA: 0x41ECC8C Offset: 0x41ECC8C VA: 0x41ECC8C Slot: 90
	protected override bool IsShowInfoPanelOpenBtn() { }

	// RVA: 0x41ECCEC Offset: 0x41ECCEC VA: 0x41ECCEC Slot: 89
	protected override bool IsShowToggleDisplayTypeBtn() { }

	// RVA: 0x41ECD48 Offset: 0x41ECD48 VA: 0x41ECD48 Slot: 91
	protected override bool IsShowLoadOut() { }

	// RVA: 0x41ECDA8 Offset: 0x41ECDA8 VA: 0x41ECDA8 Slot: 92
	protected override EInventory.ItemSubType RoomCardType() { }

	// RVA: 0x41ECE10 Offset: 0x41ECE10 VA: 0x41ECE10 Slot: 86
	protected override void RefreshRoomCard() { }

	// RVA: 0x41ECF38 Offset: 0x41ECF38 VA: 0x41ECF38 Slot: 97
	protected override void OnBtnGameStartCallBack() { }

	// RVA: 0x41ED130 Offset: 0x41ED130 VA: 0x41ED130
	private void DownLoadFailed() { }

	// RVA: 0x41ED190 Offset: 0x41ED190 VA: 0x41ED190
	private void ShowDownLoadFailedWnd() { }

	// RVA: 0x41ED538 Offset: 0x41ED538 VA: 0x41ED538 Slot: 96
	protected override string GetCurrentGameStartInfo() { }

	// RVA: 0x41ED854 Offset: 0x41ED854 VA: 0x41ED854 Slot: 99
	protected override void OnBtnCustomize() { }

	// RVA: 0x41EDAF8 Offset: 0x41EDAF8 VA: 0x41EDAF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41EDDAC Offset: 0x41EDDAC VA: 0x41EDDAC Slot: 82
	protected override void RefreshUIData(bool mapModeChanged) { }

	// RVA: 0x41EF3D8 Offset: 0x41EF3D8 VA: 0x41EF3D8
	private void OnAuthorBtnClick() { }

	// RVA: 0x41EF5B4 Offset: 0x41EF5B4 VA: 0x41EF5B4
	private void OnPreviewClick() { }

	// RVA: 0x41EF934 Offset: 0x41EF934 VA: 0x41EF934
	protected void OnShowDisclaimer() { }

	// RVA: 0x41EFB60 Offset: 0x41EFB60 VA: 0x41EFB60
	private void OnWorkShopShareClick() { }

	// RVA: 0x41EFC20 Offset: 0x41EFC20 VA: 0x41EFC20
	private void ShareWorkShopCode(object data) { }

	// RVA: 0x41EFE7C Offset: 0x41EFE7C VA: 0x41EFE7C
	private bool HasCustomParaRoom() { }

	// RVA: 0x41EFF34 Offset: 0x41EFF34 VA: 0x41EFF34
	private void OnSubscriptionBtnClick() { }

	// RVA: 0x41F016C Offset: 0x41F016C VA: 0x41F016C
	private void ShowConfirmWindow() { }

	// RVA: 0x41F0428 Offset: 0x41F0428 VA: 0x41F0428
	private void OnOkBtnClick() { }

	// RVA: 0x41F05AC Offset: 0x41F05AC VA: 0x41F05AC
	private void OnCancelBtnClick() { }

	// RVA: 0x41F07B0 Offset: 0x41F07B0 VA: 0x41F07B0
	private void OnCopyCodeBtnClick() { }

	// RVA: 0x41F09FC Offset: 0x41F09FC VA: 0x41F09FC
	private void OnOtherBtnClick() { }

	// RVA: 0x41F0B28 Offset: 0x41F0B28 VA: 0x41F0B28 Slot: 100
	protected override void OnInfoPanelOpenClick() { }

	// RVA: 0x41F0D94 Offset: 0x41F0D94 VA: 0x41F0D94 Slot: 101
	protected override void OnInfoPanelCloseClick() { }

	// RVA: 0x41F0FCC Offset: 0x41F0FCC VA: 0x41F0FCC
	private void Report(object data) { }

	// RVA: 0x41F11B0 Offset: 0x41F11B0 VA: 0x41F11B0
	private void RefreshWorkShopView() { }

	// RVA: 0x41F1420 Offset: 0x41F1420 VA: 0x41F1420 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x41F1B64 Offset: 0x41F1B64 VA: 0x41F1B64 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x41F1C38 Offset: 0x41F1C38 VA: 0x41F1C38 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x41F1D2C Offset: 0x41F1D2C VA: 0x41F1D2C Slot: 85
	protected override void InitItemWidthAndHeight() { }

	// RVA: 0x41F1DEC Offset: 0x41F1DEC VA: 0x41F1DEC Slot: 102
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x41F1EFC Offset: 0x41F1EFC VA: 0x41F1EFC
	private bool NeedSkipTag(string tagKey) { }

	// RVA: 0x41EED1C Offset: 0x41EED1C VA: 0x41EED1C
	private bool RefreshTags(uint[] tagsInfo, uint[] limitTagsInfo) { }

	// RVA: 0x41F1FE8 Offset: 0x41F1FE8 VA: 0x41F1FE8
	public void OnCloseMatchMaking() { }

	// RVA: 0x41F20C8 Offset: 0x41F20C8 VA: 0x41F20C8
	public void OnAutoDisableCodeAndMatchMaking() { }

	// RVA: 0x41F2148 Offset: 0x41F2148 VA: 0x41F2148 Slot: 98
	protected override void OnBtnMatchMakingCallBack() { }

	// RVA: 0x41F2238 Offset: 0x41F2238 VA: 0x41F2238 Slot: 94
	protected override void StartRoom() { }

	// RVA: 0x41EBA6C Offset: 0x41EBA6C VA: 0x41EBA6C
	protected void StartRoomWithOutTips() { }

	// RVA: 0x41EA894 Offset: 0x41EA894 VA: 0x41EA894
	public void RefreshRoomParams() { }

	// RVA: 0x41F24E4 Offset: 0x41F24E4 VA: 0x41F24E4
	public void RefreshRoomParamsKey() { }

	// RVA: 0x41F26B4 Offset: 0x41F26B4 VA: 0x41F26B4
	public void OnRoomCustomParamsChanged(string text) { }

	// RVA: 0x41F2868 Offset: 0x41F2868 VA: 0x41F2868
	private void Update() { }

	// RVA: 0x41F19E0 Offset: 0x41F19E0 VA: 0x41F19E0
	public void DownLoadOneFile(string url, string workshopCode) { }

	// RVA: 0x41EDD1C Offset: 0x41EDD1C VA: 0x41EDD1C
	private void DisposeUnityWebRequest() { }

	// RVA: 0x41F1914 Offset: 0x41F1914 VA: 0x41F1914
	private bool IsCurrentWorkShopRoom(string workshopCode) { }

	// RVA: 0x41F2A30 Offset: 0x41F2A30 VA: 0x41F2A30
	private void OnUGCWaitDownloadMap() { }

	// RVA: 0x41F2E28 Offset: 0x41F2E28 VA: 0x41F2E28
	public void .ctor() { }

	// RVA: 0x41F2F04 Offset: 0x41F2F04 VA: 0x41F2F04
	private static void .cctor() { }

	// RVA: 0x41F2F70 Offset: 0x41F2F70 VA: 0x41F2F70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41F2F78 Offset: 0x41F2F78 VA: 0x41F2F78
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x41F2F80 Offset: 0x41F2F80 VA: 0x41F2F80
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x41F2F88 Offset: 0x41F2F88 VA: 0x41F2F88
	public void <>iFixBaseProxy_MatchMaking() { }

	// RVA: 0x41F2F90 Offset: 0x41F2F90 VA: 0x41F2F90
	public void <>iFixBaseProxy_RefreshRoomCard() { }

	// RVA: 0x41F2F98 Offset: 0x41F2F98 VA: 0x41F2F98
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x41F2FA0 Offset: 0x41F2FA0 VA: 0x41F2FA0
	public void <>iFixBaseProxy_RefreshUIData(bool P0) { }

	// RVA: 0x41F2FA8 Offset: 0x41F2FA8 VA: 0x41F2FA8
	public void <>iFixBaseProxy_OnInfoPanelOpenClick() { }

	// RVA: 0x41F2FB0 Offset: 0x41F2FB0 VA: 0x41F2FB0
	public void <>iFixBaseProxy_OnInfoPanelCloseClick() { }

	// RVA: 0x41F2FB8 Offset: 0x41F2FB8 VA: 0x41F2FB8
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x41F2FC0 Offset: 0x41F2FC0 VA: 0x41F2FC0
	public void <>iFixBaseProxy_InitItemWidthAndHeight() { }

	// RVA: 0x41F2FC8 Offset: 0x41F2FC8 VA: 0x41F2FC8
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }

	// RVA: 0x41F2FD0 Offset: 0x41F2FD0 VA: 0x41F2FD0
	public void <>iFixBaseProxy_OnBtnMatchMakingCallBack() { }

	// RVA: 0x41F2FD8 Offset: 0x41F2FD8 VA: 0x41F2FD8
	public void <>iFixBaseProxy_StartRoom() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23937
{

	// Fields
	public static readonly UIWorkShopRoomController.<>c <>9; // 0x0
	public static Action<string> <>9__16_0; // 0x8
	public static Action<string> <>9__17_0; // 0x10
	public static Action <>9__29_0; // 0x18
	public static Action<string> <>9__61_0; // 0x20

	// Methods

	// RVA: 0x41F2FE0 Offset: 0x41F2FE0 VA: 0x41F2FE0
	private static void .cctor() { }

	// RVA: 0x41F3044 Offset: 0x41F3044 VA: 0x41F3044
	public void .ctor() { }

	// RVA: 0x41F304C Offset: 0x41F304C VA: 0x41F304C
	internal void <MatchMaking>b__16_0(string s) { }

	// RVA: 0x41F3198 Offset: 0x41F3198 VA: 0x41F3198
	internal void <MatchMakingWithOutPreCheck>b__17_0(string s) { }

	// RVA: 0x41F32E4 Offset: 0x41F32E4 VA: 0x41F32E4
	internal void <ShowDownLoadFailedWnd>b__29_0() { }

	// RVA: 0x41F33FC Offset: 0x41F33FC VA: 0x41F33FC
	internal void <StartRoomWithOutTips>b__61_0(string s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 23938
{

	// Fields
	public UGCCreatorLabelConfig authorLabelConfig; // 0x10

	// Methods

	// RVA: 0x41F3548 Offset: 0x41F3548 VA: 0x41F3548
	public void .ctor() { }

	// RVA: 0x41F3550 Offset: 0x41F3550 VA: 0x41F3550
	internal void <RefreshUIData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 23939
{

	// Fields
	public UIWorkShopRoomController <>4__this; // 0x10
	public UIRoomMatchMakingWaitingController ctrl; // 0x18

	// Methods

	// RVA: 0x41F3738 Offset: 0x41F3738 VA: 0x41F3738
	public void .ctor() { }

	// RVA: 0x41F3740 Offset: 0x41F3740 VA: 0x41F3740
	internal void <OnUGCWaitDownloadMap>b__0() { }
}

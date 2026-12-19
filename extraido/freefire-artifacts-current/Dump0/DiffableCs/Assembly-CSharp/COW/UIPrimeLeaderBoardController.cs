// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeLeaderBoardController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18287
{

	// Fields
	private UIPrimeLeaderBoardView m_View; // 0xB0
	private GameObject m_GlaiveObj; // 0xB8
	private UIMaleAvatar m_FirstPlaceAvatar; // 0xC0
	private UIMaleAvatar m_SecondPlaceAvatar; // 0xC8
	private UIMaleAvatar m_ThirdPlaceAvatar; // 0xD0
	private UIBaseProfileInfoController m_FirstProfileInfoController; // 0xD8
	private UIBaseProfileInfoController m_SecondProfileInfoController; // 0xE0
	private UIBaseProfileInfoController m_ThirdProfileInfoController; // 0xE8
	private List<bool> m_AvatarAnonymous; // 0xF0
	private UIModelPrime m_ModelPrime; // 0xF8
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x100
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x108
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x110
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x118
	private UIPopMenuSmallControler m_FriendPopMenuCtrl; // 0x120
	private UIPopMenuSmallControler m_TimePopMenuCtrl; // 0x128
	private UIPopMenuSmallControler m_LeaderBoardTimePopMenuCtrl; // 0x130
	private List<PopMenuData> m_TimePopMenuList; // 0x138
	private List<PopMenuData> m_FriendPopMenuList; // 0x140
	private Dictionary<uint, string> m_PopMenuToKey; // 0x148
	private Dictionary<uint, string> m_TimePopMenuToKey; // 0x150
	private UIPrimeLeaderBoardController.FriendFilter m_CurrentFriendFilter; // 0x158
	private UIPrimeLeaderBoardController.TimeFilter m_CurrentTimeFilter; // 0x15C
	private int m_RequestPropIDs; // 0x160
	private uint m_RequestBoardID; // 0x164
	public LeaderBoardInfo m_SelectedInfo; // 0x168
	private UILeaderBoardItemNewController m_SelfRankUI; // 0x170
	private bool m_HasInitExpandLeaderBoard; // 0x178
	private bool m_LeaderBoardExpand; // 0x179
	private List<ulong> m_CurrentTop3AccountIds; // 0x180
	private uint m_RankUpDelayCall; // 0x188
	private List<LeaderBoardInfo> m_LeaderBoardDatas; // 0x190
	private bool m_HasRefreshExpandLeaderBoard; // 0x198
	private List<ResourceID> m_PrimeRankingAnimationResourceIDs; // 0x1A0
	private UINewDownloadInfoController m_FirstDownloadCtrl; // 0x1A8
	private UINewDownloadInfoController m_SecondDownloadCtrl; // 0x1B0
	private UINewDownloadInfoController m_ThirdDownloadCtrl; // 0x1B8
	private GameObject m_GoMixCamera; // 0x1C0
	private bool showDoNotUseBtn; // 0x1C8

	// Methods

	// RVA: 0x26E4CA8 Offset: 0x26E4CA8 VA: 0x26E4CA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x26E4D54 Offset: 0x26E4D54 VA: 0x26E4D54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26E5F44 Offset: 0x26E5F44 VA: 0x26E5F44 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26E62DC Offset: 0x26E62DC VA: 0x26E62DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x26E6918 Offset: 0x26E6918 VA: 0x26E6918
	private void OnExpandLeaderBoardBtnClick() { }

	// RVA: 0x26E6BE8 Offset: 0x26E6BE8 VA: 0x26E6BE8
	private void OnCloseLeaderBoardBtnClick() { }

	// RVA: 0x26E6CD4 Offset: 0x26E6CD4 VA: 0x26E6CD4
	private void InitExpandLeaderBoard() { }

	// RVA: 0x26E7380 Offset: 0x26E7380 VA: 0x26E7380
	private void RefreshLeaderBoard() { }

	// RVA: 0x26E8468 Offset: 0x26E8468 VA: 0x26E8468
	public int GetPrimePointsByCurrentFilter(LeaderBoardInfo info) { }

	// RVA: 0x26E83F0 Offset: 0x26E83F0 VA: 0x26E83F0
	public UILeaderBoardItemNewController.DisplayType GetDisplayTypeByFilter() { }

	// RVA: 0x26E889C Offset: 0x26E889C VA: 0x26E889C
	public LeaderBoardIDV2.EBoardType GetEBoardTypeByFilter() { }

	// RVA: 0x26E8914 Offset: 0x26E8914 VA: 0x26E8914
	public ELeaderboard.LeaderboardMainType GetLeaderBoardMainTypeByFilter() { }

	// RVA: 0x26E5AC0 Offset: 0x26E5AC0 VA: 0x26E5AC0
	private void RequestCurrentSelectedLeaderBoard() { }

	// RVA: 0x26E898C Offset: 0x26E898C VA: 0x26E898C
	private void BeforeRequestData(int propID, uint boardV2ID = 0) { }

	// RVA: 0x26E837C Offset: 0x26E837C VA: 0x26E837C
	private void SetItemBGInfo(UILeaderBoardItemNewController ctrl) { }

	// RVA: 0x26E6684 Offset: 0x26E6684 VA: 0x26E6684
	private void HideTop3Preview() { }

	// RVA: 0x26E8AA8 Offset: 0x26E8AA8 VA: 0x26E8AA8
	private void SetPreviewVisible(int place, bool visible) { }

	// RVA: 0x26E6378 Offset: 0x26E6378 VA: 0x26E6378
	private void ShowTop3Preview() { }

	// RVA: 0x26E5634 Offset: 0x26E5634 VA: 0x26E5634
	private void InitCamera() { }

	// RVA: 0x26E8D1C Offset: 0x26E8D1C VA: 0x26E8D1C
	private void SetCameraFovAccordingToResolution(Camera camera) { }

	// RVA: 0x26E8E54 Offset: 0x26E8E54 VA: 0x26E8E54
	private void InitKingsglaive() { }

	// RVA: 0x26E90BC Offset: 0x26E90BC VA: 0x26E90BC
	private void Update() { }

	// RVA: 0x26E926C Offset: 0x26E926C VA: 0x26E926C
	public bool IsLeaderBoardExpand() { }

	// RVA: 0x26E92CC Offset: 0x26E92CC VA: 0x26E92CC
	public void ScrollToIndex(int index) { }

	// RVA: 0x26E93D8 Offset: 0x26E93D8 VA: 0x26E93D8
	public bool IsSelfRankUIInCurrentPage(int index) { }

	// RVA: 0x26E9194 Offset: 0x26E9194 VA: 0x26E9194
	public void SetSelfLocationBtnShow() { }

	// RVA: 0x26E979C Offset: 0x26E979C VA: 0x26E979C
	public int GetEasylistMaxCount() { }

	// RVA: 0x26E9884 Offset: 0x26E9884 VA: 0x26E9884
	private List<ResourceID> GetNeedDownloadPrimeRankingResources() { }

	// RVA: 0x26E9B54 Offset: 0x26E9B54 VA: 0x26E9B54
	private void InitPrimeRankingDownloadButton() { }

	// RVA: 0x26EA4D8 Offset: 0x26EA4D8 VA: 0x26EA4D8
	public void HideAllDownloadButton() { }

	// RVA: 0x26EA2E4 Offset: 0x26EA2E4 VA: 0x26EA2E4
	private void ConfigureDownloadController(UINewDownloadInfoController downloadCtrl, List<ResourceID> needDownloadResources) { }

	// RVA: 0x26EA6B4 Offset: 0x26EA6B4 VA: 0x26EA6B4
	private bool ArePrimeRankingAnimationsReady() { }

	// RVA: 0x26E8524 Offset: 0x26E8524 VA: 0x26E8524
	private void TryShowPreviewAvatar() { }

	// RVA: 0x26EA7F4 Offset: 0x26EA7F4 VA: 0x26EA7F4
	public void ShowLoading(int place, bool show) { }

	// RVA: 0x26EA748 Offset: 0x26EA748 VA: 0x26EA748
	private void HideAllLoading() { }

	// RVA: 0x26EA9E4 Offset: 0x26EA9E4 VA: 0x26EA9E4
	private bool ShowAvatar(int place, ulong accountID) { }

	// RVA: 0x26EC550 Offset: 0x26EC550 VA: 0x26EC550
	private void OnFirstCheckBtnClick() { }

	// RVA: 0x26EC6D8 Offset: 0x26EC6D8 VA: 0x26EC6D8
	private void OnSecondCheckBtnClick() { }

	// RVA: 0x26EC860 Offset: 0x26EC860 VA: 0x26EC860
	private void OnThirdCheckBtnClick() { }

	// RVA: 0x26EC29C Offset: 0x26EC29C VA: 0x26EC29C
	private void ChangeAvatarMaterial(UIMaleAvatar MaleAvatar) { }

	// RVA: 0x26EC9E8 Offset: 0x26EC9E8 VA: 0x26EC9E8
	private void ApplyFresnelMaterial(UMAData umaData) { }

	// RVA: 0x26ECD6C Offset: 0x26ECD6C VA: 0x26ECD6C
	private void OnTabChanged(int value) { }

	// RVA: 0x26E55CC Offset: 0x26E55CC VA: 0x26E55CC
	private void InitTopRight() { }

	// RVA: 0x26ED3FC Offset: 0x26ED3FC VA: 0x26ED3FC
	private void InitDoNotUseBtn() { }

	// RVA: 0x26ECE94 Offset: 0x26ECE94 VA: 0x26ECE94
	private void InitPopMenu() { }

	// RVA: 0x26ED5F0 Offset: 0x26ED5F0 VA: 0x26ED5F0
	private void GenerateFriendPopMenuData() { }

	// RVA: 0x26EDC30 Offset: 0x26EDC30 VA: 0x26EDC30
	private void GenerateTimePopMenuData() { }

	// RVA: 0x26EE270 Offset: 0x26EE270 VA: 0x26EE270
	private void GenerateLeaderBoardTimePopMenuData() { }

	// RVA: 0x26EE8B0 Offset: 0x26EE8B0 VA: 0x26EE8B0
	private void OnFriendPopMenuSelect(object data) { }

	// RVA: 0x26EE9D8 Offset: 0x26EE9D8 VA: 0x26EE9D8
	private void OnTimePopMenuSelect(object data) { }

	// RVA: 0x26EEB80 Offset: 0x26EEB80 VA: 0x26EEB80
	private void OnLeaderBoardTimePopMenuSelect(object data) { }

	// RVA: 0x26E7220 Offset: 0x26E7220 VA: 0x26E7220
	private void UpdateLeaderBoardScoreLabel() { }

	// RVA: 0x26EED28 Offset: 0x26EED28 VA: 0x26EED28
	private void OnDoNotUseBtnChanged() { }

	// RVA: 0x26E5D84 Offset: 0x26E5D84 VA: 0x26E5D84
	private void RefreshFriendLeaderboardEmpty() { }

	// RVA: 0x26EEEC4 Offset: 0x26EEEC4 VA: 0x26EEEC4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x26EF05C Offset: 0x26EF05C VA: 0x26EF05C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x26EF28C Offset: 0x26EF28C VA: 0x26EF28C
	private void OnShareBtnClick() { }

	// RVA: 0x26EF4B4 Offset: 0x26EF4B4 VA: 0x26EF4B4
	private void CheckAndShowRankUpOrEnterLeaderboardNotice() { }

	// RVA: 0x26EF724 Offset: 0x26EF724 VA: 0x26EF724
	private void ShowReachTopNotice(LeaderBoardInfo selfRankData) { }

	// RVA: 0x26EFF94 Offset: 0x26EFF94 VA: 0x26EFF94
	private void OnReachTopContinueBtnClick() { }

	// RVA: 0x26EFD70 Offset: 0x26EFD70 VA: 0x26EFD70
	private void ShowRankUpNotice(uint beforeRank, uint afterRank) { }

	// RVA: 0x26EFB80 Offset: 0x26EFB80 VA: 0x26EFB80
	private void ShowEnterLeaderBoardNotice(uint rank) { }

	// RVA: 0x26F0044 Offset: 0x26F0044 VA: 0x26F0044 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26F048C Offset: 0x26F048C VA: 0x26F048C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26F057C Offset: 0x26F057C VA: 0x26F057C Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x26F0760 Offset: 0x26F0760 VA: 0x26F0760 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x26F07D0 Offset: 0x26F07D0 VA: 0x26F07D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x26F0E6C Offset: 0x26F0E6C VA: 0x26F0E6C
	private void <InitExpandLeaderBoard>b__45_0() { }

	[CompilerGenerated]
	// RVA: 0x26F0F88 Offset: 0x26F0F88 VA: 0x26F0F88
	private void <InitExpandLeaderBoard>b__45_1() { }

	[CompilerGenerated]
	// RVA: 0x26F109C Offset: 0x26F109C VA: 0x26F109C
	private void <ShowRankUpNotice>b__101_0() { }

	[CompilerGenerated]
	// RVA: 0x26F1110 Offset: 0x26F1110 VA: 0x26F1110
	private void <ShowEnterLeaderBoardNotice>b__102_0() { }

	// RVA: 0x26F1184 Offset: 0x26F1184 VA: 0x26F1184
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26F118C Offset: 0x26F118C VA: 0x26F118C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x26F1194 Offset: 0x26F1194 VA: 0x26F1194
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x26F119C Offset: 0x26F119C VA: 0x26F119C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x26F11A4 Offset: 0x26F11A4 VA: 0x26F11A4
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FriendFilter // TypeDefIndex: 18283
{

	// Fields
	public int value__; // 0x0
	public const UIPrimeLeaderBoardController.FriendFilter Region = 0;
	public const UIPrimeLeaderBoardController.FriendFilter Friend = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TimeFilter // TypeDefIndex: 18284
{

	// Fields
	public int value__; // 0x0
	public const UIPrimeLeaderBoardController.TimeFilter Monthly = 0;
	public const UIPrimeLeaderBoardController.TimeFilter Yearly = 1;
	public const UIPrimeLeaderBoardController.TimeFilter Totally = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 18285
{

	// Fields
	public UINewDownloadInfoController downloadCtrl; // 0x10
	public List<ResourceID> needDownloadResources; // 0x18

	// Methods

	// RVA: 0x26F11AC Offset: 0x26F11AC VA: 0x26F11AC
	public void .ctor() { }

	// RVA: 0x26F11B4 Offset: 0x26F11B4 VA: 0x26F11B4
	internal void <ConfigureDownloadController>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 18286
{

	// Fields
	public UIPrimeLeaderBoardController <>4__this; // 0x10
	public UMAData umaData; // 0x18
	public UnityAction<UMAData> characterUpdatedCallback; // 0x20

	// Methods

	// RVA: 0x26F1328 Offset: 0x26F1328 VA: 0x26F1328
	public void .ctor() { }

	// RVA: 0x26F1330 Offset: 0x26F1330 VA: 0x26F1330
	internal void <ChangeAvatarMaterial>b__0(UMAData data) { }
}

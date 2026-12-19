// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanActiveExchangeMallController : UIPreviewNavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20027
{

	// Fields
	private UIClanActiveExchangeMallView m_View; // 0x150
	private UIModelMall m_ModelMall; // 0x158
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x160
	private UIModelClan m_ModelClan; // 0x168
	private UIModelInventory m_ModelInventory; // 0x170
	private UIModelCollection m_ModelCollection; // 0x178
	private List<ExchangeStoreItemDesc> m_ExchangeItemList; // 0x180
	private ExchangeStoreItemDesc m_CurrentSelectItemDesc; // 0x188
	private bool m_StoreResReadyFlag; // 0x190
	private bool m_ClanInfoReadyFlag; // 0x191
	private uint m_GoposId; // 0x194
	private UIEasyList m_EasyList; // 0x198
	private ClanDiamondAwardSettingDesc m_AwardDesc; // 0x1A0
	private bool m_HasTopShowSelected; // 0x1A8
	private UICountDownController m_CountDownCtrl; // 0x1B0
	private UIBaseProfileInfoController m_BaseProfile; // 0x1B8
	private UIClanPrivilegeSharePreviewController m_SharePreviewCtrl; // 0x1C0
	private bool m_IsSharing; // 0x1C8

	// Properties
	public uint CurrentSelectItemID { get; }

	// Methods

	// RVA: 0x2EC0A0C Offset: 0x2EC0A0C VA: 0x2EC0A0C
	public uint get_CurrentSelectItemID() { }

	// RVA: 0x2EC0A84 Offset: 0x2EC0A84 VA: 0x2EC0A84
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EC0B30 Offset: 0x2EC0B30 VA: 0x2EC0B30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EC1404 Offset: 0x2EC1404 VA: 0x2EC1404 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EC14F8 Offset: 0x2EC14F8 VA: 0x2EC14F8 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x2EC1574 Offset: 0x2EC1574 VA: 0x2EC1574
	private IEnumerator DelayRefreshPreviewBorder() { }

	// RVA: 0x2EC1650 Offset: 0x2EC1650 VA: 0x2EC1650 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2EC1D94 Offset: 0x2EC1D94 VA: 0x2EC1D94
	private static void GotoClanLeaderboard() { }

	// RVA: 0x2EC1818 Offset: 0x2EC1818 VA: 0x2EC1818
	private void InitToken() { }

	// RVA: 0x2EC1F64 Offset: 0x2EC1F64 VA: 0x2EC1F64
	private void ShowGuideTokenDetailTips() { }

	// RVA: 0x2EC1BA8 Offset: 0x2EC1BA8 VA: 0x2EC1BA8
	private void UpdateAllUI() { }

	// RVA: 0x2EC268C Offset: 0x2EC268C VA: 0x2EC268C
	private int GetItemIndexById(uint id) { }

	// RVA: 0x2EC21A0 Offset: 0x2EC21A0 VA: 0x2EC21A0
	private void GenerateData() { }

	// RVA: 0x2EC2DC4 Offset: 0x2EC2DC4 VA: 0x2EC2DC4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2EC2E28 Offset: 0x2EC2E28 VA: 0x2EC2E28 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2EC2E90 Offset: 0x2EC2E90 VA: 0x2EC2E90 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2EC2EF0 Offset: 0x2EC2EF0 VA: 0x2EC2EF0 Slot: 121
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2EC2FD0 Offset: 0x2EC2FD0 VA: 0x2EC2FD0 Slot: 122
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2EC3040 Offset: 0x2EC3040 VA: 0x2EC3040 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EC3BC0 Offset: 0x2EC3BC0 VA: 0x2EC3BC0 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EC3C80 Offset: 0x2EC3C80 VA: 0x2EC3C80
	private void OnMallItemClicked(UiClanactiveMallitemClickContext ctx) { }

	// RVA: 0x2EC3364 Offset: 0x2EC3364 VA: 0x2EC3364
	private void RefreshCurrentItemView(ExchangeStoreItemDesc itemDesc, bool refreshEasyList = false) { }

	// RVA: 0x2EC2780 Offset: 0x2EC2780 VA: 0x2EC2780
	private void HandleShowItemList(List<ExchangeStoreItemDesc> itemList) { }

	// RVA: 0x2EC2CB4 Offset: 0x2EC2CB4 VA: 0x2EC2CB4
	private void SortShowItemList() { }

	// RVA: 0x2EC4474 Offset: 0x2EC4474 VA: 0x2EC4474
	private int StoreItemSort(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x2EC46BC Offset: 0x2EC46BC VA: 0x2EC46BC
	private void OnBuyBtnClick() { }

	// RVA: 0x2EC25C4 Offset: 0x2EC25C4 VA: 0x2EC25C4
	private void OnTopShowBtnClick() { }

	// RVA: 0x2EC3F24 Offset: 0x2EC3F24 VA: 0x2EC3F24
	private void UnselectTopShowItem() { }

	// RVA: 0x2EC3F88 Offset: 0x2EC3F88 VA: 0x2EC3F88
	private void UnselectCurrentSelectEasyListItem() { }

	// RVA: 0x2EC386C Offset: 0x2EC386C VA: 0x2EC386C
	private void RefreshTopShowPreview(bool isShow) { }

	// RVA: 0x2EC4E1C Offset: 0x2EC4E1C VA: 0x2EC4E1C
	private void RefreshEquipmentBtn(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x2EC4F44 Offset: 0x2EC4F44 VA: 0x2EC4F44
	private void RefreshShareBtn() { }

	// RVA: 0x2EC2288 Offset: 0x2EC2288 VA: 0x2EC2288
	private void RefreshTopShowUI() { }

	// RVA: 0x2EC568C Offset: 0x2EC568C VA: 0x2EC568C
	private void OnPrivilegeHelpButtonClick() { }

	// RVA: 0x2EC58D8 Offset: 0x2EC58D8 VA: 0x2EC58D8
	private void OnEquipBtnClick() { }

	// RVA: 0x2EC5940 Offset: 0x2EC5940 VA: 0x2EC5940
	private void OnSponsoredDetailsGotoBtnClick() { }

	// RVA: 0x2EC509C Offset: 0x2EC509C VA: 0x2EC509C
	private void RefreshPrivilegeIcon() { }

	// RVA: 0x2EC52C0 Offset: 0x2EC52C0 VA: 0x2EC52C0
	private void RefreshPrivilegeEffectingTag() { }

	// RVA: 0x2EC3918 Offset: 0x2EC3918 VA: 0x2EC3918
	private void RefreshSponsorContainer() { }

	// RVA: 0x2EC40F0 Offset: 0x2EC40F0 VA: 0x2EC40F0
	private void RefreshTopShowBuyButtonView() { }

	// RVA: 0x2EC5B80 Offset: 0x2EC5B80 VA: 0x2EC5B80
	private void OnShareBtnClick() { }

	// RVA: 0x2EC5E00 Offset: 0x2EC5E00 VA: 0x2EC5E00
	private void OnShare() { }

	// RVA: 0x2EC5F5C Offset: 0x2EC5F5C VA: 0x2EC5F5C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2EC5FB8 Offset: 0x2EC5FB8 VA: 0x2EC5FB8 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x2EC6024 Offset: 0x2EC6024 VA: 0x2EC6024 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2EC24D0 Offset: 0x2EC24D0 VA: 0x2EC24D0
	private void PreLoadShareCDN() { }

	// RVA: 0x2EC6110 Offset: 0x2EC6110 VA: 0x2EC6110
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x2EC61DC Offset: 0x2EC61DC VA: 0x2EC61DC
	private void <>n__0(UIWidget previewBorder) { }

	[CompilerGenerated]
	// RVA: 0x2EC61E4 Offset: 0x2EC61E4 VA: 0x2EC61E4
	private void <RefreshPrivilegeEffectingTag>b__56_0() { }

	// RVA: 0x2EC6210 Offset: 0x2EC6210 VA: 0x2EC6210
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EC6218 Offset: 0x2EC6218 VA: 0x2EC6218
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2EC6220 Offset: 0x2EC6220 VA: 0x2EC6220
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2EC6228 Offset: 0x2EC6228 VA: 0x2EC6228
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2EC6230 Offset: 0x2EC6230 VA: 0x2EC6230
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2EC6238 Offset: 0x2EC6238 VA: 0x2EC6238
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2EC6240 Offset: 0x2EC6240 VA: 0x2EC6240
	public void <>iFixBaseProxy_AfterSharePreview() { }

	// RVA: 0x2EC6248 Offset: 0x2EC6248 VA: 0x2EC6248
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20025
{

	// Fields
	public static readonly UIClanActiveExchangeMallController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__27_0; // 0x8

	// Methods

	// RVA: 0x2EC6250 Offset: 0x2EC6250 VA: 0x2EC6250
	private static void .cctor() { }

	// RVA: 0x2EC62B4 Offset: 0x2EC62B4 VA: 0x2EC62B4
	public void .ctor() { }

	// RVA: 0x2EC62BC Offset: 0x2EC62BC VA: 0x2EC62BC
	internal void <InitToken>b__27_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshPreviewBorder>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20026
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanActiveExchangeMallController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2EC1624 Offset: 0x2EC1624 VA: 0x2EC1624
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2EC6320 Offset: 0x2EC6320 VA: 0x2EC6320 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2EC6324 Offset: 0x2EC6324 VA: 0x2EC6324 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2EC63B4 Offset: 0x2EC63B4 VA: 0x2EC63B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2EC63BC Offset: 0x2EC63BC VA: 0x2EC63BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2EC63FC Offset: 0x2EC63FC VA: 0x2EC63FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

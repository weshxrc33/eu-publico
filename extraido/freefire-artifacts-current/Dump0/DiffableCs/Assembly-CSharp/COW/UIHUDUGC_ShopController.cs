// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_ShopController : UIHUDUGC_InternalHudController // TypeDefIndex: 22219
{

	// Fields
	private UIHUDUGC_ShopView m_View; // 0xC8
	private UGCUGCShopHudRepItem m_ViewData; // 0xD0
	private UGCShopRepItem m_BindUGCShopRepItem; // 0xD8
	private UGCEntityRepItem m_BindEntityComponent; // 0xE0
	private UGCWalletRepItem m_BindUGCWalletRepItem; // 0xE8
	private UGCShopItemRepItem m_BindSelectedShopItemRepItem; // 0xF0
	private string m_SelectedItemEntityID; // 0xF8
	private UIHudUGCAskPurchaseListController m_AskListCtrl; // 0x100
	private List<UIHUDUGC_ShopShelfController> m_CachedShopShelfCtrls; // 0x108
	private List<UIHUDUGC_MoneyController> m_CachedMoneyCtrls; // 0x110
	private Dictionary<int, string> m_Wallet; // 0x118
	private Coroutine m_RepositionCoroutine; // 0x120

	// Methods

	// RVA: 0x39BBDEC Offset: 0x39BBDEC VA: 0x39BBDEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x39BBE98 Offset: 0x39BBE98 VA: 0x39BBE98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39BC64C Offset: 0x39BC64C VA: 0x39BC64C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39BC6DC Offset: 0x39BC6DC VA: 0x39BC6DC Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x39BC9C8 Offset: 0x39BC9C8 VA: 0x39BC9C8 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x39BCAC4 Offset: 0x39BCAC4 VA: 0x39BCAC4
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x39BCB34 Offset: 0x39BCB34 VA: 0x39BCB34
	private void OnBindShopIDChanged(string cur) { }

	// RVA: 0x39BCBA0 Offset: 0x39BCBA0 VA: 0x39BCBA0
	private void RefreshUI(string shopEntityID) { }

	// RVA: 0x39BD618 Offset: 0x39BD618 VA: 0x39BD618
	private void RefreshName(string name) { }

	// RVA: 0x39BD6C8 Offset: 0x39BD6C8 VA: 0x39BD6C8
	private void RefreshEntityName(string name) { }

	// RVA: 0x39BD008 Offset: 0x39BD008 VA: 0x39BD008
	private void RefreshShelf(List<object> shelves) { }

	// RVA: 0x39BD930 Offset: 0x39BD930 VA: 0x39BD930
	private void ScheduleTableReposition() { }

	[IteratorStateMachine]
	// RVA: 0x39BD9C4 Offset: 0x39BD9C4 VA: 0x39BD9C4
	private IEnumerator DelayedRepositionTable() { }

	// RVA: 0x39BDAA0 Offset: 0x39BDAA0 VA: 0x39BDAA0
	private void RefreshAskBuyBtn() { }

	// RVA: 0x39BDEE8 Offset: 0x39BDEE8 VA: 0x39BDEE8
	private void OnBindMoneyEntityChangeEvent(string cur) { }

	// RVA: 0x39BE630 Offset: 0x39BE630 VA: 0x39BE630
	private void OnBindMoneyListChangeEvent(List<object> cur) { }

	// RVA: 0x39BDF50 Offset: 0x39BDF50 VA: 0x39BDF50
	private void BindMoneyList() { }

	// RVA: 0x39BE698 Offset: 0x39BE698 VA: 0x39BE698
	private void OnBindWalletChangeEvent(string cur) { }

	// RVA: 0x39BEE60 Offset: 0x39BEE60 VA: 0x39BEE60
	private void OnRequestTypeChange(int requestType) { }

	// RVA: 0x39BEEC8 Offset: 0x39BEEC8 VA: 0x39BEEC8
	private void OnAskListChangeEvent(List<object> askedList) { }

	// RVA: 0x39BE8C4 Offset: 0x39BE8C4 VA: 0x39BE8C4
	private void OnWalletContentChanged(List<object> cur) { }

	// RVA: 0x39BC558 Offset: 0x39BC558 VA: 0x39BC558
	public void RefreshBuyBtn(bool canPurchase) { }

	// RVA: 0x39BF078 Offset: 0x39BF078 VA: 0x39BF078
	private void OnSelectItemCanPurchasChangeEvent(bool canBuy) { }

	// RVA: 0x39BF0E0 Offset: 0x39BF0E0 VA: 0x39BF0E0
	private void OnSelectItemCurToLimitChangeEvent(int limit) { }

	// RVA: 0x39BF148 Offset: 0x39BF148 VA: 0x39BF148
	private void OnBGBtnClick() { }

	// RVA: 0x39BF408 Offset: 0x39BF408 VA: 0x39BF408
	private void OnCloseBtnClick() { }

	// RVA: 0x39BF1A8 Offset: 0x39BF1A8 VA: 0x39BF1A8
	private void CloseHud() { }

	// RVA: 0x39BF468 Offset: 0x39BF468 VA: 0x39BF468
	private void OnCoinBtnClick() { }

	// RVA: 0x39BF4C4 Offset: 0x39BF4C4 VA: 0x39BF4C4
	private void OnBuyBtnClick() { }

	// RVA: 0x39BF634 Offset: 0x39BF634 VA: 0x39BF634
	private void OnCapacityBtnClick() { }

	// RVA: 0x39BF690 Offset: 0x39BF690 VA: 0x39BF690
	private void OnHelpBtnClick() { }

	// RVA: 0x39BF6EC Offset: 0x39BF6EC VA: 0x39BF6EC
	private void OnAskBtnClick() { }

	// RVA: 0x39BFA68 Offset: 0x39BFA68 VA: 0x39BFA68
	private void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x39BFCFC Offset: 0x39BFCFC VA: 0x39BFCFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39BFE30 Offset: 0x39BFE30 VA: 0x39BFE30
	private void <OnUIInit>b__14_0(UgcPlayerFactionChangedContext ctx) { }

	[CompilerGenerated]
	// RVA: 0x39BFE34 Offset: 0x39BFE34 VA: 0x39BFE34
	private void <OnUIInit>b__14_1(Player.PNMKAFJOPBC ctx) { }

	// RVA: 0x39BFE38 Offset: 0x39BFE38 VA: 0x39BFE38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39BFE40 Offset: 0x39BFE40 VA: 0x39BFE40
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x39BFE48 Offset: 0x39BFE48 VA: 0x39BFE48
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x39BFE50 Offset: 0x39BFE50 VA: 0x39BFE50
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AskPurchaseType // TypeDefIndex: 22217
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_ShopController.AskPurchaseType Fobidden = 1;
	public const UIHUDUGC_ShopController.AskPurchaseType Team = 2;
	public const UIHUDUGC_ShopController.AskPurchaseType Faction = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayedRepositionTable>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22218
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGC_ShopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39BDA74 Offset: 0x39BDA74 VA: 0x39BDA74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39BFE58 Offset: 0x39BFE58 VA: 0x39BFE58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39BFE5C Offset: 0x39BFE5C VA: 0x39BFE5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39BFF00 Offset: 0x39BFF00 VA: 0x39BFF00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39BFF08 Offset: 0x39BFF08 VA: 0x39BFF08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39BFF48 Offset: 0x39BFF48 VA: 0x39BFF48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

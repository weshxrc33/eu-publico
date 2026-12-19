// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInGameShopController : UIHudInGameShopBaseController // TypeDefIndex: 21520
{

	// Fields
	protected bool m_ShopItemInited; // 0xE4
	protected HPNFKCFLLDJ m_ChoosedItemInfo; // 0xE8
	private int m_CurBagCapacity; // 0xF0
	private int m_MaxBagCapacity; // 0xF4
	protected Dictionary<uint, UIHudInGameShopCategoryController> m_Categorys; // 0xF8
	private uint m_TipDelayCall; // 0x100
	private UIHudInGameShopItemViewExt.CoinIconType coinType; // 0x104

	// Properties
	protected virtual Dictionary<int, List<HPNFKCFLLDJ>> ShopItems { get; }
	protected virtual JNGDAKAEFCJ ShopType { get; }

	// Methods

	// RVA: 0x3613010 Offset: 0x3613010 VA: 0x3613010
	public static ResourceID GetResourceID() { }

	// RVA: 0x36130BC Offset: 0x36130BC VA: 0x36130BC Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x3613224 Offset: 0x3613224 VA: 0x3613224 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3613750 Offset: 0x3613750 VA: 0x3613750 Slot: 67
	protected virtual void InitSpecialEvent() { }

	// RVA: 0x36138D4 Offset: 0x36138D4 VA: 0x36138D4 Slot: 58
	protected override void OnInitSpecialUIElement() { }

	// RVA: 0x3613A0C Offset: 0x3613A0C VA: 0x3613A0C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3613DD8 Offset: 0x3613DD8 VA: 0x3613DD8 Slot: 59
	protected override void OnTokenChanged(int data) { }

	// RVA: 0x3613ECC Offset: 0x3613ECC VA: 0x3613ECC
	protected void OnShowHud(bool s) { }

	// RVA: 0x3613D0C Offset: 0x3613D0C VA: 0x3613D0C
	protected void stopCoroutines() { }

	// RVA: 0x3613FC0 Offset: 0x3613FC0 VA: 0x3613FC0 Slot: 36
	protected override void OnVisibilityChanged() { }

	[IDTag(1)]
	// RVA: 0x36143A8 Offset: 0x36143A8 VA: 0x36143A8
	private void InitShopItems() { }

	[IteratorStateMachine]
	[IDTag(0)]
	// RVA: 0x36142E0 Offset: 0x36142E0 VA: 0x36142E0
	private IEnumerator InitShopItems(int cntPerFrame) { }

	// RVA: 0x36149C0 Offset: 0x36149C0 VA: 0x36149C0 Slot: 68
	protected virtual int GetShowCoinValue() { }

	// RVA: 0x3614A7C Offset: 0x3614A7C VA: 0x3614A7C Slot: 69
	protected virtual Dictionary<int, List<HPNFKCFLLDJ>> get_ShopItems() { }

	// RVA: 0x3614B38 Offset: 0x3614B38 VA: 0x3614B38
	protected void RefreshShopItems(bool isAddItem) { }

	// RVA: 0x3614F9C Offset: 0x3614F9C VA: 0x3614F9C Slot: 70
	protected virtual void GetOwnerInfo(ref int tokenCount, ref int curBagCapacity, ref int maxBagCapacity) { }

	// RVA: 0x361515C Offset: 0x361515C VA: 0x361515C Slot: 62
	protected override void OnPurchaseBtnClick() { }

	// RVA: 0x3615468 Offset: 0x3615468 VA: 0x3615468 Slot: 71
	protected virtual void OnBuyReqBuild(NOKHDOJBDMI req) { }

	// RVA: 0x36155A8 Offset: 0x36155A8 VA: 0x36155A8 Slot: 72
	protected virtual JNGDAKAEFCJ get_ShopType() { }

	// RVA: 0x3615604 Offset: 0x3615604 VA: 0x3615604 Slot: 64
	protected override void OnCloseBtnClick() { }

	// RVA: 0x3615678 Offset: 0x3615678 VA: 0x3615678 Slot: 73
	protected virtual void OnBgClick() { }

	// RVA: 0x36156EC Offset: 0x36156EC VA: 0x36156EC
	private void OnCoinBtnClick() { }

	// RVA: 0x3615A5C Offset: 0x3615A5C VA: 0x3615A5C
	private void OnCapacityBtnClick() { }

	// RVA: 0x36141B0 Offset: 0x36141B0 VA: 0x36141B0
	private void ClearSelected() { }

	// RVA: 0x3615DA4 Offset: 0x3615DA4 VA: 0x3615DA4 Slot: 61
	protected override void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x3615F08 Offset: 0x3615F08 VA: 0x3615F08
	private void OnLocalPlayerBeHurt(LocalplayerBehitContext ctx) { }

	// RVA: 0x361614C Offset: 0x361614C VA: 0x361614C
	private void OnLocalPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x36161C8 Offset: 0x36161C8 VA: 0x36161C8
	private void OnPlayerKnockDown(PlayerKnockdownContext ctx) { }

	// RVA: 0x3616384 Offset: 0x3616384 VA: 0x3616384
	private void OnBuyResultSync(int ret) { }

	// RVA: 0x36163F0 Offset: 0x36163F0 VA: 0x36163F0
	private void OnBagCapacityChanged(bool data) { }

	// RVA: 0x361488C Offset: 0x361488C VA: 0x361488C
	private void UpdateBagCapacityText() { }

	// RVA: 0x361650C Offset: 0x361650C VA: 0x361650C
	private void OnShopDiscount() { }

	// RVA: 0x3616648 Offset: 0x3616648 VA: 0x3616648
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36166DC Offset: 0x36166DC VA: 0x36166DC
	private void <OnCoinBtnClick>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x361676C Offset: 0x361676C VA: 0x361676C
	private void <OnCapacityBtnClick>b__31_0() { }

	// RVA: 0x36167FC Offset: 0x36167FC VA: 0x36167FC
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x3616804 Offset: 0x3616804 VA: 0x3616804
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x361680C Offset: 0x361680C VA: 0x361680C
	public void <>iFixBaseProxy_OnInitSpecialUIElement() { }

	// RVA: 0x3616814 Offset: 0x3616814 VA: 0x3616814
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x361681C Offset: 0x361681C VA: 0x361681C
	public void <>iFixBaseProxy_OnTokenChanged(int P0) { }

	// RVA: 0x3616824 Offset: 0x3616824 VA: 0x3616824
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x361682C Offset: 0x361682C VA: 0x361682C
	public void <>iFixBaseProxy_OnPurchaseBtnClick() { }

	// RVA: 0x3616834 Offset: 0x3616834 VA: 0x3616834
	public void <>iFixBaseProxy_OnCloseBtnClick() { }

	// RVA: 0x361683C Offset: 0x361683C VA: 0x361683C
	public void <>iFixBaseProxy_OnItemSelected(UiHudIngameShopItemSelectedContext P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitShopItems>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21519
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInGameShopController <>4__this; // 0x20
	public int cntPerFrame; // 0x28
	private Dictionary.Enumerator<int, List<HPNFKCFLLDJ>> <>7__wrap1; // 0x30
	private UIHudInGameShopCategoryController <catCtrl>5__3; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3614994 Offset: 0x3614994 VA: 0x3614994
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3616844 Offset: 0x3616844 VA: 0x3616844 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x36168BC Offset: 0x36168BC VA: 0x36168BC Slot: 6
	private bool MoveNext() { }

	// RVA: 0x36170C4 Offset: 0x36170C4 VA: 0x36170C4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x3617154 Offset: 0x3617154 VA: 0x3617154 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x361715C Offset: 0x361715C VA: 0x361715C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x361719C Offset: 0x361719C VA: 0x361719C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

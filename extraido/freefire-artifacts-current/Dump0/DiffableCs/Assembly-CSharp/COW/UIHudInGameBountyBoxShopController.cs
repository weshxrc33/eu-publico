// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInGameBountyBoxShopController : UIHudInGameShopBaseController // TypeDefIndex: 21508
{

	// Fields
	private bool m_ShopItemInited; // 0xE4
	private HPNFKCFLLDJ m_ChoosedItemInfo; // 0xE8
	private Dictionary<uint, UIHudInGameShopCategoryController> m_Categorys; // 0xF0
	private int m_CurBagCapacity; // 0xF8
	private int m_MaxBagCapacity; // 0xFC
	private bool m_HasSendReq; // 0x100

	// Methods

	// RVA: 0x35EA850 Offset: 0x35EA850 VA: 0x35EA850
	public static ResourceID GetResourceID() { }

	// RVA: 0x35EA8FC Offset: 0x35EA8FC VA: 0x35EA8FC Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x35EAA64 Offset: 0x35EAA64 VA: 0x35EAA64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35EAF1C Offset: 0x35EAF1C VA: 0x35EAF1C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35EB198 Offset: 0x35EB198 VA: 0x35EB198 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35EB354 Offset: 0x35EB354 VA: 0x35EB354
	private void ClearSelected() { }

	// RVA: 0x35EB424 Offset: 0x35EB424 VA: 0x35EB424
	protected void stopCoroutines() { }

	[IDTag(1)]
	// RVA: 0x35EB5B8 Offset: 0x35EB5B8 VA: 0x35EB5B8
	private void InitShopItems() { }

	[IDTag(0)]
	[IteratorStateMachine]
	// RVA: 0x35EB4F0 Offset: 0x35EB4F0 VA: 0x35EB4F0
	private IEnumerator InitShopItems(int cntPerFrame) { }

	// RVA: 0x35EBA08 Offset: 0x35EBA08 VA: 0x35EBA08
	private void GetOwnerInfo(ref int tokenCount, ref int curBagCapacity, ref int maxBagCapacity) { }

	// RVA: 0x35EBBC8 Offset: 0x35EBBC8 VA: 0x35EBBC8
	private void UpdateBagCapacityText() { }

	// RVA: 0x35EBCFC Offset: 0x35EBCFC VA: 0x35EBCFC
	private void OnBagCapacityChanged(bool data) { }

	// RVA: 0x35EBDF8 Offset: 0x35EBDF8 VA: 0x35EBDF8 Slot: 62
	protected override void OnPurchaseBtnClick() { }

	// RVA: 0x35EC2A4 Offset: 0x35EC2A4 VA: 0x35EC2A4 Slot: 61
	protected override void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x35EC350 Offset: 0x35EC350 VA: 0x35EC350 Slot: 64
	protected override void OnCloseBtnClick() { }

	// RVA: 0x35EC3C4 Offset: 0x35EC3C4 VA: 0x35EC3C4
	protected void OnShowHud(bool s) { }

	// RVA: 0x35EC470 Offset: 0x35EC470 VA: 0x35EC470
	private void OnLocalPlayerBeHurt(int weaponDataID) { }

	// RVA: 0x35EC500 Offset: 0x35EC500 VA: 0x35EC500
	private void OnLocalPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x35EC57C Offset: 0x35EC57C VA: 0x35EC57C
	public void .ctor() { }

	// RVA: 0x35EC60C Offset: 0x35EC60C VA: 0x35EC60C
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x35EC614 Offset: 0x35EC614 VA: 0x35EC614
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35EC618 Offset: 0x35EC618 VA: 0x35EC618
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35EC61C Offset: 0x35EC61C VA: 0x35EC61C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35EC620 Offset: 0x35EC620 VA: 0x35EC620
	public void <>iFixBaseProxy_OnPurchaseBtnClick() { }

	// RVA: 0x35EC674 Offset: 0x35EC674 VA: 0x35EC674
	public void <>iFixBaseProxy_OnItemSelected(UiHudIngameShopItemSelectedContext P0) { }

	// RVA: 0x35EC6D8 Offset: 0x35EC6D8 VA: 0x35EC6D8
	public void <>iFixBaseProxy_OnCloseBtnClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitShopItems>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21507
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInGameBountyBoxShopController <>4__this; // 0x20
	public int cntPerFrame; // 0x28
	private Dictionary.Enumerator<int, List<HPNFKCFLLDJ>> <>7__wrap1; // 0x30
	private UIHudInGameShopCategoryController <catCtrl>5__3; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35EBCD0 Offset: 0x35EBCD0 VA: 0x35EBCD0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35EC72C Offset: 0x35EC72C VA: 0x35EC72C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35EC7A4 Offset: 0x35EC7A4 VA: 0x35EC7A4 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x35ECEE4 Offset: 0x35ECEE4 VA: 0x35ECEE4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x35ECF74 Offset: 0x35ECF74 VA: 0x35ECF74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35ECF7C Offset: 0x35ECF7C VA: 0x35ECF7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35ECFBC Offset: 0x35ECFBC VA: 0x35ECFBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

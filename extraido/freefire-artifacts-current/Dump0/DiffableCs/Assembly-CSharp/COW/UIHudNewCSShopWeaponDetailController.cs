// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudNewCSShopWeaponDetailController : UIBaseController // TypeDefIndex: 21717
{

	// Fields
	private uint m_CurItemId; // 0xAC
	private List<UIHudInventoryTagController> m_TagCtrls; // 0xB0
	private UIHudNewCSShopWeaponDetailView m_View; // 0xB8
	private bool m_HasPlayOpenAnim; // 0xC0
	private UIHudWeaponPropertyListHelper m_PropertyListHelper; // 0xC8
	private uint m_CurDisplayWeaponItemId; // 0xD0

	// Methods

	// RVA: 0x372C688 Offset: 0x372C688 VA: 0x372C688
	public static ResourceID GetResourceID() { }

	// RVA: 0x372C734 Offset: 0x372C734 VA: 0x372C734 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x372CB0C Offset: 0x372CB0C VA: 0x372CB0C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x372CC44 Offset: 0x372CC44 VA: 0x372CC44
	private void OnCloseBtnClick() { }

	// RVA: 0x372CE18 Offset: 0x372CE18 VA: 0x372CE18
	public void ShowAndPlayAnim() { }

	// RVA: 0x372CF04 Offset: 0x372CF04 VA: 0x372CF04 Slot: 40
	public override void Hide() { }

	// RVA: 0x372CD78 Offset: 0x372CD78 VA: 0x372CD78
	public void HideAndPlayAnim(bool showDetailBtn) { }

	[IteratorStateMachine]
	// RVA: 0x372CF7C Offset: 0x372CF7C VA: 0x372CF7C
	private IEnumerator WaitAnimAndHide(bool showDetailBtn) { }

	[IDTag(1)]
	// RVA: 0x372D068 Offset: 0x372D068 VA: 0x372D068
	public void ShowDetail(uint itemId) { }

	// RVA: 0x372D360 Offset: 0x372D360 VA: 0x372D360
	private JLKLCBKGBAO GetDisplayWeaponData(uint itemId) { }

	// RVA: 0x372E0BC Offset: 0x372E0BC VA: 0x372E0BC
	private JLKLCBKGBAO GetWeaponDataByItemId(uint itemId) { }

	// RVA: 0x372E1AC Offset: 0x372E1AC VA: 0x372E1AC
	private MKFCJLKOPLJ GetCurrentReplacerData(uint replacerItemId) { }

	// RVA: 0x372E670 Offset: 0x372E670 VA: 0x372E670
	private uint GetCurrentReplacerTargetWeaponId(Player localPlayer, AACOHFNEAJJ invMgr) { }

	[IDTag(0)]
	// RVA: 0x372E894 Offset: 0x372E894 VA: 0x372E894
	public void ShowDetail(string title, string desc) { }

	// RVA: 0x372DDBC Offset: 0x372DDBC VA: 0x372DDBC
	private void RefreshItemDetail(CHJDJHMPOJG itemData) { }

	// RVA: 0x372D690 Offset: 0x372D690 VA: 0x372D690
	private void RefreshWeaponDetail(JLKLCBKGBAO weapondata) { }

	// RVA: 0x372D4C8 Offset: 0x372D4C8 VA: 0x372D4C8
	private void ResetTag() { }

	// RVA: 0x372CBD0 Offset: 0x372CBD0 VA: 0x372CBD0
	private void ResetProperty(bool needClearItem) { }

	// RVA: 0x372ED38 Offset: 0x372ED38 VA: 0x372ED38
	private void RefreshAllPropertyReinforcedIcons() { }

	// RVA: 0x372EF10 Offset: 0x372EF10 VA: 0x372EF10
	private void OnSyncReinforceItems() { }

	// RVA: 0x372EF70 Offset: 0x372EF70 VA: 0x372EF70
	private void OnReinforceItemChanged(uint itemId) { }

	// RVA: 0x372F064 Offset: 0x372F064 VA: 0x372F064
	private void RefreshWeaponPropertyLayout() { }

	// RVA: 0x372EC2C Offset: 0x372EC2C VA: 0x372EC2C
	private void RefreshPropertyTableVisible() { }

	// RVA: 0x372EB14 Offset: 0x372EB14 VA: 0x372EB14
	private uint GetCurrentReinforceItemId(JLKLCBKGBAO displayWeaponData) { }

	// RVA: 0x372F208 Offset: 0x372F208 VA: 0x372F208
	public void .ctor() { }

	// RVA: 0x372F2C0 Offset: 0x372F2C0 VA: 0x372F2C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x372F2C8 Offset: 0x372F2C8 VA: 0x372F2C8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x372F2D0 Offset: 0x372F2D0 VA: 0x372F2D0
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 21715
{

	// Fields
	public JLKLCBKGBAO weapondata; // 0x10

	// Methods

	// RVA: 0x372EB0C Offset: 0x372EB0C VA: 0x372EB0C
	public void .ctor() { }

	// RVA: 0x372F2D8 Offset: 0x372F2D8 VA: 0x372F2D8
	internal bool <RefreshWeaponDetail>b__0(WeaponTabData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitAnimAndHide>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21716
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudNewCSShopWeaponDetailController <>4__this; // 0x20
	public bool showDetailBtn; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x372D03C Offset: 0x372D03C VA: 0x372D03C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x372F314 Offset: 0x372F314 VA: 0x372F314 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x372F318 Offset: 0x372F318 VA: 0x372F318 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x372F590 Offset: 0x372F590 VA: 0x372F590 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x372F598 Offset: 0x372F598 VA: 0x372F598 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x372F5D8 Offset: 0x372F5D8 VA: 0x372F5D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

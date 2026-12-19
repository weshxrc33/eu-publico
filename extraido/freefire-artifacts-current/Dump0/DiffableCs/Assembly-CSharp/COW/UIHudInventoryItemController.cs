// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryItemController : UIInventoryItemControllerBase // TypeDefIndex: 21538
{

	// Fields
	protected UIHudInventoryItemView m_View; // 0xE0
	private uint m_AsyncLoadUIAtlasTicket; // 0xE8

	// Methods

	// RVA: 0x36286BC Offset: 0x36286BC VA: 0x36286BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3628768 Offset: 0x3628768 VA: 0x3628768
	public static bool KillCamDontDestroy() { }

	// RVA: 0x36287B4 Offset: 0x36287B4 VA: 0x36287B4 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x3628814 Offset: 0x3628814 VA: 0x3628814 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3628894 Offset: 0x3628894 VA: 0x3628894 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3628CBC Offset: 0x3628CBC VA: 0x3628CBC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3628D3C Offset: 0x3628D3C VA: 0x3628D3C
	private void CancelAsyncLoadIconUIAtlasTicket() { }

	// RVA: 0x3628DE8 Offset: 0x3628DE8 VA: 0x3628DE8 Slot: 69
	protected virtual void CreateHudView() { }

	// RVA: 0x3628A88 Offset: 0x3628A88 VA: 0x3628A88
	public void ShowAmmoGuideEffect(bool isShow) { }

	// RVA: 0x3628F64 Offset: 0x3628F64 VA: 0x3628F64 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3629078 Offset: 0x3629078 VA: 0x3629078
	public void OnRecycle() { }

	// RVA: 0x362926C Offset: 0x362926C VA: 0x362926C
	public void OnReInit() { }

	// RVA: 0x362946C Offset: 0x362946C VA: 0x362946C
	public void SetItemNameColor(Color newColor) { }

	// RVA: 0x3629524 Offset: 0x3629524 VA: 0x3629524
	public void RefreshDisplayName() { }

	// RVA: 0x36296D0 Offset: 0x36296D0 VA: 0x36296D0 Slot: 70
	public virtual void SetUIData(UIItem item) { }

	// RVA: 0x362A174 Offset: 0x362A174 VA: 0x362A174
	private void RefreshCollectionTrialDragState(CHJDJHMPOJG itemData) { }

	// RVA: 0x362A2CC Offset: 0x362A2CC VA: 0x362A2CC Slot: 71
	public virtual void RefeshCount(int count) { }

	// RVA: 0x3629D58 Offset: 0x3629D58 VA: 0x3629D58
	public void SetItemBg(CHJDJHMPOJG itemData) { }

	// RVA: 0x362A358 Offset: 0x362A358 VA: 0x362A358
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x362A420 Offset: 0x362A420 VA: 0x362A420
	private void OnOpBtnGOClick() { }

	// RVA: 0x362AF60 Offset: 0x362AF60 VA: 0x362AF60
	private void PlaySoundByUseItem(LGDPEFPFOBK item) { }

	// RVA: 0x362AFC4 Offset: 0x362AFC4 VA: 0x362AFC4 Slot: 61
	protected override void OnItemToggleChanged() { }

	// RVA: 0x362AB18 Offset: 0x362AB18 VA: 0x362AB18
	private bool HasWeaponCanReplace() { }

	// RVA: 0x362B258 Offset: 0x362B258 VA: 0x362B258
	public void HideOpBtnGo() { }

	// RVA: 0x362B364 Offset: 0x362B364 VA: 0x362B364
	public UISprite GetItemIcon() { }

	// RVA: 0x362B3CC Offset: 0x362B3CC VA: 0x362B3CC Slot: 62
	public override UIToggle GetToggle() { }

	// RVA: 0x362B434 Offset: 0x362B434 VA: 0x362B434 Slot: 63
	public override GameObject GetHighlightGO() { }

	// RVA: 0x362B49C Offset: 0x362B49C VA: 0x362B49C Slot: 64
	public override void SetHighlightGoActive(bool paramActive) { }

	// RVA: 0x362B59C Offset: 0x362B59C VA: 0x362B59C Slot: 65
	public override GameObject GetDragGO() { }

	// RVA: 0x362B604 Offset: 0x362B604 VA: 0x362B604 Slot: 66
	public override GameObject GetNonDragGO() { }

	// RVA: 0x362B66C Offset: 0x362B66C VA: 0x362B66C
	private void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x362B88C Offset: 0x362B88C VA: 0x362B88C Slot: 67
	public override GameObject GetDragRedGo() { }

	// RVA: 0x362B8F4 Offset: 0x362B8F4 VA: 0x362B8F4 Slot: 60
	protected override bool HandleReleaseEvent(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x362C580 Offset: 0x362C580 VA: 0x362C580 Slot: 72
	protected virtual void ShowItemCount(int count) { }

	// RVA: 0x362C6B0 Offset: 0x362C6B0 VA: 0x362C6B0
	private bool IsShopToken() { }

	// RVA: 0x362C770 Offset: 0x362C770 VA: 0x362C770
	public void .ctor() { }

	// RVA: 0x362C778 Offset: 0x362C778 VA: 0x362C778
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x362C780 Offset: 0x362C780 VA: 0x362C780
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x362C788 Offset: 0x362C788 VA: 0x362C788
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x362C790 Offset: 0x362C790 VA: 0x362C790
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x362C798 Offset: 0x362C798 VA: 0x362C798
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x362C7A0 Offset: 0x362C7A0 VA: 0x362C7A0
	public void <>iFixBaseProxy_OnItemToggleChanged() { }

	// RVA: 0x362C7A8 Offset: 0x362C7A8 VA: 0x362C7A8
	public bool <>iFixBaseProxy_HandleReleaseEvent(UIInventoryItemDragDropContainer P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 21537
{

	// Fields
	public LLKBKJNHFAO weapon; // 0x10

	// Methods

	// RVA: 0x3629D50 Offset: 0x3629D50 VA: 0x3629D50
	public void .ctor() { }

	// RVA: 0x362C7B0 Offset: 0x362C7B0 VA: 0x362C7B0
	internal string <SetUIData>b__0() { }
}

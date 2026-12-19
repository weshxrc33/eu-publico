// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultClothSetRecommendController : UIBaseController, IEasyList // TypeDefIndex: 22838
{

	// Fields
	private UINewVaultClothSetRecommendView m_View; // 0xB0
	private uint m_SelectClothID; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private UIModelAvatar m_ModelAvatar; // 0xC8
	private UIClickMask m_ClickMask; // 0xD0
	private Action OnClose; // 0xD8
	private uint m_CurrentSelectSetID; // 0xE0
	private List<UIStandardItemMAXBController> m_ClothSetList; // 0xE8
	private UINewVaultClothSetRecommendItemController m_CurrentSelectSetItemCtrl; // 0xF0

	// Methods

	// RVA: 0x3CC6124 Offset: 0x3CC6124 VA: 0x3CC6124
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CC61D0 Offset: 0x3CC61D0 VA: 0x3CC61D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CC6500 Offset: 0x3CC6500 VA: 0x3CC6500 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3CC6564 Offset: 0x3CC6564 VA: 0x3CC6564 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3CC65EC Offset: 0x3CC65EC VA: 0x3CC65EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3CC666C Offset: 0x3CC666C VA: 0x3CC666C
	public void SetViewData(uint selectClothID, UIWidget Clickbg, Action onClose) { }

	// RVA: 0x3CC70CC Offset: 0x3CC70CC VA: 0x3CC70CC
	private AvatarWardrobeData GetRealSeriesItemData(AvatarWardrobeData data) { }

	// RVA: 0x3CC7230 Offset: 0x3CC7230 VA: 0x3CC7230 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CC7310 Offset: 0x3CC7310 VA: 0x3CC7310 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CC73FC Offset: 0x3CC73FC VA: 0x3CC73FC
	public UIMaleAvatar TryGetNewVaultAvatar() { }

	// RVA: 0x3CC752C Offset: 0x3CC752C VA: 0x3CC752C
	public void SetCurrentSelectSetID(uint setID, UINewVaultClothSetRecommendItemController itemCtrl) { }

	// RVA: 0x3CC75B4 Offset: 0x3CC75B4 VA: 0x3CC75B4
	private HashSet<uint> GetCurrentCheckedClothIDs() { }

	// RVA: 0x3CC7AE0 Offset: 0x3CC7AE0 VA: 0x3CC7AE0
	private void OnDressUpClick() { }

	// RVA: 0x3CC86E4 Offset: 0x3CC86E4 VA: 0x3CC86E4
	public void .ctor() { }

	// RVA: 0x3CC876C Offset: 0x3CC876C VA: 0x3CC876C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CC8774 Offset: 0x3CC8774 VA: 0x3CC8774
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3CC877C Offset: 0x3CC877C VA: 0x3CC877C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3CC8784 Offset: 0x3CC8784 VA: 0x3CC8784
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 22837
{

	// Fields
	public AvatarWardrobeData selectClothData; // 0x10
	public UINewVaultClothSetRecommendController <>4__this; // 0x18

	// Methods

	// RVA: 0x3CC86DC Offset: 0x3CC86DC VA: 0x3CC86DC
	public void .ctor() { }

	// RVA: 0x3CC878C Offset: 0x3CC878C VA: 0x3CC878C
	internal bool <OnDressUpClick>b__0(AvatarWardrobeData e) { }

	// RVA: 0x3CC87BC Offset: 0x3CC87BC VA: 0x3CC87BC
	internal void <OnDressUpClick>b__1() { }
}

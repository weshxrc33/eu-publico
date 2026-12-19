// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTakeTurnsShopController : UIHudTakeTurnsShopBaseController // TypeDefIndex: 16685
{

	// Fields
	private MMEEJCMLFJD m_RoundState; // 0x120
	private List<UIHudTakeTurnsShopRoundItemBaseController> m_RoundItemCtrls; // 0x128
	private List<int> m_RoundTypes; // 0x130
	private List<int> m_RoundStates; // 0x138
	private HashSet<int> m_RoundScrollPlayed; // 0x140
	private bool m_NeedPlayRoundScroll; // 0x148
	private float m_RoundScrollStartX; // 0x14C
	private float m_RoundScrollTarX; // 0x150
	private const float RoundScrollDuration = 1;
	private uint m_OthersChoosingMaskDelayCall; // 0x154
	private UIHudCSShopWeaponDetailController m_WeaponDetail; // 0x158
	protected Vector3 m_TitleRootPosDefault; // 0x160
	protected Color m_TitleLabelColorDefault; // 0x16C
	protected Vector3 m_CloseBtnPosDefault; // 0x17C
	protected Color m_CloseIconColorDefault; // 0x188
	protected string m_CloseIconNameDefault; // 0x198
	protected Color m_BuyBtnLabelColorTopDefault; // 0x1A0
	protected Color m_BuyBtnLabelColorBottomDefault; // 0x1B0
	protected string m_BuyBtnIconDefault; // 0x1C0
	private VisualInstanceHolder m_AdditionalUIHolder; // 0x1C8
	private int m_DetailTouchFrame; // 0x1D0

	// Methods

	// RVA: 0x1EE1DBC Offset: 0x1EE1DBC VA: 0x1EE1DBC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1EE1E9C Offset: 0x1EE1E9C VA: 0x1EE1E9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EE1F48 Offset: 0x1EE1F48 VA: 0x1EE1F48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EE21A0 Offset: 0x1EE21A0 VA: 0x1EE21A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1EE2818 Offset: 0x1EE2818 VA: 0x1EE2818 Slot: 66
	protected override void SetUIData() { }

	// RVA: 0x1EE296C Offset: 0x1EE296C VA: 0x1EE296C Slot: 57
	protected override void OnInitSpecialUIElement() { }

	// RVA: 0x1EE29DC Offset: 0x1EE29DC VA: 0x1EE29DC Slot: 56
	protected override void RecordDefaultSkinInfo() { }

	// RVA: 0x1EE226C Offset: 0x1EE226C VA: 0x1EE226C
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1EE2B9C Offset: 0x1EE2B9C VA: 0x1EE2B9C
	private void SetSkinElement(UISprite sprite, string name, string defaultName) { }

	// RVA: 0x1EE2D3C Offset: 0x1EE2D3C VA: 0x1EE2D3C Slot: 68
	protected override UIHudTakeTurnsShopCategoryBaseController CreateCategory(Transform container) { }

	// RVA: 0x1EE2E1C Offset: 0x1EE2E1C VA: 0x1EE2E1C
	public void SetTakeTurnsShopView(MMEEJCMLFJD state, int curRound, int maxRound) { }

	// RVA: 0x1EE3B40 Offset: 0x1EE3B40 VA: 0x1EE3B40
	private void SetItemView(MMEEJCMLFJD state, int curRound, int maxRound) { }

	// RVA: 0x1EE4310 Offset: 0x1EE4310 VA: 0x1EE4310
	private void SetRoundItem(int curRound, int maxRound) { }

	// RVA: 0x1EE39DC Offset: 0x1EE39DC VA: 0x1EE39DC
	private UIHudTakeTurnsShopRoundItemBaseController CreateItem() { }

	// RVA: 0x1EE4750 Offset: 0x1EE4750 VA: 0x1EE4750
	private void Update() { }

	// RVA: 0x1EE4970 Offset: 0x1EE4970 VA: 0x1EE4970 Slot: 69
	protected override bool CheckCanPurchase() { }

	// RVA: 0x1EE4AD8 Offset: 0x1EE4AD8 VA: 0x1EE4AD8
	private void OnOthersChoosingMaskClick() { }

	// RVA: 0x1EE4D2C Offset: 0x1EE4D2C VA: 0x1EE4D2C
	private void OnLongPress(UihudCsshopWeaponItemLongPressContext ctx) { }

	// RVA: 0x1EE4F44 Offset: 0x1EE4F44 VA: 0x1EE4F44
	public void .ctor() { }

	// RVA: 0x1EE5078 Offset: 0x1EE5078 VA: 0x1EE5078
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1EE5080 Offset: 0x1EE5080 VA: 0x1EE5080
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EE5088 Offset: 0x1EE5088 VA: 0x1EE5088
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1EE5090 Offset: 0x1EE5090 VA: 0x1EE5090
	public void <>iFixBaseProxy_SetUIData() { }

	// RVA: 0x1EE5098 Offset: 0x1EE5098 VA: 0x1EE5098
	public void <>iFixBaseProxy_OnInitSpecialUIElement() { }

	// RVA: 0x1EE50A0 Offset: 0x1EE50A0 VA: 0x1EE50A0
	public void <>iFixBaseProxy_RecordDefaultSkinInfo() { }

	// RVA: 0x1EE50FC Offset: 0x1EE50FC VA: 0x1EE50FC
	public UIHudTakeTurnsShopCategoryBaseController <>iFixBaseProxy_CreateCategory(Transform P0) { }

	// RVA: 0x1EE5104 Offset: 0x1EE5104 VA: 0x1EE5104
	public bool <>iFixBaseProxy_CheckCanPurchase() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 16684
{

	// Fields
	public TweenScale ts; // 0x10

	// Methods

	// RVA: 0x1EE4D24 Offset: 0x1EE4D24 VA: 0x1EE4D24
	public void .ctor() { }

	// RVA: 0x1EE510C Offset: 0x1EE510C VA: 0x1EE510C
	internal void <OnOthersChoosingMaskClick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTakeTurnsShopItemBaseController : UIBaseController // TypeDefIndex: 16688
{

	// Fields
	protected UIHudTakeTurnsShopItemViewExt m_View; // 0xB0
	protected CSShopItemData m_Data; // 0xB8
	protected bool m_Selected; // 0xC0
	private uint m_PurchaseCnt; // 0xC4
	private uint m_LimitCnt; // 0xC8
	protected uint m_Quality; // 0xCC
	private uint m_Price; // 0xD0
	private GameObject[] m_BuffTips; // 0xD8
	private float m_StartPressTime; // 0xE0
	private uint m_BuffId; // 0xE4
	private GameObject m_PressedBtn; // 0xE8
	private VisualInstanceHolder m_AdditionalSkinned; // 0xF0

	// Methods

	// RVA: 0x1EE6710 Offset: 0x1EE6710 VA: 0x1EE6710
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EE67BC Offset: 0x1EE67BC VA: 0x1EE67BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EE7034 Offset: 0x1EE7034 VA: 0x1EE7034 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1EE7738 Offset: 0x1EE7738 VA: 0x1EE7738
	private void Update() { }

	// RVA: 0x1EE77AC Offset: 0x1EE77AC VA: 0x1EE77AC
	private void OnItemBtnClick() { }

	// RVA: 0x1EE7964 Offset: 0x1EE7964 VA: 0x1EE7964
	public UIButton GetTutorialBindingBtn() { }

	// RVA: 0x1EE7A2C Offset: 0x1EE7A2C VA: 0x1EE7A2C
	public UIWidget GetTutorialBindingWidget() { }

	// RVA: 0x1EDFD78 Offset: 0x1EDFD78 VA: 0x1EDFD78
	public void SetUIData(CSShopItemData data, uint quality = 0, bool isPurchaseRefresh = false) { }

	// RVA: 0x1EE7548 Offset: 0x1EE7548 VA: 0x1EE7548
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1EE1604 Offset: 0x1EE1604 VA: 0x1EE1604
	public UIToggleButton GetToggleButton() { }

	// RVA: 0x1EE822C Offset: 0x1EE822C VA: 0x1EE822C
	private void RefreshPrice(int playerCoin) { }

	// RVA: 0x1EE7DAC Offset: 0x1EE7DAC VA: 0x1EE7DAC
	private void CheckItemsValid() { }

	// RVA: 0x1EE7F8C Offset: 0x1EE7F8C VA: 0x1EE7F8C
	private void CheckLimitation() { }

	// RVA: 0x1EE7AF4 Offset: 0x1EE7AF4 VA: 0x1EE7AF4
	private uint GetLimitCount() { }

	// RVA: 0x1EE82B0 Offset: 0x1EE82B0 VA: 0x1EE82B0
	private void OnItemPurchased(UiHudCsshopItemPurchasedContext ctx) { }

	// RVA: 0x1EE7BCC Offset: 0x1EE7BCC VA: 0x1EE7BCC
	private bool CheckPriceValid() { }

	// RVA: 0x1EE8384 Offset: 0x1EE8384 VA: 0x1EE8384
	private void OnItemSelected(uint selectedItemId, uint selectedPurchaseCnt) { }

	// RVA: 0x1EE78B4 Offset: 0x1EE78B4 VA: 0x1EE78B4
	private void SetSelected(bool v) { }

	// RVA: 0x1EE845C Offset: 0x1EE845C VA: 0x1EE845C
	private void OnCoinChanged(int data) { }

	// RVA: 0x1EE84CC Offset: 0x1EE84CC VA: 0x1EE84CC
	private void OnShow() { }

	// RVA: 0x1EE852C Offset: 0x1EE852C VA: 0x1EE852C
	private void RefreshLimitation(UiCspurhaseLimitationContext data) { }

	// RVA: 0x1EE8644 Offset: 0x1EE8644 VA: 0x1EE8644
	private void OnFreeCardCountChanged() { }

	// RVA: 0x1EE8768 Offset: 0x1EE8768 VA: 0x1EE8768
	public void ShowTutorial(TutorialEventEnum eTutorialEvent) { }

	// RVA: 0x1EE8898 Offset: 0x1EE8898 VA: 0x1EE8898
	private void OnODFactionChange(int value) { }

	// RVA: 0x1EE8900 Offset: 0x1EE8900 VA: 0x1EE8900
	private void OnItemAccountChanged(uint itemID) { }

	// RVA: 0x1EE8988 Offset: 0x1EE8988 VA: 0x1EE8988
	public void SetBuffData(uint buffId) { }

	// RVA: 0x1EE8BA0 Offset: 0x1EE8BA0 VA: 0x1EE8BA0
	public uint GetDataItemId() { }

	// RVA: 0x1EE8C18 Offset: 0x1EE8C18 VA: 0x1EE8C18
	private void OnItemPress(GameObject go, bool pressed) { }

	// RVA: 0x1EE8E00 Offset: 0x1EE8E00 VA: 0x1EE8E00
	private void OnItemClick(GameObject go) { }

	// RVA: 0x1EE8FFC Offset: 0x1EE8FFC VA: 0x1EE8FFC
	public UIWidget GetItemWidget() { }

	// RVA: 0x1EE8E78 Offset: 0x1EE8E78 VA: 0x1EE8E78
	private void ShowDetail() { }

	// RVA: 0x1EE8CC4 Offset: 0x1EE8CC4 VA: 0x1EE8CC4
	public void HideDetail() { }

	// RVA: 0x1EE9064 Offset: 0x1EE9064 VA: 0x1EE9064
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1EE90FC Offset: 0x1EE90FC VA: 0x1EE90FC
	private bool <RefreshLimitation>b__32_0(FKMPJFFMIFD i) { }

	// RVA: 0x1EE912C Offset: 0x1EE912C VA: 0x1EE912C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EE9134 Offset: 0x1EE9134 VA: 0x1EE9134
	public void <>iFixBaseProxy_OnUIDestory() { }
}

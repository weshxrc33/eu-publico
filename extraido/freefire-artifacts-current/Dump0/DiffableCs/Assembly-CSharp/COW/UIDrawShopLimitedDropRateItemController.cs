// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopLimitedDropRateItemController : UIBaseController // TypeDefIndex: 16525
{

	// Fields
	private UIGachaRulesPopUpDropRateV2ItemView m_View; // 0xB0
	private UIStandardItemMiniController m_MiniItem; // 0xB8
	private uint m_DrawShopId; // 0xC0
	private uint m_PoolItemId; // 0xC4
	private string m_Probability; // 0xC8
	private BaseItemInfo m_ItemInfo; // 0xD0
	private UIModelDrawShop m_ModelDrawShop; // 0xD8

	// Methods

	// RVA: 0x1E07C68 Offset: 0x1E07C68 VA: 0x1E07C68
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E07D14 Offset: 0x1E07D14 VA: 0x1E07D14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E07F04 Offset: 0x1E07F04 VA: 0x1E07F04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E07F84 Offset: 0x1E07F84 VA: 0x1E07F84
	public void SetViewInfo(uint drawShopId, uint poolItemId, string probability) { }

	// RVA: 0x1E08028 Offset: 0x1E08028 VA: 0x1E08028 Slot: 56
	protected virtual void RefreshDisplay() { }

	// RVA: 0x1E08128 Offset: 0x1E08128 VA: 0x1E08128
	private BaseItemInfo GetItemDataByPoolItemId(uint drawShopId, uint poolItemId) { }

	// RVA: 0x1E083E4 Offset: 0x1E083E4 VA: 0x1E083E4
	private void SetStandardItemMini() { }

	// RVA: 0x1E08688 Offset: 0x1E08688 VA: 0x1E08688
	private void SetStatusSprites() { }

	// RVA: 0x1E087E0 Offset: 0x1E087E0 VA: 0x1E087E0
	private bool IsItemRemoved(UIModelDrawShop.DrawShopLimitedPoolContentData limitedData, uint poolItemId) { }

	// RVA: 0x1E088A4 Offset: 0x1E088A4 VA: 0x1E088A4
	public void .ctor() { }

	// RVA: 0x1E0894C Offset: 0x1E0894C VA: 0x1E0894C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E08954 Offset: 0x1E08954 VA: 0x1E08954
	public void <>iFixBaseProxy_OnUIDestory() { }
}

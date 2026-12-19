// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopPreviewPopWndItemController : UIBaseController // TypeDefIndex: 16541
{

	// Fields
	private UIDrawShopPreviewPopWndItemView m_View; // 0xB0
	private UIStandardItemMiniController m_ItemCtrl; // 0xB8
	private uint m_ChestId; // 0xC0
	private uint m_GoodsId; // 0xC4
	private BaseItemInfo m_ItemInfo; // 0xC8
	private bool m_IsGrandPrize; // 0xD0

	// Methods

	// RVA: 0x1E11F0C Offset: 0x1E11F0C VA: 0x1E11F0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E11FB8 Offset: 0x1E11FB8 VA: 0x1E11FB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E1214C Offset: 0x1E1214C VA: 0x1E1214C
	public void SetViewData(uint chestId, uint goodsId, BaseItemInfo itemInfo, bool isGrandPrize = false) { }

	// RVA: 0x1E123EC Offset: 0x1E123EC VA: 0x1E123EC
	private void RefreshStateDisplay() { }

	// RVA: 0x1E125D0 Offset: 0x1E125D0 VA: 0x1E125D0
	private void RefreshVFX() { }

	// RVA: 0x1E12668 Offset: 0x1E12668 VA: 0x1E12668 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E126C4 Offset: 0x1E126C4 VA: 0x1E126C4
	public void .ctor() { }

	// RVA: 0x1E1274C Offset: 0x1E1274C VA: 0x1E1274C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E12754 Offset: 0x1E12754 VA: 0x1E12754
	public void <>iFixBaseProxy_OnUIDestory() { }
}

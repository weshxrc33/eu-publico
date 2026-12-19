// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITailorUnlockPopupWndController : UIMallPurchaseBaseController // TypeDefIndex: 19281
{

	// Fields
	private TailorUnlockDesc m_TailorUnlockDesc; // 0x150
	private UIModelInventory m_ModelInventory; // 0x158
	private uint m_UniqueTokenItemID; // 0x160
	private uint m_GeneralTokenItemID; // 0x164
	private const string TOKENFORMAT = "{0}/{1}";
	private const string TOKENNOTENOUGHFORMAT = "[FF0000]{0}[-]/{1}";
	private int m_tokenCnt; // 0x168
	private uint m_needCnt; // 0x16C
	private bool m_isBundleCloth; // 0x170

	// Methods

	// RVA: 0x2B279F4 Offset: 0x2B279F4 VA: 0x2B279F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B27AA0 Offset: 0x2B27AA0 VA: 0x2B27AA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B27BFC Offset: 0x2B27BFC VA: 0x2B27BFC
	protected void OnTailorUnlockBtnClick() { }

	// RVA: 0x2B27ED0 Offset: 0x2B27ED0 VA: 0x2B27ED0
	public void RefreshData(TailorUnlockDesc tailorUnlockDesc, uint uniqueTokenID, uint generalTokenID, bool isBundleCloth = false, ETailorUnlockTokenType TokenType = 0) { }

	// RVA: 0x2B28254 Offset: 0x2B28254 VA: 0x2B28254
	private void RefreshBuyBtnTokenUI() { }

	// RVA: 0x2B28504 Offset: 0x2B28504 VA: 0x2B28504
	public void .ctor() { }

	// RVA: 0x2B2850C Offset: 0x2B2850C VA: 0x2B2850C
	public void <>iFixBaseProxy_OnUIInit() { }
}

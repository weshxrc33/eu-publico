// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINB2RESYSGrandPrizeController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15076
{

	// Fields
	private uint m_CurrentChooseId; // 0xF0
	private uint m_ChooseRefreshDelayKey; // 0xF4
	private BaseItemInfo m_LeftPrizeItem; // 0xF8
	private BaseItemInfo m_RightPrizeItem; // 0x100
	private readonly Vector3 SelectBundleScale; // 0x108
	private readonly Vector3 UnselectBundleScale; // 0x114
	private UINB2RESYSGrandPrizeView m_View; // 0x120
	private UIModelNB2RESYS m_Model; // 0x128
	private UINB2RESYSGrandPrizeController.EDisplayMode m_DisplayMode; // 0x130
	private bool m_IsChooseRequestSent; // 0x134
	private BaseItemInfo m_AdditionalPrizeItem; // 0x138

	// Methods

	// RVA: 0x1841680 Offset: 0x1841680 VA: 0x1841680
	private void InitChooseView() { }

	// RVA: 0x1841F8C Offset: 0x1841F8C VA: 0x1841F8C
	private void OnChooseAnimReachRefreshPoint() { }

	// RVA: 0x1841994 Offset: 0x1841994 VA: 0x1841994
	private void CancelChooseRefreshDelay() { }

	// RVA: 0x1841A48 Offset: 0x1841A48 VA: 0x1841A48
	private BaseItemInfo CreatePrizeItem(uint itemId) { }

	// RVA: 0x1841D78 Offset: 0x1841D78 VA: 0x1841D78
	private void RefreshChooseView() { }

	// RVA: 0x1841FE8 Offset: 0x1841FE8 VA: 0x1841FE8
	private void OnClickLeftPrize() { }

	// RVA: 0x18421C8 Offset: 0x18421C8 VA: 0x18421C8
	private void OnClickRightPrize() { }

	// RVA: 0x1842054 Offset: 0x1842054 VA: 0x1842054
	private void SelectPrize(uint itemId) { }

	// RVA: 0x1842234 Offset: 0x1842234 VA: 0x1842234
	private void OnClickLeftPrizePreview() { }

	// RVA: 0x18423D4 Offset: 0x18423D4 VA: 0x18423D4
	private void OnClickRightPrizePreview() { }

	// RVA: 0x1842430 Offset: 0x1842430 VA: 0x1842430
	private void OnClickChooseConfirm() { }

	// RVA: 0x1842578 Offset: 0x1842578 VA: 0x1842578
	private void CommitPendingChoiceIfNeeded() { }

	// RVA: 0x1842614 Offset: 0x1842614 VA: 0x1842614
	public static ResourceID GetResourceID() { }

	// RVA: 0x18426C0 Offset: 0x18426C0 VA: 0x18426C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1842C58 Offset: 0x1842C58 VA: 0x1842C58 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1842CC4 Offset: 0x1842CC4 VA: 0x1842CC4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1842D1C Offset: 0x1842D1C VA: 0x1842D1C
	public void SetDisplayMode(UINB2RESYSGrandPrizeController.EDisplayMode displayMode) { }

	// RVA: 0x1841B34 Offset: 0x1841B34 VA: 0x1841B34
	private bool PlayModeAnim(string animName, out float eventTime) { }

	// RVA: 0x1842F28 Offset: 0x1842F28 VA: 0x1842F28
	private void RefreshCurrentMode() { }

	// RVA: 0x1842E80 Offset: 0x1842E80 VA: 0x1842E80
	private void LoadModeCdn() { }

	// RVA: 0x18432FC Offset: 0x18432FC VA: 0x18432FC
	private void LoadCdn(UINetworkTexture texture, int cdnType) { }

	// RVA: 0x1843518 Offset: 0x1843518 VA: 0x1843518
	private void OnClickClose() { }

	// RVA: 0x1842290 Offset: 0x1842290 VA: 0x1842290
	private void OpenItemPreview(BaseItemInfo item) { }

	// RVA: 0x1843574 Offset: 0x1843574 VA: 0x1843574 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1843714 Offset: 0x1843714 VA: 0x1843714 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1842FB0 Offset: 0x1842FB0 VA: 0x1842FB0
	private void InitPurchaseView() { }

	// RVA: 0x1843798 Offset: 0x1843798 VA: 0x1843798
	private string GetDiscountTag(uint originalPrice, uint currentPrice) { }

	// RVA: 0x18439C8 Offset: 0x18439C8 VA: 0x18439C8
	private void OnClickAdditionalPrizePreview() { }

	// RVA: 0x1843A24 Offset: 0x1843A24 VA: 0x1843A24
	private void OnClickAdditionalPurchase() { }

	// RVA: 0x1843C1C Offset: 0x1843C1C VA: 0x1843C1C
	public void .ctor() { }

	// RVA: 0x1843C44 Offset: 0x1843C44 VA: 0x1843C44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1843C4C Offset: 0x1843C4C VA: 0x1843C4C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1843C54 Offset: 0x1843C54 VA: 0x1843C54
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDisplayMode // TypeDefIndex: 15075
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSGrandPrizeController.EDisplayMode None = 0;
	public const UINB2RESYSGrandPrizeController.EDisplayMode Choose = 1;
	public const UINB2RESYSGrandPrizeController.EDisplayMode Purchase = 2;
}

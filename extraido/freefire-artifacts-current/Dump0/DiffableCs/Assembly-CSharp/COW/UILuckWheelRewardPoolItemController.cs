// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILuckWheelRewardPoolItemController : UIBaseController // TypeDefIndex: 22657
{

	// Fields
	private UILuckWheelRewardPoolItemView m_View; // 0xB0
	private CSLuckyWheelShopItemDesc m_RewardItem; // 0xB8
	private UIModelLuckyWheel m_Model; // 0xC0
	private UIModelGacha m_ModelGacha; // 0xC8
	private UILuckyWheelPreviewRewardPoolItemController m_ItemCtrl; // 0xD0
	private uint m_Price; // 0xD8
	private bool m_CanBuyItem; // 0xDC
	public bool ForceFullScreenPreview; // 0xDD
	private uint m_DelayCall; // 0xE0
	private Vector3 m_OriginalPos; // 0xE4

	// Methods

	// RVA: 0x3BFE1DC Offset: 0x3BFE1DC VA: 0x3BFE1DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BFE288 Offset: 0x3BFE288 VA: 0x3BFE288 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BFE694 Offset: 0x3BFE694 VA: 0x3BFE694 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3BFE74C Offset: 0x3BFE74C VA: 0x3BFE74C
	public void SetViewData(CSLuckyWheelShopItemDesc rewardItem, bool needRefreshAnim = false) { }

	// RVA: 0x3BFE80C Offset: 0x3BFE80C VA: 0x3BFE80C
	private void SetStandItemMiniData(CSLuckyWheelShopItemDesc rewardItem) { }

	// RVA: 0x3BFE590 Offset: 0x3BFE590 VA: 0x3BFE590
	private void AddEventDelegate() { }

	// RVA: 0x3BFE8D0 Offset: 0x3BFE8D0 VA: 0x3BFE8D0
	private void RefreshBuyBtnState() { }

	// RVA: 0x3BFEAD0 Offset: 0x3BFEAD0 VA: 0x3BFEAD0
	private void RefreshPrice() { }

	// RVA: 0x3BFECC8 Offset: 0x3BFECC8 VA: 0x3BFECC8
	private void RefreshTag() { }

	// RVA: 0x3BFF134 Offset: 0x3BFF134 VA: 0x3BFF134
	private void OnBuyBtnClick() { }

	// RVA: 0x3BFF580 Offset: 0x3BFF580 VA: 0x3BFF580
	public void PlayUnLockVfx() { }

	// RVA: 0x3BFF63C Offset: 0x3BFF63C VA: 0x3BFF63C
	public void HideUnLockVfx() { }

	// RVA: 0x3BFF6B0 Offset: 0x3BFF6B0 VA: 0x3BFF6B0
	public void PlayAnimation(CSLuckyWheelShopItemDesc desc) { }

	// RVA: 0x3BFF9A4 Offset: 0x3BFF9A4 VA: 0x3BFF9A4
	public void SkipAnimation() { }

	// RVA: 0x3BFFAC8 Offset: 0x3BFFAC8 VA: 0x3BFFAC8
	public void ResetAnimation() { }

	// RVA: 0x3BFFBC0 Offset: 0x3BFFBC0 VA: 0x3BFFBC0
	public void SetBuyBtnState(bool flag) { }

	// RVA: 0x3BFFC3C Offset: 0x3BFFC3C VA: 0x3BFFC3C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BFFCC4 Offset: 0x3BFFCC4 VA: 0x3BFFCC4
	private void <OnBuyBtnClick>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x3BFFCF0 Offset: 0x3BFFCF0 VA: 0x3BFFCF0
	private void <PlayAnimation>b__22_0() { }

	// RVA: 0x3BFFD20 Offset: 0x3BFFD20 VA: 0x3BFFD20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BFFD28 Offset: 0x3BFFD28 VA: 0x3BFFD28
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisInventoryUpgradePopController : UIPopupWindowController // TypeDefIndex: 16930
{

	// Fields
	private UIHippoCrisisInventoryUpgradePopView m_View; // 0xF0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xF8
	private bool m_CanUpgradeByMaterial; // 0x100
	private bool m_CanUpgradeByMoney; // 0x101
	private uint m_NextSafeBoxId; // 0x104

	// Methods

	// RVA: 0x1FC1E68 Offset: 0x1FC1E68 VA: 0x1FC1E68
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FC1F14 Offset: 0x1FC1F14 VA: 0x1FC1F14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FC2338 Offset: 0x1FC2338 VA: 0x1FC2338 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FC239C Offset: 0x1FC239C VA: 0x1FC239C
	public void SetViewData(HippoWarehouseLevelDesc nextLevelInfo) { }

	// RVA: 0x1FC2AB4 Offset: 0x1FC2AB4 VA: 0x1FC2AB4
	public void SetSafeBoxData(uint currentSafeBoxCap, uint nextSafeBoxCap, uint nextSafeBoxId) { }

	// RVA: 0x1FC2C80 Offset: 0x1FC2C80 VA: 0x1FC2C80
	private void SafeBoxUpgradClick() { }

	// RVA: 0x1FC2E90 Offset: 0x1FC2E90 VA: 0x1FC2E90
	private void OnUpgradeBtnClick() { }

	// RVA: 0x1FC3038 Offset: 0x1FC3038 VA: 0x1FC3038
	private void OnMoneyUpgradeClick() { }

	// RVA: 0x1FC31E0 Offset: 0x1FC31E0 VA: 0x1FC31E0
	public void .ctor() { }

	// RVA: 0x1FC31F0 Offset: 0x1FC31F0 VA: 0x1FC31F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FC31F8 Offset: 0x1FC31F8 VA: 0x1FC31F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

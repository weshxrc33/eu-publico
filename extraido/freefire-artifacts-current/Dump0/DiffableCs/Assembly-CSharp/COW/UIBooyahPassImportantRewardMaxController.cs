// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassImportantRewardMaxController : UIBaseController // TypeDefIndex: 19875
{

	// Fields
	private BaseItemInfo m_ItemInfo; // 0xB0
	private UIBooyahPassImportantRewardMaxView m_View; // 0xB8
	private UIModelBooyahPass m_ModelBooyahPass; // 0xC0
	private UIBooyahPassImportantRewardMaxController.ERewardType m_RewardType; // 0xC8
	private UIStandardItemMAXBController m_MaxCtrl; // 0xD0
	private float m_CountLabelExpandVector; // 0xD8

	// Methods

	// RVA: 0x2DE2B60 Offset: 0x2DE2B60 VA: 0x2DE2B60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DE2DEC Offset: 0x2DE2DEC VA: 0x2DE2DEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DE2E98 Offset: 0x2DE2E98 VA: 0x2DE2E98
	public void SetViewData(BaseItemInfo info, UIBooyahPassImportantRewardMaxController.ERewardType type) { }

	// RVA: 0x2DE2FA4 Offset: 0x2DE2FA4 VA: 0x2DE2FA4
	private void RefreshStandArdMaxBView() { }

	// RVA: 0x2DE3258 Offset: 0x2DE3258 VA: 0x2DE3258
	private void RefreshPrivilegeView() { }

	// RVA: 0x2DE36F8 Offset: 0x2DE36F8 VA: 0x2DE36F8
	private void RefreshIconView() { }

	// RVA: 0x2DE37F8 Offset: 0x2DE37F8 VA: 0x2DE37F8
	private void RefreshCdnView() { }

	// RVA: 0x2DE3904 Offset: 0x2DE3904 VA: 0x2DE3904
	private void ShowPrivilegeRewardTips() { }

	// RVA: 0x2DE3C50 Offset: 0x2DE3C50 VA: 0x2DE3C50
	public void .ctor() { }

	// RVA: 0x2DE3CF0 Offset: 0x2DE3CF0 VA: 0x2DE3CF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERewardType // TypeDefIndex: 19874
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassImportantRewardMaxController.ERewardType StandArdMaxB = 0;
	public const UIBooyahPassImportantRewardMaxController.ERewardType Privilege = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMemberShipDescController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22752
{

	// Fields
	private const string PRICE_TEMPLATE = "${0}";
	private const string DAILY_TIME = "03:00";
	private EVipCard.VipCardType m_MemberShipType; // 0xAC
	private ClientMemberShipCardData m_ClientMemberShipCardData; // 0xB0
	private UIMemberShipDescView m_View; // 0xB8
	private UIModelMemberShip m_Model; // 0xC0
	private bool m_PreferSubscription; // 0xC8
	private bool m_HasOwned; // 0xC9

	// Methods

	// RVA: 0x3C45BDC Offset: 0x3C45BDC VA: 0x3C45BDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C45C88 Offset: 0x3C45C88 VA: 0x3C45C88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C46384 Offset: 0x3C46384 VA: 0x3C46384 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C463FC Offset: 0x3C463FC VA: 0x3C463FC
	private void InitView() { }

	// RVA: 0x3C465DC Offset: 0x3C465DC VA: 0x3C465DC
	private void RefreshDefaultSubscription() { }

	// RVA: 0x3C46850 Offset: 0x3C46850 VA: 0x3C46850
	private void SetStaticData() { }

	// RVA: 0x3C467B0 Offset: 0x3C467B0 VA: 0x3C467B0
	private bool HasSubscribed() { }

	// RVA: 0x3C46D6C Offset: 0x3C46D6C VA: 0x3C46D6C
	private void UpdatePurchaseButton() { }

	// RVA: 0x3C471EC Offset: 0x3C471EC VA: 0x3C471EC
	private void ShowHideDiscountTags(bool active) { }

	// RVA: 0x3C47400 Offset: 0x3C47400 VA: 0x3C47400
	private void OnCountDownFinished() { }

	// RVA: 0x3C47460 Offset: 0x3C47460 VA: 0x3C47460
	private void OnSubscriptionDone() { }

	// RVA: 0x3C4790C Offset: 0x3C4790C VA: 0x3C4790C
	private void UpdateSubscription() { }

	// RVA: 0x3C461D0 Offset: 0x3C461D0 VA: 0x3C461D0
	private void SyncSubscriptionToggleStatus() { }

	// RVA: 0x3C46250 Offset: 0x3C46250 VA: 0x3C46250
	private void RefreshPurchaseBtnByPackageType() { }

	// RVA: 0x3C47F48 Offset: 0x3C47F48 VA: 0x3C47F48
	private void RefreshPrice() { }

	// RVA: 0x3C48CD0 Offset: 0x3C48CD0 VA: 0x3C48CD0
	private void RefreshMemberShipCompliance() { }

	// RVA: 0x3C48E0C Offset: 0x3C48E0C VA: 0x3C48E0C
	private void UpdateSubscriptionBonus() { }

	// RVA: 0x3C476F4 Offset: 0x3C476F4 VA: 0x3C476F4
	private bool IsInGracePeriod() { }

	// RVA: 0x3C47800 Offset: 0x3C47800 VA: 0x3C47800
	private bool OnHold() { }

	// RVA: 0x3C48F28 Offset: 0x3C48F28 VA: 0x3C48F28
	private void LogSubscriptionStatus() { }

	// RVA: 0x3C4922C Offset: 0x3C4922C VA: 0x3C4922C
	private void OnSubscriptionToggleBoxClick() { }

	// RVA: 0x3C492A8 Offset: 0x3C492A8 VA: 0x3C492A8
	private void OnSubscriptionHintButtonClick() { }

	// RVA: 0x3C49454 Offset: 0x3C49454 VA: 0x3C49454
	private void OnBtnPurchaseClick() { }

	// RVA: 0x3C49B18 Offset: 0x3C49B18 VA: 0x3C49B18
	private void OnBtnThirdPartyPurchaseClick() { }

	// RVA: 0x3C499B4 Offset: 0x3C499B4 VA: 0x3C499B4
	private void GotoSubscription() { }

	// RVA: 0x3C49D00 Offset: 0x3C49D00 VA: 0x3C49D00
	private void OnGracePeriodButtonClick() { }

	// RVA: 0x3C49DDC Offset: 0x3C49DDC VA: 0x3C49DDC
	private void OnFixOnHoldButtonClick() { }

	// RVA: 0x3C49EB8 Offset: 0x3C49EB8 VA: 0x3C49EB8
	private void OnHelpBtnClick() { }

	// RVA: 0x3C4A42C Offset: 0x3C4A42C VA: 0x3C4A42C
	private void OnCancelBtnClick() { }

	// RVA: 0x3C4A59C Offset: 0x3C4A59C VA: 0x3C4A59C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C4A99C Offset: 0x3C4A99C VA: 0x3C4A99C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C4AA28 Offset: 0x3C4AA28 VA: 0x3C4AA28
	public void SetViewData(EVipCard.VipCardType vipType) { }

	// RVA: 0x3C4AC04 Offset: 0x3C4AC04 VA: 0x3C4AC04
	public void PlayTitleClampInVFX() { }

	// RVA: 0x3C4AD50 Offset: 0x3C4AD50 VA: 0x3C4AD50
	public void .ctor() { }

	// RVA: 0x3C4ADE8 Offset: 0x3C4ADE8 VA: 0x3C4ADE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C4ADF0 Offset: 0x3C4ADF0 VA: 0x3C4ADF0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

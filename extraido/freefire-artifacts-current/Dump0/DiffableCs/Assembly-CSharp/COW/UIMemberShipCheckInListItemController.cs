// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMemberShipCheckInListItemController : UIEasyListItemController // TypeDefIndex: 22751
{

	// Fields
	private const string TIMEFORMAT = "{0}.{1}";
	private UIMemberShipCheckInListItemView m_View; // 0xC8
	private UIModelMemberShip m_Model; // 0xD0
	private UIPaymentMemberShipController.CheckInData m_Data; // 0xD8
	private Dictionary<EVipCard.VipCardType, uint> m_EVipCardTypeToDiamondCnt; // 0xE0
	private Color m_NormalColor; // 0xE8
	private Color m_LastDayColor; // 0xF8

	// Methods

	// RVA: 0x3C43B30 Offset: 0x3C43B30 VA: 0x3C43B30
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C43BDC Offset: 0x3C43BDC VA: 0x3C43BDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C43E68 Offset: 0x3C43E68 VA: 0x3C43E68 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3C44058 Offset: 0x3C44058 VA: 0x3C44058
	private void InitView() { }

	// RVA: 0x3C44204 Offset: 0x3C44204 VA: 0x3C44204
	private void ProcessItemData() { }

	// RVA: 0x3C447C0 Offset: 0x3C447C0 VA: 0x3C447C0
	private void RefreshReissueView() { }

	// RVA: 0x3C44D28 Offset: 0x3C44D28 VA: 0x3C44D28
	private void RefreshMoreRewardsView() { }

	// RVA: 0x3C443E8 Offset: 0x3C443E8 VA: 0x3C443E8
	private void RefreshCheckInView() { }

	// RVA: 0x3C450C4 Offset: 0x3C450C4 VA: 0x3C450C4
	private void RefreshLastDayLabel() { }

	// RVA: 0x3C44DD8 Offset: 0x3C44DD8 VA: 0x3C44DD8
	private void RefreshLockedView() { }

	// RVA: 0x3C452DC Offset: 0x3C452DC VA: 0x3C452DC
	private void OnButtonClick() { }

	// RVA: 0x3C45608 Offset: 0x3C45608 VA: 0x3C45608
	private void PopupCheckInDetailTips() { }

	// RVA: 0x3C45038 Offset: 0x3C45038 VA: 0x3C45038
	private bool IsToday() { }

	// RVA: 0x3C45960 Offset: 0x3C45960 VA: 0x3C45960
	private bool IsLastDay() { }

	// RVA: 0x3C45B30 Offset: 0x3C45B30 VA: 0x3C45B30
	public void .ctor() { }

	// RVA: 0x3C45BD4 Offset: 0x3C45BD4 VA: 0x3C45BD4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileReportPenaltyItemController : UIEasyListItemController // TypeDefIndex: 23154
{

	// Fields
	private const string TeammateCheatingBanType = "Illegal rank boosting or leeching";
	private UIProfileReportItemView m_View; // 0xC8
	private UIModelCredit m_CreditModel; // 0xD0
	private ulong m_PenzaltyAccountId; // 0xD8

	// Methods

	// RVA: 0x3E59264 Offset: 0x3E59264 VA: 0x3E59264
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E59310 Offset: 0x3E59310 VA: 0x3E59310 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E595D4 Offset: 0x3E595D4 VA: 0x3E595D4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E598EC Offset: 0x3E598EC VA: 0x3E598EC
	private void RefreshPenzaltyNickName(CreditPenaltyInfo dataInfo) { }

	// RVA: 0x3E59BE0 Offset: 0x3E59BE0 VA: 0x3E59BE0
	private void GetPenzaltyPlayerInfo(CreditPenaltyInfo dataInfo, out ulong accountId, out string nickName, out bool isPunishing) { }

	// RVA: 0x3E59C94 Offset: 0x3E59C94 VA: 0x3E59C94
	private void OnPenzaltyNickNameBtnClick() { }

	// RVA: 0x3E59DE0 Offset: 0x3E59DE0 VA: 0x3E59DE0
	public void .ctor() { }

	// RVA: 0x3E59DE8 Offset: 0x3E59DE8 VA: 0x3E59DE8
	public void <>iFixBaseProxy_OnUIInit() { }
}

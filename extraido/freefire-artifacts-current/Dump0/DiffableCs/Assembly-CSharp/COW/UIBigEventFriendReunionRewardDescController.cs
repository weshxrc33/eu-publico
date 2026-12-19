// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventFriendReunionRewardDescController : UIBaseController // TypeDefIndex: 14765
{

	// Fields
	private UIBigEventFriendReunionRewardDescView m_View; // 0xB0
	private List<UIStandardItemMiniController> m_List; // 0xB8
	private UIStandardItemMiniController m_ExchangeRewardItem; // 0xC0
	private ClientActivityDesc m_Desc; // 0xC8
	private UIBigEventFriendReunionRewardDescController.BtnOperateType m_curOperation; // 0xD0
	private UIModelActivity m_ModelActivity; // 0xD8
	private bool m_ExchangeFinished; // 0xE0
	private bool m_ExchangeItemLack; // 0xE1

	// Methods

	// RVA: 0x171079C Offset: 0x171079C VA: 0x171079C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1710840 Offset: 0x1710840 VA: 0x1710840 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1710AC4 Offset: 0x1710AC4 VA: 0x1710AC4
	public void SetData(ClientActivityDesc desc, ActivityClientInfo info) { }

	// RVA: 0x1711590 Offset: 0x1711590 VA: 0x1711590
	private void OnGetRewardClick() { }

	// RVA: 0x1711698 Offset: 0x1711698 VA: 0x1711698
	private void OnGoToClick() { }

	// RVA: 0x1711744 Offset: 0x1711744 VA: 0x1711744
	private void OnExchangeClick() { }

	// RVA: 0x1711798 Offset: 0x1711798 VA: 0x1711798
	private void OnExchangeNoClick() { }

	// RVA: 0x17119C8 Offset: 0x17119C8 VA: 0x17119C8
	private void OnBtnOperate() { }

	// RVA: 0x1711018 Offset: 0x1711018 VA: 0x1711018
	private void UpdateBtnOperateStatus() { }

	// RVA: 0x1711B14 Offset: 0x1711B14 VA: 0x1711B14
	public void .ctor() { }

	// RVA: 0x1711BCC Offset: 0x1711BCC VA: 0x1711BCC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BtnOperateType // TypeDefIndex: 14764
{

	// Fields
	public int value__; // 0x0
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType GoTo = 0;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType GetReward = 1;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType RewardFinished = 2;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType RewardUnfinish = 3;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType Exchange = 4;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType ExchangeNo = 5;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType ExchangeNoFinished = 6;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType Forcast = 7;
	public const UIBigEventFriendReunionRewardDescController.BtnOperateType Callback = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGitfGetRewardController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 21015
{

	// Fields
	private const string GIFT_CHAT_MESSAGE_KEY = "T_50_TT_THANKS_GIFT_CHAT";
	private UIGiftGetRewardView m_View; // 0xF0
	private RewardBtn m_BtnData; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private GiftRewardPopupData m_Data; // 0x108
	private CSSharedItemData m_ItemData; // 0x110
	private FriendInfo m_SenderInfo; // 0x118
	private bool m_IsFriend; // 0x120
	private bool m_IsRequestingClaim; // 0x121
	private UIMallV2IntimacyProfileInfoController m_ReceiveGiftCallsignCtrl; // 0x128
	private UIMallV2IntimacyProfileInfoController m_GiftCardCallsignCtrl; // 0x130
	private UIStandardItemMAXBController m_ReceiveGiftItemCtrl; // 0x138
	private UIStandardItemMAXBController m_GiftCardItemCtrl; // 0x140

	// Methods

	// RVA: 0x3376360 Offset: 0x3376360 VA: 0x3376360
	public static ResourceID GetResourceID() { }

	// RVA: 0x337640C Offset: 0x337640C VA: 0x337640C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3376890 Offset: 0x3376890 VA: 0x3376890 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x33768EC Offset: 0x33768EC VA: 0x33768EC
	public void ShowGiftMessage(GiftRewardPopupData info) { }

	// RVA: 0x3377204 Offset: 0x3377204 VA: 0x3377204
	private void RefreshCallsignView() { }

	// RVA: 0x3377468 Offset: 0x3377468 VA: 0x3377468
	private void OnOKBtnClick() { }

	// RVA: 0x33776D8 Offset: 0x33776D8 VA: 0x33776D8
	private void OnAddFriendBtnClick() { }

	// RVA: 0x337783C Offset: 0x337783C VA: 0x337783C
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x3377A34 Offset: 0x3377A34 VA: 0x3377A34 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3377CF0 Offset: 0x3377CF0 VA: 0x3377CF0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3377D7C Offset: 0x3377D7C VA: 0x3377D7C
	public void .ctor() { }

	// RVA: 0x3377D84 Offset: 0x3377D84 VA: 0x3377D84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3377D8C Offset: 0x3377D8C VA: 0x3377D8C
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

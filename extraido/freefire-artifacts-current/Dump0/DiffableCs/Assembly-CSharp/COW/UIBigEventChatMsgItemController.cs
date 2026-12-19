// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventChatMsgItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15445
{

	// Fields
	private UIBigEventChatMsgItemView m_View; // 0xB0
	private UIModelBigEvent m_ModelBigEvent; // 0xB8
	private MessageInfo m_MsgInfo; // 0xC0
	private FastBigEventMsg m_BigEventMsgInfo; // 0xC8
	private EBigEventChatMsgType m_CurType; // 0xD0
	private EChannel.ChannelType m_Channel; // 0xD4
	private bool m_IsSelf; // 0xD8
	private bool m_BtnGiveClicked; // 0xD9
	private const uint MAX_SUB_GROUP_CNT = 2;
	private ulong m_SenderID; // 0xE0

	// Methods

	// RVA: 0x19CC5C4 Offset: 0x19CC5C4 VA: 0x19CC5C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x19CC668 Offset: 0x19CC668 VA: 0x19CC668 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19CC9D0 Offset: 0x19CC9D0 VA: 0x19CC9D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19CCA2C Offset: 0x19CCA2C VA: 0x19CCA2C
	public void SetViewData(MessageInfo msgInfo, bool isSelf, EChannel.ChannelType channel, ulong senderID = 0) { }

	// RVA: 0x19CCC5C Offset: 0x19CCC5C VA: 0x19CCC5C
	private void SetJumpsuit2BView(string serializedInfo) { }

	// RVA: 0x19CD008 Offset: 0x19CD008 VA: 0x19CD008
	private void OnBtnJoinClick() { }

	// RVA: 0x19CD48C Offset: 0x19CD48C VA: 0x19CD48C
	private void OnBtnGiveClick() { }

	// RVA: 0x19CD564 Offset: 0x19CD564 VA: 0x19CD564
	private void SendGiveMsg() { }

	// RVA: 0x19CD658 Offset: 0x19CD658 VA: 0x19CD658
	private void OnBtnNavigateClick() { }

	// RVA: 0x19CD6AC Offset: 0x19CD6AC VA: 0x19CD6AC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19CD724 Offset: 0x19CD724 VA: 0x19CD724 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19CD780 Offset: 0x19CD780 VA: 0x19CD780
	public void .ctor() { }

	// RVA: 0x19CD818 Offset: 0x19CD818 VA: 0x19CD818
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19CD820 Offset: 0x19CD820 VA: 0x19CD820
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GiftRewardPopupData // TypeDefIndex: 18476
{

	// Fields
	public string Message; // 0x10
	public RewardBtn BtnData; // 0x18
	public string ReceiverName; // 0x20
	public string SenderName; // 0x28
	public EGiftRewardPopupWndType GiftType; // 0x30
	public ulong SenderAccountID; // 0x38
	public uint FriendIntimacyAdd; // 0x40
	public MailAttachment MailAttachment; // 0x48

	// Methods

	// RVA: 0x2794C98 Offset: 0x2794C98 VA: 0x2794C98
	public void .ctor(string receiverName, string message, string senderName, RewardBtn btnData, EGiftRewardPopupWndType giftType, ulong senderAccountID, uint friendIntimacyAdd, MailAttachment mailAttachment) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClientEvoPassData // TypeDefIndex: 25860
{

	// Fields
	public MembershipDesc Desc; // 0x10
	public EVipCard.MembershipRebateType EvoPassType; // 0x18
	public string ProductIdentifier; // 0x20
	public string SubscriptionProductIdentifier; // 0x28
	public uint RebateId; // 0x30
	public uint SubscribeRebateId; // 0x34
	public uint DuringTime; // 0x38
	public uint SubscribeBonus; // 0x3C
	public string CDN; // 0x40
	public bool ShowSalesTag; // 0x48
	public uint GemsPrice; // 0x4C
	private PayItemData m_PayItemData; // 0x50
	private PayItemData m_SubscribePayItemData; // 0x58

	// Properties
	public PayItemData PayItemData { get; }
	public PayItemData SubscribePayItemData { get; }

	// Methods

	// RVA: 0x48003BC Offset: 0x48003BC VA: 0x48003BC
	public PayItemData get_PayItemData() { }

	// RVA: 0x47FB374 Offset: 0x47FB374 VA: 0x47FB374
	public PayItemData get_SubscribePayItemData() { }

	// RVA: 0x47FCE5C Offset: 0x47FCE5C VA: 0x47FCE5C
	public void .ctor(MembershipDesc desc) { }

	// RVA: 0x47FE2B0 Offset: 0x47FE2B0 VA: 0x47FE2B0
	public bool SupportSubscription() { }
}

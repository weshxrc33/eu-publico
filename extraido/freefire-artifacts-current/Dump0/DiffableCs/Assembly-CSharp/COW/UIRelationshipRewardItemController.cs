// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRelationshipRewardItemController : UIBaseController // TypeDefIndex: 23258
{

	// Fields
	private IntimacyAwardDesc m_desc; // 0xB0
	private IntimacyRankAwardInfo m_info; // 0xB8
	private UIRelationshipRewardItemView m_View; // 0xC0
	private ulong m_AccountID; // 0xC8
	private AwardItemState m_CurState; // 0xD0
	private const uint SpecialRankWithSpecialAwards = 5;
	private EFriend.IntimacyAwardType m_IntimacyAwardType; // 0xD4

	// Properties
	public EFriend.IntimacyAwardType IntimacyAwardType { get; }

	// Methods

	// RVA: 0x3ECFE8C Offset: 0x3ECFE8C VA: 0x3ECFE8C
	public EFriend.IntimacyAwardType get_IntimacyAwardType() { }

	// RVA: 0x3ECFEEC Offset: 0x3ECFEEC VA: 0x3ECFEEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ECFF98 Offset: 0x3ECFF98 VA: 0x3ECFF98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ED01CC Offset: 0x3ED01CC VA: 0x3ED01CC
	public void SetRewardItemInfo(IntimacyAwardDesc desc, IntimacyRankAwardInfo info, ulong accountID, AwardItemState state, EFriend.IntimacyAwardType intimacyAwardType) { }

	// RVA: 0x3ED0404 Offset: 0x3ED0404 VA: 0x3ED0404
	private void RefreshRewardState(AwardItemState state) { }

	// RVA: 0x3ED0810 Offset: 0x3ED0810 VA: 0x3ED0810
	private void ReceeiveRewards() { }

	// RVA: 0x3ED02A0 Offset: 0x3ED02A0 VA: 0x3ED02A0
	public void SetLocalPosition() { }

	// RVA: 0x3ED0A84 Offset: 0x3ED0A84 VA: 0x3ED0A84
	public void .ctor() { }

	// RVA: 0x3ED0B0C Offset: 0x3ED0B0C VA: 0x3ED0B0C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureInviteItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16797
{

	// Fields
	private UIPaymentSquadTreasureInviteItemView m_View; // 0xB0
	private UIModelFriends m_ModelFriends; // 0xB8
	private TopUpTeamInvitation m_Info; // 0xC0
	private UIPaymentSquadTreasureInviteItemDetailController m_DetailCtrl; // 0xC8
	private Vector3 m_DefaultRankScale; // 0xD0
	private Vector3 m_GrandmasterRankScale; // 0xDC

	// Methods

	// RVA: 0x1F44018 Offset: 0x1F44018 VA: 0x1F44018
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F440CC Offset: 0x1F440CC VA: 0x1F440CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F442C4 Offset: 0x1F442C4 VA: 0x1F442C4
	public void SetUIData(TopUpTeamInvitation info) { }

	// RVA: 0x1F443F0 Offset: 0x1F443F0 VA: 0x1F443F0
	private void RefreshBaseInfo() { }

	// RVA: 0x1F44814 Offset: 0x1F44814 VA: 0x1F44814
	private void RefreshInvitationDetail() { }

	// RVA: 0x1F45448 Offset: 0x1F45448 VA: 0x1F45448 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1F45544 Offset: 0x1F45544 VA: 0x1F45544 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1F455DC Offset: 0x1F455DC VA: 0x1F455DC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1F456D4 Offset: 0x1F456D4 VA: 0x1F456D4
	public void .ctor() { }

	// RVA: 0x1F457A4 Offset: 0x1F457A4 VA: 0x1F457A4
	public void <>iFixBaseProxy_OnUIInit() { }
}

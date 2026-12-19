// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarLeaderboardMemberController : UIBaseController // TypeDefIndex: 20121
{

	// Fields
	private UIClanWarLeaderboardMemberView m_View; // 0xB0
	private UIModelClan m_ModelClan; // 0xB8
	private List<GameObject> m_RankIconList; // 0xC0
	private ClanMember m_MemberInfo; // 0xC8
	private bool m_IsClanWarMember; // 0xD0

	// Methods

	// RVA: 0x2F48E70 Offset: 0x2F48E70 VA: 0x2F48E70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F49410 Offset: 0x2F49410 VA: 0x2F49410 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2F49474 Offset: 0x2F49474 VA: 0x2F49474
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F49520 Offset: 0x2F49520 VA: 0x2F49520
	private void OnMemberClick() { }

	[IDTag(1)]
	// RVA: 0x2F49710 Offset: 0x2F49710 VA: 0x2F49710
	public void RefreshClanWarView(GuildWarMemberInfo info, int rank) { }

	[IDTag(0)]
	// RVA: 0x2F499BC Offset: 0x2F499BC VA: 0x2F499BC
	public void RefreshClanWarView(TournamentMemberInfo info, int rank) { }

	// RVA: 0x2F49C68 Offset: 0x2F49C68 VA: 0x2F49C68
	public void RefreshClanActivenessView(ClanMember info, int rank) { }

	// RVA: 0x2F49EE8 Offset: 0x2F49EE8 VA: 0x2F49EE8
	public void .ctor() { }

	// RVA: 0x2F49F70 Offset: 0x2F49F70 VA: 0x2F49F70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F49F78 Offset: 0x2F49F78 VA: 0x2F49F78
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

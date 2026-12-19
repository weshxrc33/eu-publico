// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2LeaderBoardMiniController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20128
{

	// Fields
	private UIClanWarV2LeaderboardMiniView m_View; // 0xB0
	private UIModelClanWarV2 m_ModelWar; // 0xB8
	private List<UIClanWarLeaderboardMemberController> m_MemberList; // 0xC0
	private const int MAX_COUNT = 3;
	private UIModelClan m_ModelClan; // 0xC8
	private bool m_HasLeaderBoardData; // 0xD0
	public bool IfClanWarChampionshipEliminatorSettlement; // 0xD1

	// Methods

	// RVA: 0x2F52B74 Offset: 0x2F52B74 VA: 0x2F52B74
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F52C20 Offset: 0x2F52C20 VA: 0x2F52C20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F5329C Offset: 0x2F5329C VA: 0x2F5329C
	public void RefreshMembers() { }

	// RVA: 0x2F534B8 Offset: 0x2F534B8 VA: 0x2F534B8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F53574 Offset: 0x2F53574 VA: 0x2F53574 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F53678 Offset: 0x2F53678 VA: 0x2F53678
	public void CloseTitleArea() { }

	// RVA: 0x2F536EC Offset: 0x2F536EC VA: 0x2F536EC
	public void .ctor() { }

	// RVA: 0x2F537A4 Offset: 0x2F537A4 VA: 0x2F537A4
	public void <>iFixBaseProxy_OnUIInit() { }
}

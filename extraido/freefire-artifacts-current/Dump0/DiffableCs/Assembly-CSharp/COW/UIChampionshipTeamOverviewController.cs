// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamOverviewController : UIBaseController // TypeDefIndex: 16178
{

	// Fields
	private UIChampionshipTeamOverviewView m_View; // 0xB0
	private UIModelChampionship m_ModelChampionship; // 0xB8
	private EChampionship.TeamScaleType m_TeamScale; // 0xC0

	// Methods

	// RVA: 0x1C72DD4 Offset: 0x1C72DD4 VA: 0x1C72DD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C72E78 Offset: 0x1C72E78 VA: 0x1C72E78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C73278 Offset: 0x1C73278 VA: 0x1C73278
	public void SetData(TeamInfo teamInfo, uint championshipType, bool showEditButton = false) { }

	// RVA: 0x1C7392C Offset: 0x1C7392C VA: 0x1C7392C
	public void SetNationFlag(UISprite flagSprite, TeamInfo teamInfo) { }

	// RVA: 0x1C73AE4 Offset: 0x1C73AE4 VA: 0x1C73AE4
	protected void EditInfo() { }

	// RVA: 0x1C73BF4 Offset: 0x1C73BF4 VA: 0x1C73BF4
	public void .ctor() { }

	// RVA: 0x1C73C7C Offset: 0x1C73C7C VA: 0x1C73C7C
	public void <>iFixBaseProxy_OnUIInit() { }
}

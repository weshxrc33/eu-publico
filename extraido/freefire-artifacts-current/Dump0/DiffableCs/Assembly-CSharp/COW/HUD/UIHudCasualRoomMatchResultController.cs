// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudCasualRoomMatchResultController : UIBaseController // TypeDefIndex: 32182
{

	// Fields
	private const int SOLO_TOP_TEAM_HEIGHT = 60;
	private const int SOLO_TOP_TEAM_CELL_HEIGHT = 68;
	private const int SOLO_TOP_PLAYER_HEIGHT = 40;
	private const int SOLO_NORMAL_TEAM_HEIGHT = 60;
	private const int SOLO_NORMAL_TEAM_CELL_HEIGHT = 66;
	private const int SOLO_NORMAL_PLAYER_HEIGHT = 40;
	private const int SOLO_TOP_COUNT = 7;
	private const int SOLO_NORMAL_CNT_LABEL_POSX = 250;
	private const int SOLO_TOP_CNT_LABEL_POSX = 350;
	private const int DUO_TOP_TEAM_HEIGHT = 75;
	private const int DUO_TOP_TEAM_CELL_HEIGHT = 81;
	private const int DUO_TOP_PLAYER_HEIGHT = 40;
	private const int DUO_NORMAL_TEAM_HEIGHT = 70;
	private const int DUO_NORMAL_TEAM_CELL_HEIGHT = 76;
	private const int DUO_NORMAL_PLAYER_HEIGHT = 40;
	private const int DUO_TOP_COUNT = 6;
	private const int DUO_NORMAL_CNT_LABEL_POSX = 160;
	private const int DUO_TOP_CNT_LABEL_POSX = 160;
	private const int QUAD_TOP_TEAM_HEIGHT = 90;
	private const int QUAD_TOP_TEAM_CELL_HEIGHT = 98;
	private const int QUAD_TOP_PLAYER_HEIGHT = 40;
	private const int QUAD_NORMAL_TEAM_HEIGHT = 78;
	private const int QUAD_NORMAL_TEAM_CELL_HEIGHT = 84;
	private const int QUAD_NORMAL_PLAYER_HEIGHT = 40;
	private const int QUAD_TOP_COUNT = 5;
	private const int QUAD_NORMAL_CNT_LABEL_POSX = 160;
	private const int QUAD_TOP_CNT_LABEL_POSX = 160;
	private UIHudCasualRoomMatchResultView m_View; // 0xB0
	private MHDHIJFMCHE m_CurrentGroupMode; // 0xB8
	private int m_TopTeamHeight; // 0xBC
	private int m_TopTeamCellHeight; // 0xC0
	private int m_NormalTeamHeight; // 0xC4
	private int m_NormalTeamCellHeight; // 0xC8
	private int m_TopCount; // 0xCC
	private int m_TopCntLabelPosX; // 0xD0
	private int m_NormalCntLabelPosX; // 0xD4

	// Methods

	// RVA: 0x556AC50 Offset: 0x556AC50 VA: 0x556AC50
	public static ResourceID GetResourceID() { }

	// RVA: 0x556ACFC Offset: 0x556ACFC VA: 0x556ACFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x556B458 Offset: 0x556B458 VA: 0x556B458
	private void OnBackToLobbyButtonClick() { }

	// RVA: 0x556B580 Offset: 0x556B580 VA: 0x556B580
	private void OnPrevBtnClick() { }

	// RVA: 0x556B070 Offset: 0x556B070 VA: 0x556B070
	private void RefreshUI() { }

	// RVA: 0x556B6AC Offset: 0x556B6AC VA: 0x556B6AC
	public void .ctor() { }

	// RVA: 0x556B734 Offset: 0x556B734 VA: 0x556B734
	public void <>iFixBaseProxy_OnUIInit() { }
}

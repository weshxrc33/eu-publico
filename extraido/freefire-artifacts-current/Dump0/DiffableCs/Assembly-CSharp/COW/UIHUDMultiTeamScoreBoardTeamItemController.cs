// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDMultiTeamScoreBoardTeamItemController : UIBaseController // TypeDefIndex: 18989
{

	// Fields
	private UIHUDMultiTeamLeaderboard_TeamItemView m_View; // 0xB0
	private List<UIHUDMultiTeamScoreBoardPlayerItemController> m_Teammates; // 0xB8
	private List<int> m_ScoreTypes; // 0xC0
	private static float Height; // 0x0
	private int m_Score; // 0xC8
	private int m_TeamIndex; // 0xCC
	private GameObject[] m_RankGB; // 0xD0
	private int m_Rank; // 0xD8

	// Properties
	public int Score { get; }
	public int TeamIndex { get; }

	// Methods

	// RVA: 0x29B7DBC Offset: 0x29B7DBC VA: 0x29B7DBC
	public int get_Score() { }

	// RVA: 0x29B7E1C Offset: 0x29B7E1C VA: 0x29B7E1C
	public int get_TeamIndex() { }

	// RVA: 0x29B7E7C Offset: 0x29B7E7C VA: 0x29B7E7C
	public int GetRank() { }

	// RVA: 0x29B7EDC Offset: 0x29B7EDC VA: 0x29B7EDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x29B7F88 Offset: 0x29B7F88 VA: 0x29B7F88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29B8338 Offset: 0x29B8338 VA: 0x29B8338 Slot: 56
	protected virtual int SortPlayerData(Transform tr1, Transform tr2) { }

	// RVA: 0x29B85EC Offset: 0x29B85EC VA: 0x29B85EC
	public void SetViewData(List<int> scoreTypes) { }

	// RVA: 0x29B865C Offset: 0x29B865C VA: 0x29B865C Slot: 57
	public virtual UIHUDMultiTeamScoreBoardPlayerItemController CreateTeammateItem(Player player) { }

	// RVA: 0x29B8A60 Offset: 0x29B8A60 VA: 0x29B8A60
	public void SetTeamID(int teamIndex) { }

	// RVA: 0x29B8294 Offset: 0x29B8294 VA: 0x29B8294
	public void SetTeamScore(int score) { }

	// RVA: 0x29B89EC Offset: 0x29B89EC VA: 0x29B89EC
	public void Sort() { }

	// RVA: 0x29B8B80 Offset: 0x29B8B80 VA: 0x29B8B80
	public void SetRank(int rank) { }

	// RVA: 0x29B8C38 Offset: 0x29B8C38 VA: 0x29B8C38
	public int GetKill() { }

	// RVA: 0x29B8E6C Offset: 0x29B8E6C VA: 0x29B8E6C
	public int GetDamage() { }

	// RVA: 0x29B9060 Offset: 0x29B9060 VA: 0x29B9060
	public void .ctor() { }

	// RVA: 0x29B90E8 Offset: 0x29B90E8 VA: 0x29B90E8
	private static void .cctor() { }

	// RVA: 0x29B9138 Offset: 0x29B9138 VA: 0x29B9138
	public void <>iFixBaseProxy_OnUIInit() { }
}

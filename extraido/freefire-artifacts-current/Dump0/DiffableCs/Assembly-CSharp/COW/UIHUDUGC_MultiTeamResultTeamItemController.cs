// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_MultiTeamResultTeamItemController : UIEasyListItemController // TypeDefIndex: 19628
{

	// Fields
	private UIHUDUGC_MultiTeamResultTeamItemView m_View; // 0xC8
	private UIHUDUGC_MultiTeamResultController m_parentController; // 0xD0
	private UIDetailTipsInUGCMatchResultController m_Tips; // 0xD8
	private int[] m_RankToScoreRule; // 0xE0
	private List<UIHUDUGC_MultiTeamMatchResultPlayerItemController> m_items; // 0xE8
	private static float playerItemHeight; // 0x0
	private static float selfHeight; // 0x4
	private bool _dirty; // 0xF0
	[CompilerGenerated]
	private bool <Dirty>k__BackingField; // 0xF1
	public ulong TeamRank; // 0xF8

	// Properties
	public bool Dirty { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2C89E14 Offset: 0x2C89E14 VA: 0x2C89E14
	public bool get_Dirty() { }

	[CompilerGenerated]
	// RVA: 0x2C89E1C Offset: 0x2C89E1C VA: 0x2C89E1C
	public void set_Dirty(bool value) { }

	// RVA: 0x2C89E24 Offset: 0x2C89E24 VA: 0x2C89E24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C89ED0 Offset: 0x2C89ED0 VA: 0x2C89ED0
	internal void SetParentController(UIHUDUGC_MultiTeamResultController parentController) { }

	// RVA: 0x2C89F40 Offset: 0x2C89F40 VA: 0x2C89F40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C8A1F8 Offset: 0x2C8A1F8 VA: 0x2C8A1F8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C8A2EC Offset: 0x2C8A2EC VA: 0x2C8A2EC
	public void SetTitle(int index, string value) { }

	// RVA: 0x2C8A3E4 Offset: 0x2C8A3E4 VA: 0x2C8A3E4
	public void SetTeamScore(string value) { }

	// RVA: 0x2C8A460 Offset: 0x2C8A460 VA: 0x2C8A460
	public void SetTeamRank(string value) { }

	// RVA: 0x2C8A4DC Offset: 0x2C8A4DC VA: 0x2C8A4DC
	public void SetPlayerScore(int index, List<string> playerList, List<object> scoreList) { }

	// RVA: 0x2C8A730 Offset: 0x2C8A730 VA: 0x2C8A730
	public void SetMVPInfo(List<string> mvpList, bool isWin) { }

	// RVA: 0x2C8A930 Offset: 0x2C8A930 VA: 0x2C8A930
	public void SetLikeVisible(bool flag) { }

	// RVA: 0x2C8AA3C Offset: 0x2C8AA3C VA: 0x2C8AA3C
	public void SetMatchStats(MatchStats stats) { }

	// RVA: 0x2C8AB48 Offset: 0x2C8AB48 VA: 0x2C8AB48
	public void SetAddFriendVisible(bool flag) { }

	// RVA: 0x2C8AC54 Offset: 0x2C8AC54 VA: 0x2C8AC54
	public void SetReportVisible(bool flag) { }

	// RVA: 0x2C8AD60 Offset: 0x2C8AD60 VA: 0x2C8AD60 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2C8B4D4 Offset: 0x2C8B4D4 VA: 0x2C8B4D4
	public bool RefreshPlayerData(UGCPlayerStats data, bool isSingle) { }

	// RVA: 0x2C8B40C Offset: 0x2C8B40C VA: 0x2C8B40C
	public static int CalculateContainerHeight(int numOfPlayerItem) { }

	// RVA: 0x2C8B66C Offset: 0x2C8B66C VA: 0x2C8B66C
	private void OnQuestionBtnClick() { }

	// RVA: 0x2C8B8FC Offset: 0x2C8B8FC VA: 0x2C8B8FC
	public void .ctor() { }

	// RVA: 0x2C8B904 Offset: 0x2C8B904 VA: 0x2C8B904
	private static void .cctor() { }

	// RVA: 0x2C8B958 Offset: 0x2C8B958 VA: 0x2C8B958
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C8B960 Offset: 0x2C8B960 VA: 0x2C8B960
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

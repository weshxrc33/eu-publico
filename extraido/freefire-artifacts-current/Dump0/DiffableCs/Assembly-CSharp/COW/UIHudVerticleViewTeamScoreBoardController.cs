// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudVerticleViewTeamScoreBoardController : UIBaseController // TypeDefIndex: 23956
{

	// Fields
	private UIHudVerticleViewTeamScoreBoardView m_View; // 0xB0
	private KOLJMDNLMBI m_Game; // 0xB8
	private float m_CountDownTime; // 0xC0
	private bool m_IsCountDownStart; // 0xC4
	private bool m_NeedToRefreshGrid; // 0xC5
	private Dictionary<HMGPJFPFGNN, UIHudVerticleViewTeamScoreBoardItemController> m_ItemCtrlDic; // 0xC8
	private List<UIHudVerticleViewTeamScoreBoardItemController> m_LeftItemList; // 0xD0
	private List<UIHudVerticleViewTeamScoreBoardItemController> m_RightItemList; // 0xD8
	private bool m_EnableReport; // 0xE0

	// Properties
	private Dictionary<HMGPJFPFGNN, UIHudVerticleViewTeamScoreBoardItemController> ItemCtrlList { get; }

	// Methods

	// RVA: 0x4200548 Offset: 0x4200548 VA: 0x4200548
	public static ResourceID GetResourceID() { }

	// RVA: 0x42005FC Offset: 0x42005FC VA: 0x42005FC
	private Dictionary<HMGPJFPFGNN, UIHudVerticleViewTeamScoreBoardItemController> get_ItemCtrlList() { }

	// RVA: 0x42006D0 Offset: 0x42006D0 VA: 0x42006D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x420120C Offset: 0x420120C VA: 0x420120C
	public void Update() { }

	// RVA: 0x4201470 Offset: 0x4201470 VA: 0x4201470
	private bool OnEscapeClick() { }

	// RVA: 0x42015B8 Offset: 0x42015B8 VA: 0x42015B8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x4201544 Offset: 0x4201544 VA: 0x4201544
	private void ClosePage() { }

	// RVA: 0x420133C Offset: 0x420133C VA: 0x420133C
	private void OnClickNextBtn() { }

	// RVA: 0x4201728 Offset: 0x4201728 VA: 0x4201728
	private void OnClickReportBtn() { }

	// RVA: 0x4201A3C Offset: 0x4201A3C VA: 0x4201A3C
	public UIHudVerticleViewTeamScoreBoardItemController InitOneItem(Transform parent) { }

	// RVA: 0x4201B1C Offset: 0x4201B1C VA: 0x4201B1C
	public void OnAddPlayer(GEvent param) { }

	// RVA: 0x4202568 Offset: 0x4202568 VA: 0x4202568 Slot: 39
	public override void Show() { }

	// RVA: 0x4201FE0 Offset: 0x4201FE0 VA: 0x4201FE0
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x42025E8 Offset: 0x42025E8 VA: 0x42025E8
	public void OnMatchEnd() { }

	// RVA: 0x42026E0 Offset: 0x42026E0 VA: 0x42026E0
	public void OnPlayerQuit(uint playerID) { }

	// RVA: 0x42024C0 Offset: 0x42024C0 VA: 0x42024C0
	public void RefreshGrid() { }

	// RVA: 0x42028CC Offset: 0x42028CC VA: 0x42028CC
	private int SortPlayerDataByTeamIndex(Transform tr1, Transform tr2) { }

	// RVA: 0x4202B8C Offset: 0x4202B8C VA: 0x4202B8C
	private int SortPlayerData(Transform tr1, Transform tr2) { }

	// RVA: 0x42010CC Offset: 0x42010CC VA: 0x42010CC
	public void UpdateLeftScore(int leftScore) { }

	// RVA: 0x420116C Offset: 0x420116C VA: 0x420116C
	public void UpdateRightScore(int rightScore) { }

	// RVA: 0x4200F78 Offset: 0x4200F78 VA: 0x4200F78
	private void UpdateAllTitle() { }

	// RVA: 0x4202378 Offset: 0x4202378 VA: 0x4202378
	public void UpdateTeamInfo(Player player, bool isUpdateLeft) { }

	// RVA: 0x4202C10 Offset: 0x4202C10 VA: 0x4202C10
	private void OnPlayerRoleChanged(uint id, int roleId) { }

	// RVA: 0x4202E10 Offset: 0x4202E10 VA: 0x4202E10
	private void OnPlayerMatchInfoChange(uint id) { }

	// RVA: 0x4202FB0 Offset: 0x4202FB0 VA: 0x4202FB0
	private void RefreshItemDataByPlayerID(VerticleViewPlayer player) { }

	// RVA: 0x420322C Offset: 0x420322C VA: 0x420322C
	public void .ctor() { }

	// RVA: 0x420335C Offset: 0x420335C VA: 0x420335C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4203364 Offset: 0x4203364 VA: 0x4203364
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x420336C Offset: 0x420336C VA: 0x420336C
	public void <>iFixBaseProxy_Show() { }
}

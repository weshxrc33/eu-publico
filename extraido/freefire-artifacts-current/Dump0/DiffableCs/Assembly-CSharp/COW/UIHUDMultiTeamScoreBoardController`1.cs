// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDMultiTeamScoreBoardController<T> : UIBaseController // TypeDefIndex: 18986
{

	// Fields
	private UIHUDMultiTeamLeaderboardView m_View; // 0x0
	protected Dictionary<HMGPJFPFGNN, UIHUDMultiTeamScoreBoardPlayerItemController> m_ItemCtrlDic; // 0x0
	private Dictionary<byte, T> m_TeamDict; // 0x0
	private List<int> m_InfoTypeList; // 0x0
	private bool m_EnableReport; // 0x0
	private bool m_NeedSort; // 0x0
	private GLJHFEHLHLP[] m_RankScoreDatas; // 0x0
	private MKFIGJCPPEJ mGame; // 0x0

	// Properties
	protected List<int> InfoTypeList { get; }

	// Methods

	// RVA: -1 Offset: -1
	protected List<int> get_InfoTypeList() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653E30 Offset: 0x8653E30 VA: 0x8653E30
	|-UIHUDMultiTeamScoreBoardController<object>.get_InfoTypeList
	*/

	// RVA: -1 Offset: -1
	public static ResourceID GetResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653ECC Offset: 0x8653ECC VA: 0x8653ECC
	|-UIHUDMultiTeamScoreBoardController<object>.GetResourceID
	*/

	// RVA: -1 Offset: -1 Slot: 26
	protected override void OnUIInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653F48 Offset: 0x8653F48 VA: 0x8653F48
	|-UIHUDMultiTeamScoreBoardController<object>.OnUIInit
	*/

	// RVA: -1 Offset: -1 Slot: 56
	public virtual void RegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865443C Offset: 0x865443C VA: 0x865443C
	|-UIHUDMultiTeamScoreBoardController<object>.RegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 57
	protected virtual void SetInfoType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86546BC Offset: 0x86546BC VA: 0x86546BC
	|-UIHUDMultiTeamScoreBoardController<object>.SetInfoType
	*/

	// RVA: -1 Offset: -1
	private int SortTeamView(Transform tr1, Transform tr2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8654AFC Offset: 0x8654AFC VA: 0x8654AFC
	|-UIHUDMultiTeamScoreBoardController<object>.SortTeamView
	*/

	// RVA: -1 Offset: -1
	private void UpdateTitles() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8654D80 Offset: 0x8654D80 VA: 0x8654D80
	|-UIHUDMultiTeamScoreBoardController<object>.UpdateTitles
	*/

	// RVA: -1 Offset: -1 Slot: 58
	public virtual void RefreshGrid() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8654FEC Offset: 0x8654FEC VA: 0x8654FEC
	|-UIHUDMultiTeamScoreBoardController<object>.RefreshGrid
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemDataByPlayerID(HMGPJFPFGNN playerId, int intoType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655018 Offset: 0x8655018 VA: 0x8655018
	|-UIHUDMultiTeamScoreBoardController<object>.RefreshItemDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	private void Sort(HMGPJFPFGNN pId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86551A0 Offset: 0x86551A0 VA: 0x86551A0
	|-UIHUDMultiTeamScoreBoardController<object>.Sort
	*/

	// RVA: -1 Offset: -1
	private void OnClickReportBtn() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865529C Offset: 0x865529C VA: 0x865529C
	|-UIHUDMultiTeamScoreBoardController<object>.OnClickReportBtn
	*/

	// RVA: -1 Offset: -1
	private void ClosePage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655440 Offset: 0x8655440 VA: 0x8655440
	|-UIHUDMultiTeamScoreBoardController<object>.ClosePage
	*/

	// RVA: -1 Offset: -1 Slot: 59
	public virtual void OnAddPlayer(GEvent data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655480 Offset: 0x8655480 VA: 0x8655480
	|-UIHUDMultiTeamScoreBoardController<object>.OnAddPlayer
	*/

	// RVA: -1 Offset: -1 Slot: 60
	protected virtual void AddTeamItem(byte teamId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655700 Offset: 0x8655700 VA: 0x8655700
	|-UIHUDMultiTeamScoreBoardController<object>.AddTeamItem
	*/

	// RVA: -1 Offset: -1 Slot: 61
	protected virtual T GetTeamItem(byte teamIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86558E0 Offset: 0x86558E0 VA: 0x86558E0
	|-UIHUDMultiTeamScoreBoardController<object>.GetTeamItem
	*/

	// RVA: -1 Offset: -1
	protected void AddTeammateItem(Player player) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655984 Offset: 0x8655984 VA: 0x8655984
	|-UIHUDMultiTeamScoreBoardController<object>.AddTeammateItem
	*/

	// RVA: -1 Offset: -1 Slot: 62
	public virtual void OnPlayerQuit(uint playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655B18 Offset: 0x8655B18 VA: 0x8655B18
	|-UIHUDMultiTeamScoreBoardController<object>.OnPlayerQuit
	*/

	// RVA: -1 Offset: -1 Slot: 63
	protected virtual void OnKillCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655B1C Offset: 0x8655B1C VA: 0x8655B1C
	|-UIHUDMultiTeamScoreBoardController<object>.OnKillCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 64
	protected virtual void OnDeadCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655C18 Offset: 0x8655C18 VA: 0x8655C18
	|-UIHUDMultiTeamScoreBoardController<object>.OnDeadCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 65
	protected virtual void OnAssistCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655D14 Offset: 0x8655D14 VA: 0x8655D14
	|-UIHUDMultiTeamScoreBoardController<object>.OnAssistCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 66
	protected virtual void OnTotalDamageChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655E10 Offset: 0x8655E10 VA: 0x8655E10
	|-UIHUDMultiTeamScoreBoardController<object>.OnTotalDamageChanged
	*/

	// RVA: -1 Offset: -1
	private void OnScoreChanged() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8655F0C Offset: 0x8655F0C VA: 0x8655F0C
	|-UIHUDMultiTeamScoreBoardController<object>.OnScoreChanged
	*/

	// RVA: -1 Offset: -1 Slot: 36
	protected override void OnVisibilityChanged() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86562DC Offset: 0x86562DC VA: 0x86562DC
	|-UIHUDMultiTeamScoreBoardController<object>.OnVisibilityChanged
	*/

	// RVA: -1 Offset: -1
	private int SortForRank(GLJHFEHLHLP a, GLJHFEHLHLP b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86564BC Offset: 0x86564BC VA: 0x86564BC
	|-UIHUDMultiTeamScoreBoardController<object>.SortForRank
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86566DC Offset: 0x86566DC VA: 0x86566DC
	|-UIHUDMultiTeamScoreBoardController<object>..ctor
	*/
}

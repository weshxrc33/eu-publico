// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDFootballGameLeaderBoardBaseController<T> : UIBaseController // TypeDefIndex: 21391
{

	// Fields
	protected UIHudFootballGameLeaderBoardView m_View; // 0x0
	protected List<int> m_InfoTypeList; // 0x0
	protected Dictionary<HMGPJFPFGNN, T> m_ItemCtrlDic; // 0x0
	protected Dictionary<ulong, T> m_RemovedPlayerItemCtrlDic; // 0x0
	protected T m_LocalPlayerItemCtrl; // 0x0
	protected T m_LocalPlayerItemCtrlInGrid; // 0x0
	protected List<LeaderBoardSortingData> m_SortingDatas; // 0x0
	private bool m_ReportOn; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static ResourceID GetResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650FAC Offset: 0x8650FAC VA: 0x8650FAC
	|-UIHUDFootballGameLeaderBoardBaseController<object>.GetResourceID
	*/

	// RVA: -1 Offset: -1
	public T CreateItem(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651028 Offset: 0x8651028 VA: 0x8651028
	|-UIHUDFootballGameLeaderBoardBaseController<object>.CreateItem
	*/

	// RVA: -1 Offset: -1 Slot: 26
	protected override void OnUIInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86510B8 Offset: 0x86510B8 VA: 0x86510B8
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnUIInit
	*/

	// RVA: -1 Offset: -1 Slot: 38
	protected override void OnDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651274 Offset: 0x8651274 VA: 0x8651274
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnDestroy
	*/

	// RVA: -1 Offset: -1 Slot: 56
	public virtual void RegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86512B8 Offset: 0x86512B8 VA: 0x86512B8
	|-UIHUDFootballGameLeaderBoardBaseController<object>.RegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 57
	public virtual void UnRegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651594 Offset: 0x8651594 VA: 0x8651594
	|-UIHUDFootballGameLeaderBoardBaseController<object>.UnRegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 58
	protected virtual void SetInfoTypeList() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865177C Offset: 0x865177C VA: 0x865177C
	|-UIHUDFootballGameLeaderBoardBaseController<object>.SetInfoTypeList
	*/

	// RVA: -1 Offset: -1 Slot: 59
	public virtual void SetInfoTitlesByInfoType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651920 Offset: 0x8651920 VA: 0x8651920
	|-UIHUDFootballGameLeaderBoardBaseController<object>.SetInfoTitlesByInfoType
	*/

	// RVA: -1 Offset: -1 Slot: 60
	protected virtual void SetSortingTypes() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651A0C Offset: 0x8651A0C VA: 0x8651A0C
	|-UIHUDFootballGameLeaderBoardBaseController<object>.SetSortingTypes
	*/

	// RVA: -1 Offset: -1 Slot: 61
	public virtual void Sort() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651A10 Offset: 0x8651A10 VA: 0x8651A10
	|-UIHUDFootballGameLeaderBoardBaseController<object>.Sort
	*/

	// RVA: -1 Offset: -1
	private int ItemCompareWithPlayerID(Transform item2, Transform item1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651B24 Offset: 0x8651B24 VA: 0x8651B24
	|-UIHUDFootballGameLeaderBoardBaseController<object>.ItemCompareWithPlayerID
	*/

	// RVA: -1 Offset: -1
	private int ItemCompare(Transform item2, Transform item1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651D3C Offset: 0x8651D3C VA: 0x8651D3C
	|-UIHUDFootballGameLeaderBoardBaseController<object>.ItemCompare
	*/

	// RVA: -1 Offset: -1
	private bool OnEscapeClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8651FDC Offset: 0x8651FDC VA: 0x8651FDC
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnEscapeClick
	*/

	// RVA: -1 Offset: -1 Slot: 62
	protected virtual bool IsPlayerExist(HMGPJFPFGNN playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8652068 Offset: 0x8652068 VA: 0x8652068
	|-UIHUDFootballGameLeaderBoardBaseController<object>.IsPlayerExist
	*/

	// RVA: -1 Offset: -1 Slot: 63
	public virtual void OnAddPlayer(GEvent param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86520DC Offset: 0x86520DC VA: 0x86520DC
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnAddPlayer
	*/

	// RVA: -1 Offset: -1 Slot: 64
	protected virtual void OnPlayerAdded(T itemCtrl) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86525A0 Offset: 0x86525A0 VA: 0x86525A0
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnPlayerAdded
	*/

	// RVA: -1 Offset: -1
	public void RemoveItemInLeftPlayerDict(ulong userID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86525A4 Offset: 0x86525A4 VA: 0x86525A4
	|-UIHUDFootballGameLeaderBoardBaseController<object>.RemoveItemInLeftPlayerDict
	*/

	// RVA: -1 Offset: -1
	public void OnPlayerQuit(HMGPJFPFGNN pId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86526EC Offset: 0x86526EC VA: 0x86526EC
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnPlayerQuit
	*/

	// RVA: -1 Offset: -1 Slot: 65
	protected virtual void OnCommonPlayerStatsChanged(uint id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86528C0 Offset: 0x86528C0 VA: 0x86528C0
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnCommonPlayerStatsChanged
	*/

	// RVA: -1 Offset: -1
	protected void SetSortingData(EMatchResultPlayerInfoType type, ELeaderBoardSortingOrder order) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865297C Offset: 0x865297C VA: 0x865297C
	|-UIHUDFootballGameLeaderBoardBaseController<object>.SetSortingData
	*/

	// RVA: -1 Offset: -1
	protected void SetInfoTitle(UILabel infoTxt, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8652A88 Offset: 0x8652A88 VA: 0x8652A88
	|-UIHUDFootballGameLeaderBoardBaseController<object>.SetInfoTitle
	*/

	// RVA: -1 Offset: -1 Slot: 66
	protected virtual void SetRank() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653060 Offset: 0x8653060 VA: 0x8653060
	|-UIHUDFootballGameLeaderBoardBaseController<object>.SetRank
	*/

	// RVA: -1 Offset: -1 Slot: 67
	public virtual void RefreshGrid() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86533B4 Offset: 0x86533B4 VA: 0x86533B4
	|-UIHUDFootballGameLeaderBoardBaseController<object>.RefreshGrid
	*/

	// RVA: -1 Offset: -1
	private void ClosePage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86533F4 Offset: 0x86533F4 VA: 0x86533F4
	|-UIHUDFootballGameLeaderBoardBaseController<object>.ClosePage
	*/

	// RVA: -1 Offset: -1
	private void OnReportBtnClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653434 Offset: 0x8653434 VA: 0x8653434
	|-UIHUDFootballGameLeaderBoardBaseController<object>.OnReportBtnClick
	*/

	// RVA: -1 Offset: -1
	private void Update() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653830 Offset: 0x8653830 VA: 0x8653830
	|-UIHUDFootballGameLeaderBoardBaseController<object>.Update
	*/

	// RVA: -1 Offset: -1
	protected void CheckLocalPlayerItem() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865386C Offset: 0x865386C VA: 0x865386C
	|-UIHUDFootballGameLeaderBoardBaseController<object>.CheckLocalPlayerItem
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemDataByPlayerID(HMGPJFPFGNN playerId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86539DC Offset: 0x86539DC VA: 0x86539DC
	|-UIHUDFootballGameLeaderBoardBaseController<object>.RefreshItemDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8653C28 Offset: 0x8653C28 VA: 0x8653C28
	|-UIHUDFootballGameLeaderBoardBaseController<object>..ctor
	*/
}

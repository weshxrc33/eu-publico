// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDSingleFightLeaderBoardBaseController<T> : UIBaseController // TypeDefIndex: 22023
{

	// Fields
	protected UIHudSingleFightLeaderBoardView m_View; // 0x0
	protected List<int> m_InfoTypeList; // 0x0
	protected Dictionary<HMGPJFPFGNN, T> m_ItemCtrlDic; // 0x0
	protected Dictionary<ulong, T> m_RemovedPlayerItemCtrlDic; // 0x0
	protected T m_LocalPlayerItemCtrl; // 0x0
	protected T m_LocalPlayerItemCtrlInGrid; // 0x0
	protected List<LeaderBoardSortingData> m_SortingDatas; // 0x0
	private bool m_ReportOn; // 0x0
	private List<Transform> cachedTransforms; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static ResourceID GetResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8656764 Offset: 0x8656764 VA: 0x8656764
	|-UIHUDSingleFightLeaderBoardBaseController<object>.GetResourceID
	*/

	// RVA: -1 Offset: -1
	public T CreateItem(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86567E0 Offset: 0x86567E0 VA: 0x86567E0
	|-UIHUDSingleFightLeaderBoardBaseController<object>.CreateItem
	*/

	// RVA: -1 Offset: -1 Slot: 26
	protected override void OnUIInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8656870 Offset: 0x8656870 VA: 0x8656870
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnUIInit
	*/

	// RVA: -1 Offset: -1 Slot: 38
	protected override void OnDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8656AA8 Offset: 0x8656AA8 VA: 0x8656AA8
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnDestroy
	*/

	// RVA: -1 Offset: -1 Slot: 56
	public virtual void RegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8656AEC Offset: 0x8656AEC VA: 0x8656AEC
	|-UIHUDSingleFightLeaderBoardBaseController<object>.RegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 57
	public virtual void UnRegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8656E24 Offset: 0x8656E24 VA: 0x8656E24
	|-UIHUDSingleFightLeaderBoardBaseController<object>.UnRegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 58
	protected virtual void SetInfoTypeList() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865700C Offset: 0x865700C VA: 0x865700C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.SetInfoTypeList
	*/

	// RVA: -1 Offset: -1 Slot: 59
	public virtual void SetInfoTitlesByInfoType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86571B0 Offset: 0x86571B0 VA: 0x86571B0
	|-UIHUDSingleFightLeaderBoardBaseController<object>.SetInfoTitlesByInfoType
	*/

	// RVA: -1 Offset: -1 Slot: 60
	protected virtual void SetSortingTypes() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865729C Offset: 0x865729C VA: 0x865729C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.SetSortingTypes
	*/

	// RVA: -1 Offset: -1 Slot: 61
	public virtual void Sort() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86572A0 Offset: 0x86572A0 VA: 0x86572A0
	|-UIHUDSingleFightLeaderBoardBaseController<object>.Sort
	*/

	// RVA: -1 Offset: -1
	private int ItemCompareWithPlayerID(Transform item2, Transform item1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86573B4 Offset: 0x86573B4 VA: 0x86573B4
	|-UIHUDSingleFightLeaderBoardBaseController<object>.ItemCompareWithPlayerID
	*/

	// RVA: -1 Offset: -1
	private int ItemCompare(Transform item2, Transform item1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86575CC Offset: 0x86575CC VA: 0x86575CC
	|-UIHUDSingleFightLeaderBoardBaseController<object>.ItemCompare
	*/

	// RVA: -1 Offset: -1
	private bool OnEscapeClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865786C Offset: 0x865786C VA: 0x865786C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnEscapeClick
	*/

	// RVA: -1 Offset: -1 Slot: 62
	protected virtual bool IsPlayerExist(HMGPJFPFGNN playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86578F8 Offset: 0x86578F8 VA: 0x86578F8
	|-UIHUDSingleFightLeaderBoardBaseController<object>.IsPlayerExist
	*/

	// RVA: -1 Offset: -1 Slot: 63
	public virtual void OnAddPlayer(GEvent param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865796C Offset: 0x865796C VA: 0x865796C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnAddPlayer
	*/

	// RVA: -1 Offset: -1 Slot: 64
	protected virtual void OnPlayerAdded(T itemCtrl) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8657E30 Offset: 0x8657E30 VA: 0x8657E30
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnPlayerAdded
	*/

	// RVA: -1 Offset: -1
	public void RemoveItemInLeftPlayerDict(ulong userID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8657E34 Offset: 0x8657E34 VA: 0x8657E34
	|-UIHUDSingleFightLeaderBoardBaseController<object>.RemoveItemInLeftPlayerDict
	*/

	// RVA: -1 Offset: -1
	public void OnPlayerQuit(HMGPJFPFGNN pId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8657F7C Offset: 0x8657F7C VA: 0x8657F7C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnPlayerQuit
	*/

	// RVA: -1 Offset: -1 Slot: 65
	protected virtual void OnCommonPlayerStatsChanged(uint playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8658150 Offset: 0x8658150 VA: 0x8658150
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnCommonPlayerStatsChanged
	*/

	// RVA: -1 Offset: -1 Slot: 66
	protected virtual void OnCommonPlayerStatsChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865820C Offset: 0x865820C VA: 0x865820C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnCommonPlayerStatsChanged
	*/

	// RVA: -1 Offset: -1
	protected void SetSortingData(EMatchResultPlayerInfoType type, ELeaderBoardSortingOrder order) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8658248 Offset: 0x8658248 VA: 0x8658248
	|-UIHUDSingleFightLeaderBoardBaseController<object>.SetSortingData
	*/

	// RVA: -1 Offset: -1
	protected void SetInfoTitle(UILabel infoTxt, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8658354 Offset: 0x8658354 VA: 0x8658354
	|-UIHUDSingleFightLeaderBoardBaseController<object>.SetInfoTitle
	*/

	// RVA: -1 Offset: -1 Slot: 67
	protected virtual void SetRank() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865892C Offset: 0x865892C VA: 0x865892C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.SetRank
	*/

	// RVA: -1 Offset: -1 Slot: 68
	public virtual void RefreshGrid() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8658C80 Offset: 0x8658C80 VA: 0x8658C80
	|-UIHUDSingleFightLeaderBoardBaseController<object>.RefreshGrid
	*/

	// RVA: -1 Offset: -1
	private void ClosePage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8658CC0 Offset: 0x8658CC0 VA: 0x8658CC0
	|-UIHUDSingleFightLeaderBoardBaseController<object>.ClosePage
	*/

	// RVA: -1 Offset: -1
	private void OnReportBtnClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8658D00 Offset: 0x8658D00 VA: 0x8658D00
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnReportBtnClick
	*/

	// RVA: -1 Offset: -1
	private void OnRegionRankListClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86590FC Offset: 0x86590FC VA: 0x86590FC
	|-UIHUDSingleFightLeaderBoardBaseController<object>.OnRegionRankListClick
	*/

	// RVA: -1 Offset: -1
	private void Update() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86591A0 Offset: 0x86591A0 VA: 0x86591A0
	|-UIHUDSingleFightLeaderBoardBaseController<object>.Update
	*/

	// RVA: -1 Offset: -1
	protected void CheckLocalPlayerItem() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86591DC Offset: 0x86591DC VA: 0x86591DC
	|-UIHUDSingleFightLeaderBoardBaseController<object>.CheckLocalPlayerItem
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemDataByPlayerID(HMGPJFPFGNN playerId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865934C Offset: 0x865934C VA: 0x865934C
	|-UIHUDSingleFightLeaderBoardBaseController<object>.RefreshItemDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8659598 Offset: 0x8659598 VA: 0x8659598
	|-UIHUDSingleFightLeaderBoardBaseController<object>..ctor
	*/
}

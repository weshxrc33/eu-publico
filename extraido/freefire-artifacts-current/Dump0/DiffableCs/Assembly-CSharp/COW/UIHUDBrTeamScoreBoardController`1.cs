// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDBrTeamScoreBoardController<T> : UIBaseController // TypeDefIndex: 18980
{

	// Fields
	protected BrTeamScoreBoardView m_View; // 0x0
	protected Dictionary<HMGPJFPFGNN, T> m_ItemCtrlDic; // 0x0
	protected List<T> m_ItemList; // 0x0
	protected int m_LocalPlayerTeamId; // 0x0
	private List<int> m_InfoTypeList; // 0x0
	private bool m_IsSkillPage; // 0x0
	private bool m_IsAddFriendBtn; // 0x0
	private ulong m_StartShowTime; // 0x0
	private UIDetailTipsInGameController m_DetailTips; // 0x0

	// Properties
	protected List<int> InfoTypeList { get; }

	// Methods

	// RVA: -1 Offset: -1
	protected List<int> get_InfoTypeList() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C960 Offset: 0x864C960 VA: 0x864C960
	|-UIHUDBrTeamScoreBoardController<object>.get_InfoTypeList
	*/

	// RVA: -1 Offset: -1
	public static ResourceID GetResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C9FC Offset: 0x864C9FC VA: 0x864C9FC
	|-UIHUDBrTeamScoreBoardController<object>.GetResourceID
	*/

	// RVA: -1 Offset: -1 Slot: 26
	protected override void OnUIInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864CA78 Offset: 0x864CA78 VA: 0x864CA78
	|-UIHUDBrTeamScoreBoardController<object>.OnUIInit
	*/

	// RVA: -1 Offset: -1
	public void ReInitData() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864CF24 Offset: 0x864CF24 VA: 0x864CF24
	|-UIHUDBrTeamScoreBoardController<object>.ReInitData
	*/

	// RVA: -1 Offset: -1 Slot: 36
	protected override void OnVisibilityChanged() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864D9B4 Offset: 0x864D9B4 VA: 0x864D9B4
	|-UIHUDBrTeamScoreBoardController<object>.OnVisibilityChanged
	*/

	// RVA: -1 Offset: -1 Slot: 56
	public virtual void RegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864DBDC Offset: 0x864DBDC VA: 0x864DBDC
	|-UIHUDBrTeamScoreBoardController<object>.RegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 57
	public virtual void UpdateAllTitle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864DDB4 Offset: 0x864DDB4 VA: 0x864DDB4
	|-UIHUDBrTeamScoreBoardController<object>.UpdateAllTitle
	*/

	// RVA: -1 Offset: -1
	private void SetScoreBoardPage(bool isSkillPage = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864DDB8 Offset: 0x864DDB8 VA: 0x864DDB8
	|-UIHUDBrTeamScoreBoardController<object>.SetScoreBoardPage
	*/

	// RVA: -1 Offset: -1
	private void CheckAndSetInteractionBtn() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864E064 Offset: 0x864E064 VA: 0x864E064
	|-UIHUDBrTeamScoreBoardController<object>.CheckAndSetInteractionBtn
	*/

	// RVA: -1 Offset: -1
	private void SetInteractionBtn(bool isAddFriend = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864E384 Offset: 0x864E384 VA: 0x864E384
	|-UIHUDBrTeamScoreBoardController<object>.SetInteractionBtn
	*/

	// RVA: -1 Offset: -1 Slot: 58
	public virtual void RefreshGrid() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864E598 Offset: 0x864E598 VA: 0x864E598
	|-UIHUDBrTeamScoreBoardController<object>.RefreshGrid
	*/

	// RVA: -1 Offset: -1 Slot: 59
	protected virtual bool IsSelfTeam(HMGPJFPFGNN pId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864E89C Offset: 0x864E89C VA: 0x864E89C
	|-UIHUDBrTeamScoreBoardController<object>.IsSelfTeam
	*/

	// RVA: -1 Offset: -1 Slot: 60
	public virtual T InitOneItem(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864EA0C Offset: 0x864EA0C VA: 0x864EA0C
	|-UIHUDBrTeamScoreBoardController<object>.InitOneItem
	*/

	// RVA: -1 Offset: -1
	private ItemType CreateItem<ItemType>(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784DA24 Offset: 0x784DA24 VA: 0x784DA24
	|-UIHUDBrTeamScoreBoardController<object>.CreateItem<object>
	*/

	// RVA: -1 Offset: -1 Slot: 61
	protected virtual void SetInfoType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864EA54 Offset: 0x864EA54 VA: 0x864EA54
	|-UIHUDBrTeamScoreBoardController<object>.SetInfoType
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemDataByPlayerID(HMGPJFPFGNN playerId, int intoType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864EE94 Offset: 0x864EE94 VA: 0x864EE94
	|-UIHUDBrTeamScoreBoardController<object>.RefreshItemDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemSlotDataByPlayerID(HMGPJFPFGNN playerId, JIDOABAGEAB slot) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864F038 Offset: 0x864F038 VA: 0x864F038
	|-UIHUDBrTeamScoreBoardController<object>.RefreshItemSlotDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemSlotDataByPlayerID(HMGPJFPFGNN playerId, PBJFPNMNEIK slot) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864F1DC Offset: 0x864F1DC VA: 0x864F1DC
	|-UIHUDBrTeamScoreBoardController<object>.RefreshItemSlotDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	protected void InitData() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864F380 Offset: 0x864F380 VA: 0x864F380
	|-UIHUDBrTeamScoreBoardController<object>.InitData
	*/

	// RVA: -1 Offset: -1
	private void ClosePage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FBC8 Offset: 0x864FBC8 VA: 0x864FBC8
	|-UIHUDBrTeamScoreBoardController<object>.ClosePage
	*/

	// RVA: -1 Offset: -1
	private void OnClickSkillPage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FC08 Offset: 0x864FC08 VA: 0x864FC08
	|-UIHUDBrTeamScoreBoardController<object>.OnClickSkillPage
	*/

	// RVA: -1 Offset: -1
	private void OnClickWeaponPage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FCD0 Offset: 0x864FCD0 VA: 0x864FCD0
	|-UIHUDBrTeamScoreBoardController<object>.OnClickWeaponPage
	*/

	// RVA: -1 Offset: -1
	private void OnClickReportBtnPage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FD98 Offset: 0x864FD98 VA: 0x864FD98
	|-UIHUDBrTeamScoreBoardController<object>.OnClickReportBtnPage
	*/

	// RVA: -1 Offset: -1
	private void OnClickAddFriendBtnPage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FDDC Offset: 0x864FDDC VA: 0x864FDDC
	|-UIHUDBrTeamScoreBoardController<object>.OnClickAddFriendBtnPage
	*/

	// RVA: -1 Offset: -1
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FE20 Offset: 0x864FE20 VA: 0x864FE20
	|-UIHUDBrTeamScoreBoardController<object>.OnPlayerBeHit
	*/

	// RVA: -1 Offset: -1 Slot: 62
	public virtual void OnAddPlayer(GEvent param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864FF80 Offset: 0x864FF80 VA: 0x864FF80
	|-UIHUDBrTeamScoreBoardController<object>.OnAddPlayer
	*/

	// RVA: -1 Offset: -1 Slot: 63
	protected virtual void OnKillCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650524 Offset: 0x8650524 VA: 0x8650524
	|-UIHUDBrTeamScoreBoardController<object>.OnKillCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 64
	protected virtual void OnPVEKillCountChanged(uint id, int value1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86505E4 Offset: 0x86505E4 VA: 0x86505E4
	|-UIHUDBrTeamScoreBoardController<object>.OnPVEKillCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 65
	protected virtual void OnSelfReviveCountChanged(uint id, int value1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86506A4 Offset: 0x86506A4 VA: 0x86506A4
	|-UIHUDBrTeamScoreBoardController<object>.OnSelfReviveCountChanged
	*/

	// RVA: -1 Offset: -1
	protected void OnAssistCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650764 Offset: 0x8650764 VA: 0x8650764
	|-UIHUDBrTeamScoreBoardController<object>.OnAssistCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 66
	protected virtual void OnTotalDamageChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650824 Offset: 0x8650824 VA: 0x8650824
	|-UIHUDBrTeamScoreBoardController<object>.OnTotalDamageChanged
	*/

	// RVA: -1 Offset: -1 Slot: 67
	protected virtual void OnInventoryEquipmentStateChanged(uint param0, uint param1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86508E4 Offset: 0x86508E4 VA: 0x86508E4
	|-UIHUDBrTeamScoreBoardController<object>.OnInventoryEquipmentStateChanged
	*/

	// RVA: -1 Offset: -1 Slot: 68
	protected virtual void OnInventoryItemChanged(uint id, int value1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650A10 Offset: 0x8650A10 VA: 0x8650A10
	|-UIHUDBrTeamScoreBoardController<object>.OnInventoryItemChanged
	*/

	// RVA: -1 Offset: -1
	private void OnShowDetailTips(GEvent data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650AD4 Offset: 0x8650AD4 VA: 0x8650AD4
	|-UIHUDBrTeamScoreBoardController<object>.OnShowDetailTips
	*/

	// RVA: -1 Offset: -1
	private void HideDetailTips() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650D08 Offset: 0x8650D08 VA: 0x8650D08
	|-UIHUDBrTeamScoreBoardController<object>.HideDetailTips
	*/

	// RVA: -1 Offset: -1
	private void OnIngameAddFriendConfirmed(ulong accountId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650DD0 Offset: 0x8650DD0 VA: 0x8650DD0
	|-UIHUDBrTeamScoreBoardController<object>.OnIngameAddFriendConfirmed
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8650E10 Offset: 0x8650E10 VA: 0x8650E10
	|-UIHUDBrTeamScoreBoardController<object>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<T> // TypeDefIndex: 18979
{

	// Fields
	public static readonly UIHUDBrTeamScoreBoardController.<>c<T> <>9; // 0x0
	public static Comparison<Transform> <>9__19_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2EB10 Offset: 0x7B2EB10 VA: 0x7B2EB10
	|-UIHUDBrTeamScoreBoardController.<>c<object>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2ECE0 Offset: 0x7B2ECE0 VA: 0x7B2ECE0
	|-UIHUDBrTeamScoreBoardController.<>c<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int <RefreshGrid>b__19_0(Transform item1, Transform item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2ECE8 Offset: 0x7B2ECE8 VA: 0x7B2ECE8
	|-UIHUDBrTeamScoreBoardController.<>c<object>.<RefreshGrid>b__19_0
	*/
}

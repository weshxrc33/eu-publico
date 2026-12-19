// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDTeamBattleScoreBoardController<T> : UIBaseController // TypeDefIndex: 18992
{

	// Fields
	protected TeamScoreBoardView m_View; // 0x0
	private List<int> m_InfoTypeList; // 0x0
	protected Dictionary<HMGPJFPFGNN, T> m_ItemCtrlDic; // 0x0
	protected List<T> m_LeftItemList; // 0x0
	protected List<T> m_RightItemList; // 0x0
	protected int m_LocalPlayerTeamId; // 0x0
	private bool m_EnableReport; // 0x0
	private bool m_EnableAddFriend; // 0x0
	protected bool m_EnableSwitchSkill; // 0x0
	protected ScoreBoardData m_DataShowing; // 0x0
	protected bool m_CSTeamIconNewStyle; // 0x0
	protected bool m_CSTeamIconOldStyle; // 0x0
	private string m_AbiltyIntroBgSpriteDefault; // 0x0
	private string m_AbiltyIntroBgSkinSpriteDefault; // 0x0
	private bool m_LastEnableCSAbilityPoint; // 0x0
	private uint m_LastCSShopSkinType; // 0x0
	private ulong m_StartShowTime; // 0x0
	private UIDetailTipsInGameController m_DetailTips; // 0x0

	// Properties
	protected List<int> InfoTypeList { get; }
	protected Dictionary<HMGPJFPFGNN, T> ItemCtrlList { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static ResourceID GetResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86597F4 Offset: 0x86597F4 VA: 0x86597F4
	|-UIHUDTeamBattleScoreBoardController<object>.GetResourceID
	*/

	// RVA: -1 Offset: -1
	protected List<int> get_InfoTypeList() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8659870 Offset: 0x8659870 VA: 0x8659870
	|-UIHUDTeamBattleScoreBoardController<object>.get_InfoTypeList
	*/

	// RVA: -1 Offset: -1
	protected Dictionary<HMGPJFPFGNN, T> get_ItemCtrlList() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865990C Offset: 0x865990C VA: 0x865990C
	|-UIHUDTeamBattleScoreBoardController<object>.get_ItemCtrlList
	*/

	// RVA: -1 Offset: -1 Slot: 56
	protected virtual void SetInfoType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86599E4 Offset: 0x86599E4 VA: 0x86599E4
	|-UIHUDTeamBattleScoreBoardController<object>.SetInfoType
	*/

	// RVA: -1 Offset: -1 Slot: 26
	protected override void OnUIInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8659E24 Offset: 0x8659E24 VA: 0x8659E24
	|-UIHUDTeamBattleScoreBoardController<object>.OnUIInit
	*/

	// RVA: -1 Offset: -1
	private void RecordDefaultSkinInfo() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8659FEC Offset: 0x8659FEC VA: 0x8659FEC
	|-UIHUDTeamBattleScoreBoardController<object>.RecordDefaultSkinInfo
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public override void OnUIReInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865A134 Offset: 0x865A134 VA: 0x865A134
	|-UIHUDTeamBattleScoreBoardController<object>.OnUIReInit
	*/

	// RVA: -1 Offset: -1
	private void RefreshCSAbilityPointSwitchState() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865AA88 Offset: 0x865AA88 VA: 0x865AA88
	|-UIHUDTeamBattleScoreBoardController<object>.RefreshCSAbilityPointSwitchState
	*/

	// RVA: -1 Offset: -1
	private void CacheCSAbilityPointMatchSettingState() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865AC60 Offset: 0x865AC60 VA: 0x865AC60
	|-UIHUDTeamBattleScoreBoardController<object>.CacheCSAbilityPointMatchSettingState
	*/

	// RVA: -1 Offset: -1
	private bool UpdateCSAbilityPointMatchSettingCache(out bool enableChanged, out bool skinTypeChanged) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865ACF4 Offset: 0x865ACF4 VA: 0x865ACF4
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateCSAbilityPointMatchSettingCache
	*/

	// RVA: -1 Offset: -1
	private void SetSkin(bool resetToDefault = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865ADCC Offset: 0x865ADCC VA: 0x865ADCC
	|-UIHUDTeamBattleScoreBoardController<object>.SetSkin
	*/

	// RVA: -1 Offset: -1
	private void HideClanInfo() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B10C Offset: 0x865B10C VA: 0x865B10C
	|-UIHUDTeamBattleScoreBoardController<object>.HideClanInfo
	*/

	// RVA: -1 Offset: -1 Slot: 33
	protected override void OnUIDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B19C Offset: 0x865B19C VA: 0x865B19C
	|-UIHUDTeamBattleScoreBoardController<object>.OnUIDestroy
	*/

	// RVA: -1 Offset: -1
	private bool OnEscapeClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B3F4 Offset: 0x865B3F4 VA: 0x865B3F4
	|-UIHUDTeamBattleScoreBoardController<object>.OnEscapeClick
	*/

	// RVA: -1 Offset: -1 Slot: 57
	protected virtual ResourceID GetTitileResourceID() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B480 Offset: 0x865B480 VA: 0x865B480
	|-UIHUDTeamBattleScoreBoardController<object>.GetTitileResourceID
	*/

	// RVA: -1 Offset: -1 Slot: 38
	protected override void OnDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B4FC Offset: 0x865B4FC VA: 0x865B4FC
	|-UIHUDTeamBattleScoreBoardController<object>.OnDestroy
	*/

	// RVA: -1 Offset: -1 Slot: 39
	public override void Show() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B648 Offset: 0x865B648 VA: 0x865B648
	|-UIHUDTeamBattleScoreBoardController<object>.Show
	*/

	// RVA: -1 Offset: -1 Slot: 58
	public virtual void RegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865B710 Offset: 0x865B710 VA: 0x865B710
	|-UIHUDTeamBattleScoreBoardController<object>.RegisterUIEvent
	*/

	// RVA: -1 Offset: -1 Slot: 59
	public virtual void UnRegisterUIEvent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865BB98 Offset: 0x865BB98 VA: 0x865BB98
	|-UIHUDTeamBattleScoreBoardController<object>.UnRegisterUIEvent
	*/

	// RVA: -1 Offset: -1
	private void OnGetOverrideMatchSetting() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865BEAC Offset: 0x865BEAC VA: 0x865BEAC
	|-UIHUDTeamBattleScoreBoardController<object>.OnGetOverrideMatchSetting
	*/

	// RVA: -1 Offset: -1
	private void ClosePage() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865C094 Offset: 0x865C094 VA: 0x865C094
	|-UIHUDTeamBattleScoreBoardController<object>.ClosePage
	*/

	// RVA: -1 Offset: -1
	private void OnClickReportBtn() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865C0D4 Offset: 0x865C0D4 VA: 0x865C0D4
	|-UIHUDTeamBattleScoreBoardController<object>.OnClickReportBtn
	*/

	// RVA: -1 Offset: -1
	private void OnClickAddFriendBtn() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865C610 Offset: 0x865C610 VA: 0x865C610
	|-UIHUDTeamBattleScoreBoardController<object>.OnClickAddFriendBtn
	*/

	// RVA: -1 Offset: -1
	private void OnRegionRankListBtnClick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865CAF4 Offset: 0x865CAF4 VA: 0x865CAF4
	|-UIHUDTeamBattleScoreBoardController<object>.OnRegionRankListBtnClick
	*/

	// RVA: -1 Offset: -1
	private void OnClickBtnSwitchSkill() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865CB98 Offset: 0x865CB98 VA: 0x865CB98
	|-UIHUDTeamBattleScoreBoardController<object>.OnClickBtnSwitchSkill
	*/

	// RVA: -1 Offset: -1
	private void SwitchToDataShowing(ScoreBoardData target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865D2F4 Offset: 0x865D2F4 VA: 0x865D2F4
	|-UIHUDTeamBattleScoreBoardController<object>.SwitchToDataShowing
	*/

	// RVA: -1 Offset: -1
	private void OnKDAMenuSelected() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865DA70 Offset: 0x865DA70 VA: 0x865DA70
	|-UIHUDTeamBattleScoreBoardController<object>.OnKDAMenuSelected
	*/

	// RVA: -1 Offset: -1
	private void OnSkillMenuSelected() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865DAB4 Offset: 0x865DAB4 VA: 0x865DAB4
	|-UIHUDTeamBattleScoreBoardController<object>.OnSkillMenuSelected
	*/

	// RVA: -1 Offset: -1
	private void OnAbiltiyMenuSelected() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865DAF8 Offset: 0x865DAF8 VA: 0x865DAF8
	|-UIHUDTeamBattleScoreBoardController<object>.OnAbiltiyMenuSelected
	*/

	// RVA: -1 Offset: -1
	private void UpdateInteractBtnSprite() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865DBC0 Offset: 0x865DBC0 VA: 0x865DBC0
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateInteractBtnSprite
	*/

	// RVA: -1 Offset: -1 Slot: 60
	public virtual T InitOneItem(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865DC5C Offset: 0x865DC5C VA: 0x865DC5C
	|-UIHUDTeamBattleScoreBoardController<object>.InitOneItem
	*/

	// RVA: -1 Offset: -1
	private ItemType CreateItem<ItemType>(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784DAC4 Offset: 0x784DAC4 VA: 0x784DAC4
	|-UIHUDTeamBattleScoreBoardController<object>.CreateItem<object>
	*/

	// RVA: -1 Offset: -1 Slot: 61
	public virtual void OnAddPlayer(GEvent param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865DCA4 Offset: 0x865DCA4 VA: 0x865DCA4
	|-UIHUDTeamBattleScoreBoardController<object>.OnAddPlayer
	*/

	// RVA: -1 Offset: -1
	private void UpdateAddFriendBtn() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865E358 Offset: 0x865E358 VA: 0x865E358
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateAddFriendBtn
	*/

	// RVA: -1 Offset: -1
	private void OnReplaceSamoInfo(uint id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865E6B8 Offset: 0x865E6B8 VA: 0x865E6B8
	|-UIHUDTeamBattleScoreBoardController<object>.OnReplaceSamoInfo
	*/

	// RVA: -1 Offset: -1 Slot: 62
	protected virtual bool IsTeamOnLeft(HMGPJFPFGNN pId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865E8A8 Offset: 0x865E8A8 VA: 0x865E8A8
	|-UIHUDTeamBattleScoreBoardController<object>.IsTeamOnLeft
	*/

	// RVA: -1 Offset: -1
	public void OnPlayerQuit(uint playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EA18 Offset: 0x865EA18 VA: 0x865EA18
	|-UIHUDTeamBattleScoreBoardController<object>.OnPlayerQuit
	*/

	// RVA: -1 Offset: -1 Slot: 63
	public virtual void RefreshGrid() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EB7C Offset: 0x865EB7C VA: 0x865EB7C
	|-UIHUDTeamBattleScoreBoardController<object>.RefreshGrid
	*/

	// RVA: -1 Offset: -1
	protected int SortPlayerDataByTeamIndex(Transform tr1, Transform tr2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EBE8 Offset: 0x865EBE8 VA: 0x865EBE8
	|-UIHUDTeamBattleScoreBoardController<object>.SortPlayerDataByTeamIndex
	*/

	// RVA: -1 Offset: -1 Slot: 64
	protected virtual int SortPlayerData(Transform tr1, Transform tr2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EDB4 Offset: 0x865EDB4 VA: 0x865EDB4
	|-UIHUDTeamBattleScoreBoardController<object>.SortPlayerData
	*/

	// RVA: -1 Offset: -1
	public void UpdateLeftScore(int leftScore) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EDF4 Offset: 0x865EDF4 VA: 0x865EDF4
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateLeftScore
	*/

	// RVA: -1 Offset: -1
	public void UpdateRightScore(int rightScore) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EE48 Offset: 0x865EE48 VA: 0x865EE48
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateRightScore
	*/

	// RVA: -1 Offset: -1
	public void UpdateLeftCustomIcon(ResourceID spriteName, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EE9C Offset: 0x865EE9C VA: 0x865EE9C
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateLeftCustomIcon
	*/

	// RVA: -1 Offset: -1
	public void UpdateRightCustomIcon(ResourceID spriteName, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865EF5C Offset: 0x865EF5C VA: 0x865EF5C
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateRightCustomIcon
	*/

	// RVA: -1 Offset: -1 Slot: 65
	public virtual void UpdateAllTitle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865F01C Offset: 0x865F01C VA: 0x865F01C
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateAllTitle
	*/

	// RVA: -1 Offset: -1 Slot: 66
	public virtual void RefreshUISkinChange() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865F06C Offset: 0x865F06C VA: 0x865F06C
	|-UIHUDTeamBattleScoreBoardController<object>.RefreshUISkinChange
	*/

	// RVA: -1 Offset: -1 Slot: 67
	public virtual void UpdateLeftTitle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865F330 Offset: 0x865F330 VA: 0x865F330
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateLeftTitle
	*/

	// RVA: -1 Offset: -1 Slot: 68
	public virtual void UpdateRightTitle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865F504 Offset: 0x865F504 VA: 0x865F504
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateRightTitle
	*/

	// RVA: -1 Offset: -1
	protected void UpdateInfoTitle(UILabel infoTxt, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865F6D8 Offset: 0x865F6D8 VA: 0x865F6D8
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateInfoTitle
	*/

	// RVA: -1 Offset: -1
	public void UpdateTeamInfo(Player player, bool isUpdateLeft) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865F92C Offset: 0x865F92C VA: 0x865F92C
	|-UIHUDTeamBattleScoreBoardController<object>.UpdateTeamInfo
	*/

	// RVA: -1 Offset: -1
	private void OnFactionIDChanged(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865FBA8 Offset: 0x865FBA8 VA: 0x865FBA8
	|-UIHUDTeamBattleScoreBoardController<object>.OnFactionIDChanged
	*/

	// RVA: -1 Offset: -1 Slot: 69
	protected virtual void OnKillCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x865FFA0 Offset: 0x865FFA0 VA: 0x865FFA0
	|-UIHUDTeamBattleScoreBoardController<object>.OnKillCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 70
	protected virtual void OnDeadCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866005C Offset: 0x866005C VA: 0x866005C
	|-UIHUDTeamBattleScoreBoardController<object>.OnDeadCountChanged
	*/

	// RVA: -1 Offset: -1
	protected void OnAssistCountChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660118 Offset: 0x8660118 VA: 0x8660118
	|-UIHUDTeamBattleScoreBoardController<object>.OnAssistCountChanged
	*/

	// RVA: -1 Offset: -1 Slot: 71
	protected virtual void OnTotalDamageChanged(uint playerID, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86601D4 Offset: 0x86601D4 VA: 0x86601D4
	|-UIHUDTeamBattleScoreBoardController<object>.OnTotalDamageChanged
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemDataByPlayerID(HMGPJFPFGNN playerId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660290 Offset: 0x8660290 VA: 0x8660290
	|-UIHUDTeamBattleScoreBoardController<object>.RefreshItemDataByPlayerID
	*/

	// RVA: -1 Offset: -1
	protected void RefreshItemData(HMGPJFPFGNN playerId, int index, string msg) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866042C Offset: 0x866042C VA: 0x866042C
	|-UIHUDTeamBattleScoreBoardController<object>.RefreshItemData
	*/

	// RVA: -1 Offset: -1 Slot: 36
	protected override void OnVisibilityChanged() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86604D4 Offset: 0x86604D4 VA: 0x86604D4
	|-UIHUDTeamBattleScoreBoardController<object>.OnVisibilityChanged
	*/

	// RVA: -1 Offset: -1
	private void OnBattleLevelPlayerLevelChanged(uint playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660818 Offset: 0x8660818 VA: 0x8660818
	|-UIHUDTeamBattleScoreBoardController<object>.OnBattleLevelPlayerLevelChanged
	*/

	// RVA: -1 Offset: -1
	private void OnSFRoleplayRefreshIcon(uint playerID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86609D8 Offset: 0x86609D8 VA: 0x86609D8
	|-UIHUDTeamBattleScoreBoardController<object>.OnSFRoleplayRefreshIcon
	*/

	// RVA: -1 Offset: -1
	private void OnShowDetailTips(GEvent data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660AFC Offset: 0x8660AFC VA: 0x8660AFC
	|-UIHUDTeamBattleScoreBoardController<object>.OnShowDetailTips
	*/

	// RVA: -1 Offset: -1
	private void HideDetailTips() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660D30 Offset: 0x8660D30 VA: 0x8660D30
	|-UIHUDTeamBattleScoreBoardController<object>.HideDetailTips
	*/

	// RVA: -1 Offset: -1
	private void OnIngameAddFriendConfirmed(ulong accountId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660DF8 Offset: 0x8660DF8 VA: 0x8660DF8
	|-UIHUDTeamBattleScoreBoardController<object>.OnIngameAddFriendConfirmed
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8660E38 Offset: 0x8660E38 VA: 0x8660E38
	|-UIHUDTeamBattleScoreBoardController<object>..ctor
	*/
}

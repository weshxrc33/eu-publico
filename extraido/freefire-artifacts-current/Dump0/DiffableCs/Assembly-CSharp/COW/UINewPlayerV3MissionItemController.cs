// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3MissionItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 18116
{

	// Fields
	private NewPlayerMissionData m_MissionData; // 0xC8
	private NewPlayerSevenDaysData m_NormalMissionDesc; // 0xD0
	private UINewPlayerV3MissionItemView m_View; // 0xD8
	private EActivity.State m_MissionStatus; // 0xE0
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xE8
	private UIModelNewPlayerUpGrades m_ModelNewPlayerUpGrades; // 0xF0
	private ENewbieGuideType m_GotoGuideId; // 0xF8
	private UIStandardItemMiniController m_Reward; // 0x100
	private UIStandardItemMiniController m_RewardLimit; // 0x108
	private int m_DefaultMissonDescWidth; // 0x110
	private bool m_IsLocked; // 0x114

	// Methods

	// RVA: 0x2642820 Offset: 0x2642820 VA: 0x2642820
	public static ResourceID GetResourceID() { }

	// RVA: 0x26428CC Offset: 0x26428CC VA: 0x26428CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2642C04 Offset: 0x2642C04 VA: 0x2642C04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2642C84 Offset: 0x2642C84 VA: 0x2642C84 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2642CE8 Offset: 0x2642CE8 VA: 0x2642CE8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2642D4C Offset: 0x2642D4C VA: 0x2642D4C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2642F5C Offset: 0x2642F5C VA: 0x2642F5C
	private void RefreshMissionView() { }

	// RVA: 0x2643088 Offset: 0x2643088 VA: 0x2643088
	private void RefreshBigRewardView() { }

	// RVA: 0x264331C Offset: 0x264331C VA: 0x264331C
	private void RefreshNormalMissionView() { }

	// RVA: 0x2644380 Offset: 0x2644380 VA: 0x2644380
	private void RefreshNormalMissionText(NewPlayerSevenDaysData missionDesc) { }

	// RVA: 0x26435D8 Offset: 0x26435D8 VA: 0x26435D8
	private void ProcessMissionState(ActivityInfo missionInfo) { }

	// RVA: 0x2643688 Offset: 0x2643688 VA: 0x2643688
	private void RefreshDailyBigRewardProgressTips() { }

	// RVA: 0x26445A0 Offset: 0x26445A0 VA: 0x26445A0
	private void RefreshNormalMissionProgressTips(ActivityInfo missionInfo, NewPlayerSevenDaysData missionDesc) { }

	// RVA: 0x26447B8 Offset: 0x26447B8 VA: 0x26447B8
	private void RefreshButtonView() { }

	// RVA: 0x2643B58 Offset: 0x2643B58 VA: 0x2643B58
	private void RefreshBigRewardButtonView() { }

	// RVA: 0x2643D6C Offset: 0x2643D6C VA: 0x2643D6C
	private void RefreshAward(AwardDesc award, bool isLimit, bool isBigMission) { }

	// RVA: 0x26449E8 Offset: 0x26449E8 VA: 0x26449E8
	private void RefreshLogo(bool isBigMission, bool bShowLogo) { }

	// RVA: 0x2644C10 Offset: 0x2644C10 VA: 0x2644C10
	private void NormalMissionButtonClick() { }

	// RVA: 0x2645504 Offset: 0x2645504 VA: 0x2645504
	private void DailyBigRewardButtonClick() { }

	// RVA: 0x264575C Offset: 0x264575C VA: 0x264575C
	private void CheckGoToTrainIsland() { }

	// RVA: 0x2645A1C Offset: 0x2645A1C VA: 0x2645A1C
	private void CheckGoToRankGame(ENewbieGuideType ranktype) { }

	// RVA: 0x2645254 Offset: 0x2645254 VA: 0x2645254
	private void CheckGoToMatchState(object[] args) { }

	// RVA: 0x2645EEC Offset: 0x2645EEC VA: 0x2645EEC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2645F78 Offset: 0x2645F78 VA: 0x2645F78 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2646044 Offset: 0x2646044 VA: 0x2646044
	public void .ctor() { }

	// RVA: 0x2646054 Offset: 0x2646054 VA: 0x2646054
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x264605C Offset: 0x264605C VA: 0x264605C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2646064 Offset: 0x2646064 VA: 0x2646064
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x264606C Offset: 0x264606C VA: 0x264606C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

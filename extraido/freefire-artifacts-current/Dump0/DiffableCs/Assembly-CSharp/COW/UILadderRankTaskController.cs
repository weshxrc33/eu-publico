// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderRankTaskController : UIPreviewBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22439
{

	// Fields
	private UILadderRankTaskView m_View; // 0xC8
	private UIModelPeriodicLadderMatch m_UIModelPeriodicLadderMatch; // 0xD0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xD8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xE0
	private UIModelHippoCrisisLadderMatch m_ModelHippoCrisisLadderMatch; // 0xE8
	private UIModelProfile m_ModelProfile; // 0xF0
	private ELadderRankTaskSubTab m_CurSubTab; // 0xF8
	private ELadderRankTaskSubTab m_CurPreviewRankTab; // 0xFC
	private UICountDownController m_CDController; // 0x100
	private UILadderMatchSeasonSwitchController m_SeasonSwtichCtrl; // 0x108
	private UILadderMatchSeasonSwitch_2027Controller m_SeasonSwtich2027Ctrl; // 0x110
	private List<uint> m_BRCanClaimStages; // 0x118
	private List<uint> m_CSCanClaimStages; // 0x120
	private List<WinRewardData> m_BRWinRewardDataList; // 0x128
	private List<WinRewardData> m_CSWinRewardDataList; // 0x130
	private List<UILadderWinRewardItemController> m_WinRewardItems; // 0x138
	private bool m_NeedForceRefeshPreview; // 0x140
	private bool m_IsBRWinPassOpen; // 0x141
	private bool m_IsCSWinPassOpen; // 0x142
	private ERanking.WinPassType m_BRWinPassType; // 0x144
	private ERanking.WinPassType m_CSWinPassType; // 0x148
	private bool m_IsRankMatchUnlock; // 0x14C
	private int m_FirstCupUIFXLevel; // 0x150
	private int m_SecondCupUIFXLevel; // 0x154
	private int m_FinalCupUIFXLevel; // 0x158
	public Vector2 RankRewardSize; // 0x15C
	public Vector2 KickOffSize; // 0x164
	public UITable2.Margin PreviewRewardMargin; // 0x170
	public UITable2.Margin KickOffMargin; // 0x178
	private UITable2.Item m_CurPrevScrollKickOffItem; // 0x180
	private UILadderKickOffRewardItemController m_KickOffCtrl; // 0x188
	private string m_TitleTipsDesc; // 0x190
	private int m_BRWinPassOpenSeasonID; // 0x198
	private int m_CSWinPassOpenSeasonID; // 0x19C
	private UICSPeakTournamentTaskRewardController m_CSPeakTournmentTaskRewardCtrl; // 0x1A0
	private UITaskController m_TaskCtrl; // 0x1A8
	private uint m_RankCallsignPreviewSourceItemId; // 0x1B0
	private Vector3 m_RankCallsignPreviewSourceWorldPos; // 0x1B4
	private GameObject m_RankCallsignPreviewTrail; // 0x1C0

	// Methods

	// RVA: 0x3AC4868 Offset: 0x3AC4868 VA: 0x3AC4868
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AC4914 Offset: 0x3AC4914 VA: 0x3AC4914
	private bool IsRankYear2027Open() { }

	// RVA: 0x3AC49C8 Offset: 0x3AC49C8 VA: 0x3AC49C8
	public void ShowSubTab(UITaskController taskCtrl, ELadderRankTaskSubTab subTab) { }

	// RVA: 0x3AC5284 Offset: 0x3AC5284 VA: 0x3AC5284 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AC5D30 Offset: 0x3AC5D30 VA: 0x3AC5D30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AC5EA4 Offset: 0x3AC5EA4 VA: 0x3AC5EA4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3AC6024 Offset: 0x3AC6024 VA: 0x3AC6024 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3AC60D0 Offset: 0x3AC60D0 VA: 0x3AC60D0 Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3AC6154 Offset: 0x3AC6154 VA: 0x3AC6154
	public bool IsPreviewHiding() { }

	// RVA: 0x3AC61C0 Offset: 0x3AC61C0 VA: 0x3AC61C0
	public void RecoverPreviewByCondition() { }

	// RVA: 0x3AC625C Offset: 0x3AC625C VA: 0x3AC625C
	private void ShowPreviewItem(BaseItemInfo info) { }

	// RVA: 0x3AC64F8 Offset: 0x3AC64F8 VA: 0x3AC64F8
	private void ShowRankCallsignAwardPreview(BaseItemInfo info, EInventory.AwardType itemType, Nullable<Vector3> previewSource) { }

	// RVA: 0x3AC6C9C Offset: 0x3AC6C9C VA: 0x3AC6C9C
	public void RecordRankCallsignPreviewSource(uint itemId, Vector3 worldPos) { }

	// RVA: 0x3AC6720 Offset: 0x3AC6720 VA: 0x3AC6720
	private void PlayRankCallsignPreviewTrail(uint itemId, Vector3 startPos) { }

	// RVA: 0x3AC5D9C Offset: 0x3AC5D9C VA: 0x3AC5D9C
	private void DestroyRankCallsignPreviewTrail() { }

	// RVA: 0x3AC6D40 Offset: 0x3AC6D40 VA: 0x3AC6D40
	private void SetLadderMatchlockView(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x3AC7110 Offset: 0x3AC7110 VA: 0x3AC7110
	private void OnClickTitleTipsBtn() { }

	// RVA: 0x3AC7208 Offset: 0x3AC7208 VA: 0x3AC7208
	private void OnClickGotoRankSystemBtn() { }

	// RVA: 0x3AC4B24 Offset: 0x3AC4B24 VA: 0x3AC4B24
	private void OnSelectTab(ELadderRankTaskSubTab subTab) { }

	// RVA: 0x3ACB13C Offset: 0x3ACB13C VA: 0x3ACB13C
	private void OnSeasonStateChanged() { }

	// RVA: 0x3AC7C74 Offset: 0x3AC7C74 VA: 0x3AC7C74
	private void SetWinPassTitleByType(ERanking.WinPassType winPassType, JAOINJHFCPM matchMode) { }

	// RVA: 0x3AC8EF8 Offset: 0x3AC8EF8 VA: 0x3AC8EF8
	private void SetTitleLabel(string title) { }

	// RVA: 0x3AC7B40 Offset: 0x3AC7B40 VA: 0x3AC7B40
	private void ShowNormalPage(bool isWinReward) { }

	// RVA: 0x3AC7E94 Offset: 0x3AC7E94 VA: 0x3AC7E94
	private void SetBRCountDownView() { }

	// RVA: 0x3AC9030 Offset: 0x3AC9030 VA: 0x3AC9030
	private void SetCSCountDownView() { }

	// RVA: 0x3ACA5A0 Offset: 0x3ACA5A0 VA: 0x3ACA5A0
	private void SetPeriodicTitleAndCountDownView() { }

	// RVA: 0x3ACAABC Offset: 0x3ACAABC VA: 0x3ACAABC
	private void SetHippoCrisisTitleAndCountDownView() { }

	// RVA: 0x3ACB24C Offset: 0x3ACB24C VA: 0x3ACB24C
	private void ShowSeasonSwtichContainer() { }

	// RVA: 0x3AC79CC Offset: 0x3AC79CC VA: 0x3AC79CC
	private void ShowSeasonSwtichPage(JAOINJHFCPM matchmode, bool isWinPassPage = false) { }

	// RVA: 0x3ACB638 Offset: 0x3ACB638 VA: 0x3ACB638
	private void OnRankUPRewardTipsBtnClick() { }

	// RVA: 0x3AC5BFC Offset: 0x3AC5BFC VA: 0x3AC5BFC
	private void InitTable2Template() { }

	// RVA: 0x3ACB7F0 Offset: 0x3ACB7F0 VA: 0x3ACB7F0
	private void RefreshRankRewardTitle(bool isShowFirstRankTitle) { }

	// RVA: 0x3ACB894 Offset: 0x3ACB894 VA: 0x3ACB894
	private void OnPreviewRewardScrollMoving() { }

	// RVA: 0x3AC850C Offset: 0x3AC850C VA: 0x3AC850C
	private void RefreshBRPreviewRewardView(bool needRefesh = false) { }

	// RVA: 0x3ACBCC8 Offset: 0x3ACBCC8 VA: 0x3ACBCC8
	private void InjectRankCallsignAward(LadderLevelData levelData) { }

	// RVA: 0x3ACBEE8 Offset: 0x3ACBEE8 VA: 0x3ACBEE8
	private void InjectRankCallsignAwardItem(LadderLevelData levelData, uint itemId) { }

	// RVA: 0x3AC96A8 Offset: 0x3AC96A8 VA: 0x3AC96A8
	private void RefreshCSPreviewRewardView(bool needRefresh = false) { }

	// RVA: 0x3ACA09C Offset: 0x3ACA09C VA: 0x3ACA09C
	private void RefreshPeriodicPreviewRewardView(bool needRefresh = false) { }

	// RVA: 0x3ACA724 Offset: 0x3ACA724 VA: 0x3ACA724
	private void RefreshHippoCrisisPreviewRewardView(bool needRefresh = false) { }

	// RVA: 0x3ACBE10 Offset: 0x3ACBE10 VA: 0x3ACBE10
	private void BuildTable2(int displayIndex) { }

	// RVA: 0x3ACC0D0 Offset: 0x3ACC0D0 VA: 0x3ACC0D0
	private int ConsumeSelectedRankCallsignScrollIndex() { }

	// RVA: 0x3ACC1BC Offset: 0x3ACC1BC VA: 0x3ACC1BC
	private int FindPreviewRewardIndexByCallsignItem(uint itemId) { }

	// RVA: 0x3AC7858 Offset: 0x3AC7858 VA: 0x3AC7858
	private void ShowWinPassPreheatView(JAOINJHFCPM matchmode, int openSeasonID) { }

	// RVA: 0x3AC77B8 Offset: 0x3AC77B8 VA: 0x3AC77B8
	private bool CheckNeedShowBRWinPassPreheat() { }

	// RVA: 0x3AC8F90 Offset: 0x3AC8F90 VA: 0x3AC8F90
	private bool CheckNeedShowCSWinPassPreheat() { }

	// RVA: 0x3ACC468 Offset: 0x3ACC468 VA: 0x3ACC468
	private void OnWinRewardClaimBtnClick() { }

	// RVA: 0x3ACC69C Offset: 0x3ACC69C VA: 0x3ACC69C
	private void OnWinRewardGotoBtnClick() { }

	// RVA: 0x3AC8090 Offset: 0x3AC8090 VA: 0x3AC8090
	private void SetBRWinPassView() { }

	// RVA: 0x3ACD0CC Offset: 0x3ACD0CC VA: 0x3ACD0CC
	private void SetBRWinRewardBtnView() { }

	// RVA: 0x3AC922C Offset: 0x3AC922C VA: 0x3AC922C
	private void SetCSWinPassView() { }

	// RVA: 0x3ACCC60 Offset: 0x3ACCC60 VA: 0x3ACCC60
	private void SetCupUIFXByProcess(uint process) { }

	// RVA: 0x3ACD2D4 Offset: 0x3ACD2D4 VA: 0x3ACD2D4
	private void SetCSWinRewardBtnView() { }

	// RVA: 0x3ACCD30 Offset: 0x3ACCD30 VA: 0x3ACCD30
	private void RefreshWinPass(List<WinRewardData> winRewardDatas) { }

	// RVA: 0x3ACD4DC Offset: 0x3ACD4DC VA: 0x3ACD4DC
	private void ResetWinPassSelectedState(BaseItemInfo info) { }

	// RVA: 0x3ACD6DC Offset: 0x3ACD6DC VA: 0x3ACD6DC
	private void OnWinCupTipsBtnClick() { }

	// RVA: 0x3ACAC64 Offset: 0x3ACAC64 VA: 0x3ACAC64
	private void RefreshCSPeakRewardView(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x3AC7658 Offset: 0x3AC7658 VA: 0x3AC7658
	private void HideCSPeakRewardView() { }

	// RVA: 0x3ACD814 Offset: 0x3ACD814 VA: 0x3ACD814 Slot: 90
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3ACDAD0 Offset: 0x3ACDAD0 VA: 0x3ACDAD0
	private void RefreshCurrentRankCallsignProgress() { }

	// RVA: 0x3ACDC50 Offset: 0x3ACDC50 VA: 0x3ACDC50 Slot: 91
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3ACDD6C Offset: 0x3ACDD6C VA: 0x3ACDD6C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3ACDFAC Offset: 0x3ACDFAC VA: 0x3ACDFAC
	private void <OnUIInit>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x3ACDFB0 Offset: 0x3ACDFB0 VA: 0x3ACDFB0
	private UITable2.IUITable2Item <InitTable2Template>b__69_0() { }

	[CompilerGenerated]
	// RVA: 0x3ACE0F8 Offset: 0x3ACE0F8 VA: 0x3ACE0F8
	private UITable2.IUITable2Item <InitTable2Template>b__69_1() { }

	// RVA: 0x3ACE240 Offset: 0x3ACE240 VA: 0x3ACE240
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ACE248 Offset: 0x3ACE248 VA: 0x3ACE248
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3ACE250 Offset: 0x3ACE250 VA: 0x3ACE250
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

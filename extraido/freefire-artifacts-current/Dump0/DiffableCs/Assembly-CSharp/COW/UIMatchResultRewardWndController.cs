// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchResultRewardWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22733
{

	// Fields
	private const int MaxShowRewardItemCount = 5;
	private const int ScrollViewPanelExtraWidth = 26;
	private UIMatchResultRewardWndView m_View; // 0xF0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xF8
	private UIModelMatch m_ModelMatch; // 0x100
	private UIModelProfile m_ModelProfile; // 0x108
	private UIMatchResultRewardBonusIconController m_MatchResultRewardBonusIconController; // 0x110
	private UIBooyahBountyMatchResultRewardController m_BooyahBountyReward; // 0x118
	private UILimitedTimeRankResultItemController m_LimitedTimeRankResultItemCtrl; // 0x120
	private readonly List<UIStandardItemMiniController> m_MatchResultRewardItems; // 0x128
	private UIWeaponExpContentController m_WeaponExpContentController; // 0x130
	private uint m_DelayCallISkipAni; // 0x138
	private uint m_DelayCallTaskSkipAni; // 0x13C
	private bool m_CanClaimAward; // 0x140
	private ulong m_StartShowTime; // 0x148
	private const float DELAYTIMESKIPMASK = 4;
	private const float DELAYTASKTIMESKIPANI = 1.5;
	private uint m_GetBpExpAfterMatchResult; // 0x150
	private Vector2 TASK_ITEM_SIZE; // 0x154
	private float m_DefaultPanelY; // 0x15C
	private float m_ShowVFXThreshold; // 0x160
	private UIBigEventTokenMatchResultRewardController m_UIBigEventTokenMatchResultRewardController; // 0x168

	// Methods

	// RVA: 0x3C2FB74 Offset: 0x3C2FB74 VA: 0x3C2FB74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C2FC20 Offset: 0x3C2FC20 VA: 0x3C2FC20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C3095C Offset: 0x3C3095C VA: 0x3C3095C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C30AA4 Offset: 0x3C30AA4 VA: 0x3C30AA4
	private void SetVeteranLogs() { }

	// RVA: 0x3C307DC Offset: 0x3C307DC VA: 0x3C307DC
	private void InitLabel() { }

	// RVA: 0x3C30CA0 Offset: 0x3C30CA0 VA: 0x3C30CA0
	private void SetBottomLabelAndAwardsToClaim() { }

	// RVA: 0x3C30DA4 Offset: 0x3C30DA4 VA: 0x3C30DA4
	public void HackTestAddBpExp(uint bpExp) { }

	// RVA: 0x3C30E08 Offset: 0x3C30E08 VA: 0x3C30E08
	public uint GetBpExp() { }

	// RVA: 0x3C30E68 Offset: 0x3C30E68 VA: 0x3C30E68
	public void SetContent() { }

	// RVA: 0x3C32490 Offset: 0x3C32490 VA: 0x3C32490
	private void SetBaseReward() { }

	// RVA: 0x3C326E8 Offset: 0x3C326E8 VA: 0x3C326E8
	private void ShowRewardDetail(Transform parent, MatchIncome income, MatchStats stats, ulong timeStamp) { }

	// RVA: 0x3C30F1C Offset: 0x3C30F1C VA: 0x3C30F1C
	public void SetRewards() { }

	// RVA: 0x3C33124 Offset: 0x3C33124 VA: 0x3C33124
	public void AddTaskInfo(List<MatchResultTaskInfo> curShowTaskInfo, List<MatchResultTaskInfo> taskList) { }

	// RVA: 0x3C31BC4 Offset: 0x3C31BC4 VA: 0x3C31BC4
	public void SetTasks() { }

	// RVA: 0x3C3049C Offset: 0x3C3049C VA: 0x3C3049C
	private void InitRewardItemTemplate() { }

	// RVA: 0x3C35BD0 Offset: 0x3C35BD0 VA: 0x3C35BD0
	private void RefreshTable2View(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C33394 Offset: 0x3C33394 VA: 0x3C33394
	public void AddNewPlayerMissionNoProgress(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C33AB8 Offset: 0x3C33AB8 VA: 0x3C33AB8
	public void AddVeteranMissionNoProgress(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C34204 Offset: 0x3C34204 VA: 0x3C34204
	public void AddBpDailyMissionNoProgress(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C34804 Offset: 0x3C34804 VA: 0x3C34804
	public void AddBpDailyChestMissionNoProgress(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C34D54 Offset: 0x3C34D54 VA: 0x3C34D54
	public void AddBpWeeklyMissionNoProgress(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C35300 Offset: 0x3C35300 VA: 0x3C35300
	public void AddBigEventMissonNoProgress(List<MatchResultTaskInfo> curShowTaskInfo) { }

	// RVA: 0x3C35B48 Offset: 0x3C35B48 VA: 0x3C35B48
	private void CalculateAllTaskAddBpExp(List<MatchResultTaskInfo> taskInfoList) { }

	// RVA: 0x3C35EF0 Offset: 0x3C35EF0 VA: 0x3C35EF0
	private int CompareMatchresultTaskInfo(MatchResultTaskInfo a, MatchResultTaskInfo b) { }

	// RVA: 0x3C36154 Offset: 0x3C36154 VA: 0x3C36154
	private uint GetProgressOrderId(MatchResultTaskInfo info) { }

	// RVA: 0x3C36214 Offset: 0x3C36214 VA: 0x3C36214
	private uint GetTaskTypeOrderId(MatchResultTaskInfo info) { }

	// RVA: 0x3C3634C Offset: 0x3C3634C VA: 0x3C3634C
	public void ShowVFX() { }

	// RVA: 0x3C364D8 Offset: 0x3C364D8 VA: 0x3C364D8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C3666C Offset: 0x3C3666C VA: 0x3C3666C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C36774 Offset: 0x3C36774 VA: 0x3C36774
	private void StartBooyahPassPurchasedProcedure(bool success, bool isPremiumPlus) { }

	// RVA: 0x3C36A40 Offset: 0x3C36A40 VA: 0x3C36A40
	private void Update() { }

	// RVA: 0x3C36A9C Offset: 0x3C36A9C VA: 0x3C36A9C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C36BD8 Offset: 0x3C36BD8 VA: 0x3C36BD8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C36C64 Offset: 0x3C36C64 VA: 0x3C36C64 Slot: 59
	public override int GlassDelay() { }

	// RVA: 0x3C36CC0 Offset: 0x3C36CC0 VA: 0x3C36CC0
	private void CloseWnd() { }

	// RVA: 0x3C36D24 Offset: 0x3C36D24 VA: 0x3C36D24
	private void OnSkipMaskClick() { }

	// RVA: 0x3C36EBC Offset: 0x3C36EBC VA: 0x3C36EBC
	private void OnClanActivenessBtnClick() { }

	// RVA: 0x3C30900 Offset: 0x3C30900 VA: 0x3C30900
	private bool ShowBigEventRewardTrans() { }

	// RVA: 0x3C32868 Offset: 0x3C32868 VA: 0x3C32868
	private void RefreshBooyahBountyMatchResultReward() { }

	// RVA: 0x3C32BD0 Offset: 0x3C32BD0 VA: 0x3C32BD0
	private void RefreshBigEventTakenGetReward() { }

	// RVA: 0x3C32E40 Offset: 0x3C32E40 VA: 0x3C32E40
	private void RefreshLimitedTimeRankResult() { }

	// RVA: 0x3C371F0 Offset: 0x3C371F0 VA: 0x3C371F0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3C37290 Offset: 0x3C37290 VA: 0x3C37290
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C37330 Offset: 0x3C37330 VA: 0x3C37330
	private void <OnUIInit>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x3C373B0 Offset: 0x3C373B0 VA: 0x3C373B0
	private void <SetTasks>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x3C37430 Offset: 0x3C37430 VA: 0x3C37430
	private UITable2.IUITable2Item <InitRewardItemTemplate>b__36_1() { }

	[CompilerGenerated]
	// RVA: 0x3C374E4 Offset: 0x3C374E4 VA: 0x3C374E4
	private UITable2.IUITable2Item <InitRewardItemTemplate>b__36_0() { }

	// RVA: 0x3C37598 Offset: 0x3C37598 VA: 0x3C37598
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C375A0 Offset: 0x3C375A0 VA: 0x3C375A0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C375A8 Offset: 0x3C375A8 VA: 0x3C375A8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3C375B0 Offset: 0x3C375B0 VA: 0x3C375B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3C375B8 Offset: 0x3C375B8 VA: 0x3C375B8
	public int <>iFixBaseProxy_GlassDelay() { }

	// RVA: 0x3C375C0 Offset: 0x3C375C0 VA: 0x3C375C0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMatchResultState // TypeDefIndex: 22725
{

	// Fields
	public int value__; // 0x0
	public const UIMatchResultRewardWndController.EMatchResultState None = 0;
	public const UIMatchResultRewardWndController.EMatchResultState Reward = 1;
	public const UIMatchResultRewardWndController.EMatchResultState Challenge = 2;
	public const UIMatchResultRewardWndController.EMatchResultState Both = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22726
{

	// Fields
	public static readonly UIMatchResultRewardWndController.<>c <>9; // 0x0
	public static Predicate<MatchResultTaskInfo> <>9__41_0; // 0x8

	// Methods

	// RVA: 0x3C375C8 Offset: 0x3C375C8 VA: 0x3C375C8
	private static void .cctor() { }

	// RVA: 0x3C3762C Offset: 0x3C3762C VA: 0x3C3762C
	public void .ctor() { }

	// RVA: 0x3C37634 Offset: 0x3C37634 VA: 0x3C37634
	internal bool <AddBpDailyChestMissionNoProgress>b__41_0(MatchResultTaskInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 22727
{

	// Fields
	public ActivityInfo item; // 0x10

	// Methods

	// RVA: 0x3C35DC0 Offset: 0x3C35DC0 VA: 0x3C35DC0
	public void .ctor() { }

	// RVA: 0x3C37664 Offset: 0x3C37664 VA: 0x3C37664
	internal bool <AddNewPlayerMissionNoProgress>b__0(MatchResultTaskInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 22728
{

	// Fields
	public ClientVeteranTaskDesc item; // 0x10

	// Methods

	// RVA: 0x3C35E08 Offset: 0x3C35E08 VA: 0x3C35E08
	public void .ctor() { }

	// RVA: 0x3C376AC Offset: 0x3C376AC VA: 0x3C376AC
	internal bool <AddVeteranMissionNoProgress>b__0(MatchResultTaskInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 22729
{

	// Fields
	public EPChallengeInfo info; // 0x10

	// Methods

	// RVA: 0x3C35E50 Offset: 0x3C35E50 VA: 0x3C35E50
	public void .ctor() { }

	// RVA: 0x3C376F4 Offset: 0x3C376F4 VA: 0x3C376F4
	internal bool <AddBpDailyMissionNoProgress>b__0(MatchResultTaskInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 22730
{

	// Fields
	public EPWeeklyQuestInfo info; // 0x10

	// Methods

	// RVA: 0x3C35E58 Offset: 0x3C35E58 VA: 0x3C35E58
	public void .ctor() { }

	// RVA: 0x3C37754 Offset: 0x3C37754 VA: 0x3C37754
	internal bool <AddBpWeeklyMissionNoProgress>b__0(MatchResultTaskInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 22731
{

	// Fields
	public KeyValuePair<uint, ClientActivityDesc> item; // 0x10

	// Methods

	// RVA: 0x3C35EA0 Offset: 0x3C35EA0 VA: 0x3C35EA0
	public void .ctor() { }

	// RVA: 0x3C377AC Offset: 0x3C377AC VA: 0x3C377AC
	internal bool <AddBigEventMissonNoProgress>b__0(MatchResultTaskInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_1 // TypeDefIndex: 22732
{

	// Fields
	public KeyValuePair<uint, ClientActivityDesc> item; // 0x10

	// Methods

	// RVA: 0x3C35EE8 Offset: 0x3C35EE8 VA: 0x3C35EE8
	public void .ctor() { }

	// RVA: 0x3C37834 Offset: 0x3C37834 VA: 0x3C37834
	internal bool <AddBigEventMissonNoProgress>b__1(MatchResultTaskInfo o) { }
}

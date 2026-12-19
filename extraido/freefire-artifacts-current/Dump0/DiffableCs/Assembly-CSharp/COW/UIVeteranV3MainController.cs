// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVeteranV3MainController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23979
{

	// Fields
	private uint m_pro; // 0x14C
	private UIVeteranV3MainView m_View; // 0x150
	private UIModelVeteran m_ModelVeteran; // 0x158
	private ulong m_AccoutntID; // 0x160
	private int m_AwardCurIndex; // 0x168
	private bool m_IsDailyRewardClaimBtnClicked; // 0x16C
	private Coroutine m_ProgressCoroutine; // 0x170
	private Coroutine m_MissionToProgressCoroutine; // 0x178
	private uint m_DailyRewardDelayCall; // 0x180
	private uint m_DelayCallClose; // 0x184
	private uint m_DelayCallHidePreview; // 0x188
	private UIVeteranV3AwardItemController m_DailyRewardCtrl; // 0x190
	private List<Transform> m_ListProgressAwardItemPos; // 0x198
	private List<Transform> m_ListMissionItemPos; // 0x1A0
	private readonly List<UIVeteranV3ProgressItemController> m_ProgressAwardCtrlList; // 0x1A8
	private readonly List<UIVeteranV3DailyMissionItemController> m_MissionItemCtrlList; // 0x1B0
	private UIVeteranV3AllTaskDoneController m_UIVeteranV3IAPAllTaskDoneController; // 0x1B8
	private UIVeteranV3DiscountStoreController m_UIVeteranV3DiscountStoreController; // 0x1C0
	private GameObject m_ProgressLineVFX; // 0x1C8
	private GameObject m_AdvancedProgressLineVFX; // 0x1D0
	private GameObject m_ProgressShiningVFX; // 0x1D8
	private GameObject m_TaskTrailVFX; // 0x1E0
	private GameObject m_PrivilegeIconVFX; // 0x1E8
	private Coroutine m_DelayRefreshView; // 0x1F0
	private bool m_IsUICtrlInit; // 0x1F8
	private readonly Vector3[] MISSION_TO_PROGRESS_TRAIL_POS_FROM_ARRAY; // 0x200
	private readonly Vector3 MISSION_TO_PROGRESS_TRAIL_POS_TO; // 0x208
	private const string VETERAN_PLAYERPREFS_PRIVILEGE = "VeteranPrivilege_{0}";
	private const string VETERAN_PLAYERPREFS_PRIVILEGE_BIGEVENT = "VeteranPrivilegeBigEvent_{0}";
	private const uint MISSION_REWARD_NUM = 3;
	private const uint MAX_PROGRESS_RAWARD_NUM = 4;
	private const uint NORMAL_PROGRESS_RAWARD_NUM = 4;
	private const int DAILY_RAWARD_PREVIEW_INDEX = -1;
	private const float PROGRESS_UP_DURATION = 1;
	private const float HIDEPREVIEW_DURATION = 0.1;
	private const float TASKTRAIL_DURATION = 0.43;

	// Methods

	// RVA: 0x420D694 Offset: 0x420D694 VA: 0x420D694
	public static ResourceID GetResourceID() { }

	// RVA: 0x420D740 Offset: 0x420D740 VA: 0x420D740 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x420E01C Offset: 0x420E01C VA: 0x420E01C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x420E080 Offset: 0x420E080 VA: 0x420E080 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x420E39C Offset: 0x420E39C VA: 0x420E39C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x420E4E0 Offset: 0x420E4E0 VA: 0x420E4E0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x420E664 Offset: 0x420E664 VA: 0x420E664
	private void OnPrivilegeClick() { }

	// RVA: 0x420E9B4 Offset: 0x420E9B4 VA: 0x420E9B4
	private void OnDailyRewardDetailInfoClick() { }

	// RVA: 0x420EB88 Offset: 0x420EB88 VA: 0x420EB88
	private void OnRuleBtnClick() { }

	// RVA: 0x420EE74 Offset: 0x420EE74 VA: 0x420EE74
	private void OnVeteranQuestionClick() { }

	// RVA: 0x420F034 Offset: 0x420F034 VA: 0x420F034
	public static UISecondConfirmSmallContoller ShowSurveyPopup(VeteranSurvey survey) { }

	// RVA: 0x420F374 Offset: 0x420F374 VA: 0x420F374
	private void OnDailyRewardClaimed(RewardWndCfg cfg) { }

	// RVA: 0x420FA24 Offset: 0x420FA24 VA: 0x420FA24
	private void DailyRewardClickCallBack() { }

	// RVA: 0x420DECC Offset: 0x420DECC VA: 0x420DECC
	private void HideUI() { }

	// RVA: 0x420FA84 Offset: 0x420FA84 VA: 0x420FA84
	private void ShowUI() { }

	// RVA: 0x420DC94 Offset: 0x420DC94 VA: 0x420DC94
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x420FD34 Offset: 0x420FD34 VA: 0x420FD34
	private void PrepareCtrl() { }

	// RVA: 0x420E5B8 Offset: 0x420E5B8 VA: 0x420E5B8
	private void RefreshView() { }

	// RVA: 0x420EEF4 Offset: 0x420EEF4 VA: 0x420EEF4
	private void RefreshSurveyEntry() { }

	[IteratorStateMachine]
	// RVA: 0x4210964 Offset: 0x4210964 VA: 0x4210964
	private IEnumerator DelayRefreshView() { }

	// RVA: 0x4210A40 Offset: 0x4210A40 VA: 0x4210A40
	private void AutoOpenDailyRewardPopWnd() { }

	// RVA: 0x4210CD4 Offset: 0x4210CD4 VA: 0x4210CD4
	private void RefreshCountTime() { }

	// RVA: 0x4210E04 Offset: 0x4210E04 VA: 0x4210E04
	private void RefreshBubble() { }

	// RVA: 0x420F4F4 Offset: 0x420F4F4 VA: 0x420F4F4
	private void RefreshDailyReward(bool isPlayAni = false) { }

	[IteratorStateMachine]
	// RVA: 0x420F42C Offset: 0x420F42C VA: 0x420F42C
	private IEnumerator ShowNextDayTipsBubble(float delayTime) { }

	// RVA: 0x4211400 Offset: 0x4211400 VA: 0x4211400
	private void RefreshProgressCon() { }

	// RVA: 0x4211468 Offset: 0x4211468 VA: 0x4211468
	private void RefreshActivenessValue() { }

	// RVA: 0x4211544 Offset: 0x4211544 VA: 0x4211544
	private void RefreshProgressAward() { }

	// RVA: 0x42118C4 Offset: 0x42118C4 VA: 0x42118C4
	private void RefreshMissionReward() { }

	// RVA: 0x4211F74 Offset: 0x4211F74 VA: 0x4211F74
	private void RefreshRewardItemSelectState(int index) { }

	// RVA: 0x42122B0 Offset: 0x42122B0 VA: 0x42122B0
	private void RefreshSpecialAwardPurchaseBtnState() { }

	// RVA: 0x420FC2C Offset: 0x420FC2C VA: 0x420FC2C
	private void HidePaidBattlePass() { }

	// RVA: 0x4212310 Offset: 0x4212310 VA: 0x4212310
	private void RefreshVeteransDiscountStore() { }

	// RVA: 0x420FBA4 Offset: 0x420FBA4 VA: 0x420FBA4
	private void SetGameObjectActive(VFXCreateHelper go, bool isActive) { }

	// RVA: 0x420DA94 Offset: 0x420DA94 VA: 0x420DA94
	private void AddEventDelegate() { }

	// RVA: 0x421129C Offset: 0x421129C VA: 0x421129C
	private void SetDailyRewardCheckInBtnState(bool isTodayClaimed, bool isAllClaim) { }

	// RVA: 0x42125B0 Offset: 0x42125B0 VA: 0x42125B0
	private void SetPreviewItem() { }

	// RVA: 0x4212704 Offset: 0x4212704 VA: 0x4212704
	private void SetLineState(int index) { }

	// RVA: 0x42127C8 Offset: 0x42127C8 VA: 0x42127C8
	private void SetLineVfxState(ref GameObject showGameObject, Transform showTransform, ref GameObject hideGameObject) { }

	// RVA: 0x420E0E8 Offset: 0x420E0E8 VA: 0x420E0E8
	private void OnClose() { }

	// RVA: 0x4212A10 Offset: 0x4212A10 VA: 0x4212A10
	private void CloseNavigation() { }

	// RVA: 0x4212ACC Offset: 0x4212ACC VA: 0x4212ACC
	public void NotifyProgressItemSelected(int levelID) { }

	// RVA: 0x4212B50 Offset: 0x4212B50 VA: 0x4212B50
	private void OnTaskRewardClaimed(UiGetAwardWindowClosedContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x4212CA0 Offset: 0x4212CA0 VA: 0x4212CA0
	private IEnumerator PlayMissionToProgressAnimation(int index, uint incrementActiveness) { }

	// RVA: 0x4212D9C Offset: 0x4212D9C VA: 0x4212D9C
	private void PlayProgressShiningVFX(uint incrementActiveness) { }

	[IteratorStateMachine]
	// RVA: 0x4212FE0 Offset: 0x4212FE0 VA: 0x4212FE0
	private IEnumerator PlayProgressUpAnimation(uint oldActiveness, uint curActiveness, float duration) { }

	// RVA: 0x42130F4 Offset: 0x42130F4 VA: 0x42130F4 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x4213154 Offset: 0x4213154 VA: 0x4213154 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x42131BC Offset: 0x42131BC VA: 0x42131BC Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x4213218 Offset: 0x4213218 VA: 0x4213218 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x42133E0 Offset: 0x42133E0 VA: 0x42133E0 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x421346C Offset: 0x421346C VA: 0x421346C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x42135F0 Offset: 0x42135F0 VA: 0x42135F0
	private void <RefreshMissionReward>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x4213688 Offset: 0x4213688 VA: 0x4213688
	private void <OnClose>b__75_0() { }

	// RVA: 0x4213698 Offset: 0x4213698 VA: 0x4213698
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42136A0 Offset: 0x42136A0 VA: 0x42136A0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x42136A8 Offset: 0x42136A8 VA: 0x42136A8
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x42136B0 Offset: 0x42136B0 VA: 0x42136B0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x42136B8 Offset: 0x42136B8 VA: 0x42136B8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x42136C0 Offset: 0x42136C0 VA: 0x42136C0
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 23973
{

	// Fields
	public VeteranSurvey survey; // 0x10

	// Methods

	// RVA: 0x420F36C Offset: 0x420F36C VA: 0x420F36C
	public void .ctor() { }

	// RVA: 0x42136C8 Offset: 0x42136C8 VA: 0x42136C8
	internal void <ShowSurveyPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 23974
{

	// Fields
	public UIVeteranV3MainController <>4__this; // 0x10
	public BaseItemInfo info; // 0x18

	// Methods

	// RVA: 0x4211294 Offset: 0x4211294 VA: 0x4211294
	public void .ctor() { }

	// RVA: 0x42137C0 Offset: 0x42137C0 VA: 0x42137C0
	internal void <RefreshDailyReward>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshView>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23975
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVeteranV3MainController <>4__this; // 0x20
	private int <selectedRewardIndex>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4210A14 Offset: 0x4210A14 VA: 0x4210A14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x42139AC Offset: 0x42139AC VA: 0x42139AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x42139B0 Offset: 0x42139B0 VA: 0x42139B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4213CDC Offset: 0x4213CDC VA: 0x4213CDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4213CE4 Offset: 0x4213CE4 VA: 0x4213CE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4213D24 Offset: 0x4213D24 VA: 0x4213D24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayMissionToProgressAnimation>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23976
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVeteranV3MainController <>4__this; // 0x20
	public int index; // 0x28
	public uint incrementActiveness; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4212D70 Offset: 0x4212D70 VA: 0x4212D70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4213D2C Offset: 0x4213D2C VA: 0x4213D2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4213D30 Offset: 0x4213D30 VA: 0x4213D30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4213FE8 Offset: 0x4213FE8 VA: 0x4213FE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4213FF0 Offset: 0x4213FF0 VA: 0x4213FF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4214030 Offset: 0x4214030 VA: 0x4214030 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressUpAnimation>d__81 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23977
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float duration; // 0x20
	public uint oldActiveness; // 0x24
	public uint curActiveness; // 0x28
	public UIVeteranV3MainController <>4__this; // 0x30
	private float <lerpValue>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x42130C8 Offset: 0x42130C8 VA: 0x42130C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4214038 Offset: 0x4214038 VA: 0x4214038 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x421403C Offset: 0x421403C VA: 0x421403C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4214200 Offset: 0x4214200 VA: 0x4214200 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4214208 Offset: 0x4214208 VA: 0x4214208 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4214248 Offset: 0x4214248 VA: 0x4214248 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNextDayTipsBubble>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23978
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVeteranV3MainController <>4__this; // 0x20
	public float delayTime; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x42113D4 Offset: 0x42113D4 VA: 0x42113D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4214250 Offset: 0x4214250 VA: 0x4214250 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4214254 Offset: 0x4214254 VA: 0x4214254 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4214394 Offset: 0x4214394 VA: 0x4214394 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x421439C Offset: 0x421439C VA: 0x421439C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x42143DC Offset: 0x42143DC VA: 0x42143DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

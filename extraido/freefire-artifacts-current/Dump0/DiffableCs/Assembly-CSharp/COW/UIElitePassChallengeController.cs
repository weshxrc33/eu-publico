// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIElitePassChallengeController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20427
{

	// Fields
	private UIElitePassChallengeView m_View; // 0xB0
	private UIModelBooyahPass m_BPModel; // 0xB8
	private UIModelMall m_ModelMall; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xD0
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xD8
	private UIGuideTipsController m_GuideTipsCtrl; // 0xE0
	private UICountDownController m_CDController; // 0xE8
	private bool m_NeedForceUpdateTab; // 0xF0
	private List<BaseItemInfo> m_DailyProcessReward; // 0xF8
	private UIStandardItemMiniController m_FPDailyRewardItem; // 0x100
	private UIStandardItemMAXDController m_PPDailyRewardItem; // 0x108
	private EEPTaskTab m_CurrentTab; // 0x110
	private Coroutine m_BPClaimChallengeAwardCoroutine; // 0x118
	private BaseItemInfo m_RealPreviewInfo; // 0x120
	private bool m_PlayAnim; // 0x128
	private Vector3 m_ScrollViewOriginPos; // 0x12C
	private Vector3 m_Table2OriginPos; // 0x138
	private Vector3 m_ImportantLabelPos; // 0x144
	private float m_TaskScrollviewHeightOri; // 0x150
	private const float PPDAILY_SCROLLVIEW_OFFSET = 67;
	private const float TASK_SCROLLVIEW_WIDTH = 660;
	private const float TASK_SCROLLVIEW_HEIGHT_DES = 460;
	private const float BP_FLY_VFX_TIME = 0.667;
	private const float BP_LEVEL_UP_TIME = 1.2;
	private const float BP_EXP_PORGRESS_INCRE_TIME = 0.5;
	public Vector2 ElitePassTaskSize; // 0x154
	public UITable2.Margin ElitePassTaskMargin; // 0x160
	private uint m_NewbieGuideDelayCall; // 0x168
	private ulong m_DailyProcessEndTime; // 0x170
	private UITaskController m_ParentCtrl; // 0x178
	private bool m_NotSetMaxRewardPreview; // 0x180
	private uint m_DailyProcessNeedChallengeNum; // 0x184

	// Properties
	public bool PlayAnim { get; }

	// Methods

	// RVA: 0x3081794 Offset: 0x3081794 VA: 0x3081794
	public bool get_PlayAnim() { }

	// RVA: 0x30817F4 Offset: 0x30817F4 VA: 0x30817F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x30818A0 Offset: 0x30818A0 VA: 0x30818A0
	private bool IsWeeklyTaskTab(EEPTaskTab tab) { }

	// RVA: 0x3081910 Offset: 0x3081910 VA: 0x3081910
	private bool IsValidTab(EEPTaskTab tab) { }

	// RVA: 0x30819CC Offset: 0x30819CC VA: 0x30819CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3082B04 Offset: 0x3082B04 VA: 0x3082B04 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x3082C38 Offset: 0x3082C38 VA: 0x3082C38 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3084540 Offset: 0x3084540 VA: 0x3084540 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3082718 Offset: 0x3082718 VA: 0x3082718
	private void GetMaxRewardProgressPos() { }

	// RVA: 0x308254C Offset: 0x308254C VA: 0x308254C
	private void InitState() { }

	// RVA: 0x30827A4 Offset: 0x30827A4 VA: 0x30827A4
	private void InitLabel() { }

	// RVA: 0x30845D4 Offset: 0x30845D4 VA: 0x30845D4
	private void SetBackFlowNode() { }

	// RVA: 0x30847B0 Offset: 0x30847B0 VA: 0x30847B0
	private void SetTaskRefreshLabel() { }

	// RVA: 0x3084A34 Offset: 0x3084A34 VA: 0x3084A34
	private void SetBooyahPassCon() { }

	// RVA: 0x3084C34 Offset: 0x3084C34 VA: 0x3084C34
	private void SetBpProgressCon() { }

	// RVA: 0x3084394 Offset: 0x3084394 VA: 0x3084394
	private void RefreshBooyahPassCon() { }

	// RVA: 0x3084DB0 Offset: 0x3084DB0 VA: 0x3084DB0
	private void SetTreasureBoxView() { }

	// RVA: 0x3085B2C Offset: 0x3085B2C VA: 0x3085B2C
	private void SetBpDailyChestView() { }

	// RVA: 0x3086DB4 Offset: 0x3086DB4 VA: 0x3086DB4
	private void SetDailyProcessRewardView() { }

	// RVA: 0x3086EAC Offset: 0x3086EAC VA: 0x3086EAC
	private void SetBPBigRewardClaimState() { }

	// RVA: 0x30870C8 Offset: 0x30870C8 VA: 0x30870C8
	private void SetBPBigRewardProgressPos(uint id) { }

	// RVA: 0x3086F94 Offset: 0x3086F94 VA: 0x3086F94
	private void SetBigRewardViewBP() { }

	// RVA: 0x3087234 Offset: 0x3087234 VA: 0x3087234
	private void SetBigRewardNormalViewBP(BooyahPassBaseItemData previewBigRewardItemData) { }

	// RVA: 0x308770C Offset: 0x308770C VA: 0x308770C
	private void SetBigRewardPrivilegeViewBp(BooyahPassBaseItemData previewBigRewardItemData) { }

	// RVA: 0x30829D0 Offset: 0x30829D0 VA: 0x30829D0
	private void InitTable2Template() { }

	// RVA: 0x3087AF8 Offset: 0x3087AF8 VA: 0x3087AF8
	public void RefreshDailyTaskView() { }

	// RVA: 0x3087B84 Offset: 0x3087B84 VA: 0x3087B84
	public void ShowTab(EEPTaskTab tab) { }

	// RVA: 0x3087C48 Offset: 0x3087C48 VA: 0x3087C48
	public void ResetCurrentTab() { }

	// RVA: 0x3082F44 Offset: 0x3082F44 VA: 0x3082F44
	private void RefreshCurrentTab() { }

	// RVA: 0x30885D4 Offset: 0x30885D4 VA: 0x30885D4
	private void ShowNewbieGuide() { }

	// RVA: 0x3088978 Offset: 0x3088978 VA: 0x3088978
	private void ShowTaskGuide1() { }

	// RVA: 0x3087FC4 Offset: 0x3087FC4 VA: 0x3087FC4
	private void InsertLadderMatchTaskInfo(int firstOnGoingIndex, int firstClaimedIndex) { }

	// RVA: 0x3088DD4 Offset: 0x3088DD4 VA: 0x3088DD4
	private void ShowElitePassGuide() { }

	// RVA: 0x3082E88 Offset: 0x3082E88 VA: 0x3082E88
	private void CancelNewbieGuideDelayCall() { }

	// RVA: 0x3087E54 Offset: 0x3087E54 VA: 0x3087E54
	private void SetDailyPPScrollViewPos() { }

	// RVA: 0x3087CAC Offset: 0x3087CAC VA: 0x3087CAC
	private void ResetScrollViewPos() { }

	// RVA: 0x3088E34 Offset: 0x3088E34 VA: 0x3088E34
	private int EPChallengeSortFunc(EPChallengeInfo x, EPChallengeInfo y) { }

	// RVA: 0x3086A98 Offset: 0x3086A98 VA: 0x3086A98
	public void SetNewQuaityIcon(uint id) { }

	// RVA: 0x3088FD0 Offset: 0x3088FD0 VA: 0x3088FD0
	private void RefreshTaskContent(uint week, int taskIndex, uint newChallengeID) { }

	// RVA: 0x3086E30 Offset: 0x3086E30 VA: 0x3086E30
	public void RefreshDailyRewardState() { }

	// RVA: 0x3089350 Offset: 0x3089350 VA: 0x3089350
	private void OnDailyFPRulesTipsClick() { }

	// RVA: 0x308959C Offset: 0x308959C VA: 0x308959C
	private void OnDailyPPRulesTipsClick() { }

	// RVA: 0x30897E8 Offset: 0x30897E8 VA: 0x30897E8
	private void OnGotoBPBtnClick() { }

	// RVA: 0x3089960 Offset: 0x3089960 VA: 0x3089960
	private void OnDailyHelpBtnClick() { }

	// RVA: 0x3089CEC Offset: 0x3089CEC VA: 0x3089CEC
	private void OnWeeklyHelpBtnClick() { }

	// RVA: 0x3089F9C Offset: 0x3089F9C VA: 0x3089F9C
	private void OnTreasureBoxClaimBtnClick() { }

	// RVA: 0x308A1A8 Offset: 0x308A1A8 VA: 0x308A1A8
	private void OnBPDailyChestBtnClick() { }

	// RVA: 0x308A3B4 Offset: 0x308A3B4 VA: 0x308A3B4
	private void OnClaimAllBtnClick() { }

	// RVA: 0x308A95C Offset: 0x308A95C VA: 0x308A95C
	private void OnBpBigRewardClaimBtnClick() { }

	// RVA: 0x308AB20 Offset: 0x308AB20 VA: 0x308AB20
	private void OnPrivilegeBtnClick() { }

	// RVA: 0x308AC14 Offset: 0x308AC14 VA: 0x308AC14
	private void OnBpBigRewardUnLock() { }

	// RVA: 0x308AD8C Offset: 0x308AD8C VA: 0x308AD8C
	private void OnBPBigRewardCheckBtnClick() { }

	// RVA: 0x308AFEC Offset: 0x308AFEC VA: 0x308AFEC
	private void OnEPChallengeUpdate(bool hasDailyChallengeReward) { }

	// RVA: 0x308B084 Offset: 0x308B084 VA: 0x308B084
	private void StopNewbieGuide(int value) { }

	// RVA: 0x308B184 Offset: 0x308B184 VA: 0x308B184
	private void OnBpUnlocked() { }

	// RVA: 0x308B1F8 Offset: 0x308B1F8 VA: 0x308B1F8
	private void HideBackFlow() { }

	// RVA: 0x308B278 Offset: 0x308B278 VA: 0x308B278
	public void OnBPDataReady() { }

	// RVA: 0x308B334 Offset: 0x308B334 VA: 0x308B334
	public void OnRefreshTask() { }

	// RVA: 0x308B3B0 Offset: 0x308B3B0 VA: 0x308B3B0
	private void OnBPChallengeClaimPlayUIFX(uint expIncre) { }

	// RVA: 0x30844B8 Offset: 0x30844B8 VA: 0x30844B8
	private void SetGameObjectActive(VFXCreateHelper go, bool isActive) { }

	[IteratorStateMachine]
	// RVA: 0x308B460 Offset: 0x308B460 VA: 0x308B460
	private IEnumerator PlayBPClaimChallengeAwardVFX(uint expIncre) { }

	// RVA: 0x308B52C Offset: 0x308B52C VA: 0x308B52C
	private void Update() { }

	[IteratorStateMachine]
	// RVA: 0x308B588 Offset: 0x308B588 VA: 0x308B588
	private IEnumerator PlayExpProgressUpdate(uint oldExpValue, uint newExpValue, int levelUpdateNum, float duration) { }

	[IteratorStateMachine]
	// RVA: 0x308B68C Offset: 0x308B68C VA: 0x308B68C
	private IEnumerator ExpProgressChangeAni(uint oldNum, uint newNum, float duration) { }

	// RVA: 0x30840AC Offset: 0x30840AC VA: 0x30840AC
	private void SetMaxRewardPreviewView() { }

	// RVA: 0x308B778 Offset: 0x308B778 VA: 0x308B778
	private void SetMaxRewardPreviewDisplay(bool isShow, bool isFP = false, bool isDescShow = true) { }

	// RVA: 0x3083D70 Offset: 0x3083D70 VA: 0x3083D70
	public void SetClaimAllBtnClick() { }

	// RVA: 0x308B820 Offset: 0x308B820 VA: 0x308B820 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x308BA18 Offset: 0x308BA18 VA: 0x308BA18 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x308BAA8 Offset: 0x308BAA8 VA: 0x308BAA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x308BC54 Offset: 0x308BC54 VA: 0x308BC54
	private void <OnUIInit>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x308BEEC Offset: 0x308BEEC VA: 0x308BEEC
	private UITable2.IUITable2Item <InitTable2Template>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x308C034 Offset: 0x308C034 VA: 0x308C034
	private UITable2.IUITable2Item <InitTable2Template>b__58_1() { }

	[CompilerGenerated]
	// RVA: 0x308C17C Offset: 0x308C17C VA: 0x308C17C
	private void <RefreshCurrentTab>b__62_0() { }

	[CompilerGenerated]
	// RVA: 0x308C180 Offset: 0x308C180 VA: 0x308C180
	private void <RefreshCurrentTab>b__62_1() { }

	// RVA: 0x308C1E0 Offset: 0x308C1E0 VA: 0x308C1E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x308C1E8 Offset: 0x308C1E8 VA: 0x308C1E8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x308C1F0 Offset: 0x308C1F0 VA: 0x308C1F0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x308C1F8 Offset: 0x308C1F8 VA: 0x308C1F8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20421
{

	// Fields
	public static readonly UIElitePassChallengeController.<>c <>9; // 0x0
	public static Converter<BundleShowData, BaseItemInfo> <>9__50_0; // 0x8
	public static Converter<BundleShowData, BaseItemInfo> <>9__51_0; // 0x10

	// Methods

	// RVA: 0x308C200 Offset: 0x308C200 VA: 0x308C200
	private static void .cctor() { }

	// RVA: 0x308C264 Offset: 0x308C264 VA: 0x308C264
	public void .ctor() { }

	// RVA: 0x308C26C Offset: 0x308C26C VA: 0x308C26C
	internal BaseItemInfo <SetTreasureBoxView>b__50_0(BundleShowData temp) { }

	// RVA: 0x308C2F4 Offset: 0x308C2F4 VA: 0x308C2F4
	internal BaseItemInfo <SetBpDailyChestView>b__51_0(BundleShowData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 20422
{

	// Fields
	public UITaskController taskCtrl; // 0x10

	// Methods

	// RVA: 0x308C37C Offset: 0x308C37C VA: 0x308C37C
	public void .ctor() { }

	// RVA: 0x308C384 Offset: 0x308C384 VA: 0x308C384
	internal void <ShowTaskGuide1>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 20423
{

	// Fields
	public uint newChallengeID; // 0x10

	// Methods

	// RVA: 0x308C474 Offset: 0x308C474 VA: 0x308C474
	public void .ctor() { }

	// RVA: 0x308C47C Offset: 0x308C47C VA: 0x308C47C
	internal bool <RefreshTaskContent>b__0(EPWeeklyQuestInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ExpProgressChangeAni>d__97 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20424
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint oldNum; // 0x20
	public uint newNum; // 0x24
	public float duration; // 0x28
	public UIElitePassChallengeController <>4__this; // 0x30
	private float <lerpValue>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x308C4A4 Offset: 0x308C4A4 VA: 0x308C4A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x308C4D0 Offset: 0x308C4D0 VA: 0x308C4D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x308C4D4 Offset: 0x308C4D4 VA: 0x308C4D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x308C5E4 Offset: 0x308C5E4 VA: 0x308C5E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x308C5EC Offset: 0x308C5EC VA: 0x308C5EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x308C62C Offset: 0x308C62C VA: 0x308C62C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBPClaimChallengeAwardVFX>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20425
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIElitePassChallengeController <>4__this; // 0x20
	public uint expIncre; // 0x28
	private int <levelUpdateNum>5__2; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x308C634 Offset: 0x308C634 VA: 0x308C634
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x308C660 Offset: 0x308C660 VA: 0x308C660 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x308C664 Offset: 0x308C664 VA: 0x308C664 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x308C9B8 Offset: 0x308C9B8 VA: 0x308C9B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x308C9C0 Offset: 0x308C9C0 VA: 0x308C9C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x308CA00 Offset: 0x308CA00 VA: 0x308CA00 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayExpProgressUpdate>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20426
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint oldExpValue; // 0x20
	public uint newExpValue; // 0x24
	public UIElitePassChallengeController <>4__this; // 0x28
	public int levelUpdateNum; // 0x30
	public float duration; // 0x34
	private uint <oldGrade>5__2; // 0x38
	private uint <newPeriodExpNum>5__3; // 0x3C
	private float <durationSecond>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x308CA08 Offset: 0x308CA08 VA: 0x308CA08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x308CA34 Offset: 0x308CA34 VA: 0x308CA34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x308CA38 Offset: 0x308CA38 VA: 0x308CA38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x308CCC8 Offset: 0x308CCC8 VA: 0x308CCC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x308CCD0 Offset: 0x308CCD0 VA: 0x308CCD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x308CD10 Offset: 0x308CD10 VA: 0x308CD10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowDifficultySelectionController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17053
{

	// Fields
	private const string GUIDE_STEP1_KEY = "HgSnow_GuideStep1";
	private const string GUIDE_STEP2_KEY = "HgSnow_GuideStep2";
	private const string GUIDE_STEP3_KEY = "HgSnow_GuideStep3";
	private const string GUIDE_STEP5_KEY = "HgSnow_GuideStep5";
	private const string GUIDE_STEP6_KEY = "HgSnow_GuideStep6";
	private int m_CurGuideStep; // 0x124
	private UICommonGuideController m_CommonGuideCtrl; // 0x128
	private UIModelHuntingGround m_Model; // 0x130
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x138
	private UIHGSnowDifficultySelectionView m_View; // 0x140
	private bool m_HasInitMainUI; // 0x148
	private bool m_HasInitCurSeasonRankUI; // 0x149
	private List<Transform> m_DifficultyItemList; // 0x150
	private List<UIHGSnowDifficultySelectionItemController> m_SmallItemList; // 0x158
	private List<UIHGSnowDifficultySelectionBigItemController> m_BigItemList; // 0x160
	private int m_SmallItemCount; // 0x168
	private UIHGSnowDifficultyRecordDetailController m_RecordDetailCtrl; // 0x170
	private UIHGSnowRankResultController m_RankResultCtrl; // 0x178
	private uint m_CurChapterId; // 0x180
	private string m_ClickAnimName; // 0x188
	private Coroutine m_ClickItemAnimCor; // 0x190
	private MapModeData m_MapModeData; // 0x198
	private UIModelMapOpeningInfo m_ModelMap; // 0x1A0
	private UIModelOptionalDownload m_ModelDownload; // 0x1A8
	private UINewDownloadInfoController m_Downloader; // 0x1B0
	private bool m_IsCurChapterDownloadFinish; // 0x1B8
	private bool m_IsInfiniteDownloadFinish; // 0x1B9
	public bool IsChoosingDifficulty; // 0x1BA

	// Methods

	// RVA: 0x206869C Offset: 0x206869C VA: 0x206869C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2068748 Offset: 0x2068748 VA: 0x2068748 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2068F98 Offset: 0x2068F98 VA: 0x2068F98 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2069228 Offset: 0x2069228 VA: 0x2069228 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x20693D0 Offset: 0x20693D0 VA: 0x20693D0
	private void InitMainUIData() { }

	// RVA: 0x20691AC Offset: 0x20691AC VA: 0x20691AC
	private void RefreshRedTips() { }

	[IteratorStateMachine]
	// RVA: 0x2069A8C Offset: 0x2069A8C VA: 0x2069A8C
	private IEnumerator PlayBigItemsAnim() { }

	[IteratorStateMachine]
	// RVA: 0x20690FC Offset: 0x20690FC VA: 0x20690FC
	private IEnumerator PlayItemsAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2069B94 Offset: 0x2069B94 VA: 0x2069B94
	private IEnumerator PlayClickItemsAnim() { }

	// RVA: 0x2069054 Offset: 0x2069054 VA: 0x2069054
	private void RefreshShopTokenNum() { }

	// RVA: 0x2069C70 Offset: 0x2069C70 VA: 0x2069C70
	private void InitLastSeasonPVERankResult() { }

	// RVA: 0x2069EDC Offset: 0x2069EDC VA: 0x2069EDC
	private void InitCurSeasonPVERankBubble() { }

	[IteratorStateMachine]
	// RVA: 0x206A184 Offset: 0x206A184 VA: 0x206A184
	private IEnumerator PlayRankBubbleAnim(List<UIModelHuntingGround.HgSnowLeaderboardBubble> bubbleAccounts) { }

	// RVA: 0x20648B8 Offset: 0x20648B8 VA: 0x20648B8
	public static void ShowDiffirentKeyByType(UILabel titleLabel, UILabel valLbael, string type, UIModelHuntingGround.HuntingGroundMissionData data) { }

	// RVA: 0x20673F8 Offset: 0x20673F8 VA: 0x20673F8
	public void PlayItemUnlockAnim(uint difficulty, bool isUnlock) { }

	// RVA: 0x206988C Offset: 0x206988C VA: 0x206988C
	private void InitTimeLimitMissionEntrance() { }

	// RVA: 0x20696B0 Offset: 0x20696B0 VA: 0x20696B0
	private void InitInfiniteMissionEntrance() { }

	// RVA: 0x206A284 Offset: 0x206A284 VA: 0x206A284
	private void OnSelectChapter(uint chapterId, bool isAutoSelected) { }

	// RVA: 0x206A714 Offset: 0x206A714 VA: 0x206A714
	private void RefreshInfiniteMissionRes() { }

	// RVA: 0x206A34C Offset: 0x206A34C VA: 0x206A34C
	private void RefreshNormalMissionItem(bool isAutoSelected, bool isResUpdate = false) { }

	// RVA: 0x206B374 Offset: 0x206B374 VA: 0x206B374
	private void OnShowRecordDetail(UiHuntinggroundsnowShowrecorddetailContext data) { }

	// RVA: 0x206B690 Offset: 0x206B690 VA: 0x206B690
	private void OnBtnTalentClick() { }

	// RVA: 0x206B808 Offset: 0x206B808 VA: 0x206B808
	private void OnBtnRankClick() { }

	// RVA: 0x206BA1C Offset: 0x206BA1C VA: 0x206BA1C
	private void OnBtnShopClick() { }

	// RVA: 0x206BAE8 Offset: 0x206BAE8 VA: 0x206BAE8
	private void OnBtnTokenClick() { }

	// RVA: 0x206BB44 Offset: 0x206BB44 VA: 0x206BB44 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x206BCC4 Offset: 0x206BCC4 VA: 0x206BCC4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x206A7C8 Offset: 0x206A7C8 VA: 0x206A7C8
	private void PlayGuide() { }

	// RVA: 0x206BDB4 Offset: 0x206BDB4 VA: 0x206BDB4 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x206BE94 Offset: 0x206BE94 VA: 0x206BE94 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x206B028 Offset: 0x206B028 VA: 0x206B028
	private void UpdateDownloadList() { }

	// RVA: 0x206BF04 Offset: 0x206BF04 VA: 0x206BF04
	protected void TryDownloadMapRes() { }

	// RVA: 0x206C1C8 Offset: 0x206C1C8 VA: 0x206C1C8
	public void .ctor() { }

	// RVA: 0x206C354 Offset: 0x206C354 VA: 0x206C354
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x206C35C Offset: 0x206C35C VA: 0x206C35C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x206C364 Offset: 0x206C364 VA: 0x206C364
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDifficultyDataType // TypeDefIndex: 17048
{

	// Fields
	public int value__; // 0x0
	public const UIHGSnowDifficultySelectionController.EDifficultyDataType MaxCount = 1;
	public const UIHGSnowDifficultySelectionController.EDifficultyDataType TotalTime = 2;
	public const UIHGSnowDifficultySelectionController.EDifficultyDataType FastestTime = 3;
	public const UIHGSnowDifficultySelectionController.EDifficultyDataType MaxDamage = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigItemsAnim>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17049
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2069B3C Offset: 0x2069B3C VA: 0x2069B3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x206C36C Offset: 0x206C36C VA: 0x206C36C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x206C370 Offset: 0x206C370 VA: 0x206C370 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x206C4C4 Offset: 0x206C4C4 VA: 0x206C4C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x206C4CC Offset: 0x206C4CC VA: 0x206C4CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x206C50C Offset: 0x206C50C VA: 0x206C50C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayClickItemsAnim>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17050
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionController <>4__this; // 0x20
	private WaitForSeconds <itemSeconds>5__2; // 0x28
	private int <i>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2069C44 Offset: 0x2069C44 VA: 0x2069C44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x206C514 Offset: 0x206C514 VA: 0x206C514 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x206C518 Offset: 0x206C518 VA: 0x206C518 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x206C768 Offset: 0x206C768 VA: 0x206C768 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x206C770 Offset: 0x206C770 VA: 0x206C770 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x206C7B0 Offset: 0x206C7B0 VA: 0x206C7B0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayItemsAnim>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17051
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionController <>4__this; // 0x20
	private WaitForSeconds <itemSeconds>5__2; // 0x28
	private int <i>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2069B68 Offset: 0x2069B68 VA: 0x2069B68
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x206C7B8 Offset: 0x206C7B8 VA: 0x206C7B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x206C7BC Offset: 0x206C7BC VA: 0x206C7BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x206CAAC Offset: 0x206CAAC VA: 0x206CAAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x206CAB4 Offset: 0x206CAB4 VA: 0x206CAB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x206CAF4 Offset: 0x206CAF4 VA: 0x206CAF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayRankBubbleAnim>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17052
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionController <>4__this; // 0x20
	public List<UIModelHuntingGround.HgSnowLeaderboardBubble> bubbleAccounts; // 0x28
	private WaitForSeconds <second>5__2; // 0x30
	private List.Enumerator<UIModelHuntingGround.HgSnowLeaderboardBubble> <>7__wrap2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x206A258 Offset: 0x206A258 VA: 0x206A258
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x206CAFC Offset: 0x206CAFC VA: 0x206CAFC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x206CB74 Offset: 0x206CB74 VA: 0x206CB74 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x206CF74 Offset: 0x206CF74 VA: 0x206CF74
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x206D004 Offset: 0x206D004 VA: 0x206D004 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x206D00C Offset: 0x206D00C VA: 0x206D00C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x206D04C Offset: 0x206D04C VA: 0x206D04C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

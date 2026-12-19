// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRankYearChestOpenWnd_2027Controller : UIPopupWindowController // TypeDefIndex: 23224
{

	// Fields
	private const string LOCAL_SAVE_CHEST_ANIM_PLAYED = "RankYearChestAnimPlayed";
	private const string LOCAL_SAVE_COLLECTION_PLAYED = "RankYearChestCollectionPlayed";
	private const string CHEST_IN_END_EVT = "RankYearChest2027InEnd";
	private const string CHEST_DISSOLVE_END_EVT = "RankYearChest2027DissolveEnd";
	private const string CHEST_BOOM_END_EVT = "RankYearChest2027BoomEnd";
	private const string CHEST_DISSOLVE_02_PLAY_SOUND_EVT = "RankYearChest2027Dissolve02PlaySound";
	private const string CHEST_IN_CLIP = "UIFX_RankYearChest2027_Box_Once_In01";
	private const string CHEST_DISSOLVE_CLIP_FORMAT = "UIFX_RankYearChest2027_Box_Once_Dissolve_0{0}";
	private const string CHEST_BOOM_CLIP_FORMAT = "UIFX_RankYearChest2027_Box_Once_Boom0{0}";
	private const int CHEST_LEVEL_COUNT = 3;
	private const int CHEST_ANIM_START_DELAY_FRAMES = 2;
	private static readonly string[] CHEST_OPEN_TIP_KEYS; // 0x0
	private const string CHEST_SYMBOL_FORMAT = "[S{0}]";
	private static readonly Regex CHEST_SYMBOL_REGEX; // 0x8
	private readonly List<CommonRewardItemInfo> m_RewardList; // 0xF0
	private readonly List<BaseItemInfo> m_GrandRewardInfoList; // 0xF8
	private UIRankYearChestOpenWnd_2027View m_View; // 0x100
	private UIRankYearChestGrandPrizeCollectionContent_2027Controller m_GrandPrizeCollectionCtrl; // 0x108
	private UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade m_ChestGrade; // 0x110
	private int m_ShownGrandFeatureCount; // 0x114
	private bool m_IsWaitingGrandFeature; // 0x118
	private bool m_IsPlaying; // 0x119
	private string m_ChestOpenTipText; // 0x120
	private string m_GuaranteeTipText; // 0x128
	private AutoOpenBoxBundleData m_AutoOpenBoxBundleData; // 0x130
	private string m_TransferHint; // 0x138
	private UIRankYearChestOpenWnd_2027Controller.EChestAnimStep m_ChestAnimStep; // 0x140
	private GameObject m_ChestInVFX; // 0x148
	private readonly GameObject[] m_ChestLoopVFXs; // 0x150
	private readonly GameObject[] m_ChestOpenVFXs; // 0x158
	private Coroutine m_ChestAnimStartCoroutine; // 0x160
	private bool m_IsWaitingChestUnlock; // 0x168
	private Action m_OnClosed; // 0x170

	// Methods

	// RVA: 0x3EA05B0 Offset: 0x3EA05B0 VA: 0x3EA05B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EA0664 Offset: 0x3EA0664 VA: 0x3EA0664
	public void SetOpenResult(CSOpenRankYearChestsRes result, bool isAutoOpened = false, Action onClosed) { }

	// RVA: 0x3EA1834 Offset: 0x3EA1834 VA: 0x3EA1834 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3EA189C Offset: 0x3EA189C VA: 0x3EA189C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EA1B28 Offset: 0x3EA1B28 VA: 0x3EA1B28 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3EA157C Offset: 0x3EA157C VA: 0x3EA157C
	private void PlayChestAnim() { }

	// RVA: 0x3EA13D0 Offset: 0x3EA13D0 VA: 0x3EA13D0
	private void PrepareGrandPrizeCollection() { }

	// RVA: 0x3EA246C Offset: 0x3EA246C VA: 0x3EA246C
	private void ShowNextGrandRewardFeature() { }

	// RVA: 0x3EA2E90 Offset: 0x3EA2E90 VA: 0x3EA2E90
	private void OnGrandRewardFeatureClosed(int grandRewardIndex) { }

	// RVA: 0x3EA2DC0 Offset: 0x3EA2DC0 VA: 0x3EA2DC0
	private BaseItemInfo GetGrandRewardInfo(int grandRewardIndex) { }

	// RVA: 0x3EA2F88 Offset: 0x3EA2F88 VA: 0x3EA2F88
	private void OnSkipClick() { }

	// RVA: 0x3EA29A0 Offset: 0x3EA29A0 VA: 0x3EA29A0
	private void ShowRewardPage() { }

	// RVA: 0x3EA3264 Offset: 0x3EA3264 VA: 0x3EA3264
	private void OnRewardPageClosed() { }

	// RVA: 0x3EA3194 Offset: 0x3EA3194 VA: 0x3EA3194
	private void FinishRewardSequence() { }

	// RVA: 0x3EA32BC Offset: 0x3EA32BC VA: 0x3EA32BC
	private void RefreshChestView() { }

	// RVA: 0x3EA3388 Offset: 0x3EA3388 VA: 0x3EA3388
	private void HideChestView() { }

	// RVA: 0x3EA1EDC Offset: 0x3EA1EDC VA: 0x3EA1EDC
	private void StartChestAnim() { }

	[IteratorStateMachine]
	// RVA: 0x3EA3C48 Offset: 0x3EA3C48 VA: 0x3EA3C48
	private IEnumerator StartChestAnimDelayed() { }

	// RVA: 0x3EA3CF4 Offset: 0x3EA3CF4 VA: 0x3EA3CF4
	private void StopChestAnimStartDelay() { }

	// RVA: 0x3EA3100 Offset: 0x3EA3100 VA: 0x3EA3100
	private void SkipChestAnim() { }

	// RVA: 0x3EA1D80 Offset: 0x3EA1D80 VA: 0x3EA1D80
	private void StopChestAnim() { }

	// RVA: 0x3EA3D74 Offset: 0x3EA3D74 VA: 0x3EA3D74
	private void StopChestAnimClip() { }

	// RVA: 0x3EA3BC8 Offset: 0x3EA3BC8 VA: 0x3EA3BC8
	private void PlayNextChestAnimStep() { }

	// RVA: 0x3EA3E30 Offset: 0x3EA3E30 VA: 0x3EA3E30
	private UIRankYearChestOpenWnd_2027Controller.EChestAnimStep GetNextChestAnimStep() { }

	// RVA: 0x3EA41D8 Offset: 0x3EA41D8 VA: 0x3EA41D8
	private void PlayChestAnimStep(UIRankYearChestOpenWnd_2027Controller.EChestAnimStep animStep) { }

	// RVA: 0x3EA5170 Offset: 0x3EA5170 VA: 0x3EA5170
	private void PlayGrandPrizeCollectionStep() { }

	// RVA: 0x3EA21E8 Offset: 0x3EA21E8 VA: 0x3EA21E8
	private List<uint> BuildGrandRewardIDs() { }

	// RVA: 0x3EA5674 Offset: 0x3EA5674 VA: 0x3EA5674
	private void OnCollectionFinished(int grandRewardIndex) { }

	// RVA: 0x3EA47F0 Offset: 0x3EA47F0 VA: 0x3EA47F0
	private void PlayChestAnimClip(string clipName) { }

	// RVA: 0x3EA3684 Offset: 0x3EA3684 VA: 0x3EA3684
	private void SampleChestAnimFirstFrame(string clipName) { }

	// RVA: 0x3EA580C Offset: 0x3EA580C VA: 0x3EA580C
	private void OnChestAnimEvt(string animEvtName) { }

	// RVA: 0x3EA46B8 Offset: 0x3EA46B8 VA: 0x3EA46B8
	private GameObject ShowChestVFX(ref GameObject chestVFX, ResourceID resID, Transform holder) { }

	// RVA: 0x3EA3848 Offset: 0x3EA3848 VA: 0x3EA3848
	private void PrepareChestVFX(ref GameObject chestVFX, ResourceID resID, Transform holder) { }

	// RVA: 0x3EA59F8 Offset: 0x3EA59F8 VA: 0x3EA59F8
	private GameObject CreateChestVFX(ResourceID resID, Transform holder) { }

	[IDTag(1)]
	// RVA: 0x3EA33FC Offset: 0x3EA33FC VA: 0x3EA33FC
	private void HideChestVFX() { }

	[IDTag(0)]
	// RVA: 0x3EA5E08 Offset: 0x3EA5E08 VA: 0x3EA5E08
	private void HideChestVFX(GameObject chestVFX) { }

	// RVA: 0x3EA3514 Offset: 0x3EA3514 VA: 0x3EA3514
	private static int GetChestLevel(UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade rewardGrade) { }

	// RVA: 0x3EA39C0 Offset: 0x3EA39C0 VA: 0x3EA39C0
	private static ResourceID GetChestLoopVFXResID(int chestLevel) { }

	// RVA: 0x3EA4AE8 Offset: 0x3EA4AE8 VA: 0x3EA4AE8
	private static ResourceID GetChestOpenVFXResID(int chestLevel) { }

	// RVA: 0x3EA4CF0 Offset: 0x3EA4CF0 VA: 0x3EA4CF0
	private static ResourceID GetChestLevelUpSoundResID(int chestLevel) { }

	// RVA: 0x3EA4F10 Offset: 0x3EA4F10 VA: 0x3EA4F10
	private static ResourceID GetChestOpenSoundResID(int chestLevel) { }

	// RVA: 0x3EA4088 Offset: 0x3EA4088 VA: 0x3EA4088
	private void OnChestAnimFinished() { }

	// RVA: 0x3EA1DE8 Offset: 0x3EA1DE8 VA: 0x3EA1DE8
	private static bool CanSkipChestAnim(UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade chestGrade) { }

	// RVA: 0x3EA5EF0 Offset: 0x3EA5EF0 VA: 0x3EA5EF0
	private static void MarkChestAnimPlayed(UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade chestGrade) { }

	// RVA: 0x3EA5FEC Offset: 0x3EA5FEC VA: 0x3EA5FEC
	private static string GetChestAnimPlayedKey(UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade chestGrade) { }

	// RVA: 0x3EA55C0 Offset: 0x3EA55C0 VA: 0x3EA55C0
	private static bool CanSkipCollectionPage() { }

	// RVA: 0x3EA5764 Offset: 0x3EA5764 VA: 0x3EA5764
	private static void MarkCollectionPagePlayed() { }

	// RVA: 0x3EA0DD0 Offset: 0x3EA0DD0 VA: 0x3EA0DD0
	private void BuildOpenResult(CSOpenRankYearChestsRes result) { }

	// RVA: 0x3EA6700 Offset: 0x3EA6700 VA: 0x3EA6700
	private void BuildChestOpenTipText(CSOpenRankYearChestsRes result) { }

	// RVA: 0x3EA60CC Offset: 0x3EA60CC VA: 0x3EA60CC
	private static void CollectOpenedAwards(CSOpenRankYearChestsRes result, List<ExchangedAward> openedAwards, HashSet<uint> openedSourceIDs) { }

	// RVA: 0x3EA6408 Offset: 0x3EA6408 VA: 0x3EA6408
	private void AddItemRewards(CSOpenRankYearChestsRes result, List<Item> items, HashSet<uint> openedSourceIDs) { }

	// RVA: 0x3EA661C Offset: 0x3EA661C VA: 0x3EA661C
	private static UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade GetHighestChestGrade(CSOpenRankYearChestsRes result) { }

	// RVA: 0x3EA6E34 Offset: 0x3EA6E34 VA: 0x3EA6E34
	private static CommonRewardItemInfo BuildItemRewardInfo(CSOpenRankYearChestsRes result, Item item) { }

	// RVA: 0x3EA62C0 Offset: 0x3EA62C0 VA: 0x3EA62C0
	private static CommonRewardItemInfo FindExchangedRewardInfo(CSOpenRankYearChestsRes result, uint awardId, uint awardNum, uint awardTime) { }

	// RVA: 0x3EA6F38 Offset: 0x3EA6F38 VA: 0x3EA6F38
	public void .ctor() { }

	// RVA: 0x3EA706C Offset: 0x3EA706C VA: 0x3EA706C
	private static void .cctor() { }

	// RVA: 0x3EA71DC Offset: 0x3EA71DC VA: 0x3EA71DC
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x3EA71E4 Offset: 0x3EA71E4 VA: 0x3EA71E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EA71EC Offset: 0x3EA71EC VA: 0x3EA71EC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERankYearRewardGrade // TypeDefIndex: 23218
{

	// Fields
	public int value__; // 0x0
	public const UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade Grand = 0;
	public const UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade Middle = 1;
	public const UIRankYearChestOpenWnd_2027Controller.ERankYearRewardGrade Small = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EChestAnimStep // TypeDefIndex: 23219
{

	// Fields
	public int value__; // 0x0
	public const UIRankYearChestOpenWnd_2027Controller.EChestAnimStep Idle = 0;
	public const UIRankYearChestOpenWnd_2027Controller.EChestAnimStep In = 1;
	public const UIRankYearChestOpenWnd_2027Controller.EChestAnimStep Dissolve = 2;
	public const UIRankYearChestOpenWnd_2027Controller.EChestAnimStep Boom = 3;
	public const UIRankYearChestOpenWnd_2027Controller.EChestAnimStep Collection = 4;
	public const UIRankYearChestOpenWnd_2027Controller.EChestAnimStep Done = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 23220
{

	// Fields
	public UIRankYearChestOpenWnd_2027Controller <>4__this; // 0x10
	public int grandRewardIndex; // 0x18

	// Methods

	// RVA: 0x3EA71F4 Offset: 0x3EA71F4 VA: 0x3EA71F4
	public void .ctor() { }

	// RVA: 0x3EA71FC Offset: 0x3EA71FC VA: 0x3EA71FC
	internal void <ShowNextGrandRewardFeature>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 23221
{

	// Fields
	public UIRankYearChestOpenWnd_2027Controller <>4__this; // 0x10
	public int grandRewardIndex; // 0x18

	// Methods

	// RVA: 0x3EA7220 Offset: 0x3EA7220 VA: 0x3EA7220
	public void .ctor() { }

	// RVA: 0x3EA7228 Offset: 0x3EA7228 VA: 0x3EA7228
	internal void <PlayGrandPrizeCollectionStep>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 23222
{

	// Fields
	public List<int> chestLevels; // 0x10

	// Methods

	// RVA: 0x3EA724C Offset: 0x3EA724C VA: 0x3EA724C
	public void .ctor() { }

	// RVA: 0x3EA7254 Offset: 0x3EA7254 VA: 0x3EA7254
	internal string <BuildChestOpenTipText>b__0(Match match) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartChestAnimDelayed>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23223
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRankYearChestOpenWnd_2027Controller <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EA74B8 Offset: 0x3EA74B8 VA: 0x3EA74B8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EA74E4 Offset: 0x3EA74E4 VA: 0x3EA74E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EA74E8 Offset: 0x3EA74E8 VA: 0x3EA74E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EA758C Offset: 0x3EA758C VA: 0x3EA758C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EA7594 Offset: 0x3EA7594 VA: 0x3EA7594 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EA75D4 Offset: 0x3EA75D4 VA: 0x3EA75D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

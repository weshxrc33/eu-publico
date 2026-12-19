// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2ProgressController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20140
{

	// Fields
	private const string UP_ANIM = "UIFX_UIClanWarV2Progress_UP";
	private const string DOWN_ANIM = "UIFX_UIClanWarV2Progress_Down";
	private Vector3 DOWN_ARROW_SCALE; // 0xAC
	private Color UP_COLOR; // 0xB8
	private Color DOWN_COLOR; // 0xC8
	private UIClanWarV2ProgressView m_View; // 0xD8
	private UIModelClanWarV2 m_ModelWar; // 0xE0
	private int m_DistanceToLast; // 0xE8
	private int m_DistanceToNext; // 0xEC
	private float m_LeftPos; // 0xF0
	private float m_LeftAnchor; // 0xF4
	private float m_RightPos; // 0xF8
	private float m_RightAnchor; // 0xFC
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x100
	private UIModelClan m_ModelClan; // 0x108
	private LeaderBoardInfo m_SelfInfo; // 0x110
	private LeaderBoardInfo m_LastClanInfo; // 0x118
	private LeaderBoardInfo m_NextClanInfo; // 0x120
	private uint m_NotifyID; // 0x128
	private ELeaderBoardTitleRegionType m_SelectedRegion; // 0x12C
	private bool m_OnBoard; // 0x130
	private uint m_Rank; // 0x134
	private bool m_IsCS; // 0x138
	private UILabel ScoreLabel; // 0x140
	private Animation RankChangeAnim; // 0x148
	private GameObject RankChange; // 0x150
	private GameObject Up; // 0x158
	private GameObject Down; // 0x160
	private UISprite Arrow; // 0x168
	private UILabel RankChangeLabel; // 0x170
	private Vector3 m_ContentOriginPosition; // 0x178
	private Vector3 m_ContentOriginDownPosition; // 0x184
	private Vector3 m_OriginClanAreaDeleteLabelPos; // 0x190
	private List<UIClanWarCSMatchResultBarItemController> m_CSMatchResultList; // 0x1A0

	// Methods

	// RVA: 0x2F5A7CC Offset: 0x2F5A7CC VA: 0x2F5A7CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F5A878 Offset: 0x2F5A878 VA: 0x2F5A878 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F5AFE4 Offset: 0x2F5AFE4 VA: 0x2F5AFE4
	private void GotoLeaderboard() { }

	// RVA: 0x2F5B314 Offset: 0x2F5B314 VA: 0x2F5B314
	public void RefreshViewBySelectedRegion(uint notifyID = 0, ELeaderBoardTitleRegionType type = 0) { }

	// RVA: 0x2F5AD78 Offset: 0x2F5AD78 VA: 0x2F5AD78
	private void InitState() { }

	// RVA: 0x2F5D318 Offset: 0x2F5D318 VA: 0x2F5D318
	private void SetDefultState() { }

	// RVA: 0x2F5C1D0 Offset: 0x2F5C1D0 VA: 0x2F5C1D0
	private void RefreshCSMatchResult() { }

	// RVA: 0x2F5CB24 Offset: 0x2F5CB24 VA: 0x2F5CB24
	private void RefreshRankChange() { }

	// RVA: 0x2F5CDB4 Offset: 0x2F5CDB4 VA: 0x2F5CDB4
	private void RefreshDistance() { }

	// RVA: 0x2F5CED8 Offset: 0x2F5CED8 VA: 0x2F5CED8
	private void SetLastClanInfo() { }

	// RVA: 0x2F5D0F8 Offset: 0x2F5D0F8 VA: 0x2F5D0F8
	private void SetNextClanInfo() { }

	// RVA: 0x2F5C9F0 Offset: 0x2F5C9F0 VA: 0x2F5C9F0
	private void SetTitleIcon() { }

	// RVA: 0x2F5D510 Offset: 0x2F5D510 VA: 0x2F5D510
	private void OnRuleBtnClick() { }

	// RVA: 0x2F5D780 Offset: 0x2F5D780 VA: 0x2F5D780
	private void OnMatchResultClick() { }

	// RVA: 0x2F5C8D4 Offset: 0x2F5C8D4 VA: 0x2F5C8D4
	private void ShowScoreNumber(uint number) { }

	[IteratorStateMachine]
	// RVA: 0x2F5D8AC Offset: 0x2F5D8AC VA: 0x2F5D8AC
	private IEnumerator StartNumberRoll(uint startPoint, uint endPoint) { }

	// RVA: 0x2F5D9A8 Offset: 0x2F5D9A8 VA: 0x2F5D9A8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F5DA34 Offset: 0x2F5DA34 VA: 0x2F5DA34 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F5DB00 Offset: 0x2F5DB00 VA: 0x2F5DB00
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2F5DC78 Offset: 0x2F5DC78 VA: 0x2F5DC78
	private bool <RefreshViewBySelectedRegion>b__37_0(LeaderBoardInfo x) { }

	[CompilerGenerated]
	// RVA: 0x2F5DCA0 Offset: 0x2F5DCA0 VA: 0x2F5DCA0
	private bool <RefreshViewBySelectedRegion>b__37_1(LeaderBoardInfo x) { }

	// RVA: 0x2F5DCC8 Offset: 0x2F5DCC8 VA: 0x2F5DCC8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20137
{

	// Fields
	public static readonly UIClanWarV2ProgressController.<>c <>9; // 0x0
	public static Func<GuildWarMemberStats, uint> <>9__40_0; // 0x8

	// Methods

	// RVA: 0x2F5DCD0 Offset: 0x2F5DCD0 VA: 0x2F5DCD0
	private static void .cctor() { }

	// RVA: 0x2F5DD34 Offset: 0x2F5DD34 VA: 0x2F5DD34
	public void .ctor() { }

	// RVA: 0x2F5DD3C Offset: 0x2F5DD3C VA: 0x2F5DD3C
	internal uint <RefreshCSMatchResult>b__40_0(GuildWarMemberStats x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 20138
{

	// Fields
	public int lastOne; // 0x10

	// Methods

	// RVA: 0x2F5C9E8 Offset: 0x2F5C9E8 VA: 0x2F5C9E8
	public void .ctor() { }

	// RVA: 0x2F5DD54 Offset: 0x2F5DD54 VA: 0x2F5DD54
	internal bool <RefreshViewBySelectedRegion>b__2(LeaderBoardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartNumberRoll>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20139
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint startPoint; // 0x20
	public uint endPoint; // 0x24
	public UIClanWarV2ProgressController <>4__this; // 0x28
	private float <lerpValue>5__2; // 0x30
	private float <speed>5__3; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F5D97C Offset: 0x2F5D97C VA: 0x2F5D97C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F5DD78 Offset: 0x2F5DD78 VA: 0x2F5DD78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F5DD7C Offset: 0x2F5DD7C VA: 0x2F5DD7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F5DEDC Offset: 0x2F5DEDC VA: 0x2F5DEDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F5DEE4 Offset: 0x2F5DEE4 VA: 0x2F5DEE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F5DF24 Offset: 0x2F5DF24 VA: 0x2F5DF24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

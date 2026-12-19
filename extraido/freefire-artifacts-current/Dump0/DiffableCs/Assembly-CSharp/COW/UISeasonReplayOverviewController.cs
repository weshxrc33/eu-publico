// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplayOverviewController : UIBaseController, IUISeasonReplayItem // TypeDefIndex: 23423
{

	// Fields
	private uint m_SeasonID; // 0xAC
	private bool m_IsBR; // 0xB0
	private float m_AnimationTimer; // 0xB4
	private UISeasonReplayOverviewView m_View; // 0xB8
	private UIModelSeasonReplay m_ModelReplay; // 0xC0
	private List<Vector2> m_Points; // 0xC8
	private Mesh m_ShadowMesh; // 0xD0
	private List<RankingSeasonRankRecord> m_RankData; // 0xD8
	private List<RankingSeasonReplayEvent> m_HighlightList; // 0xE0
	private UISeasonReplayOverviewController.Linear m_MinXLinear; // 0xE8
	private UISeasonReplayOverviewController.Linear m_MaxXLinear; // 0xF0
	private const float AnimationTime = 2;
	private const int HighlightButtonGap = 40;
	private const int HighlightButtonEdgeGap = 20;
	private const int YAxisMaxRankNum = 6;
	public const int MaxHighlightNum = 4;
	private float m_InAnimTime; // 0xF8
	private uint m_Ticket_SEASONREPLAYOVERVIEWTITLE_VFX; // 0xFC
	private const string InAnimClip = "UIFX_UISeasonReplayOverview_In2";
	private const string OutAnimClip = "UIFX_UISeasonReplayOverview_Out";
	private const string ExpandSeasonalHighlightAnim = "UIFX_UISeasonReplayOverview_Open";
	private const string CollapseSeasonalHighlightAnim = "UIFX_UISeasonReplayOverview_Close";
	private Dictionary<int, UISeasonReplayOverviewController.Linear> m_DicLinear; // 0x100
	private List<UISeasonReplayOverviewController.RankingSeasonReplayEventCluster> m_HighlightClusterList; // 0x108
	private List<UISeasonReplayOverviewHighlightButtonController> m_HighlightBtnCtrls; // 0x110
	private List<UISeasonReplayOverviewHighlightController> m_HighlightCtrls; // 0x118

	// Properties
	private Dictionary<int, UISeasonReplayOverviewController.Linear> DicLinear { get; }
	private List<UISeasonReplayOverviewController.RankingSeasonReplayEventCluster> HighlightClusterList { get; }
	private List<UISeasonReplayOverviewHighlightButtonController> HighlightBtnCtrls { get; }
	private List<UISeasonReplayOverviewHighlightController> HighlightCtrls { get; }

	// Methods

	// RVA: 0x3F77758 Offset: 0x3F77758 VA: 0x3F77758
	private Dictionary<int, UISeasonReplayOverviewController.Linear> get_DicLinear() { }

	// RVA: 0x3F7782C Offset: 0x3F7782C VA: 0x3F7782C
	private List<UISeasonReplayOverviewController.RankingSeasonReplayEventCluster> get_HighlightClusterList() { }

	// RVA: 0x3F77900 Offset: 0x3F77900 VA: 0x3F77900
	private List<UISeasonReplayOverviewHighlightButtonController> get_HighlightBtnCtrls() { }

	// RVA: 0x3F779D4 Offset: 0x3F779D4 VA: 0x3F779D4
	private List<UISeasonReplayOverviewHighlightController> get_HighlightCtrls() { }

	// RVA: 0x3F77AA8 Offset: 0x3F77AA8 VA: 0x3F77AA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F77B54 Offset: 0x3F77B54 VA: 0x3F77B54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F77FEC Offset: 0x3F77FEC VA: 0x3F77FEC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F781AC Offset: 0x3F781AC VA: 0x3F781AC
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x3F782D4 Offset: 0x3F782D4 VA: 0x3F782D4 Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x3F783C4 Offset: 0x3F783C4 VA: 0x3F783C4 Slot: 56
	public void Selected(bool isFirstEnter) { }

	// RVA: 0x3F78D9C Offset: 0x3F78D9C VA: 0x3F78D9C Slot: 57
	public void UnSelected() { }

	// RVA: 0x3F78EAC Offset: 0x3F78EAC VA: 0x3F78EAC Slot: 61
	public void HideView() { }

	// RVA: 0x3F78F20 Offset: 0x3F78F20 VA: 0x3F78F20 Slot: 59
	public void HidePreview() { }

	// RVA: 0x3F78F7C Offset: 0x3F78F7C VA: 0x3F78F7C Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x3F78FD8 Offset: 0x3F78FD8 VA: 0x3F78FD8 Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x3F79054 Offset: 0x3F79054 VA: 0x3F79054 Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x3F791BC Offset: 0x3F791BC VA: 0x3F791BC Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	[IteratorStateMachine]
	// RVA: 0x3F78A84 Offset: 0x3F78A84 VA: 0x3F78A84
	private IEnumerator DelayedAction(float time, Action action) { }

	// RVA: 0x3F78654 Offset: 0x3F78654 VA: 0x3F78654
	private void SetUIView() { }

	// RVA: 0x3F792CC Offset: 0x3F792CC VA: 0x3F792CC
	private void RefreshHasReachedGrandMaster() { }

	// RVA: 0x3F794F8 Offset: 0x3F794F8 VA: 0x3F794F8
	private void RefreshExpandButton() { }

	// RVA: 0x3F7896C Offset: 0x3F7896C VA: 0x3F7896C
	private void Draw() { }

	// RVA: 0x3F795A4 Offset: 0x3F795A4 VA: 0x3F795A4
	private void DrawAxis() { }

	// RVA: 0x3F7B614 Offset: 0x3F7B614 VA: 0x3F7B614
	private void DrawXAxis() { }

	// RVA: 0x3F7BA84 Offset: 0x3F7BA84 VA: 0x3F7BA84
	private void DrawYAxis(List<uint> sortedRankList) { }

	// RVA: 0x3F7ADB8 Offset: 0x3F7ADB8 VA: 0x3F7ADB8
	private void DrawLine() { }

	// RVA: 0x3F7AF90 Offset: 0x3F7AF90 VA: 0x3F7AF90
	private void DrawShadow() { }

	// RVA: 0x3F7C130 Offset: 0x3F7C130 VA: 0x3F7C130
	private void OnInAnimationEnd() { }

	// RVA: 0x3F7B58C Offset: 0x3F7B58C VA: 0x3F7B58C
	private void HideChart() { }

	// RVA: 0x3F78B60 Offset: 0x3F78B60 VA: 0x3F78B60
	private void ShowChart() { }

	// RVA: 0x3F7C334 Offset: 0x3F7C334 VA: 0x3F7C334
	private void ShowHighlight() { }

	// RVA: 0x3F7C530 Offset: 0x3F7C530 VA: 0x3F7C530
	private void CarouselHighlightButtonImmediately() { }

	[IteratorStateMachine]
	// RVA: 0x3F7C7A0 Offset: 0x3F7C7A0 VA: 0x3F7C7A0
	private IEnumerator AnimateChart() { }

	// RVA: 0x3F79BFC Offset: 0x3F79BFC VA: 0x3F79BFC
	private void DrawHighlight() { }

	// RVA: 0x3F789F4 Offset: 0x3F789F4 VA: 0x3F789F4
	private void DisableExpandButton() { }

	// RVA: 0x3F7C198 Offset: 0x3F7C198 VA: 0x3F7C198
	private void EnableExpandButton() { }

	// RVA: 0x3F7CF0C Offset: 0x3F7CF0C VA: 0x3F7CF0C
	private void ExpandSeasonalHighlight() { }

	// RVA: 0x3F7D878 Offset: 0x3F7D878 VA: 0x3F7D878
	private void CollapseSeasonalHighlight() { }

	// RVA: 0x3F7D168 Offset: 0x3F7D168 VA: 0x3F7D168
	private void ShowSeasonalHighlightDetail() { }

	// RVA: 0x3F78C1C Offset: 0x3F78C1C VA: 0x3F78C1C
	private void ShowOriginalHighlightButton() { }

	// RVA: 0x3F7D6F8 Offset: 0x3F7D6F8 VA: 0x3F7D6F8
	private void ShowSimplifiedHighlightButton() { }

	// RVA: 0x3F7C228 Offset: 0x3F7C228 VA: 0x3F7C228
	private void ShowSeasonalHighlightGuide() { }

	// RVA: 0x3F7E4C0 Offset: 0x3F7E4C0 VA: 0x3F7E4C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F7E548 Offset: 0x3F7E548 VA: 0x3F7E548
	private void <Selected>b__41_0() { }

	// RVA: 0x3F7E574 Offset: 0x3F7E574 VA: 0x3F7E574
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F7E57C Offset: 0x3F7E57C VA: 0x3F7E57C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RankingSeasonReplayEventCluster // TypeDefIndex: 23418
{

	// Fields
	[CompilerGenerated]
	private float <Ratio>k__BackingField; // 0x10
	[CompilerGenerated]
	private List<RankingSeasonReplayEvent> <Highlights>k__BackingField; // 0x18

	// Properties
	public float Ratio { get; set; }
	public List<RankingSeasonReplayEvent> Highlights { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3F7E584 Offset: 0x3F7E584 VA: 0x3F7E584
	public float get_Ratio() { }

	[CompilerGenerated]
	// RVA: 0x3F7E58C Offset: 0x3F7E58C VA: 0x3F7E58C
	private void set_Ratio(float value) { }

	[CompilerGenerated]
	// RVA: 0x3F7E594 Offset: 0x3F7E594 VA: 0x3F7E594
	public List<RankingSeasonReplayEvent> get_Highlights() { }

	[CompilerGenerated]
	// RVA: 0x3F7E59C Offset: 0x3F7E59C VA: 0x3F7E59C
	private void set_Highlights(List<RankingSeasonReplayEvent> value) { }

	// RVA: 0x3F7E5A4 Offset: 0x3F7E5A4 VA: 0x3F7E5A4
	public void .ctor() { }

	// RVA: 0x3F7C968 Offset: 0x3F7C968 VA: 0x3F7C968
	public void .ctor(float ratio) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Linear // TypeDefIndex: 23419
{

	// Fields
	private float mk; // 0x10
	private float mb; // 0x14

	// Methods

	// RVA: 0x3F7C87C Offset: 0x3F7C87C VA: 0x3F7C87C
	public void .ctor(float x1, float y1, float x2, float y2) { }

	// RVA: 0x3F7C8EC Offset: 0x3F7C8EC VA: 0x3F7C8EC
	public float GetY(float x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23420
{

	// Fields
	public static readonly UISeasonReplayOverviewController.<>c <>9; // 0x0
	public static Func<float, float, float> <>9__54_0; // 0x8
	public static Converter<Vector2, Vector3> <>9__57_0; // 0x10
	public static Comparison<RankingSeasonReplayEvent> <>9__65_0; // 0x18

	// Methods

	// RVA: 0x3F7E630 Offset: 0x3F7E630 VA: 0x3F7E630
	private static void .cctor() { }

	// RVA: 0x3F7E694 Offset: 0x3F7E694 VA: 0x3F7E694
	public void .ctor() { }

	// RVA: 0x3F7E69C Offset: 0x3F7E69C VA: 0x3F7E69C
	internal float <DrawAxis>b__54_0(float x, float y) { }

	// RVA: 0x3F7E6B0 Offset: 0x3F7E6B0 VA: 0x3F7E6B0
	internal Vector3 <DrawLine>b__57_0(Vector2 vector2) { }

	// RVA: 0x3F7E6B8 Offset: 0x3F7E6B8 VA: 0x3F7E6B8
	internal int <DrawHighlight>b__65_0(RankingSeasonReplayEvent a, RankingSeasonReplayEvent b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AnimateChart>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23421
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayOverviewController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F7C850 Offset: 0x3F7C850 VA: 0x3F7C850
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F7E764 Offset: 0x3F7E764 VA: 0x3F7E764 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F7E768 Offset: 0x3F7E768 VA: 0x3F7E768 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F7EA28 Offset: 0x3F7EA28 VA: 0x3F7EA28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F7EA30 Offset: 0x3F7EA30 VA: 0x3F7EA30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F7EA70 Offset: 0x3F7EA70 VA: 0x3F7EA70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayedAction>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23422
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float time; // 0x20
	public Action action; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F792A0 Offset: 0x3F792A0 VA: 0x3F792A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F7EA78 Offset: 0x3F7EA78 VA: 0x3F7EA78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F7EA7C Offset: 0x3F7EA7C VA: 0x3F7EA7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F7EB48 Offset: 0x3F7EB48 VA: 0x3F7EB48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F7EB50 Offset: 0x3F7EB50 VA: 0x3F7EB50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F7EB90 Offset: 0x3F7EB90 VA: 0x3F7EB90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

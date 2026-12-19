// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHippoCrisisIncomeMatchResultController : UIPopupWindowController, IEasyList // TypeDefIndex: 16986
{

	// Fields
	private UIHudHippoCrisisIncomeMatchResultView m_View; // 0xF0
	private UIHippoCrisisItemBriefBoxController m_ItemBriefBoxController; // 0xF8
	private MatchStats m_Stats; // 0x100
	private List<HippoCrisisOutGameItemUIData> m_IncomeItems; // 0x108
	private Dictionary<uint, Transform> m_ScoreLevelToEffect; // 0x110
	private Transform m_CurScoreLevelEffect; // 0x118
	private Dictionary<uint, Transform> m_ItemLevelToEffect; // 0x120
	private Transform m_CurItemLevelEffect; // 0x128
	private bool m_IsPlayingScoreLevelEffect; // 0x130
	private Animation m_GradeLevelUpAnim; // 0x138
	private string m_GradeLevelUpAnimName; // 0x140
	private ResourceID m_LastGradeIconResID; // 0x148
	private Dictionary<uint, ResourceID> m_ScoreLevelToAudioSource; // 0x150
	private UIMaleAvatar m_Avatar; // 0x158
	private IEnumerator m_SpawnItemCoroutine; // 0x160
	private IEnumerator m_ScoreCoroutine; // 0x168
	private uint m_CurScoreLevel; // 0x170
	private int m_ScoreIncreaseStep; // 0x174

	// Methods

	// RVA: 0x203C034 Offset: 0x203C034 VA: 0x203C034
	public static ResourceID GetResourceID() { }

	// RVA: 0x203C0E0 Offset: 0x203C0E0 VA: 0x203C0E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x203CA94 Offset: 0x203CA94 VA: 0x203CA94
	public void SetResultData(MatchIncome incomeData, MatchStats statsData, UIMaleAvatar avatar) { }

	[IteratorStateMachine]
	// RVA: 0x203D9EC Offset: 0x203D9EC VA: 0x203D9EC
	private IEnumerator CoSpawnItem(List<HippoCrisisOutGameItemUIData> showItems) { }

	[IteratorStateMachine]
	// RVA: 0x203DE14 Offset: 0x203DE14 VA: 0x203DE14
	private IEnumerator CoShowScore(float sec, uint statrValue, uint endValue) { }

	// RVA: 0x203DF28 Offset: 0x203DF28 VA: 0x203DF28
	private float GetShowSingleItemTimeByLevel(int level) { }

	// RVA: 0x203DFC8 Offset: 0x203DFC8 VA: 0x203DFC8
	private void PlayGradeLevelUpAnimToEnd() { }

	// RVA: 0x203D0C8 Offset: 0x203D0C8 VA: 0x203D0C8
	private void ShowGradeIcon(uint score, bool playAnim) { }

	// RVA: 0x203DAC0 Offset: 0x203DAC0 VA: 0x203DAC0
	private void SkipAnim() { }

	// RVA: 0x203E0A0 Offset: 0x203E0A0 VA: 0x203E0A0
	private void OnShareBtnClick() { }

	// RVA: 0x203E1FC Offset: 0x203E1FC VA: 0x203E1FC
	private void OnNextBtnClick() { }

	// RVA: 0x203E260 Offset: 0x203E260 VA: 0x203E260 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x203E330 Offset: 0x203E330 VA: 0x203E330 Slot: 78
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x203E410 Offset: 0x203E410 VA: 0x203E410 Slot: 79
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x203E480 Offset: 0x203E480 VA: 0x203E480
	private void ShowItemBriefBox(UiHippoCrisisShowItemBriefboxContext ctx) { }

	// RVA: 0x203E8A8 Offset: 0x203E8A8 VA: 0x203E8A8
	public UITexture GetBG() { }

	// RVA: 0x203E910 Offset: 0x203E910 VA: 0x203E910 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x203EA60 Offset: 0x203EA60 VA: 0x203EA60 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x203EB3C Offset: 0x203EB3C VA: 0x203EB3C
	private bool IsDoubleWeild(WeaponSkinData data) { }

	// RVA: 0x203D664 Offset: 0x203D664 VA: 0x203D664
	private void ShowGunAnim() { }

	// RVA: 0x203EC14 Offset: 0x203EC14 VA: 0x203EC14
	public void .ctor() { }

	// RVA: 0x203ECB4 Offset: 0x203ECB4 VA: 0x203ECB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x203ECBC Offset: 0x203ECBC VA: 0x203ECBC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x203ECC4 Offset: 0x203ECC4 VA: 0x203ECC4
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x203ECCC Offset: 0x203ECCC VA: 0x203ECCC
	public void <>iFixBaseProxy_BeforeScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16983
{

	// Fields
	public static readonly UIHudHippoCrisisIncomeMatchResultController.<>c <>9; // 0x0
	public static Comparison<HippoCrisisOutGameItemUIData> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x203ECD4 Offset: 0x203ECD4 VA: 0x203ECD4
	private static void .cctor() { }

	// RVA: 0x203ED38 Offset: 0x203ED38 VA: 0x203ED38
	public void .ctor() { }

	// RVA: 0x203ED40 Offset: 0x203ED40 VA: 0x203ED40
	internal int <SetResultData>b__16_0(HippoCrisisOutGameItemUIData a, HippoCrisisOutGameItemUIData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowScore>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16984
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float sec; // 0x20
	public UIHudHippoCrisisIncomeMatchResultController <>4__this; // 0x28
	public uint statrValue; // 0x30
	public uint endValue; // 0x34
	private float <currentStep>5__2; // 0x38
	private float <stepDuration>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x203DEFC Offset: 0x203DEFC VA: 0x203DEFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x203EE48 Offset: 0x203EE48 VA: 0x203EE48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x203EE4C Offset: 0x203EE4C VA: 0x203EE4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x203F02C Offset: 0x203F02C VA: 0x203F02C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x203F034 Offset: 0x203F034 VA: 0x203F034 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x203F074 Offset: 0x203F074 VA: 0x203F074 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoSpawnItem>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16985
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<HippoCrisisOutGameItemUIData> showItems; // 0x20
	public UIHudHippoCrisisIncomeMatchResultController <>4__this; // 0x28
	private int <curCnt>5__2; // 0x30
	private int <maxItemCnt>5__3; // 0x34
	private uint <curScore>5__4; // 0x38
	private int <selectCnt>5__5; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x203DDE8 Offset: 0x203DDE8 VA: 0x203DDE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x203F07C Offset: 0x203F07C VA: 0x203F07C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x203F080 Offset: 0x203F080 VA: 0x203F080 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x203F728 Offset: 0x203F728 VA: 0x203F728 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x203F730 Offset: 0x203F730 VA: 0x203F730 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x203F770 Offset: 0x203F770 VA: 0x203F770 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILabNavigationController : UINavigationController // TypeDefIndex: 17237
{

	// Fields
	public const string NAVIGATION_TITLE_KEY = "T_34_XY_LAB_SYS";
	private const string OPEN_UI_PLAYER_PREF_KEY = "UILABNAVIGATION_OPENUI";
	private const string NAVIGATION_HELP_TIPS_KEY = "T_34_XY_LAB_HELP";
	private const string GUIDE_LENGENDARY_KEY = "T_34_XY_HYPERBOOK_GUIDE6";
	private const string GUIDE_HYPERBOOK_KEY1 = "T_34_XY_HYPERBOOK_OPENTIME";
	private const string GUIDE_HYPERBOOK_KEY2 = "T_34_XY_HYPERBOOK_OPENDEC";
	private const string GUIDE_VIRTUALBRAND_KEY1 = "T_36_DY_VB_GUIDE";
	private const string GUIDE_KEY_STEP1 = "LabGuideLangendary";
	private const string GUIDE_KEY_STEP2 = "LabGuideHyperBook";
	private const string GUIDE_KEY_STEP3 = "LabGuideVirtualBrand";
	private const string GUIDE_KEY_STEP4 = "LabGuideTailor";
	private const uint LEGEND_CLOTH_SYSTEM_ID = 1;
	private const uint HYPER_BOOK_SYSTEM_ID = 2;
	public const uint VIRTUAL_BRAND_SYSTEM_ID = 3;
	public const uint TAILOR_SYSTEM_ID = 4;
	private const uint IP_COLLAB_SYSTEM_ID = 5;
	private const float DELAYCALL_GAP = 0.1;
	private UILabNavigationView m_View; // 0x128
	private Coroutine m_ScrollViewResetPositionCoroutine; // 0x130
	private readonly Queue<UILabNavigationController.UICommonGuideData> m_GuideDataQueue; // 0x138
	private uint m_DelayCallGuide; // 0x140
	private ulong m_AccountID; // 0x148
	private GameObject m_EntranceIconIPVFXGameObject; // 0x150
	private GameObject m_EntranceIconVFXGameObject; // 0x158
	private GameObject m_EntranceIconIPCDNFXGameObject; // 0x160
	private List<bool> m_OpenList; // 0x168
	private List<Transform> m_LocateTransformList; // 0x170
	private List<bool> m_HasGuideShow; // 0x178

	// Methods

	// RVA: 0x21552D0 Offset: 0x21552D0 VA: 0x21552D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x215537C Offset: 0x215537C VA: 0x215537C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2156278 Offset: 0x2156278 VA: 0x2156278 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2156320 Offset: 0x2156320 VA: 0x2156320 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2156560 Offset: 0x2156560 VA: 0x2156560
	private void RefreshLabNavigationEntranceState(uint systemID, GameObject entrance, UILabel footnoteLabel, GameObject openState, GameObject notOpenState) { }

	// RVA: 0x2156930 Offset: 0x2156930 VA: 0x2156930
	private void RefreshCollabSpecialCDNIconAndVFX() { }

	// RVA: 0x2157314 Offset: 0x2157314 VA: 0x2157314
	private void RefreshHyperBookTips() { }

	// RVA: 0x2157370 Offset: 0x2157370 VA: 0x2157370
	private void RefreshLegendClothTips() { }

	// RVA: 0x2155E6C Offset: 0x2155E6C VA: 0x2155E6C
	private void PrepareLabEntrances() { }

	// RVA: 0x215606C Offset: 0x215606C VA: 0x215606C
	private void StartDelayScrollViewResetPosition() { }

	[IteratorStateMachine]
	// RVA: 0x21573CC Offset: 0x21573CC VA: 0x21573CC
	private IEnumerator DelayScrollViewResetPosition() { }

	// RVA: 0x21574A8 Offset: 0x21574A8 VA: 0x21574A8
	private void ReMoveScrollView() { }

	// RVA: 0x2157630 Offset: 0x2157630 VA: 0x2157630
	private void OnBookEntranceBtnClick() { }

	// RVA: 0x2157B4C Offset: 0x2157B4C VA: 0x2157B4C
	private void OnLegendClothEntranceBtnClick() { }

	// RVA: 0x2157DBC Offset: 0x2157DBC VA: 0x2157DBC
	private void OnVirtualBrandEntranceBtnClick() { }

	// RVA: 0x2157F60 Offset: 0x2157F60 VA: 0x2157F60
	private void OnTailorEntranceBtnClick() { }

	// RVA: 0x2158080 Offset: 0x2158080 VA: 0x2158080
	private void OnIPCollabEntranceBtnClick() { }

	// RVA: 0x21555A4 Offset: 0x21555A4 VA: 0x21555A4
	private void AddEventDelegate() { }

	// RVA: 0x2157930 Offset: 0x2157930 VA: 0x2157930
	public static bool OnEntranceBtnClickCheck(uint systemID) { }

	// RVA: 0x2156110 Offset: 0x2156110 VA: 0x2156110
	private static void WriteOpenUIPlayerPref() { }

	// RVA: 0x21557F8 Offset: 0x21557F8 VA: 0x21557F8
	private void InitGuideInfo() { }

	// RVA: 0x21581E4 Offset: 0x21581E4 VA: 0x21581E4
	private void SetGuideSetting() { }

	// RVA: 0x2158D94 Offset: 0x2158D94 VA: 0x2158D94
	private void StartGuide() { }

	// RVA: 0x2158E88 Offset: 0x2158E88 VA: 0x2158E88
	private void DelayCallExcuteGuide() { }

	// RVA: 0x2158FE8 Offset: 0x2158FE8 VA: 0x2158FE8
	private void ExcuteGuide() { }

	// RVA: 0x21591AC Offset: 0x21591AC VA: 0x21591AC
	private void ExcuteNext() { }

	// RVA: 0x215936C Offset: 0x215936C VA: 0x215936C
	public void .ctor() { }

	// RVA: 0x21596F8 Offset: 0x21596F8 VA: 0x21596F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2159700 Offset: 0x2159700 VA: 0x2159700
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2159708 Offset: 0x2159708 VA: 0x2159708
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UICommonGuideData // TypeDefIndex: 17234
{

	// Fields
	public string PlayerPrefKey; // 0x10
	public CommonGuideSetting Setting; // 0x18
	public UIButton FinishGuideBtn; // 0x20
	public UIWidget GuidingWidget; // 0x28
	public UIAnchor.Side Side; // 0x30
	public uint SortID; // 0x34

	// Methods

	// RVA: 0x2158D4C Offset: 0x2158D4C VA: 0x2158D4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17235
{

	// Fields
	public static readonly UILabNavigationController.<>c <>9; // 0x0
	public static Comparison<UILabNavigationController.UICommonGuideData> <>9__50_0; // 0x8

	// Methods

	// RVA: 0x2159710 Offset: 0x2159710 VA: 0x2159710
	private static void .cctor() { }

	// RVA: 0x2159774 Offset: 0x2159774 VA: 0x2159774
	public void .ctor() { }

	// RVA: 0x215977C Offset: 0x215977C VA: 0x215977C
	internal int <SetGuideSetting>b__50_0(UILabNavigationController.UICommonGuideData a, UILabNavigationController.UICommonGuideData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayScrollViewResetPosition>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17236
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILabNavigationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x215747C Offset: 0x215747C VA: 0x215747C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21597A8 Offset: 0x21597A8 VA: 0x21597A8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21597AC Offset: 0x21597AC VA: 0x21597AC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x215995C Offset: 0x215995C VA: 0x215995C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2159964 Offset: 0x2159964 VA: 0x2159964 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21599A4 Offset: 0x21599A4 VA: 0x21599A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonReplayBattleStyleController : UIBaseController, IUISeasonReplayItem, IUIModelDataChangeObserver // TypeDefIndex: 27842
{

	// Fields
	private UISeasonReplayBattleStyleController.RoleColorStruct[] RoleColorStructList; // 0xB0
	private UISeasonReplayBattleStyleView m_View; // 0xB8
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0xC0
	private UIModelActivity m_ModelActivity; // 0xC8
	private UIModelProfile m_ModelProfile; // 0xD0
	private SeasonReplayThresholdData m_data; // 0xD8
	private float[] m_TargetValue; // 0xE0
	private bool m_IsBR; // 0xE8
	private OccupationHistory m_CurSelectOccupationInfo; // 0xF0
	private const int TagNum = 5;
	private const int RoleTagNum = 4;
	private const int LeaderBoardNum = 7;
	private uint m_Ticket_SEASONREPLAYBATTLESTYLEREC_UIFX; // 0xF8
	private uint m_Ticket_SEASONREPLAYBATTLESTYLETITLE_UIFX; // 0xFC
	private List<GameObject> m_LeaderBoardItems; // 0x100
	private Dictionary<uint, GameObject> m_OccupationTransDic; // 0x108
	private Dictionary<uint, GameObject> m_OccupationVFXDic; // 0x110
	private GameObject m_MainOccupationEliteVFX; // 0x118
	private bool m_IsInitLeaderBoardInfo; // 0x120
	private Color DefaultValueColor; // 0x124
	private Color IncreaseValueColor; // 0x134
	private UICSRankIconController m_CSRankIconController; // 0x148
	private UIBRRankIconController m_BRRankIconController; // 0x150
	private List<OccupationHistory> m_OccupationDataList; // 0x158

	// Properties
	private string ProfileRedPointKey { get; }
	private string ShareRedPointKey { get; }

	// Methods

	// RVA: 0x4FA8EA4 Offset: 0x4FA8EA4 VA: 0x4FA8EA4
	private string get_ProfileRedPointKey() { }

	// RVA: 0x4FA8F6C Offset: 0x4FA8F6C VA: 0x4FA8F6C
	private string get_ShareRedPointKey() { }

	// RVA: 0x4FA9034 Offset: 0x4FA9034 VA: 0x4FA9034
	public static ResourceID GetResourceID() { }

	// RVA: 0x4FA90E0 Offset: 0x4FA90E0 VA: 0x4FA90E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4FA9C44 Offset: 0x4FA9C44 VA: 0x4FA9C44
	private void OnAnimEvent(string data) { }

	[IteratorStateMachine]
	// RVA: 0x4FA9D18 Offset: 0x4FA9D18 VA: 0x4FA9D18
	private IEnumerator ShowLeaderBoardInfo() { }

	// RVA: 0x4FA9DCC Offset: 0x4FA9DCC VA: 0x4FA9DCC
	private void OnShareBtnClick() { }

	// RVA: 0x4FA9FA8 Offset: 0x4FA9FA8 VA: 0x4FA9FA8 Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x4FABD60 Offset: 0x4FABD60 VA: 0x4FABD60
	private void InitLeaderBoardInfo() { }

	// RVA: 0x4FACFDC Offset: 0x4FACFDC VA: 0x4FACFDC
	private void UpdateProfileData() { }

	// RVA: 0x4FAD1CC Offset: 0x4FAD1CC VA: 0x4FAD1CC
	private void UpdateClanName() { }

	// RVA: 0x4FAA564 Offset: 0x4FAA564 VA: 0x4FAA564
	private void InitBannerData() { }

	// RVA: 0x4FAACF0 Offset: 0x4FAACF0 VA: 0x4FAACF0
	private void InitOccupationData() { }

	// RVA: 0x4FAD394 Offset: 0x4FAD394 VA: 0x4FAD394
	private void RefreshMainRole() { }

	// RVA: 0x4FAD7F0 Offset: 0x4FAD7F0 VA: 0x4FAD7F0
	private void SetRoleView(UISprite sprite, UILabel name, UILabel lv, OccupationHistory occupationInfo, bool isMainRole = false) { }

	// RVA: 0x4FADCD0 Offset: 0x4FADCD0 VA: 0x4FADCD0
	private void OnOccupationSwitchBtn() { }

	// RVA: 0x4FADE50 Offset: 0x4FADE50 VA: 0x4FADE50
	private void OnOccupationSwitchMaskBtn() { }

	// RVA: 0x4FAB6B8 Offset: 0x4FAB6B8 VA: 0x4FAB6B8
	private void InitSeasonStatsData() { }

	// RVA: 0x4FABB80 Offset: 0x4FABB80 VA: 0x4FABB80
	private void InitMedalsData() { }

	// RVA: 0x4FADF00 Offset: 0x4FADF00 VA: 0x4FADF00
	private void SetSeasonStatsData(UILabel value, UILabel name, GameObject increaseGo, SeasonReplayUpwardData seasonReplayUpwardData, Animation increaseAnim) { }

	// RVA: 0x4FAE13C Offset: 0x4FAE13C VA: 0x4FAE13C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4FAE21C Offset: 0x4FAE21C VA: 0x4FAE21C Slot: 56
	public void Selected(bool isFirstEnter) { }

	[IteratorStateMachine]
	// RVA: 0x4FAE440 Offset: 0x4FAE440 VA: 0x4FAE440
	private IEnumerator PlayInAnim() { }

	// RVA: 0x4FAE4F4 Offset: 0x4FAE4F4 VA: 0x4FAE4F4 Slot: 57
	public void UnSelected() { }

	// RVA: 0x4FAE604 Offset: 0x4FAE604 VA: 0x4FAE604 Slot: 61
	public void HideView() { }

	// RVA: 0x4FAE6D4 Offset: 0x4FAE6D4 VA: 0x4FAE6D4 Slot: 59
	public void HidePreview() { }

	// RVA: 0x4FAE730 Offset: 0x4FAE730 VA: 0x4FAE730 Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x4FAE78C Offset: 0x4FAE78C VA: 0x4FAE78C
	private void OnStartSeasonBtnClicked() { }

	// RVA: 0x4FAE8B8 Offset: 0x4FAE8B8 VA: 0x4FAE8B8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x4FAE9B0 Offset: 0x4FAE9B0 VA: 0x4FAE9B0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x4FAEB64 Offset: 0x4FAEB64 VA: 0x4FAEB64 Slot: 66
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4FAEC50 Offset: 0x4FAEC50 VA: 0x4FAEC50 Slot: 65
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4FAEE5C Offset: 0x4FAEE5C VA: 0x4FAEE5C Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x4FAEED8 Offset: 0x4FAEED8 VA: 0x4FAEED8 Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x4FAEF4C Offset: 0x4FAEF4C VA: 0x4FAEF4C Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	// RVA: 0x4FAEFA8 Offset: 0x4FAEFA8 VA: 0x4FAEFA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4FAF0B4 Offset: 0x4FAF0B4 VA: 0x4FAF0B4
	private void <InitOccupationData>b__39_5() { }

	[CompilerGenerated]
	// RVA: 0x4FAF244 Offset: 0x4FAF244 VA: 0x4FAF244
	private void <InitOccupationData>b__39_6() { }

	[CompilerGenerated]
	// RVA: 0x4FAF3D4 Offset: 0x4FAF3D4 VA: 0x4FAF3D4
	private void <InitOccupationData>b__39_7() { }

	[CompilerGenerated]
	// RVA: 0x4FAF564 Offset: 0x4FAF564 VA: 0x4FAF564
	private void <InitOccupationData>b__39_8() { }

	[CompilerGenerated]
	// RVA: 0x4FAF6F4 Offset: 0x4FAF6F4 VA: 0x4FAF6F4
	private void <InitOccupationData>b__39_9() { }

	// RVA: 0x4FAF884 Offset: 0x4FAF884 VA: 0x4FAF884
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4FAF88C Offset: 0x4FAF88C VA: 0x4FAF88C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4FAF894 Offset: 0x4FAF894 VA: 0x4FAF894
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x4FAF89C Offset: 0x4FAF89C VA: 0x4FAF89C
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct RoleColorStruct // TypeDefIndex: 27838
{

	// Fields
	public Color RoleBG; // 0x0
	public Color RoleBGLine; // 0x10
	public Color RoleBGLight; // 0x20
	public Color RoleBGLine01; // 0x30
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27839
{

	// Fields
	public static readonly UISeasonReplayBattleStyleController.<>c <>9; // 0x0
	public static Comparison<RankingSeasonLeaderboardInfo> <>9__34_0; // 0x8
	public static Predicate<OccupationHistory> <>9__39_0; // 0x10
	public static Predicate<OccupationHistory> <>9__39_1; // 0x18
	public static Predicate<OccupationHistory> <>9__39_2; // 0x20
	public static Predicate<OccupationHistory> <>9__39_3; // 0x28
	public static Predicate<OccupationHistory> <>9__39_4; // 0x30
	public static Predicate<OccupationHistory> <>9__39_10; // 0x38
	public static Predicate<OccupationHistory> <>9__39_11; // 0x40
	public static Predicate<OccupationHistory> <>9__39_12; // 0x48
	public static Predicate<OccupationHistory> <>9__39_13; // 0x50
	public static Predicate<OccupationHistory> <>9__39_14; // 0x58

	// Methods

	// RVA: 0x4FAF8A4 Offset: 0x4FAF8A4 VA: 0x4FAF8A4
	private static void .cctor() { }

	// RVA: 0x4FAF908 Offset: 0x4FAF908 VA: 0x4FAF908
	public void .ctor() { }

	// RVA: 0x4FAF910 Offset: 0x4FAF910 VA: 0x4FAF910
	internal int <InitLeaderBoardInfo>b__34_0(RankingSeasonLeaderboardInfo a, RankingSeasonLeaderboardInfo b) { }

	// RVA: 0x4FAF9AC Offset: 0x4FAF9AC VA: 0x4FAF9AC
	internal bool <InitOccupationData>b__39_0(OccupationHistory x) { }

	// RVA: 0x4FAF9CC Offset: 0x4FAF9CC VA: 0x4FAF9CC
	internal bool <InitOccupationData>b__39_1(OccupationHistory x) { }

	// RVA: 0x4FAF9EC Offset: 0x4FAF9EC VA: 0x4FAF9EC
	internal bool <InitOccupationData>b__39_2(OccupationHistory x) { }

	// RVA: 0x4FAFA0C Offset: 0x4FAFA0C VA: 0x4FAFA0C
	internal bool <InitOccupationData>b__39_3(OccupationHistory x) { }

	// RVA: 0x4FAFA2C Offset: 0x4FAFA2C VA: 0x4FAFA2C
	internal bool <InitOccupationData>b__39_4(OccupationHistory x) { }

	// RVA: 0x4FAFA4C Offset: 0x4FAFA4C VA: 0x4FAFA4C
	internal bool <InitOccupationData>b__39_10(OccupationHistory x) { }

	// RVA: 0x4FAFA6C Offset: 0x4FAFA6C VA: 0x4FAFA6C
	internal bool <InitOccupationData>b__39_11(OccupationHistory x) { }

	// RVA: 0x4FAFA8C Offset: 0x4FAFA8C VA: 0x4FAFA8C
	internal bool <InitOccupationData>b__39_12(OccupationHistory x) { }

	// RVA: 0x4FAFAAC Offset: 0x4FAFAAC VA: 0x4FAFAAC
	internal bool <InitOccupationData>b__39_13(OccupationHistory x) { }

	// RVA: 0x4FAFACC Offset: 0x4FAFACC VA: 0x4FAFACC
	internal bool <InitOccupationData>b__39_14(OccupationHistory x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayInAnim>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27840
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayBattleStyleController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4FAFAEC Offset: 0x4FAFAEC VA: 0x4FAFAEC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4FAFB18 Offset: 0x4FAFB18 VA: 0x4FAFB18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4FAFB1C Offset: 0x4FAFB1C VA: 0x4FAFB1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4FAFC84 Offset: 0x4FAFC84 VA: 0x4FAFC84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4FAFC8C Offset: 0x4FAFC8C VA: 0x4FAFC8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4FAFCCC Offset: 0x4FAFCCC VA: 0x4FAFCCC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowLeaderBoardInfo>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27841
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayBattleStyleController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4FAFCD4 Offset: 0x4FAFCD4 VA: 0x4FAFCD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4FAFD00 Offset: 0x4FAFD00 VA: 0x4FAFD00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4FAFD04 Offset: 0x4FAFD04 VA: 0x4FAFD04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4FAFF04 Offset: 0x4FAFF04 VA: 0x4FAFF04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4FAFF0C Offset: 0x4FAFF0C VA: 0x4FAFF0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4FAFF4C Offset: 0x4FAFF4C VA: 0x4FAFF4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

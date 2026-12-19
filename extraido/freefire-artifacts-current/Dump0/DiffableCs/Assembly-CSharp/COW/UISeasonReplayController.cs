// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonReplayController : UINavigationController, IUIModelDataChangeObserver, ICombineShare, IShare // TypeDefIndex: 23408
{

	// Fields
	private bool m_SeasonReplayDataAlready; // 0x124
	private bool m_AlreadyClickFirstPage; // 0x125
	private bool m_HasRefreshUIView; // 0x126
	private List<IUISeasonReplayItem> m_ItemControllerList; // 0x128
	private int m_CurSelectIndex; // 0x130
	private int m_PreSelectIndex; // 0x134
	private bool m_IsFinishedSeasonReplay; // 0x138
	private bool m_SeasonReplayV2; // 0x139
	public bool IsInOutAnimPlaying; // 0x13A
	private UISeasonReplayView m_View; // 0x140
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0x148
	private UIModelActivity m_ModelActivity; // 0x150
	private UIModelProfile m_ModelProfile; // 0x158
	private bool m_IsBR; // 0x160
	private bool m_KellyOut; // 0x161
	private const float CannotClickAlpha = 0.4;
	private uint m_Ticket_SEASONREPLAYCLOUD_UIFX; // 0x164
	private uint m_Ticket_SEASONREPLAYCLOUDONCE_UIFX; // 0x168
	private string m_PageTitle; // 0x170
	public string StartSeasonBtnLabelTxt; // 0x178
	private readonly string[] CloseLogName; // 0x180
	private GameObject[] SelectedTabObj; // 0x188
	private Dictionary<int, Type> m_IndexToTypeDic; // 0x190
	private UISeasonReplayUtil m_UISeasonReplayUtil; // 0x198
	private Vector3 HidePos; // 0x1A0
	private Vector3 FirstPagePos; // 0x1AC
	private List<Vector3> ItemTmpPosList; // 0x1B8
	private List<IUISeasonReplayItem> m_validItemControllerList; // 0x1C0
	private bool m_HasShownFirstPage; // 0x1C8
	private uint m_DelayCallId; // 0x1CC
	private uint m_DelayCallSpineId; // 0x1D0

	// Properties
	private List<IUISeasonReplayItem> ValidItemControllerList { get; }

	// Methods

	// RVA: 0x3F65D8C Offset: 0x3F65D8C VA: 0x3F65D8C
	private List<IUISeasonReplayItem> get_ValidItemControllerList() { }

	// RVA: 0x3F66074 Offset: 0x3F66074 VA: 0x3F66074
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F66120 Offset: 0x3F66120 VA: 0x3F66120 Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x3F66FD0 Offset: 0x3F66FD0 VA: 0x3F66FD0
	private IEnumerator ShowCloseBtn() { }

	// RVA: 0x3F670AC Offset: 0x3F670AC VA: 0x3F670AC
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x3F67260 Offset: 0x3F67260 VA: 0x3F67260 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F67340 Offset: 0x3F67340 VA: 0x3F67340
	private void OnAnimOutFinish(string data) { }

	// RVA: 0x3F6750C Offset: 0x3F6750C VA: 0x3F6750C
	private void ShowCurrentChildCtrl() { }

	// RVA: 0x3F67BDC Offset: 0x3F67BDC VA: 0x3F67BDC Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x3F67C3C Offset: 0x3F67C3C VA: 0x3F67C3C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3F68960 Offset: 0x3F68960 VA: 0x3F68960 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3F68AD8 Offset: 0x3F68AD8 VA: 0x3F68AD8 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3F68E38 Offset: 0x3F68E38 VA: 0x3F68E38
	private void OnOverviewBtnClicked() { }

	// RVA: 0x3F69434 Offset: 0x3F69434 VA: 0x3F69434
	private void OnDestinyWeaponBtnClicked() { }

	// RVA: 0x3F6952C Offset: 0x3F6952C VA: 0x3F6952C
	private void OnSocialBtnlBtnClicked() { }

	// RVA: 0x3F69624 Offset: 0x3F69624 VA: 0x3F69624
	public void OnBattleStylelBtnClicked() { }

	// RVA: 0x3F6971C Offset: 0x3F6971C VA: 0x3F6971C
	private void OnNextBtnClicked() { }

	// RVA: 0x3F69974 Offset: 0x3F69974 VA: 0x3F69974
	private void OnFirstPageCloseBtnClicked() { }

	// RVA: 0x3F69A34 Offset: 0x3F69A34 VA: 0x3F69A34
	private void OnFirstPageBtnClicked() { }

	// RVA: 0x3F69C50 Offset: 0x3F69C50 VA: 0x3F69C50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F69D54 Offset: 0x3F69D54 VA: 0x3F69D54
	private void RefreshUIView() { }

	// RVA: 0x3F685B0 Offset: 0x3F685B0 VA: 0x3F685B0
	private void ShowFirstPage() { }

	// RVA: 0x3F68F30 Offset: 0x3F68F30 VA: 0x3F68F30
	private void OnSelectClick(int idx) { }

	// RVA: 0x3F678B8 Offset: 0x3F678B8 VA: 0x3F678B8
	private void RefreshSwitchView() { }

	// RVA: 0x3F69F7C Offset: 0x3F69F7C VA: 0x3F69F7C
	private void RefreshTabSelectState() { }

	// RVA: 0x3F6A144 Offset: 0x3F6A144 VA: 0x3F6A144
	public void OnShareBtnClick() { }

	// RVA: 0x3F6A3D4 Offset: 0x3F6A3D4 VA: 0x3F6A3D4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3F6A630 Offset: 0x3F6A630 VA: 0x3F6A630 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3F6A9B8 Offset: 0x3F6A9B8 VA: 0x3F6A9B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F6AB8C Offset: 0x3F6AB8C VA: 0x3F6AB8C
	public void OnStartSeasonBtnClicked() { }

	// RVA: 0x3F6ACE0 Offset: 0x3F6ACE0 VA: 0x3F6ACE0
	private void DownloadForReplaySocial() { }

	// RVA: 0x3F6ADD8 Offset: 0x3F6ADD8 VA: 0x3F6ADD8
	private void RequestAvatarProfileForSocialReplay() { }

	// RVA: 0x3F6AED4 Offset: 0x3F6AED4 VA: 0x3F6AED4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F6AF90 Offset: 0x3F6AF90 VA: 0x3F6AF90 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F6B1A4 Offset: 0x3F6B1A4 VA: 0x3F6B1A4 Slot: 79
	public CombineScreenshotData OnBeforeCombineScreenshot(int index) { }

	// RVA: 0x3F6B724 Offset: 0x3F6B724 VA: 0x3F6B724 Slot: 80
	public void OnAfterCombineScreenshot(int index) { }

	[IteratorStateMachine]
	// RVA: 0x3F6BD00 Offset: 0x3F6BD00 VA: 0x3F6BD00 Slot: 81
	private IEnumerator GCommon.ICombineShare.PrepareControllerBeforeScreenshot() { }

	// RVA: 0x3F6B9E0 Offset: 0x3F6B9E0 VA: 0x3F6B9E0
	private void AfterCombineShareFinish() { }

	// RVA: 0x3F6B8D0 Offset: 0x3F6B8D0 VA: 0x3F6B8D0
	private void AfterFirstPageScreenShot() { }

	// RVA: 0x3F6B4D8 Offset: 0x3F6B4D8 VA: 0x3F6B4D8
	private CombineScreenshotData BeforeFirstPageScreenShot() { }

	// RVA: 0x3F6BDDC Offset: 0x3F6BDDC VA: 0x3F6BDDC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F6C0D8 Offset: 0x3F6C0D8 VA: 0x3F6C0D8
	private void <OnFirstPageBtnClicked>b__50_0() { }

	[CompilerGenerated]
	// RVA: 0x3F6C1B8 Offset: 0x3F6C1B8 VA: 0x3F6C1B8
	private void <ShowFirstPage>b__53_0() { }

	// RVA: 0x3F6C218 Offset: 0x3F6C218 VA: 0x3F6C218
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F6C220 Offset: 0x3F6C220 VA: 0x3F6C220
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3F6C228 Offset: 0x3F6C228 VA: 0x3F6C228
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x3F6C230 Offset: 0x3F6C230 VA: 0x3F6C230
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3F6C238 Offset: 0x3F6C238 VA: 0x3F6C238
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3F6C240 Offset: 0x3F6C240 VA: 0x3F6C240
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3F6C248 Offset: 0x3F6C248 VA: 0x3F6C248
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3F6C250 Offset: 0x3F6C250 VA: 0x3F6C250
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3F6C258 Offset: 0x3F6C258 VA: 0x3F6C258
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3F6C260 Offset: 0x3F6C260 VA: 0x3F6C260
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23405
{

	// Fields
	public static readonly UISeasonReplayController.<>c <>9; // 0x0
	public static Action <>9__57_0; // 0x8

	// Methods

	// RVA: 0x3F6C268 Offset: 0x3F6C268 VA: 0x3F6C268
	private static void .cctor() { }

	// RVA: 0x3F6C2CC Offset: 0x3F6C2CC VA: 0x3F6C2CC
	public void .ctor() { }

	// RVA: 0x3F6C2D4 Offset: 0x3F6C2D4 VA: 0x3F6C2D4
	internal void <OnShareBtnClick>b__57_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GCommon-ICombineShare-PrepareControllerBeforeScreenshot>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23406
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F6BDB0 Offset: 0x3F6BDB0 VA: 0x3F6BDB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F6C470 Offset: 0x3F6C470 VA: 0x3F6C470 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F6C474 Offset: 0x3F6C474 VA: 0x3F6C474 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F6C6F4 Offset: 0x3F6C6F4 VA: 0x3F6C6F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F6C6FC Offset: 0x3F6C6FC VA: 0x3F6C6FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F6C73C Offset: 0x3F6C73C VA: 0x3F6C73C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowCloseBtn>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23407
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplayController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F67080 Offset: 0x3F67080 VA: 0x3F67080
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F6C744 Offset: 0x3F6C744 VA: 0x3F6C744 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F6C748 Offset: 0x3F6C748 VA: 0x3F6C748 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F6C878 Offset: 0x3F6C878 VA: 0x3F6C878 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F6C880 Offset: 0x3F6C880 VA: 0x3F6C880 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F6C8C0 Offset: 0x3F6C8C0 VA: 0x3F6C8C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

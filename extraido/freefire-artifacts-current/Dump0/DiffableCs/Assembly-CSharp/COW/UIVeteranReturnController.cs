// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVeteranReturnController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23803
{

	// Fields
	private UIVeteranReturnView m_View; // 0xF0
	private UIModelVeteran m_VeteranModel; // 0xF8
	private UIModelGroup m_GroupModel; // 0x100
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0x108
	private UIPopupWindowTopBtnController m_TopBtn; // 0x110
	private List<UIStandardItemMiniController> m_ItemCtrlList; // 0x118
	private List<AwardDesc> m_RewardList; // 0x120
	private List<UIVeteranReturnTagController> tagCtrls; // 0x128
	private JAOINJHFCPM m_ResultMatchMode; // 0x130
	private NDBAPALGBFN m_ResultGameMode; // 0x134
	private List<MapModeData> m_ResultMaps; // 0x138
	private State m_State; // 0x140
	private UIVeteranFirstSignInRewardWndController m_FirstSignInRewardCtrl; // 0x148
	private UIVeteranBarragePanelController m_VeteranBarragePanelCtrl; // 0x150
	private uint m_DelayCall; // 0x158
	private uint m_DelayIn; // 0x15C
	private uint m_DelayClose; // 0x160
	private bool isAttamptToCreatGroup; // 0x164
	private bool m_IsSelectCSSpecial; // 0x165
	public uint player_choice; // 0x168
	private const string SoloLabelKey = "T_40_MF_VETERAN_STARTSOLO";
	private const string GroupLabelKey = "T_40_MF_VETERAN_STARTTEAM";
	private const string RankProtectionBubbleLabelKey = "T_36_P_VETERAN_PROTECT";
	private VeteranModeMainDesc m_VeteranModeMainDesc; // 0x170
	private bool m_HasCloseRewardWnd; // 0x178
	private bool m_VeteranReturnCanGoTo; // 0x179
	private uint m_VeteranReturnGopos; // 0x17C
	private string m_VeteranReturnSubGopos; // 0x180
	public ulong m_StartShowTime; // 0x188

	// Methods

	// RVA: 0x410EED0 Offset: 0x410EED0 VA: 0x410EED0
	public static ResourceID GetResourceID() { }

	// RVA: 0x410EF7C Offset: 0x410EF7C VA: 0x410EF7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x410FD8C Offset: 0x410FD8C VA: 0x410FD8C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x410FDEC Offset: 0x410FDEC VA: 0x410FDEC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4110090 Offset: 0x4110090 VA: 0x4110090 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x411038C Offset: 0x411038C VA: 0x411038C
	private bool IsShowCSSpecialMatchContainer() { }

	// RVA: 0x41104B4 Offset: 0x41104B4 VA: 0x41104B4
	private void ShowFirstSignInReward() { }

	// RVA: 0x411060C Offset: 0x411060C VA: 0x411060C
	private void SetModeSubView() { }

	// RVA: 0x4110AE8 Offset: 0x4110AE8 VA: 0x4110AE8
	private void SetDefaultBg() { }

	// RVA: 0x4110CB8 Offset: 0x4110CB8 VA: 0x4110CB8
	private void SetMainTitleAndTagView() { }

	// RVA: 0x411122C Offset: 0x411122C VA: 0x411122C
	private void ClearTags() { }

	[IteratorStateMachine]
	// RVA: 0x4111434 Offset: 0x4111434 VA: 0x4111434
	private IEnumerator PlaceTagPos() { }

	// RVA: 0x4111528 Offset: 0x4111528 VA: 0x4111528
	private void SetPreGroupView() { }

	// RVA: 0x4111888 Offset: 0x4111888 VA: 0x4111888
	private void SetRightBottomView() { }

	// RVA: 0x4111D1C Offset: 0x4111D1C VA: 0x4111D1C
	private void RefreshRankProtectHint() { }

	// RVA: 0x4111E28 Offset: 0x4111E28 VA: 0x4111E28
	private void RefreshRankProtectionBubble() { }

	// RVA: 0x4111FB4 Offset: 0x4111FB4 VA: 0x4111FB4
	private bool HasRankProtectHint() { }

	// RVA: 0x410F89C Offset: 0x410F89C VA: 0x410F89C
	private void InitViewData() { }

	// RVA: 0x410FAD4 Offset: 0x410FAD4 VA: 0x410FAD4
	private void RefreshUI() { }

	// RVA: 0x4112344 Offset: 0x4112344 VA: 0x4112344
	private void RefreshCSSpecialMatchUI() { }

	// RVA: 0x4112460 Offset: 0x4112460 VA: 0x4112460
	private void ShowBarrage() { }

	// RVA: 0x41125F0 Offset: 0x41125F0 VA: 0x41125F0
	private void OnCSSpecialMatchBtnClick() { }

	// RVA: 0x4112698 Offset: 0x4112698 VA: 0x4112698
	private void OnVeteranReturnSubGOBtnClick() { }

	// RVA: 0x4112A2C Offset: 0x4112A2C VA: 0x4112A2C
	private void ClaimFirstSignInReward() { }

	// RVA: 0x4112158 Offset: 0x4112158 VA: 0x4112158
	private void InitResultGameModeAndMatchMode() { }

	// RVA: 0x4112AA0 Offset: 0x4112AA0 VA: 0x4112AA0
	private bool SetGameModeAndMatchMode() { }

	// RVA: 0x4112DB0 Offset: 0x4112DB0 VA: 0x4112DB0
	private void SoloGameBtnClick() { }

	// RVA: 0x41130F0 Offset: 0x41130F0 VA: 0x41130F0
	private void GroupGameBtnClick() { }

	// RVA: 0x41134B8 Offset: 0x41134B8 VA: 0x41134B8
	private void OnGroupSuccess() { }

	[IDTag(0)]
	// RVA: 0x4113544 Offset: 0x4113544 VA: 0x4113544
	private void OnStartMatchMaking(StartMatchmakingContext param) { }

	[IDTag(1)]
	// RVA: 0x4113608 Offset: 0x4113608 VA: 0x4113608
	private void OnStartMatchMaking(GroupStartNtfContext param) { }

	// RVA: 0x41136CC Offset: 0x41136CC VA: 0x41136CC
	private void OnGameModeUpdate(UiMapModeSelectedContext param) { }

	// RVA: 0x41137B4 Offset: 0x41137B4 VA: 0x41137B4
	private void OnGameModeMainOpen(bool param) { }

	// RVA: 0x411389C Offset: 0x411389C VA: 0x411389C
	private void OnCloseButtonClick() { }

	// RVA: 0x4112780 Offset: 0x4112780 VA: 0x4112780
	private void CloseBtnClick() { }

	// RVA: 0x41139DC Offset: 0x41139DC VA: 0x41139DC Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x4113A4C Offset: 0x4113A4C VA: 0x4113A4C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4113C34 Offset: 0x4113C34 VA: 0x4113C34 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4113DAC Offset: 0x4113DAC VA: 0x4113DAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4113F14 Offset: 0x4113F14 VA: 0x4113F14
	private void <RefreshUI>b__47_0() { }

	[CompilerGenerated]
	// RVA: 0x4113FAC Offset: 0x4113FAC VA: 0x4113FAC
	private void <RefreshUI>b__47_1() { }

	// RVA: 0x4113FBC Offset: 0x4113FBC VA: 0x4113FBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4113FC4 Offset: 0x4113FC4 VA: 0x4113FC4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x4113FCC Offset: 0x4113FCC VA: 0x4113FCC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4113FD4 Offset: 0x4113FD4 VA: 0x4113FD4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4113FDC Offset: 0x4113FDC VA: 0x4113FDC
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23801
{

	// Fields
	public static readonly UIVeteranReturnController.<>c <>9; // 0x0
	public static Converter<MapModeData, uint> <>9__55_0; // 0x8

	// Methods

	// RVA: 0x4113FE4 Offset: 0x4113FE4 VA: 0x4113FE4
	private static void .cctor() { }

	// RVA: 0x4114048 Offset: 0x4114048 VA: 0x4114048
	public void .ctor() { }

	// RVA: 0x4114050 Offset: 0x4114050 VA: 0x4114050
	internal uint <SoloGameBtnClick>b__55_0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlaceTagPos>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23802
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVeteranReturnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4114068 Offset: 0x4114068 VA: 0x4114068
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4114094 Offset: 0x4114094 VA: 0x4114094 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4114098 Offset: 0x4114098 VA: 0x4114098 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x411423C Offset: 0x411423C VA: 0x411423C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4114244 Offset: 0x4114244 VA: 0x4114244 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4114284 Offset: 0x4114284 VA: 0x4114284 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

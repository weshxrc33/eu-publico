// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyStartGameController : UILobbyBaseStartGameController, IUIModelDataChangeObserver // TypeDefIndex: 16953
{

	// Fields
	private const int InviteGroupBoxPanelDepth = 30;
	private bool m_FirstOpenModesPanel; // 0xB8
	private bool m_FirstOpenDifficultyModesPanel; // 0xB9
	private bool m_IsNeedPreStart; // 0xBA
	private bool m_AutoChangeToGroup; // 0xBB
	private UIHippoCrisisLobbyStartGameView m_View; // 0xC0
	private MHDHIJFMCHE m_GroupMode; // 0xC8
	private MHDHIJFMCHE m_CachedGroupMode; // 0xCC
	private BitArrayBoolean m_GroupModeSelectEnable; // 0xD0
	private const uint GroupModeSelectNormalLogic = 1;
	private uint m_StartGameCoolDownResumeDelayID; // 0xD8
	private bool m_NeedChangePanelDepth; // 0xDC
	private int CustomPanelDepth; // 0xE0
	private UIModelUser m_ModelUser; // 0xE8
	private UIModelMapOpeningInfo m_ModelMap; // 0xF0
	private UIModelGroup m_ModelGroup; // 0xF8
	private UIModelCustomRoom m_ModelCustomRoom; // 0x100
	private UIModelInventory m_ModelInventory; // 0x108
	private UIModelMatch m_ModelMatch; // 0x110
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x118
	private UIHippoCrisisLobbyGroupStartGameController m_GroupCtrl; // 0x120
	private UILobbyV2StartGameTeamModesPanelController m_StartGameTeamModesPanelController; // 0x128
	private UIHippoCrisisLobbyDifficultyPanelController m_DifficultyPanelCtrl; // 0x130
	private UIHippoCrisisRankIconController m_HippoCrisisRankIconCtrl; // 0x138
	private uint m_CommonColor; // 0x140
	private uint m_HardColor; // 0x144

	// Properties
	private MapModeData m_SelectedMapData { get; set; }
	private UILobbyV2StartGameTeamModesPanelController StartGameTeamModesPanelController { get; }

	// Methods

	// RVA: 0x2013064 Offset: 0x2013064 VA: 0x2013064
	private MapModeData get_m_SelectedMapData() { }

	// RVA: 0x20130D8 Offset: 0x20130D8 VA: 0x20130D8
	private void set_m_SelectedMapData(MapModeData value) { }

	// RVA: 0x2013158 Offset: 0x2013158 VA: 0x2013158
	private UILobbyV2StartGameTeamModesPanelController get_StartGameTeamModesPanelController() { }

	// RVA: 0x20133C0 Offset: 0x20133C0 VA: 0x20133C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x201346C Offset: 0x201346C VA: 0x201346C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2014AA4 Offset: 0x2014AA4 VA: 0x2014AA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2014C58 Offset: 0x2014C58 VA: 0x2014C58
	public void RefreshCachedUISelectedData() { }

	// RVA: 0x2014F38 Offset: 0x2014F38 VA: 0x2014F38
	private void OnGroupChangeGroupModeNtf(uint groupMode, bool intraTeamDuel) { }

	// RVA: 0x201507C Offset: 0x201507C VA: 0x201507C
	private void OnCreateGroupFail() { }

	// RVA: 0x20152B8 Offset: 0x20152B8 VA: 0x20152B8
	private void OnFefreshAfterRestartMatchMaking() { }

	[IDTag(1)]
	// RVA: 0x20157DC Offset: 0x20157DC VA: 0x20157DC
	private void ChangePublicState(bool isPublic) { }

	[IDTag(0)]
	// RVA: 0x201584C Offset: 0x201584C VA: 0x201584C
	private void ChangePublicState(bool isPublic, bool isManual) { }

	// RVA: 0x2015A34 Offset: 0x2015A34 VA: 0x2015A34
	public void RefreshGroupLeaderView() { }

	[IDTag(1)]
	// RVA: 0x2015C3C Offset: 0x2015C3C VA: 0x2015C3C
	private void ChangeGroupMode(ChangeLobbyGroupContext ctx) { }

	[IDTag(0)]
	// RVA: 0x2015CDC Offset: 0x2015CDC VA: 0x2015CDC
	private void ChangeGroupMode(MHDHIJFMCHE mode, EGroup.CreateFromType fromType = 1) { }

	// RVA: 0x2016A10 Offset: 0x2016A10 VA: 0x2016A10
	private void RevertGroupMode(MHDHIJFMCHE mode) { }

	[IDTag(1)]
	[IteratorStateMachine]
	// RVA: 0x2016ADC Offset: 0x2016ADC VA: 0x2016ADC
	private IEnumerator CloseGroupModePanel(float seconds) { }

	[IDTag(0)]
	// RVA: 0x2016BD0 Offset: 0x2016BD0 VA: 0x2016BD0
	private void CloseGroupModePanel() { }

	// RVA: 0x2016C9C Offset: 0x2016C9C VA: 0x2016C9C
	private void CloseDifficultyPanel() { }

	// RVA: 0x2016D88 Offset: 0x2016D88 VA: 0x2016D88
	private void CloseModeSelectionPanels(string data) { }

	// RVA: 0x201700C Offset: 0x201700C VA: 0x201700C
	private void OnEndMatchMaking(EndMatchmakingContext ctx) { }

	// RVA: 0x20171D4 Offset: 0x20171D4 VA: 0x20171D4
	private void OnMatchmakingShow() { }

	// RVA: 0x201730C Offset: 0x201730C VA: 0x201730C
	private void OnMatchmakingHide() { }

	// RVA: 0x2017404 Offset: 0x2017404 VA: 0x2017404
	private void OnGroupQuit() { }

	// RVA: 0x20174D4 Offset: 0x20174D4 VA: 0x20174D4
	private void OnGroupCreateSuccess() { }

	// RVA: 0x201789C Offset: 0x201789C VA: 0x201789C
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x2017B78 Offset: 0x2017B78 VA: 0x2017B78
	private void OnGroupInfoSync() { }

	// RVA: 0x2017078 Offset: 0x2017078 VA: 0x2017078
	private void SetOverMaskShow(bool show) { }

	// RVA: 0x2014800 Offset: 0x2014800 VA: 0x2014800
	private void RefreshLadderContainerView() { }

	// RVA: 0x2014660 Offset: 0x2014660 VA: 0x2014660
	private void UpdateSelectedGroupModeUI() { }

	// RVA: 0x2017E4C Offset: 0x2017E4C VA: 0x2017E4C
	private void UpdateSelectDifficultyUI(int value) { }

	// RVA: 0x2015318 Offset: 0x2015318 VA: 0x2015318
	private void UpdateSelectedMapModeUI() { }

	// RVA: 0x20175A0 Offset: 0x20175A0 VA: 0x20175A0
	private void OpenGroupUI() { }

	// RVA: 0x20150F8 Offset: 0x20150F8 VA: 0x20150F8
	public void SetDefaultMode() { }

	// RVA: 0x20183FC Offset: 0x20183FC VA: 0x20183FC
	private void OnEnterGameBtnClick() { }

	// RVA: 0x20189C4 Offset: 0x20189C4 VA: 0x20189C4
	private void OnPreStartBtnClick() { }

	// RVA: 0x2018B28 Offset: 0x2018B28 VA: 0x2018B28
	private void OnPreStartBtnClickFromAdjustBtn() { }

	// RVA: 0x2018C8C Offset: 0x2018C8C VA: 0x2018C8C
	private void OnTeamModeBtnClick() { }

	// RVA: 0x2019120 Offset: 0x2019120 VA: 0x2019120
	private void OnAdjustDifficultyModeBtnClick() { }

	// RVA: 0x201954C Offset: 0x201954C VA: 0x201954C
	private void OnLadderBtnClick() { }

	// RVA: 0x2019774 Offset: 0x2019774 VA: 0x2019774
	private void OnPentaBtnClick() { }

	// RVA: 0x2019830 Offset: 0x2019830 VA: 0x2019830
	private void OnSquardBtnClick() { }

	// RVA: 0x20198EC Offset: 0x20198EC VA: 0x20198EC
	private void OnDuoBtnClick() { }

	// RVA: 0x2018394 Offset: 0x2018394 VA: 0x2018394
	private void OnSoloBtnClick() { }

	// RVA: 0x2015AA0 Offset: 0x2015AA0 VA: 0x2015AA0
	private void EnableModeSelectionButtons(bool v) { }

	// RVA: 0x20166DC Offset: 0x20166DC VA: 0x20166DC
	private bool QuitToSolo() { }

	// RVA: 0x20167EC Offset: 0x20167EC VA: 0x20167EC
	private bool CheckGroupMode() { }

	// RVA: 0x20199A8 Offset: 0x20199A8 VA: 0x20199A8 Slot: 56
	public override bool CheckPlayerLimits(MHDHIJFMCHE groupMode, bool showTips = true) { }

	// RVA: 0x2017FE0 Offset: 0x2017FE0 VA: 0x2017FE0
	private bool IsSoloSupported(MapModeData mapData, bool showTips = true) { }

	// RVA: 0x200EDB0 Offset: 0x200EDB0 VA: 0x200EDB0
	public void CloseGroupCtrl() { }

	// RVA: 0x20141A4 Offset: 0x20141A4 VA: 0x20141A4
	public void RefreshRightBottomGroupModeUI() { }

	// RVA: 0x2019F64 Offset: 0x2019F64 VA: 0x2019F64
	private void RefreshStartBtn() { }

	// RVA: 0x201A0C4 Offset: 0x201A0C4 VA: 0x201A0C4
	public UIWidget GetPreStartWidgetForGuide() { }

	// RVA: 0x201A12C Offset: 0x201A12C VA: 0x201A12C
	public UIButton GetEnterGameBtnForGuide() { }

	// RVA: 0x201A194 Offset: 0x201A194 VA: 0x201A194
	public UIWidget GetEnterGameBtnWidgetForGuide() { }

	// RVA: 0x20142A8 Offset: 0x20142A8 VA: 0x20142A8
	private void RefreshDefaultLabelText() { }

	// RVA: 0x201A1FC Offset: 0x201A1FC VA: 0x201A1FC
	private void PreStartCompleted() { }

	// RVA: 0x201A2E0 Offset: 0x201A2E0 VA: 0x201A2E0 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x201A3FC Offset: 0x201A3FC VA: 0x201A3FC Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x201A658 Offset: 0x201A658 VA: 0x201A658
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x201A6F4 Offset: 0x201A6F4 VA: 0x201A6F4
	private void <OnEnterGameBtnClick>b__62_0() { }

	// RVA: 0x201A738 Offset: 0x201A738 VA: 0x201A738
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x201A740 Offset: 0x201A740 VA: 0x201A740
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x201A748 Offset: 0x201A748 VA: 0x201A748
	public bool <>iFixBaseProxy_CheckPlayerLimits(MHDHIJFMCHE P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16951
{

	// Fields
	public static readonly UIHippoCrisisLobbyStartGameController.<>c <>9; // 0x0
	public static Converter<MapModeData, uint> <>9__42_0; // 0x8

	// Methods

	// RVA: 0x201A750 Offset: 0x201A750 VA: 0x201A750
	private static void .cctor() { }

	// RVA: 0x201A7B4 Offset: 0x201A7B4 VA: 0x201A7B4
	public void .ctor() { }

	// RVA: 0x201A7BC Offset: 0x201A7BC VA: 0x201A7BC
	internal uint <ChangeGroupMode>b__42_0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseGroupModePanel>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16952
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public UIHippoCrisisLobbyStartGameController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2016BA4 Offset: 0x2016BA4 VA: 0x2016BA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x201A7D4 Offset: 0x201A7D4 VA: 0x201A7D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x201A7D8 Offset: 0x201A7D8 VA: 0x201A7D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x201A8A4 Offset: 0x201A8A4 VA: 0x201A8A4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x201A8AC Offset: 0x201A8AC VA: 0x201A8AC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x201A8EC Offset: 0x201A8EC VA: 0x201A8EC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

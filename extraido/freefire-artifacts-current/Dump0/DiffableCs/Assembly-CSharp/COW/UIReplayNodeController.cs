// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIReplayNodeController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23272
{

	// Fields
	private UIReplayNodeView m_View; // 0xB0
	private const string FIRST_OPEN_KEY = "FIRST_OPEN_REPLAY_NODE";
	private bool m_IsFirstOpenController; // 0xB8
	private bool m_ReplayEnableWhenOpen; // 0xB9
	private EReplayNodeShowType m_ReplayNodeShowType; // 0xBC
	private List<ReplayMatchAchievementData> mlistReplayMatchAchievementData; // 0xC0
	private uint mCurSelectedAchievementGroup; // 0xC8
	private UIPopMenuSmallControler m_ModeAchievementPopMenuController; // 0xD0
	private List<MobileReplayInfo> replayListData; // 0xD8
	private bool m_IsOnlyShowHighLight; // 0xE0
	private FileInfo m_ZipFileInfo; // 0xE8
	private int m_ReplayUploadIndex; // 0xF0
	private bool m_ShowReplayUploadToggle; // 0xF4

	// Properties
	public int ReplayUploadIndex { get; }
	public bool ShowReplayUploadToggle { get; }

	// Methods

	// RVA: 0x3EDB80C Offset: 0x3EDB80C VA: 0x3EDB80C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EDCAD4 Offset: 0x3EDCAD4 VA: 0x3EDCAD4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EDCC70 Offset: 0x3EDCC70 VA: 0x3EDCC70
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EDCD1C Offset: 0x3EDCD1C VA: 0x3EDCD1C
	private void GenerateAchievementMenuData() { }

	// RVA: 0x3EDD16C Offset: 0x3EDD16C VA: 0x3EDD16C
	private void OnModeHobbySelected(object obj) { }

	// RVA: 0x3EDC1FC Offset: 0x3EDC1FC VA: 0x3EDC1FC
	private void RefershAchievementPopMenu() { }

	// RVA: 0x3EDD93C Offset: 0x3EDD93C VA: 0x3EDD93C
	private bool HasReplayMatchAchievementData(uint group, List<ReplayMatchAchievementData> list) { }

	// RVA: 0x3EDDB50 Offset: 0x3EDDB50 VA: 0x3EDDB50
	public void RefreshReplayData() { }

	// RVA: 0x3EDD408 Offset: 0x3EDD408 VA: 0x3EDD408
	private void RefershReplayView(bool isResetScroll = true) { }

	// RVA: 0x3EDDC9C Offset: 0x3EDDC9C VA: 0x3EDDC9C
	private void UpdateReplayMemory() { }

	// RVA: 0x3EDDF08 Offset: 0x3EDDF08 VA: 0x3EDDF08
	private float FormatPlatformMemory(long value) { }

	// RVA: 0x3EDDF84 Offset: 0x3EDDF84 VA: 0x3EDDF84
	private void OnClickTipsBtn() { }

	// RVA: 0x3EDE0BC Offset: 0x3EDE0BC VA: 0x3EDE0BC
	private void OnToggleBtnClick() { }

	// RVA: 0x3EDE32C Offset: 0x3EDE32C VA: 0x3EDE32C
	private void OnShowReplayTypeClick() { }

	// RVA: 0x3EDE564 Offset: 0x3EDE564 VA: 0x3EDE564
	private void OnHighLightCheckboxBtnClick() { }

	// RVA: 0x3EDE614 Offset: 0x3EDE614 VA: 0x3EDE614
	public void TryRepairReplayInfo() { }

	// RVA: 0x3EDEAA8 Offset: 0x3EDEAA8 VA: 0x3EDEAA8
	private bool CheckIsReplayInfoNotMatchResult(MobileReplayInfo replayInfo) { }

	// RVA: 0x3EDEB1C Offset: 0x3EDEB1C VA: 0x3EDEB1C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3EDEBFC Offset: 0x3EDEBFC VA: 0x3EDEBFC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3EDEC6C Offset: 0x3EDEC6C VA: 0x3EDEC6C Slot: 58
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3EDEDC4 Offset: 0x3EDEDC4 VA: 0x3EDEDC4 Slot: 59
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3EDAFBC Offset: 0x3EDAFBC VA: 0x3EDAFBC
	public int get_ReplayUploadIndex() { }

	// RVA: 0x3EDB01C Offset: 0x3EDB01C VA: 0x3EDB01C
	public bool get_ShowReplayUploadToggle() { }

	// RVA: 0x3EDBF80 Offset: 0x3EDBF80 VA: 0x3EDBF80
	private void InitDebugReplayUpload() { }

	// RVA: 0x3EDEE50 Offset: 0x3EDEE50 VA: 0x3EDEE50
	private void OnEnableUpload() { }

	// RVA: 0x3EDF234 Offset: 0x3EDF234 VA: 0x3EDF234
	private void OnCannotUpload() { }

	// RVA: 0x3EDDBBC Offset: 0x3EDDBBC VA: 0x3EDDBBC
	private void OnUploadReplayIndexChange(int index) { }

	// RVA: 0x3EDEF20 Offset: 0x3EDEF20 VA: 0x3EDEF20
	private void RefreshDebugUploadBtns() { }

	// RVA: 0x3EDF31C Offset: 0x3EDF31C VA: 0x3EDF31C
	private void OnUploadClick() { }

	// RVA: 0x3EDF48C Offset: 0x3EDF48C VA: 0x3EDF48C
	private void GenerateZip() { }

	// RVA: 0x3EDF6AC Offset: 0x3EDF6AC VA: 0x3EDF6AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3EDF770 Offset: 0x3EDF770 VA: 0x3EDF770
	private void <OnUIInit>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x3EDF798 Offset: 0x3EDF798 VA: 0x3EDF798
	private bool <OnModeHobbySelected>b__13_0(ReplayMatchAchievementData x) { }

	[CompilerGenerated]
	// RVA: 0x3EDF7C0 Offset: 0x3EDF7C0 VA: 0x3EDF7C0
	private bool <RefershAchievementPopMenu>b__14_0(ReplayMatchAchievementData x) { }

	// RVA: 0x3EDF7E8 Offset: 0x3EDF7E8 VA: 0x3EDF7E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EDF7F0 Offset: 0x3EDF7F0 VA: 0x3EDF7F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23269
{

	// Fields
	public static readonly UIReplayNodeController.<>c <>9; // 0x0
	public static Predicate<MobileReplayInfo> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x3EF205C Offset: 0x3EF205C VA: 0x3EF205C
	private static void .cctor() { }

	// RVA: 0x3EF20C0 Offset: 0x3EF20C0 VA: 0x3EF20C0
	public void .ctor() { }

	// RVA: 0x3EF20C8 Offset: 0x3EF20C8 VA: 0x3EF20C8
	internal bool <RefershReplayView>b__17_0(MobileReplayInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 23270
{

	// Fields
	public ulong pendingMatchId; // 0x10

	// Methods

	// RVA: 0x3EF2130 Offset: 0x3EF2130 VA: 0x3EF2130
	public void .ctor() { }

	// RVA: 0x3EF2138 Offset: 0x3EF2138 VA: 0x3EF2138
	internal bool <RefershReplayView>b__1(MobileReplayInfo v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 23271
{

	// Fields
	public MobileReplayInfo replayInfo; // 0x10

	// Methods

	// RVA: 0x3EF215C Offset: 0x3EF215C VA: 0x3EF215C
	public void .ctor() { }

	// RVA: 0x3EF2164 Offset: 0x3EF2164 VA: 0x3EF2164
	internal bool <TryRepairReplayInfo>b__0(MatchRecordPersonal v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18369
{

	// Fields
	public const string NAVI_NAME = "T_46_ZZ_PROFILE_PAGENAME";
	public const string LEADERBOARDTITLE_TIP_TITLE = "T_46_ZZ_PROFILE_RANKTITLENAME";
	public const string LEADERBOARDTITLE_TIP_DESC = "T_46_ZZ_PROFILE_RANKTITLEDESC";
	public const string TIP_ONLY_ONE = "T_46_ZZ_PROFILE_MODULEONE";
	public const string TIP_ONLY_FIVE_ACHIEVEMENT = "T_46_ZZ_PROFILE_MODULEFIVE";
	public const string TIP_ONLY_FIVE_PRIVILEGEICON = "T_49_ZZ_PROFILE_KOLICONFIVE";
	public const string DELETE_CONFIRM_TITLE = "T_46_ZZ_PROFILE_RESETNAME";
	public const string DELETE_CONFIRM_DESC = "T_46_ZZ_PROFILE_RESETDESC";
	public const string SAVE_CONFIRM_TITLE = "T_46_ZZ_PROFILE_SAVENAME";
	public const string SAVE_CONFIRM_DESC = "T_46_ZZ_PROFILE_SAVEDESC";
	public const string SAVE_CONFIRM_YES = "T_46_ZZ_PROFILE_SAVECONFIRM";
	public const string SAVE_CONFIRM_NO = "T_46_ZZ_PROFILE_SAVEUNCONFIRM";
	private UIProfileCustomView m_View; // 0x128
	private UIModelProfileCustom m_ModelCustom; // 0x130
	private UIModelAchievement m_ModelAchievement; // 0x138
	private ulong m_SelfAccountID; // 0x140
	private UIProfilePersonProfileInfoController m_PersonInfoCtrl; // 0x148
	private UIProfileCustomCollectionController m_LeftCollectionCtrl; // 0x150
	private UIProfileCustomCellGridController m_LeftGridCtrl; // 0x158
	private UIProfileCustomCellGridController m_RightGridCtrl; // 0x160
	private List<ProfileCustomModuleData> m_LeftGridDataList; // 0x168
	private List<ProfileCustomModuleData> m_RightGridDataList; // 0x170
	private bool m_NeedCalculBoundsCache; // 0x178
	private bool m_DuringDrag; // 0x179
	private ProfileCustomDragTemplate m_ClonedDragTemplate; // 0x180
	protected ProfileCustomModuleData m_ClickData; // 0x188
	private UIModelProfileCustom.EDataSource m_LastVibrateDataSource; // 0x190
	private int m_LastVibrateCellID; // 0x194
	private bool m_DelayOpenChild_Success; // 0x198
	private bool m_LeftReady; // 0x199
	private bool m_RightReady; // 0x19A
	private bool m_Modified; // 0x19B
	private bool m_Modified_ForRevoke; // 0x19C
	private List<ProfileCustomModuleData> m_LeftRevoke; // 0x1A0
	private List<ProfileCustomModuleData> m_RightRevoke; // 0x1A8
	private bool m_LogClick; // 0x1B0
	private bool m_LogDrag; // 0x1B1
	private List<GameObject> m_CacheUIFX_One; // 0x1B8
	private List<GameObject> m_CacheUIFX_Two; // 0x1C0
	private List<GameObject> m_CacheUIFX_Three; // 0x1C8
	private List<GameObject> m_CacheUIFX_Four; // 0x1D0
	private List<GameObject> m_CacheUIFX_Six; // 0x1D8

	// Properties
	private bool m_CanRevoke { get; }

	// Methods

	// RVA: 0x273FB68 Offset: 0x273FB68 VA: 0x273FB68
	private bool get_m_CanRevoke() { }

	// RVA: 0x273FBE8 Offset: 0x273FBE8 VA: 0x273FBE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27403B4 Offset: 0x27403B4 VA: 0x27403B4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x27404C4 Offset: 0x27404C4 VA: 0x27404C4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27405C4 Offset: 0x27405C4 VA: 0x27405C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2740670 Offset: 0x2740670 VA: 0x2740670
	private void Update() { }

	[IteratorStateMachine]
	// RVA: 0x2740304 Offset: 0x2740304 VA: 0x2740304
	private IEnumerator DelayOpenChild() { }

	// RVA: 0x2740A78 Offset: 0x2740A78 VA: 0x2740A78
	private void TryRefreshCellCtrlByModelData() { }

	// RVA: 0x2740E64 Offset: 0x2740E64 VA: 0x2740E64
	private void CalculCachedBounds() { }

	// RVA: 0x2740918 Offset: 0x2740918 VA: 0x2740918
	private void TryVibrate(UIModelProfileCustom.EDataSource source = 0, int cellID = -1, bool forceVib = false) { }

	// RVA: 0x2740F28 Offset: 0x2740F28 VA: 0x2740F28
	private void OnDragStart(ProfileCustomDragTemplate ctx) { }

	// RVA: 0x2741BA0 Offset: 0x2741BA0 VA: 0x2741BA0
	private void OnDragEnd() { }

	// RVA: 0x2742BD8 Offset: 0x2742BD8 VA: 0x2742BD8
	public bool HasCurrentClick() { }

	// RVA: 0x2742C40 Offset: 0x2742C40 VA: 0x2742C40
	public bool SameWithCurrentClickData(ProfileCustomModuleData data) { }

	// RVA: 0x2742CE0 Offset: 0x2742CE0 VA: 0x2742CE0
	private void OnItemClick(ProfileCustomModuleData newData) { }

	// RVA: 0x2742EC8 Offset: 0x2742EC8 VA: 0x2742EC8
	private void OnCellClick(int dataSource, int index) { }

	// RVA: 0x2742FF0 Offset: 0x2742FF0 VA: 0x2742FF0
	private void ProcessClick(ProfileCustomModuleData oldData, UIModelProfileCustom.EDataSource targetGridType, int clickIndex) { }

	// RVA: 0x2742AE4 Offset: 0x2742AE4 VA: 0x2742AE4
	private void Atom_DeleteByDrag(int moduleID, UIModelProfileCustom.EDataSource dataSource) { }

	// RVA: 0x274344C Offset: 0x274344C VA: 0x274344C
	private void Atom_DeleteByClick(ProfileCustomModuleData ctx) { }

	// RVA: 0x2741F94 Offset: 0x2741F94 VA: 0x2741F94
	private void Atom_RemoveThenAdd(ProfileCustomModuleData sourceData, List<ProfileCustomModuleData> targetList, UIProfileCustomCellGridController targetGridCtrl) { }

	// RVA: 0x2743B30 Offset: 0x2743B30 VA: 0x2743B30
	private void Atom_DeleteAllModule() { }

	// RVA: 0x2743DF0 Offset: 0x2743DF0 VA: 0x2743DF0
	private void Atom_AutoFill() { }

	// RVA: 0x2744114 Offset: 0x2744114 VA: 0x2744114
	private void ShowAutoFillTips() { }

	// RVA: 0x27435AC Offset: 0x27435AC VA: 0x27435AC
	private bool NeedCheckCount(ProfileCustomModuleData sourceData, out int limit) { }

	// RVA: 0x2743294 Offset: 0x2743294 VA: 0x2743294
	private void RemoveByModuleIDs(IEnumerable<int> moduleIDs, UIModelProfileCustom.EDataSource source, bool refreshCellUI = false) { }

	// RVA: 0x27443D0 Offset: 0x27443D0 VA: 0x27443D0
	public void ShowDeleteAllConfirmWnd() { }

	// RVA: 0x2740BD0 Offset: 0x2740BD0 VA: 0x2740BD0
	private List<ProfileCustomModuleData> ShallowCopy(List<ProfileCustomModuleData> source) { }

	// RVA: 0x27431F4 Offset: 0x27431F4 VA: 0x27431F4
	private void RecordForRevoke() { }

	// RVA: 0x27441FC Offset: 0x27441FC VA: 0x27441FC
	private void DoRevoke() { }

	// RVA: 0x2743D10 Offset: 0x2743D10 VA: 0x2743D10
	private void RefreshRevokeBtn() { }

	// RVA: 0x27446D4 Offset: 0x27446D4 VA: 0x27446D4
	public void OnClickNewTab() { }

	// RVA: 0x27447D8 Offset: 0x27447D8 VA: 0x27447D8
	private void OnSaveBtn() { }

	// RVA: 0x2744988 Offset: 0x2744988 VA: 0x2744988
	private void ConfirmExit() { }

	// RVA: 0x2744C68 Offset: 0x2744C68 VA: 0x2744C68 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x274483C Offset: 0x274483C VA: 0x274483C
	private void PopThisNavi(bool save) { }

	// RVA: 0x2744DE0 Offset: 0x2744DE0 VA: 0x2744DE0
	public ProfileCustomDragTemplate GetDragTemplate() { }

	// RVA: 0x27412AC Offset: 0x27412AC VA: 0x27412AC
	private void RefreshTips(ProfileCustomModuleData data) { }

	// RVA: 0x2744E48 Offset: 0x2744E48 VA: 0x2744E48
	private void RefreshKOLPrivileges() { }

	// RVA: 0x2745274 Offset: 0x2745274 VA: 0x2745274 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2745400 Offset: 0x2745400 VA: 0x2745400 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x27436F0 Offset: 0x27436F0 VA: 0x27436F0
	private void ShowItemUIFX(ProfileCustomModuleData newItemData, Transform transform) { }

	// RVA: 0x274548C Offset: 0x274548C VA: 0x274548C
	private void PlayUIFXByPosition(Transform root, UIProfileCustomController.UIFXLength style, Vector3[] posArray, bool[] vertical) { }

	// RVA: 0x2745918 Offset: 0x2745918 VA: 0x2745918
	private GameObject CreateUIFXObj(Transform root, UIProfileCustomController.UIFXLength style, Vector3 locPos, bool vertical) { }

	// RVA: 0x2740530 Offset: 0x2740530 VA: 0x2740530
	private void ClearUIFX() { }

	// RVA: 0x2745B5C Offset: 0x2745B5C VA: 0x2745B5C
	private void ClearUIFXList(List<GameObject> list) { }

	// RVA: 0x2744CD0 Offset: 0x2744CD0 VA: 0x2744CD0
	private void SendEventLog() { }

	// RVA: 0x2745D6C Offset: 0x2745D6C VA: 0x2745D6C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2745F3C Offset: 0x2745F3C VA: 0x2745F3C
	private void <ConfirmExit>b__76_0() { }

	[CompilerGenerated]
	// RVA: 0x2745F44 Offset: 0x2745F44 VA: 0x2745F44
	private void <ConfirmExit>b__76_1() { }

	// RVA: 0x2745F4C Offset: 0x2745F4C VA: 0x2745F4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2745F54 Offset: 0x2745F54 VA: 0x2745F54
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2745F5C Offset: 0x2745F5C VA: 0x2745F5C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2745F64 Offset: 0x2745F64 VA: 0x2745F64
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UIFXLength // TypeDefIndex: 18367
{

	// Fields
	public int value__; // 0x0
	public const UIProfileCustomController.UIFXLength One = 1;
	public const UIProfileCustomController.UIFXLength Two = 2;
	public const UIProfileCustomController.UIFXLength Three = 3;
	public const UIProfileCustomController.UIFXLength Four = 4;
	public const UIProfileCustomController.UIFXLength Six = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayOpenChild>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18368
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProfileCustomController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2740A4C Offset: 0x2740A4C VA: 0x2740A4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2745F6C Offset: 0x2745F6C VA: 0x2745F6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2745F70 Offset: 0x2745F70 VA: 0x2745F70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x27466B0 Offset: 0x27466B0 VA: 0x27466B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x27466B8 Offset: 0x27466B8 VA: 0x27466B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x27466F8 Offset: 0x27466F8 VA: 0x27466F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

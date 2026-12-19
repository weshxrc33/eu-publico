// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarInfoLeftController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 19756
{

	// Fields
	private bool m_HasExtend; // 0xAA
	private bool m_IsExtend; // 0xAB
	[CompilerGenerated]
	private bool <IsFolderBtnClick>k__BackingField; // 0xAC
	private int[] m_LastChosenFilterExtend; // 0xB0
	private int[] m_LastChosenFilterShrink; // 0xB8
	private bool m_RefreshListByIconGridUpdate; // 0xC0
	private UIAvatarInfoLeftView m_View; // 0xC8
	private UINewDownloadInfoController m_DownloadCtrl; // 0xD0
	private List<PopMenuData> m_PopMenuList; // 0xD8
	private UIPopMenuSmallControler m_SkillTagPopCtrl; // 0xE0
	private List<string> m_SkillTagStr; // 0xE8
	private UIPopMenuSmallControler m_SkillPropertyPopCtrl; // 0xF0
	private List<string> m_SkillPropertyStr; // 0xF8
	private List<uint> m_SkillTypeEnum; // 0x100
	private int m_SkillTagChoose; // 0x108
	private int m_SkillPropertyChoose; // 0x10C
	private Vector3 ExtendPos; // 0x110
	private Vector3 ShrinkPos; // 0x11C
	private Vector3 NewCharacterGuidePos; // 0x128
	private const int LeftExtendInfoWidth = 540;
	private const int LeftShrinkInfoWidth = 330;
	private const int RightInfoWidth = 380;
	private const int DownloadPosGapWithLeft = 80;
	private const int DownloadOriginalPos = 270;
	private const int FilterWidth = 260;
	private const int SearchEntrenceBtnWidth = 50;
	private int m_ScreenWidth; // 0x134
	private List<AvatarProfile> m_AvatarList; // 0x138
	private List<AvatarProfile> m_FilteredAvatarList; // 0x140
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x148
	private UIModelLoadout m_ModelLoadout; // 0x150
	private UIModelGroup m_ModelGroup; // 0x158
	private UIInput m_CurrentInput; // 0x160
	private bool m_IsSearching; // 0x168
	private bool m_OpenSearchInput; // 0x169
	private bool m_ChangeSearchState; // 0x16A
	private string m_SearchContent; // 0x170
	private int PropertyPopMenuWidth; // 0x178
	private int TagPopMenuWidth; // 0x17C
	private uint m_NewCharacterGuideAvatarID; // 0x180
	private UIAvatarNewCharacterGuideController m_NewCharacterGuideCtrl; // 0x188
	private bool m_HasPendingAvatarRefresh; // 0x190
	private uint m_PendingRefreshAvatarId; // 0x194
	private Coroutine m_AutoScrollCo; // 0x198
	private const float DragScrollDelta = 20;

	// Properties
	public uint CurrentShowAvatar { get; }
	public uint EquipedAvatar { get; }
	public bool IsExtend { get; }
	public bool IsFolderBtnClick { get; set; }

	// Methods

	// RVA: 0x2D286C8 Offset: 0x2D286C8 VA: 0x2D286C8
	public uint get_CurrentShowAvatar() { }

	// RVA: 0x2D28860 Offset: 0x2D28860 VA: 0x2D28860
	public uint get_EquipedAvatar() { }

	// RVA: 0x2D289B4 Offset: 0x2D289B4 VA: 0x2D289B4
	public bool get_IsExtend() { }

	[CompilerGenerated]
	// RVA: 0x2D28A14 Offset: 0x2D28A14 VA: 0x2D28A14
	public bool get_IsFolderBtnClick() { }

	[CompilerGenerated]
	// RVA: 0x2D28A1C Offset: 0x2D28A1C VA: 0x2D28A1C
	private void set_IsFolderBtnClick(bool value) { }

	// RVA: 0x2D28A24 Offset: 0x2D28A24 VA: 0x2D28A24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D28AD0 Offset: 0x2D28AD0 VA: 0x2D28AD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D2AC30 Offset: 0x2D2AC30 VA: 0x2D2AC30
	private void CaculateDownloadCtrlPos(bool extend) { }

	// RVA: 0x2D2ACE4 Offset: 0x2D2ACE4 VA: 0x2D2ACE4
	private void SetRefreshFlag() { }

	// RVA: 0x2D2AD48 Offset: 0x2D2AD48 VA: 0x2D2AD48 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D2AFE0 Offset: 0x2D2AFE0 VA: 0x2D2AFE0 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D2B050 Offset: 0x2D2B050 VA: 0x2D2B050 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D29CD8 Offset: 0x2D29CD8 VA: 0x2D29CD8
	private void InitView() { }

	// RVA: 0x2D2B130 Offset: 0x2D2B130 VA: 0x2D2B130
	private void RefreshOnlyAvatar(uint avatarId) { }

	// RVA: 0x2D2B5A8 Offset: 0x2D2B5A8 VA: 0x2D2B5A8
	public void RefreshDownLoadInfo() { }

	// RVA: 0x2D2A45C Offset: 0x2D2A45C VA: 0x2D2A45C
	public void RefreshExtendLayout() { }

	// RVA: 0x2D2BA08 Offset: 0x2D2BA08 VA: 0x2D2BA08
	public void RefreshAvatarList(bool forceRefresh = false, bool skipSort = false) { }

	// RVA: 0x2D2A8D4 Offset: 0x2D2A8D4 VA: 0x2D2A8D4
	private void RefreshNewCharacterGuide() { }

	// RVA: 0x2D2C6E0 Offset: 0x2D2C6E0 VA: 0x2D2C6E0
	public void SelectCurrentShowAvatar() { }

	// RVA: 0x2D2C444 Offset: 0x2D2C444 VA: 0x2D2C444
	private void RefreshListView(bool forceRefresh = false) { }

	// RVA: 0x2D2C7DC Offset: 0x2D2C7DC VA: 0x2D2C7DC
	private int GetExtendIndex() { }

	// RVA: 0x2D2C93C Offset: 0x2D2C93C VA: 0x2D2C93C
	private int GetShrinkIndex() { }

	// RVA: 0x2D2A96C Offset: 0x2D2A96C VA: 0x2D2A96C
	private void RefreshSetShareLock() { }

	// RVA: 0x2D2CE84 Offset: 0x2D2CE84 VA: 0x2D2CE84
	private void OnRelseaseLockClick() { }

	// RVA: 0x2D2CF48 Offset: 0x2D2CF48 VA: 0x2D2CF48
	private bool IsFilterChangedInDifferentExtendState() { }

	// RVA: 0x2D2D084 Offset: 0x2D2D084 VA: 0x2D2D084
	private void RefreshVisableItemGrid() { }

	// RVA: 0x2D2CA9C Offset: 0x2D2CA9C VA: 0x2D2CA9C
	private void OnFolderBtnClick() { }

	// RVA: 0x2D2D850 Offset: 0x2D2D850 VA: 0x2D2D850
	private void RefreshFilter() { }

	// RVA: 0x2D2E230 Offset: 0x2D2E230 VA: 0x2D2E230
	private void OnKeyartBtnClick() { }

	// RVA: 0x2D2D8C8 Offset: 0x2D2D8C8 VA: 0x2D2D8C8
	private void OnSearchEntrenceBtnClick() { }

	// RVA: 0x2D2E8F0 Offset: 0x2D2E8F0 VA: 0x2D2E8F0
	private void OnClearBtnClick() { }

	// RVA: 0x2D2EA4C Offset: 0x2D2EA4C VA: 0x2D2EA4C
	private void OnSearchBtnClick() { }

	// RVA: 0x2D2EC10 Offset: 0x2D2EC10 VA: 0x2D2EC10
	private void OnSearchQuitBtnClick() { }

	// RVA: 0x2D2ED1C Offset: 0x2D2ED1C VA: 0x2D2ED1C
	private void OnInputChanged() { }

	// RVA: 0x2D2C324 Offset: 0x2D2C324 VA: 0x2D2C324
	private void RefreshFilteredAvatarList() { }

	// RVA: 0x2D2DABC Offset: 0x2D2DABC VA: 0x2D2DABC
	private void RefreshSearchNoResultContainer() { }

	// RVA: 0x2D2EE30 Offset: 0x2D2EE30 VA: 0x2D2EE30
	private void ModifySkillPropertyAvatarList() { }

	// RVA: 0x2D2F290 Offset: 0x2D2F290 VA: 0x2D2F290
	private void ModifySkillTagAvatarList() { }

	// RVA: 0x2D2C298 Offset: 0x2D2C298 VA: 0x2D2C298
	private bool IsFilterChosen() { }

	// RVA: 0x2D29E10 Offset: 0x2D29E10 VA: 0x2D29E10
	private void InitFilterPopMenu() { }

	// RVA: 0x2D2DBE4 Offset: 0x2D2DBE4 VA: 0x2D2DBE4
	private void InitFilterPopMenu2() { }

	// RVA: 0x2D2BEC0 Offset: 0x2D2BEC0 VA: 0x2D2BEC0
	private void ResetPopMenu() { }

	// RVA: 0x2D2F49C Offset: 0x2D2F49C VA: 0x2D2F49C
	private void GenerateSkillPropertyPopMenuData() { }

	// RVA: 0x2D2E3D8 Offset: 0x2D2E3D8 VA: 0x2D2E3D8
	private void OnSkillPropertySelected(object obj) { }

	// RVA: 0x2D2F79C Offset: 0x2D2F79C VA: 0x2D2F79C
	private void GenerateSkillTagPopMenuData() { }

	// RVA: 0x2D2E770 Offset: 0x2D2E770 VA: 0x2D2E770
	private void OnSkillTagSelected(object index) { }

	// RVA: 0x2D2FA9C Offset: 0x2D2FA9C VA: 0x2D2FA9C
	private int GetSortScore(AvatarProfile avatarProfile, AvatarProfile avatarCompare) { }

	// RVA: 0x2D2FCBC Offset: 0x2D2FCBC VA: 0x2D2FCBC
	private int SortAvatarList(AvatarProfile source, AvatarProfile target) { }

	// RVA: 0x2D2FD64 Offset: 0x2D2FD64 VA: 0x2D2FD64 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D30070 Offset: 0x2D30070 VA: 0x2D30070 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D3012C Offset: 0x2D3012C VA: 0x2D3012C
	private bool IsGachaFeaturePopupActive() { }

	// RVA: 0x2D2FFD8 Offset: 0x2D2FFD8 VA: 0x2D2FFD8
	private void TryRefreshAvatarOrDeferByGachaFeature(uint avatarId) { }

	// RVA: 0x2D3030C Offset: 0x2D3030C VA: 0x2D3030C
	private void OnGachaFeatureShowChanged(bool show) { }

	// RVA: 0x2D30428 Offset: 0x2D30428 VA: 0x2D30428
	private void onUpdateNewCharacterGuide() { }

	// RVA: 0x2D30778 Offset: 0x2D30778 VA: 0x2D30778
	private int GetAvatarIndexInAvatarList(uint avatarID) { }

	// RVA: 0x2D30910 Offset: 0x2D30910 VA: 0x2D30910
	public void ScrollToIndexByAvatarID(uint avatarID) { }

	// RVA: 0x2D30A1C Offset: 0x2D30A1C VA: 0x2D30A1C
	private void OnPresetAgentPinStateChanged(int value, bool show) { }

	[IteratorStateMachine]
	// RVA: 0x2D30B18 Offset: 0x2D30B18 VA: 0x2D30B18
	private IEnumerator AutoScrollCo(int value) { }

	// RVA: 0x2D30C0C Offset: 0x2D30C0C VA: 0x2D30C0C
	private void Update() { }

	// RVA: 0x2D30C6C Offset: 0x2D30C6C VA: 0x2D30C6C
	public void .ctor() { }

	// RVA: 0x2D30EF4 Offset: 0x2D30EF4 VA: 0x2D30EF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D30EFC Offset: 0x2D30EFC VA: 0x2D30EFC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SkillProperty // TypeDefIndex: 19751
{

	// Fields
	public int value__; // 0x0
	public const UIAvatarInfoLeftController.SkillProperty All = 0;
	public const UIAvatarInfoLeftController.SkillProperty Active = 1;
	public const UIAvatarInfoLeftController.SkillProperty Inactive = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SortOrder // TypeDefIndex: 19752
{

	// Fields
	public int value__; // 0x0
	public const UIAvatarInfoLeftController.SortOrder BigAvatarId = 0;
	public const UIAvatarInfoLeftController.SortOrder BigSortId = 1;
	public const UIAvatarInfoLeftController.SortOrder GuideAvatar = 2;
	public const UIAvatarInfoLeftController.SortOrder NotOwned = 3;
	public const UIAvatarInfoLeftController.SortOrder TimeLimitOwned = 4;
	public const UIAvatarInfoLeftController.SortOrder Owned = 5;
	public const UIAvatarInfoLeftController.SortOrder StarMarked = 6;
	public const UIAvatarInfoLeftController.SortOrder NewAvatar = 7;
	public const UIAvatarInfoLeftController.SortOrder Equiped = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19753
{

	// Fields
	public static readonly UIAvatarInfoLeftController.<>c <>9; // 0x0
	public static Predicate<AvatarSuit> <>9__60_0; // 0x8

	// Methods

	// RVA: 0x2D30F04 Offset: 0x2D30F04 VA: 0x2D30F04
	private static void .cctor() { }

	// RVA: 0x2D30F68 Offset: 0x2D30F68 VA: 0x2D30F68
	public void .ctor() { }

	// RVA: 0x2D30F70 Offset: 0x2D30F70 VA: 0x2D30F70
	internal bool <RefreshOnlyAvatar>b__60_0(AvatarSuit x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 19754
{

	// Fields
	public UIAvatarInfoLeftController <>4__this; // 0x10
	public List<ResourceID> res_list; // 0x18
	public CSSharedItemData item_data; // 0x20

	// Methods

	// RVA: 0x2D2BA00 Offset: 0x2D2BA00 VA: 0x2D2BA00
	public void .ctor() { }

	// RVA: 0x2D30F88 Offset: 0x2D30F88 VA: 0x2D30F88
	internal void <RefreshDownLoadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollCo>d__108 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19755
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarInfoLeftController <>4__this; // 0x20
	public int value; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D30BE0 Offset: 0x2D30BE0 VA: 0x2D30BE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D31300 Offset: 0x2D31300 VA: 0x2D31300 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D31304 Offset: 0x2D31304 VA: 0x2D31304 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D31610 Offset: 0x2D31610 VA: 0x2D31610 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D31618 Offset: 0x2D31618 VA: 0x2D31618 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D31658 Offset: 0x2D31658 VA: 0x2D31658 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

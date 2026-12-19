// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCellGridController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18323
{

	// Fields
	public const int COLUMN_LIMIT = 6;
	public const int ROW_LIMIT_LEFT = 4;
	public const int ROW_LIMIT_RIGHT = 8;
	private UIProfileCustomCellGridView m_View; // 0xB0
	private UIModelProfileCustom m_ModelProfileCustom; // 0xB8
	private UIModelAchievement m_ModelAchievement; // 0xC0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private int m_MaxRow; // 0xD8
	private int m_MaxColumn; // 0xDC
	private bool m_IsSelf; // 0xE0
	private bool m_InBriefBox; // 0xE1
	private bool m_CanEdit; // 0xE2
	private UIModelProfileCustom.EDataSource m_DataSource; // 0xE4
	private ProfileCustomDragTemplate m_ParentDragTemplate; // 0xE8
	private HashSet<int> m_TempTargetIndexes; // 0xF0
	private List<UIProfileCustomCellController> m_TempTargetCells; // 0xF8
	private UIProfileCustomCellController[] m_CellCtrls; // 0x100
	private Dictionary<uint, UIProfileCustomCellGridController.CtrlManager> m_DictCtrlManager; // 0x108
	private GameObject m_LoadingPrefab; // 0x110
	private ProfileDataPunishSwitchConfig m_ProfileDataPunishConfig; // 0x118

	// Properties
	public bool CanEdit { get; }
	public UIModelProfileCustom.EDataSource DataSource { get; }
	public List<UIProfileCustomCellController> TempTargetCells { get; }

	// Methods

	// RVA: 0x270AE68 Offset: 0x270AE68 VA: 0x270AE68
	public bool get_CanEdit() { }

	// RVA: 0x270AF68 Offset: 0x270AF68 VA: 0x270AF68
	public UIModelProfileCustom.EDataSource get_DataSource() { }

	// RVA: 0x270AFC8 Offset: 0x270AFC8 VA: 0x270AFC8
	public List<UIProfileCustomCellController> get_TempTargetCells() { }

	// RVA: 0x270B028 Offset: 0x270B028 VA: 0x270B028 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x270B798 Offset: 0x270B798 VA: 0x270B798 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x270B8AC Offset: 0x270B8AC VA: 0x270B8AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x270B958 Offset: 0x270B958 VA: 0x270B958
	public void SetDepth(int depth) { }

	// RVA: 0x270B9D4 Offset: 0x270B9D4 VA: 0x270B9D4
	public Transform UIFXParent() { }

	// RVA: 0x270BA3C Offset: 0x270BA3C VA: 0x270BA3C
	public void ShowNetworkBlock(bool show) { }

	[IDTag(1)]
	// RVA: 0x270BCCC Offset: 0x270BCCC VA: 0x270BCCC
	public int PositionToIndex(Vector2Int pos) { }

	[IDTag(0)]
	// RVA: 0x270BD90 Offset: 0x270BD90 VA: 0x270BD90
	public int PositionToIndex(int row, int col) { }

	// RVA: 0x270BE10 Offset: 0x270BE10 VA: 0x270BE10
	public Vector2Int IndexToPosition(int index) { }

	// RVA: 0x270BE98 Offset: 0x270BE98 VA: 0x270BE98
	private bool IsDataValid(ProfileCustomModuleData data) { }

	// RVA: 0x270BF28 Offset: 0x270BF28 VA: 0x270BF28
	private UIProfileCustomCellGridController.EDirtyState GetDataDirtyState(ProfileCustomModuleData data, bool isSelf) { }

	// RVA: 0x270C7A8 Offset: 0x270C7A8 VA: 0x270C7A8
	public List<UIProfileCustomCellGridController.DirtyLog> RefreshViewByModuleData(List<ProfileCustomModuleData> dataList, bool modifyCacheFlag = false) { }

	// RVA: 0x270DDA0 Offset: 0x270DDA0 VA: 0x270DDA0
	public void InitConfig(int row, int column, bool inBriefBox, bool canEdit, bool enableCellClick, bool isSelf, UIModelProfileCustom.EDataSource dataSource, ProfileCustomDragTemplate template) { }

	// RVA: 0x270E254 Offset: 0x270E254 VA: 0x270E254
	public void SetProfileDataPunishConfig(ProfileDataPunishSwitchConfig config) { }

	// RVA: 0x270E2C4 Offset: 0x270E2C4 VA: 0x270E2C4
	public void CalculCellBoundsCache(Transform boundsRelativeTrans) { }

	// RVA: 0x270E3D4 Offset: 0x270E3D4 VA: 0x270E3D4
	public bool RefreshDragTargets(ProfileCustomDragTemplate dragTemplate) { }

	// RVA: 0x270E5C8 Offset: 0x270E5C8 VA: 0x270E5C8
	public bool RefreshClickTargets(ProfileCustomModuleData data, int clickIndex) { }

	// RVA: 0x270C444 Offset: 0x270C444 VA: 0x270C444
	private bool CalculateTempTargets(Vector2Int targetPos, Vector2Int cellSize, bool checkConflict) { }

	// RVA: 0x270D9D4 Offset: 0x270D9D4 VA: 0x270D9D4
	public void ClearTargetCells() { }

	// RVA: 0x270E6C0 Offset: 0x270E6C0 VA: 0x270E6C0
	public void DeleteDataIDs(IEnumerable<int> dataIDs, bool refreshCellUI) { }

	// RVA: 0x270D65C Offset: 0x270D65C VA: 0x270D65C
	public UIBaseController RecordDataToCells(ProfileCustomModuleData data, List<UIProfileCustomCellController> target) { }

	// RVA: 0x270D46C Offset: 0x270D46C VA: 0x270D46C
	public void DeleteAll(bool refreshCell = true) { }

	// RVA: 0x270DAC4 Offset: 0x270DAC4 VA: 0x270DAC4
	public void RefreshCellStyle(bool useTempTarget) { }

	// RVA: 0x270F1D8 Offset: 0x270F1D8 VA: 0x270F1D8
	public void RefreshCellDuringDrag(int dataSource, int index) { }

	// RVA: 0x270F2F8 Offset: 0x270F2F8 VA: 0x270F2F8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x270F938 Offset: 0x270F938 VA: 0x270F938 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x270B36C Offset: 0x270B36C VA: 0x270B36C
	private void InitCtrlManagers() { }

	// RVA: 0x270EC08 Offset: 0x270EC08 VA: 0x270EC08
	private UIProfileCustomCollectionItemBaseController OpenItemCtrl(ProfileCollectionItemTemplate eCtrlType) { }

	// RVA: 0x270FAA4 Offset: 0x270FAA4 VA: 0x270FAA4
	public void .ctor() { }

	// RVA: 0x270FC08 Offset: 0x270FC08 VA: 0x270FC08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x270FC10 Offset: 0x270FC10 VA: 0x270FC10
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CtrlManager // TypeDefIndex: 18320
{

	// Fields
	public ProfileCollectionItemTemplate ItemTemplate; // 0x10
	public List<UIProfileCustomCollectionItemBaseController> NormalList; // 0x18
	public List<UIProfileCustomCollectionItemBaseController> CacheList; // 0x20

	// Methods

	// RVA: 0x270E9B8 Offset: 0x270E9B8 VA: 0x270E9B8
	public bool CacheOne(int index) { }

	// RVA: 0x270EFD8 Offset: 0x270EFD8 VA: 0x270EFD8
	public void CacheAll() { }

	// RVA: 0x270F9F4 Offset: 0x270F9F4 VA: 0x270F9F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDirtyState // TypeDefIndex: 18321
{

	// Fields
	public int value__; // 0x0
	public const UIProfileCustomCellGridController.EDirtyState Not = 0;
	public const UIProfileCustomCellGridController.EDirtyState Template = 1;
	public const UIProfileCustomCellGridController.EDirtyState Position = 2;
	public const UIProfileCustomCellGridController.EDirtyState EvoGunSkin = 3;
	public const UIProfileCustomCellGridController.EDirtyState EvoGunProficiency = 4;
	public const UIProfileCustomCellGridController.EDirtyState BundleOpened = 5;
	public const UIProfileCustomCellGridController.EDirtyState BadgeInvalid = 6;
	public const UIProfileCustomCellGridController.EDirtyState BigEventAchievementNotOpen = 7;
	public const UIProfileCustomCellGridController.EDirtyState WeaponProficiencyWithInvalidSkin = 8;
	public const UIProfileCustomCellGridController.EDirtyState SocialMediaUnlinked = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DirtyLog // TypeDefIndex: 18322
{

	// Fields
	public ProfileCustomModuleData Data; // 0x10
	public UIProfileCustomCellGridController.EDirtyState DirtyState; // 0x18

	// Methods

	// RVA: 0x270D654 Offset: 0x270D654 VA: 0x270D654
	public void .ctor() { }
}

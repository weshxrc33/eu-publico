// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITitleShowController : UIBaseController, IEasyList // TypeDefIndex: 23586
{

	// Fields
	[CompilerGenerated]
	private uint <SelectedTitleId>k__BackingField; // 0xAC
	[CompilerGenerated]
	private uint <PendingToShowId>k__BackingField; // 0xB0
	private TitleInfo m_SelectedInfo; // 0xB8
	private TitleInfo m_PendingInfo; // 0xC0
	private ETitleBtnState m_TitleBtnState; // 0xC8
	private UIModelCollection m_ModelCollection; // 0xD0
	private UITitleShowView m_View; // 0xD8
	private UIProfilePlayerPreferenceSettingPopWndController m_parent; // 0xE0
	private UIModelAchievement m_ModelAchievement; // 0xE8
	private UIPopMenuSmallControler m_QualityFilterCtrl; // 0xF0
	private List<PopMenuData> m_QualityFilterPopDatas; // 0xF8
	private int m_CurrentQualityFilterType; // 0x100
	private int m_FilterTitleLeftAnchor; // 0x104
	private HashSet<int> m_AvailableQualityTypes; // 0x108
	private Dictionary<int, string> m_QualityFilterKeyDict; // 0x110
	private Dictionary<int, uint> m_QualityFilterColorDict; // 0x118

	// Properties
	public uint SelectedTitleId { get; set; }
	public uint PendingToShowId { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x403C064 Offset: 0x403C064 VA: 0x403C064
	public uint get_SelectedTitleId() { }

	[CompilerGenerated]
	// RVA: 0x403C06C Offset: 0x403C06C VA: 0x403C06C
	private void set_SelectedTitleId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x403C074 Offset: 0x403C074 VA: 0x403C074
	public uint get_PendingToShowId() { }

	[CompilerGenerated]
	// RVA: 0x403C07C Offset: 0x403C07C VA: 0x403C07C
	private void set_PendingToShowId(uint value) { }

	// RVA: 0x403C084 Offset: 0x403C084 VA: 0x403C084
	public static ResourceID GetResourceID() { }

	// RVA: 0x403C130 Offset: 0x403C130 VA: 0x403C130 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x403CAA4 Offset: 0x403CAA4 VA: 0x403CAA4
	public void SetParent(UIProfilePlayerPreferenceSettingPopWndController parent) { }

	// RVA: 0x403CB0C Offset: 0x403CB0C VA: 0x403CB0C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x403C438 Offset: 0x403C438 VA: 0x403C438
	private void InitPendingToShowId() { }

	// RVA: 0x403C54C Offset: 0x403C54C VA: 0x403C54C
	private void InitTitleShowPanel() { }

	// RVA: 0x403BED4 Offset: 0x403BED4 VA: 0x403BED4
	public void OnTitleItemClick(TitleInfo info) { }

	// RVA: 0x403CFB4 Offset: 0x403CFB4 VA: 0x403CFB4
	private void OnTitleBtnClick() { }

	// RVA: 0x403CC24 Offset: 0x403CC24 VA: 0x403CC24
	private void RefreshTitleDesc() { }

	// RVA: 0x403D234 Offset: 0x403D234 VA: 0x403D234
	private void RefreshItemView() { }

	// RVA: 0x403CEB4 Offset: 0x403CEB4 VA: 0x403CEB4
	private void RefreshTitleBtnView() { }

	// RVA: 0x403CB84 Offset: 0x403CB84 VA: 0x403CB84
	private void InitTitleBtnState() { }

	// RVA: 0x403D448 Offset: 0x403D448 VA: 0x403D448
	private void ChangeTitleBtnState() { }

	// RVA: 0x403D4CC Offset: 0x403D4CC VA: 0x403D4CC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x403D5AC Offset: 0x403D5AC VA: 0x403D5AC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x403C6BC Offset: 0x403C6BC VA: 0x403C6BC
	private void SetQualityFilter(int currentQualityFilterType) { }

	// RVA: 0x403D61C Offset: 0x403D61C VA: 0x403D61C
	private void UpdateAvailableQualityTypes() { }

	// RVA: 0x403DAE0 Offset: 0x403DAE0 VA: 0x403DAE0
	private void OnQualityFilterClick() { }

	// RVA: 0x403DF78 Offset: 0x403DF78 VA: 0x403DF78
	private void OnQualityTypeSelected(object obj) { }

	// RVA: 0x403D980 Offset: 0x403D980 VA: 0x403D980
	public int GetItemQualityFilterType(byte quality) { }

	// RVA: 0x403DA28 Offset: 0x403DA28 VA: 0x403DA28
	public int GetItemClassTypeFilterType(uint classType) { }

	// RVA: 0x403E424 Offset: 0x403E424 VA: 0x403E424
	public void .ctor() { }

	// RVA: 0x403E858 Offset: 0x403E858 VA: 0x403E858
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x403E860 Offset: 0x403E860 VA: 0x403E860
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeMapPickItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20989
{

	// Fields
	private UIModelMapOpeningInfo m_ModelMap; // 0xB0
	private UIModelLadderMatch m_LadderMatch; // 0xB8
	private UIModelCSLadderMatch m_CSLadderMatch; // 0xC0
	private UIGameModeMapPickItemView m_View; // 0xC8
	private UIGameModeMapPickItemController.LockType m_LockType; // 0xD0
	private bool m_Selected; // 0xD4
	public bool forchMatch; // 0xD5
	public MapModeData MapData; // 0xD8
	private UINewDownloadInfoController m_DownloadCtrl; // 0xE0
	private List<uint> m_RankLimitMapList; // 0xE8
	private uint m_ModeMaxLadder; // 0xF0
	private uint m_ModeUnLockLevel; // 0xF4
	private bool m_ShowFrame; // 0xF8

	// Properties
	private bool IsLock { get; }

	// Methods

	// RVA: 0x335E76C Offset: 0x335E76C VA: 0x335E76C
	private bool get_IsLock() { }

	// RVA: 0x335E7D4 Offset: 0x335E7D4 VA: 0x335E7D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x335E880 Offset: 0x335E880 VA: 0x335E880 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x335ED6C Offset: 0x335ED6C VA: 0x335ED6C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x335EE28 Offset: 0x335EE28 VA: 0x335EE28 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x335F470 Offset: 0x335F470 VA: 0x335F470
	public void SetData(MapModeData data) { }

	// RVA: 0x335FCEC Offset: 0x335FCEC VA: 0x335FCEC
	private bool MapIsInRankLImit() { }

	// RVA: 0x335FE84 Offset: 0x335FE84 VA: 0x335FE84
	private UIGameModeMapPickItemController.LockType GetLockType() { }

	// RVA: 0x335F3F8 Offset: 0x335F3F8 VA: 0x335F3F8
	private void RefreshRankMap() { }

	// RVA: 0x335FF40 Offset: 0x335FF40 VA: 0x335FF40
	public void RefreshViewByRankMap() { }

	// RVA: 0x3360570 Offset: 0x3360570 VA: 0x3360570
	public void TrySelect() { }

	// RVA: 0x3360B88 Offset: 0x3360B88 VA: 0x3360B88
	public void TryUnselect() { }

	// RVA: 0x335FA0C Offset: 0x335FA0C VA: 0x335FA0C
	public bool IsSelected() { }

	// RVA: 0x335F058 Offset: 0x335F058 VA: 0x335F058
	private void RefreshView() { }

	// RVA: 0x335F310 Offset: 0x335F310 VA: 0x335F310
	private void RefreshForceMatch() { }

	// RVA: 0x3360EE4 Offset: 0x3360EE4 VA: 0x3360EE4
	private void RefreshDownloadState() { }

	// RVA: 0x33614A4 Offset: 0x33614A4 VA: 0x33614A4
	private void OnClickDownload() { }

	// RVA: 0x3360D20 Offset: 0x3360D20 VA: 0x3360D20
	private bool RefreshLock() { }

	// RVA: 0x33611B4 Offset: 0x33611B4 VA: 0x33611B4
	private void RefreshTopView() { }

	// RVA: 0x3361580 Offset: 0x3361580 VA: 0x3361580
	private void RefreshOpenTime() { }

	// RVA: 0x33605E4 Offset: 0x33605E4 VA: 0x33605E4
	private void OnClickBtnPick() { }

	// RVA: 0x3361784 Offset: 0x3361784 VA: 0x3361784
	private void OnMapProtectionClick() { }

	// RVA: 0x3361370 Offset: 0x3361370 VA: 0x3361370
	private List<ResourceID> GetNeedDownloadMapResList() { }

	// RVA: 0x3360C08 Offset: 0x3360C08 VA: 0x3360C08
	public bool CanPick() { }

	// RVA: 0x33619BC Offset: 0x33619BC VA: 0x33619BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3361A84 Offset: 0x3361A84 VA: 0x3361A84
	private bool <IsSelected>b__27_0(MapModeData x) { }

	// RVA: 0x3361AB8 Offset: 0x3361AB8 VA: 0x3361AB8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LockType // TypeDefIndex: 20988
{

	// Fields
	public int value__; // 0x0
	public const UIGameModeMapPickItemController.LockType None = 0;
	public const UIGameModeMapPickItemController.LockType Rank = 1;
	public const UIGameModeMapPickItemController.LockType Level = 2;
}

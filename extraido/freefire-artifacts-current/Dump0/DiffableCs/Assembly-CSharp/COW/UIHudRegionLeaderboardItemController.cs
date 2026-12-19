// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudRegionLeaderboardItemController : UIEasyListItemController // TypeDefIndex: 21877
{

	// Fields
	private UIHudRegionLeaderboardItemView m_View; // 0xC8
	private object m_CurData; // 0xD0
	private GameModeStatsConfigManager.GameModeStatsConfig m_Config; // 0xD8

	// Methods

	// RVA: 0x382E9B4 Offset: 0x382E9B4 VA: 0x382E9B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x382EA60 Offset: 0x382EA60 VA: 0x382EA60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x382ECE8 Offset: 0x382ECE8 VA: 0x382ECE8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x382F5F4 Offset: 0x382F5F4 VA: 0x382F5F4
	private void RefreshRankIcon(int rank, int peakRankPos) { }

	// RVA: 0x382F820 Offset: 0x382F820 VA: 0x382F820 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x383002C Offset: 0x383002C VA: 0x383002C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x382F8A8 Offset: 0x382F8A8 VA: 0x382F8A8
	private void OnNameBtnClick() { }

	// RVA: 0x38300AC Offset: 0x38300AC VA: 0x38300AC
	public void .ctor() { }

	// RVA: 0x38300B4 Offset: 0x38300B4 VA: 0x38300B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38300BC Offset: 0x38300BC VA: 0x38300BC
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x38300C4 Offset: 0x38300C4 VA: 0x38300C4
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CurMatchPlayerInfo // TypeDefIndex: 21875
{

	// Fields
	public ulong UserID; // 0x10
	public HMGPJFPFGNN PlayerID; // 0x18
	public string NickName; // 0x30
	public int Kill; // 0x38
	public int Death; // 0x3C
	public int Rank; // 0x40
	public int PeakRankPos; // 0x44
	public Dictionary<uint, float> PersistentDataDic; // 0x48

	// Methods

	// RVA: 0x38300CC Offset: 0x38300CC VA: 0x38300CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RegionRankPlayerInfo // TypeDefIndex: 21876
{

	// Fields
	public ulong UserID; // 0x10
	public string NickName; // 0x18
	public int Rank; // 0x20
	public int PeakRankPos; // 0x24
	public Dictionary<uint, float> PersistentDataDic; // 0x28

	// Methods

	// RVA: 0x3830158 Offset: 0x3830158 VA: 0x3830158
	public void .ctor() { }
}

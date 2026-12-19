// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSLoadoutAttackSetDataManager : SingletonModule<CSLoadoutAttackSetDataManager> // TypeDefIndex: 11400
{

	// Fields
	public Dictionary<uint, CSLoadoutAttackSetData> m_CSLoadoutAttackSetDataDic; // 0x18

	// Methods

	// RVA: 0x47599A0 Offset: 0x47599A0 VA: 0x47599A0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4759D50 Offset: 0x4759D50 VA: 0x4759D50 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4759DE8 Offset: 0x4759DE8 VA: 0x4759DE8
	public CSLoadoutAttackSetData GetDataById(uint id) { }

	// RVA: 0x4759EC8 Offset: 0x4759EC8 VA: 0x4759EC8
	public CSLoadoutAttackSetData GetDataByItemId(uint itemId) { }

	// RVA: 0x4759F98 Offset: 0x4759F98 VA: 0x4759F98
	public CSLoadoutAttackSetData GetRelatedDataByItemId(uint itemId) { }

	// RVA: 0x475A018 Offset: 0x475A018 VA: 0x475A018
	public CSLoadoutAttackSetData GetRelatedDataByReplacerItemId(uint replacerItemId) { }

	// RVA: 0x475A344 Offset: 0x475A344 VA: 0x475A344
	public bool IsSameReinforceData(uint itemIdA, uint itemIdB) { }

	// RVA: 0x475A3DC Offset: 0x475A3DC VA: 0x475A3DC
	public uint GetReinforceCostTokenByItemId(uint itemId, uint curReinforceCount) { }

	// RVA: 0x475A4F4 Offset: 0x475A4F4 VA: 0x475A4F4
	public void .ctor() { }
}

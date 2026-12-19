// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBarrage : UIBaseModel // TypeDefIndex: 25366
{

	// Fields
	private Dictionary<uint, Type> EBarrageTypeToUITypeDic; // 0x20
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x28
	private UIModelRelationShip m_ModelRelation; // 0x30
	private Dictionary<uint, BarrageConfigData> m_BarrageLauncherConfigDict; // 0x38
	private Dictionary<uint, Dictionary<uint, HashSet<int>>> m_BarrageRowToTypeDict; // 0x40
	public const uint PropID_BarrageDataExist = 1;

	// Properties
	private UIModelClanWarV2 ModelClanWarV2 { get; }
	private UIModelRelationShip ModelRelation { get; }
	private Dictionary<uint, BarrageConfigData> BarrageLauncherConfigDict { get; }
	private Dictionary<uint, Dictionary<uint, HashSet<int>>> BarrageRowToTypeDict { get; }

	// Methods

	// RVA: 0x4696674 Offset: 0x4696674 VA: 0x4696674
	private UIModelClanWarV2 get_ModelClanWarV2() { }

	// RVA: 0x4696744 Offset: 0x4696744 VA: 0x4696744
	private UIModelRelationShip get_ModelRelation() { }

	// RVA: 0x4696814 Offset: 0x4696814 VA: 0x4696814
	private Dictionary<uint, BarrageConfigData> get_BarrageLauncherConfigDict() { }

	// RVA: 0x4696978 Offset: 0x4696978 VA: 0x4696978
	private Dictionary<uint, Dictionary<uint, HashSet<int>>> get_BarrageRowToTypeDict() { }

	// RVA: 0x4696FA0 Offset: 0x4696FA0 VA: 0x4696FA0 Slot: 6
	public override uint GetModelType() { }

	[IDTag(0)]
	// RVA: 0x4697000 Offset: 0x4697000 VA: 0x4697000
	public HashSet<int> GetEBarrageTypesByRowId(int barrageType, uint rowId) { }

	[IDTag(1)]
	// RVA: 0x4697120 Offset: 0x4697120 VA: 0x4697120
	public HashSet<int> GetEBarrageTypesByRowId(HashSet<int> barrageTypes, uint rowId) { }

	// RVA: 0x4697364 Offset: 0x4697364 VA: 0x4697364
	public Type GetControllerTypeByEBarrageType(EBarrageType barrageType) { }

	// RVA: 0x4697430 Offset: 0x4697430 VA: 0x4697430
	public BarrageSingleConfig GetBarrageOneRowConfigByTypeAndRowId(EBarrageType barrageType, uint rowId) { }

	// RVA: 0x4697558 Offset: 0x4697558 VA: 0x4697558
	public void CheckIsExistBarrageData() { }

	// RVA: 0x4697638 Offset: 0x4697638 VA: 0x4697638
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerGrowPathData // TypeDefIndex: 24934
{

	// Fields
	public int Index; // 0x10
	public uint Level; // 0x14
	public float Progress; // 0x18
	public NewPlayerGrowPathNodeState NodeState; // 0x1C
	public NewPlayerGrowPathDataType Type; // 0x20
	public AwardDesc AwardItemDisplay; // 0x28
	public List<AwardDesc> AwardItemList; // 0x30
	public string AwardIcon; // 0x38
	public string AwardIconBig; // 0x40
	public string SystemIconName; // 0x48
	public string SystemTitle; // 0x50
	public string SystemDetail; // 0x58

	// Properties
	public EInventory.AwardType AwardType { get; }

	// Methods

	// RVA: 0x455BE28 Offset: 0x455BE28 VA: 0x455BE28
	public EInventory.AwardType get_AwardType() { }

	// RVA: 0x455BEA0 Offset: 0x455BEA0 VA: 0x455BEA0
	public void .ctor() { }
}

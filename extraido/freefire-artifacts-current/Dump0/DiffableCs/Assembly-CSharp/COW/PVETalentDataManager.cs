// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PVETalentDataManager : SingletonModule<PVETalentDataManager> // TypeDefIndex: 24982
{

	// Fields
	private Dictionary<uint, PVETalentConifgData> m_TalentConfigDict; // 0x18
	private Dictionary<uint, List<uint>> m_HgSnowTalentGroupItemDict; // 0x20
	private List<uint> m_HgSnowTalentGroupList; // 0x28

	// Properties
	public Dictionary<uint, List<uint>> HgSnowTalentGroupItemDict { get; }
	public List<uint> HgSnowTalentGroupList { get; }

	// Methods

	// RVA: 0x4577000 Offset: 0x4577000 VA: 0x4577000
	public Dictionary<uint, List<uint>> get_HgSnowTalentGroupItemDict() { }

	// RVA: 0x4577058 Offset: 0x4577058 VA: 0x4577058
	public List<uint> get_HgSnowTalentGroupList() { }

	// RVA: 0x45770B8 Offset: 0x45770B8 VA: 0x45770B8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4577730 Offset: 0x4577730 VA: 0x4577730
	public PVETalentConifgData GetPVETalentConifgData(uint id) { }

	// RVA: 0x45777EC Offset: 0x45777EC VA: 0x45777EC
	public Dictionary<uint, PVETalentConifgData> GetAllTalentConfigDict() { }

	// RVA: 0x4577844 Offset: 0x4577844 VA: 0x4577844 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45778D4 Offset: 0x45778D4 VA: 0x45778D4
	public uint GetHuntingGroundTokenId() { }

	// RVA: 0x4577AA8 Offset: 0x4577AA8 VA: 0x4577AA8
	public void .ctor() { }
}

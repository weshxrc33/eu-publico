// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesSetIDDataManager : SingletonModule<ClothesSetIDDataManager> // TypeDefIndex: 24773
{

	// Fields
	private bool m_IsLoaded; // 0x12
	private Dictionary<uint, uint> m_DictClothesSetIDToLikeItemID; // 0x18
	private Dictionary<uint, uint> m_DictLikeItemIDToClothesSetID; // 0x20
	private List<uint> m_SetIDList; // 0x28
	private Dictionary<uint, List<uint>> m_DictClothesSetIdToLinkSetId; // 0x30
	private Dictionary<uint, uint> m_DictLinkSetIDToClothesSetID; // 0x38

	// Methods

	// RVA: 0x44DE460 Offset: 0x44DE460 VA: 0x44DE460 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44DE4C0 Offset: 0x44DE4C0 VA: 0x44DE4C0
	private void LoadData() { }

	// RVA: 0x44DEA2C Offset: 0x44DEA2C VA: 0x44DEA2C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44DEB24 Offset: 0x44DEB24 VA: 0x44DEB24
	public uint GetClothesIDByClothesSetID(uint clothesSetID) { }

	// RVA: 0x44DEBF0 Offset: 0x44DEBF0 VA: 0x44DEBF0
	public List<uint> GetAllSetIDList() { }

	// RVA: 0x44DEC58 Offset: 0x44DEC58 VA: 0x44DEC58
	public List<uint> GetLikeItemIDListBySetIDList(List<uint> setIDList) { }

	// RVA: 0x44DEFB8 Offset: 0x44DEFB8 VA: 0x44DEFB8
	public uint GetClothesSetIDByLikeItemID(uint likeItemID) { }

	// RVA: 0x44DF08C Offset: 0x44DF08C VA: 0x44DF08C
	public List<uint> GetLinkSetIdListByClothesSetID(uint clothesSetID) { }

	// RVA: 0x44DF160 Offset: 0x44DF160 VA: 0x44DF160
	public uint GetClothesSetIDByLinkSetID(uint linkSetID) { }

	// RVA: 0x44DF234 Offset: 0x44DF234 VA: 0x44DF234
	public void .ctor() { }
}

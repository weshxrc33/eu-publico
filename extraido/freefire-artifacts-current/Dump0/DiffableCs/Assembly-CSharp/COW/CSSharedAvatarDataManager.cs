// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedAvatarDataManager : SingletonModule<CSSharedAvatarDataManager> // TypeDefIndex: 14635
{

	// Fields
	private Dictionary<uint, CSSharedAvatarData> m_dictIdToAvatarData; // 0x18
	private Dictionary<int, List<CSSharedAvatarData>> m_dictGenderToAvatarData; // 0x20
	private List<uint> m_DefaultPVEWeapons; // 0x28
	private List<CSSharedAvatarData> m_AvatarDataList; // 0x30
	private Dictionary<uint, int> m_FemaleWardrobeeReceipeDict; // 0x38
	private Dictionary<uint, int> m_FemaleWardrobeReceipeDictInGame; // 0x40
	private Dictionary<uint, int> m_MaleWardrobeReceipeDict; // 0x48
	private Dictionary<uint, int> m_MaleWardrobeReceipeDictInGame; // 0x50
	private List<ResourceID> m_resourceIDList; // 0x58

	// Methods

	// RVA: 0x1675428 Offset: 0x1675428 VA: 0x1675428
	public void MultiThreadLoad(object o) { }

	// RVA: 0x1675D40 Offset: 0x1675D40 VA: 0x1675D40
	public void MultiThreadInit() { }

	// RVA: 0x1675D98 Offset: 0x1675D98 VA: 0x1675D98 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1675ED0 Offset: 0x1675ED0 VA: 0x1675ED0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x167562C Offset: 0x167562C VA: 0x167562C
	private void LoadCSVData() { }

	// RVA: 0x1675F24 Offset: 0x1675F24 VA: 0x1675F24
	public CSSharedAvatarData FindCSSharedAvatarDataById(uint InId) { }

	// RVA: 0x1675FE8 Offset: 0x1675FE8 VA: 0x1675FE8
	public void SetDefaultAvatarReceipe(bool isFemale, bool inLobby, uint wardrobeType, int receipe) { }

	// RVA: 0x1676100 Offset: 0x1676100 VA: 0x1676100
	public int GetDefaultAvatarReceipeByWardrobe(bool isFemale, bool isLobby, uint wardrobeType) { }

	// RVA: 0x1676278 Offset: 0x1676278 VA: 0x1676278
	public bool IsAvatarCantEquipHeadAdditive(uint avatarId) { }

	// RVA: 0x1676300 Offset: 0x1676300 VA: 0x1676300
	public List<CSSharedAvatarData> FindCSSharedAvatarListByGender(int gender) { }

	// RVA: 0x16763C4 Offset: 0x16763C4 VA: 0x16763C4
	public uint FindDefaultAvatarIDByGender(int gender) { }

	// RVA: 0x1676504 Offset: 0x1676504 VA: 0x1676504
	public uint[] AllPVEWeapons() { }

	// RVA: 0x1676818 Offset: 0x1676818 VA: 0x1676818
	public List<CSSharedAvatarData> GetALLAvatarInfo() { }

	// RVA: 0x1676870 Offset: 0x1676870 VA: 0x1676870
	public CSSharedAvatarData FindAvatarDataByBundleID(uint bundleID) { }

	// RVA: 0x1676990 Offset: 0x1676990 VA: 0x1676990
	public string GetAvatarKeyartUrl(uint avatarID) { }

	// RVA: 0x1676A50 Offset: 0x1676A50 VA: 0x1676A50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 14634
{

	// Fields
	public uint bundleID; // 0x10

	// Methods

	// RVA: 0x1676988 Offset: 0x1676988 VA: 0x1676988
	public void .ctor() { }

	// RVA: 0x1676CF0 Offset: 0x1676CF0 VA: 0x1676CF0
	internal bool <FindAvatarDataByBundleID>b__0(CSSharedAvatarData x) { }
}

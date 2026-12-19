// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TeamClothPrivilegeManager : SingletonModule<TeamClothPrivilegeManager> // TypeDefIndex: 14488
{

	// Fields
	private Dictionary<uint, TeamConfigData> m_dictIdToTeamConfig; // 0x18
	private Dictionary<uint, PrivilegeData> m_dictIdToPrivilegeData; // 0x20
	private uint m_ActiveTeamId; // 0x28
	private ResourceID m_ResourceId; // 0x2C
	private static Dictionary<int, string> m_PrivbiligeTypeToIcon; // 0x0
	private static Dictionary<int, string> m_PrivbiligeTypeToTitle; // 0x8
	private static Dictionary<int, string> m_PrivbiligeTypeToDesc; // 0x10

	// Properties
	public ResourceID ResourceId { get; set; }

	// Methods

	// RVA: 0x16328C8 Offset: 0x16328C8 VA: 0x16328C8
	public ResourceID get_ResourceId() { }

	// RVA: 0x1632920 Offset: 0x1632920 VA: 0x1632920
	public void set_ResourceId(ResourceID value) { }

	// RVA: 0x1632980 Offset: 0x1632980 VA: 0x1632980 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1632AD4 Offset: 0x1632AD4 VA: 0x1632AD4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x1632C44 Offset: 0x1632C44 VA: 0x1632C44
	public List<TeamClothPrivilegeDetail> GetClothPrivilegeDetailByID(uint Id) { }

	// RVA: 0x1633294 Offset: 0x1633294 VA: 0x1633294
	public bool CheckClothPrivilegeById(uint Id) { }

	// RVA: 0x16333D8 Offset: 0x16333D8 VA: 0x16333D8
	public uint GetPrivilegeClothIdById(uint Id) { }

	// RVA: 0x1633814 Offset: 0x1633814 VA: 0x1633814
	public List<uint> GetPrivilegeClothIdByBundleId(uint Id, bool filterNonCloth = false) { }

	// RVA: 0x1633ED4 Offset: 0x1633ED4 VA: 0x1633ED4
	public void CheckClothPrivilege(List<UIMaleAvatar> avatars) { }

	// RVA: 0x1634914 Offset: 0x1634914 VA: 0x1634914
	private void ApplicatePrivilege(uint teamId) { }

	// RVA: 0x1633F78 Offset: 0x1633F78 VA: 0x1633F78
	public uint CheckActiveTeamID(List<UIMaleAvatar> avatars) { }

	// RVA: 0x16345DC Offset: 0x16345DC VA: 0x16345DC
	public void CancleCurrentPrivilege() { }

	// RVA: 0x1634B68 Offset: 0x1634B68 VA: 0x1634B68
	public void .ctor() { }

	// RVA: 0x1634C98 Offset: 0x1634C98 VA: 0x1634C98
	private static void .cctor() { }
}

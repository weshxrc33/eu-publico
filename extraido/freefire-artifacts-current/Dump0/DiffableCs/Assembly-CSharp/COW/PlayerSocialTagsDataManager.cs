// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayerSocialTagsDataManager : SingletonModule<PlayerSocialTagsDataManager> // TypeDefIndex: 11793
{

	// Fields
	private Dictionary<uint, List<PlayerSocialTagsData>> m_DicData; // 0x18

	// Methods

	// RVA: 0x4F2B790 Offset: 0x4F2B790 VA: 0x4F2B790 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4F2BB44 Offset: 0x4F2BB44 VA: 0x4F2BB44 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4F2BBCC Offset: 0x4F2BBCC VA: 0x4F2BBCC
	public string GetSocicalKeyById(uint typeid, uint sortid) { }

	// RVA: 0x4F2BD10 Offset: 0x4F2BD10 VA: 0x4F2BD10
	public string GetIconByTypeIDAndSortID(uint typeid, uint sortid) { }

	// RVA: 0x4F2BF90 Offset: 0x4F2BF90 VA: 0x4F2BF90
	public List<PlayerSocialTagsData> GetPlayerSocialTagsByType(uint typeid, bool needunlimited) { }

	// RVA: 0x4F2C238 Offset: 0x4F2C238 VA: 0x4F2C238
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionSkillDataManager : SingletonModule<CollectionSkillDataManager> // TypeDefIndex: 11374
{

	// Fields
	private Dictionary<uint, CollectionSkillData> m_CollectionSkillDic; // 0x18
	private List<uint> m_Skills; // 0x20

	// Methods

	// RVA: 0x463B598 Offset: 0x463B598 VA: 0x463B598 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x463B620 Offset: 0x463B620 VA: 0x463B620 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x463B9D0 Offset: 0x463B9D0 VA: 0x463B9D0
	public CollectionSkillData GetSkillDataByItemid(uint id) { }

	// RVA: 0x463BA94 Offset: 0x463BA94 VA: 0x463BA94
	public List<uint> GetSkills() { }

	// RVA: 0x463BAEC Offset: 0x463BAEC VA: 0x463BAEC
	public CollectionSkillData[] GetAllSkillDatas() { }

	// RVA: 0x463BBEC Offset: 0x463BBEC VA: 0x463BBEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CollectionSkills // TypeDefIndex: 11372
{

	// Fields
	public int value__; // 0x0
	public const CollectionSkillDataManager.CollectionSkills None = 0;
	public const CollectionSkillDataManager.CollectionSkills Wukong = 1206;
	public const CollectionSkillDataManager.CollectionSkills Homer = 5506;
	public const CollectionSkillDataManager.CollectionSkills Tasuya = 5806;
	public const CollectionSkillDataManager.CollectionSkills Sonia = 6506;
	public const CollectionSkillDataManager.CollectionSkills Alok = 2206;
	public const CollectionSkillDataManager.CollectionSkills Orion = 6206;
	public const CollectionSkillDataManager.CollectionSkills Skyler = 4006;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkinType // TypeDefIndex: 11373
{

	// Fields
	public int value__; // 0x0
	public const CollectionSkillDataManager.SkinType skin = 0;
	public const CollectionSkillDataManager.SkinType isDefault = 1;
}

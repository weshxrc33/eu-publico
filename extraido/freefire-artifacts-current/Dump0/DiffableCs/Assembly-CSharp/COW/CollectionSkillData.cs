// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionSkillData : CSVBaseData // TypeDefIndex: 11371
{

	// Fields
	public uint ItemID; // 0x10
	public uint SortID; // 0x14
	public uint SkillID; // 0x18
	public uint SkinType; // 0x1C
	public ResourceID PreviewSkillFemale; // 0x20
	public ResourceID PreviewSkillMale; // 0x24
	public ResourceID PreviewVfxSkillEffect; // 0x28
	private ResourceID[] m_1p_ResourceIds; // 0x30
	private ResourceID[] m_3p_Team_ResourceIds; // 0x38
	public uint AwakeSkillID; // 0x40
	private ResourceID[] m_Awake_1p_ResourceIds; // 0x48
	private ResourceID[] m_Awake_3p_Team_ResourceIds; // 0x50
	public uint IsHide; // 0x58
	private string m_skillType; // 0x60
	private string m_awake_skillType; // 0x68
	private List<ResourceID> m_NeedDownloadResIds; // 0x70

	// Properties
	public string skillType { get; }
	public string awakeSkillType { get; }
	public List<ResourceID> NeedDownloadResIds { get; }

	// Methods

	// RVA: 0x463A838 Offset: 0x463A838 VA: 0x463A838
	public string get_skillType() { }

	// RVA: 0x463A900 Offset: 0x463A900 VA: 0x463A900
	public string get_awakeSkillType() { }

	// RVA: 0x463A9C8 Offset: 0x463A9C8 VA: 0x463A9C8
	public List<ResourceID> get_NeedDownloadResIds() { }

	// RVA: 0x463AC98 Offset: 0x463AC98 VA: 0x463AC98
	public ResourceID Get1PResourceId(int index) { }

	// RVA: 0x463AD90 Offset: 0x463AD90 VA: 0x463AD90
	public ResourceID Get3PTeamResourceId(int index) { }

	// RVA: 0x463AE88 Offset: 0x463AE88 VA: 0x463AE88
	public ResourceID GetAwake1PResourceId(int index) { }

	// RVA: 0x463AF80 Offset: 0x463AF80 VA: 0x463AF80
	public ResourceID GetAwake3PTeamResourceId(int index) { }

	// RVA: 0x463B078 Offset: 0x463B078 VA: 0x463B078 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x463B0D4 Offset: 0x463B0D4 VA: 0x463B0D4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x463B4BC Offset: 0x463B4BC VA: 0x463B4BC
	public void .ctor() { }

	// RVA: 0x463B544 Offset: 0x463B544 VA: 0x463B544
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x463B590 Offset: 0x463B590 VA: 0x463B590
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

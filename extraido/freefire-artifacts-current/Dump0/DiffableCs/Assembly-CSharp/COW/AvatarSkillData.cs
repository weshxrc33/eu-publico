// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarSkillData : CSVBaseData // TypeDefIndex: 11257
{

	// Fields
	[CompilerGenerated]
	private string <AwakenSkillDesc>k__BackingField; // 0x10
	[CompilerGenerated]
	private string[] <SkillDescColorParam>k__BackingField; // 0x18
	private string m_SkillIconHudStrNoBlood; // 0x20
	[CompilerGenerated]
	private float <SkillCheckHackParameter>k__BackingField; // 0x28
	private ResourceID m_SkillIconNoBlood; // 0x2C
	private ResourceID m_SkillIcon; // 0x30
	private ResourceID m_SkillIconHud; // 0x34
	private ResourceID m_SkillIconHudNoBlood; // 0x38
	public char SkillIconThemeColor; // 0x3C
	[CompilerGenerated]
	private uint <Priority>k__BackingField; // 0x40
	public const int InvalidWeaponSubType = -1;
	public const int InvalidWeaponType = -1;
	[CompilerGenerated]
	private List<Vector2> <SkillSubtypeList>k__BackingField; // 0x48
	private bool m_IsZombieMode; // 0x50
	public string[] SkillDescParam; // 0x58
	public string SkillParameter6; // 0x60
	public ResourceID[] m_3p_ResourceIds; // 0x68
	public ResourceID[] m_3p_Team_ResourceIds; // 0x70
	public string SkillSummary; // 0x78
	public ResourceID[] m_1p_ResourceIds; // 0x80
	public uint[] Tag; // 0x88
	public string SkillParameter7; // 0x90
	public string ThemeColor; // 0x98
	public string m_SkillIconHudStr; // 0xA0
	public string SkillType; // 0xA8
	public string SkillName; // 0xB0
	public string SkillDesc; // 0xB8
	public float SkillParameter4; // 0xC0
	public float SkillParameter2; // 0xC4
	public float SkillParameter5; // 0xC8
	public uint OriginSkillId; // 0xCC
	public uint SkillAvatarID; // 0xD0
	public uint SkillId; // 0xD4
	public int SkillLevel; // 0xD8
	public uint AwakenSkillId; // 0xDC
	public uint AttachedSkill; // 0xE0
	public int InGameChooseOrder; // 0xE4
	public float SkillParameter1; // 0xE8
	public float SkillParameter3; // 0xEC
	public bool EnableSamoAI; // 0xF0
	public bool DontCreateAttached; // 0xF1
	public bool IsRecommend; // 0xF2
	public bool EnableNova; // 0xF3
	public bool IsActiveSkill; // 0xF4

	// Properties
	public string AwakenSkillDesc { get; set; }
	public string[] SkillDescColorParam { get; set; }
	public string SkillIconHudStr { get; }
	public float SkillCheckHackParameter { get; set; }
	public ResourceID SkillIcon { get; }
	public ResourceID SkillIconHud { get; }
	public uint Priority { get; set; }
	public List<Vector2> SkillSubtypeList { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x43EA770 Offset: 0x43EA770 VA: 0x43EA770
	public string get_AwakenSkillDesc() { }

	[CompilerGenerated]
	// RVA: 0x43EA778 Offset: 0x43EA778 VA: 0x43EA778
	private void set_AwakenSkillDesc(string value) { }

	[CompilerGenerated]
	// RVA: 0x43EA780 Offset: 0x43EA780 VA: 0x43EA780
	public string[] get_SkillDescColorParam() { }

	[CompilerGenerated]
	// RVA: 0x43EA788 Offset: 0x43EA788 VA: 0x43EA788
	private void set_SkillDescColorParam(string[] value) { }

	// RVA: 0x43EA790 Offset: 0x43EA790 VA: 0x43EA790
	public string get_SkillIconHudStr() { }

	[CompilerGenerated]
	// RVA: 0x43EA8B8 Offset: 0x43EA8B8 VA: 0x43EA8B8
	public float get_SkillCheckHackParameter() { }

	[CompilerGenerated]
	// RVA: 0x43EA8C0 Offset: 0x43EA8C0 VA: 0x43EA8C0
	private void set_SkillCheckHackParameter(float value) { }

	// RVA: 0x43EA8C8 Offset: 0x43EA8C8 VA: 0x43EA8C8
	public ResourceID get_SkillIcon() { }

	// RVA: 0x43EA9F0 Offset: 0x43EA9F0 VA: 0x43EA9F0
	public ResourceID get_SkillIconHud() { }

	[CompilerGenerated]
	// RVA: 0x43EAB18 Offset: 0x43EAB18 VA: 0x43EAB18
	public uint get_Priority() { }

	[CompilerGenerated]
	// RVA: 0x43EAB20 Offset: 0x43EAB20 VA: 0x43EAB20
	private void set_Priority(uint value) { }

	[CompilerGenerated]
	// RVA: 0x43EAB28 Offset: 0x43EAB28 VA: 0x43EAB28
	public List<Vector2> get_SkillSubtypeList() { }

	[CompilerGenerated]
	// RVA: 0x43EAB30 Offset: 0x43EAB30 VA: 0x43EAB30
	private void set_SkillSubtypeList(List<Vector2> value) { }

	// RVA: 0x43EAB38 Offset: 0x43EAB38 VA: 0x43EAB38
	public void SetZombieMode() { }

	// RVA: 0x43EAB94 Offset: 0x43EAB94 VA: 0x43EAB94
	public ResourceID Get1PResourceId(int index) { }

	// RVA: 0x43EAC8C Offset: 0x43EAC8C VA: 0x43EAC8C
	public ResourceID Get3PTeamResourceId(int index) { }

	// RVA: 0x43EAD84 Offset: 0x43EAD84 VA: 0x43EAD84
	public ResourceID Get3PResourceId(int index) { }

	// RVA: 0x43EAE7C Offset: 0x43EAE7C VA: 0x43EAE7C Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x43EB230 Offset: 0x43EB230 VA: 0x43EB230 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43EBEA8 Offset: 0x43EBEA8 VA: 0x43EBEA8
	public void ProcessSkillSubType(string SkillSubtype) { }

	// RVA: 0x43EC0F4 Offset: 0x43EC0F4 VA: 0x43EC0F4
	public string GetLevelUpDesc() { }

	// RVA: 0x43EC4B8 Offset: 0x43EC4B8 VA: 0x43EC4B8
	public string GetSpSkillDesc() { }

	// RVA: 0x43EC418 Offset: 0x43EC418 VA: 0x43EC418
	private static string BuildTempLevelStr(string u1, string u2) { }

	// RVA: 0x43EC5C0 Offset: 0x43EC5C0 VA: 0x43EC5C0
	private string BuildNewColorStr(float u1) { }

	// RVA: 0x43EC690 Offset: 0x43EC690 VA: 0x43EC690
	public string GetSkillDesc() { }

	// RVA: 0x43EC798 Offset: 0x43EC798 VA: 0x43EC798
	public bool LevelMax() { }

	// RVA: 0x43EC858 Offset: 0x43EC858 VA: 0x43EC858
	public ResourceID GetSkillResourceID(int resIndex, HMGPJFPFGNN localPlayerID, HMGPJFPFGNN skillCasterID, ResourceID defaultResID) { }

	// RVA: 0x43ECACC Offset: 0x43ECACC VA: 0x43ECACC
	public bool GetTagNameAndBgColorByIndex(uint tagIndex, out string tagName, out Nullable<Color> color) { }

	// RVA: 0x43ECE38 Offset: 0x43ECE38 VA: 0x43ECE38 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43ECE94 Offset: 0x43ECE94 VA: 0x43ECE94 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43ED530 Offset: 0x43ED530 VA: 0x43ED530
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x43ED614 Offset: 0x43ED614 VA: 0x43ED614
	private string <PostDeserializeData>b__39_0(string str) { }

	[CompilerGenerated]
	// RVA: 0x43ED668 Offset: 0x43ED668 VA: 0x43ED668
	private string <ParseData>b__40_0(string str) { }

	// RVA: 0x43ED6BC Offset: 0x43ED6BC VA: 0x43ED6BC
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x43ED6C4 Offset: 0x43ED6C4 VA: 0x43ED6C4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x43ED6CC Offset: 0x43ED6CC VA: 0x43ED6CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43ED718 Offset: 0x43ED718 VA: 0x43ED718
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

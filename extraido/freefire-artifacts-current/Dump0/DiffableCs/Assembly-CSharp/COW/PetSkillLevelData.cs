// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetSkillLevelData : CSVBaseData, IEventContext // TypeDefIndex: 11781
{

	// Fields
	private ResourceID m_SkillIconHud; // 0x10
	private ResourceID m_SkillIconHudNoBlood; // 0x14
	public int SkillID; // 0x18
	public int SkillLevel; // 0x1C
	public string SkillDesc; // 0x20
	public int UnlockPetLevel; // 0x28
	public int SkillType; // 0x2C
	public float SkillParameter1; // 0x30
	public float SkillParameter2; // 0x34
	public float SkillParameter3; // 0x38
	public int SkillParameter4; // 0x3C
	public float SkillParameter5; // 0x40

	// Properties
	public string SkillParameter1Str { get; }
	public string SkillParameter2Str { get; }
	public string SkillParameter3Str { get; }
	public string SkillParameter4Str { get; }
	public ResourceID SkillIconHud { get; }

	// Methods

	// RVA: 0x4F27C78 Offset: 0x4F27C78 VA: 0x4F27C78
	public string get_SkillParameter1Str() { }

	// RVA: 0x4F27DE4 Offset: 0x4F27DE4 VA: 0x4F27DE4
	public string get_SkillParameter2Str() { }

	// RVA: 0x4F27E78 Offset: 0x4F27E78 VA: 0x4F27E78
	public string get_SkillParameter3Str() { }

	// RVA: 0x4F27F0C Offset: 0x4F27F0C VA: 0x4F27F0C
	public string get_SkillParameter4Str() { }

	// RVA: 0x4F27FA0 Offset: 0x4F27FA0 VA: 0x4F27FA0
	public ResourceID get_SkillIconHud() { }

	// RVA: 0x4F280C8 Offset: 0x4F280C8 VA: 0x4F280C8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2817C Offset: 0x4F2817C VA: 0x4F2817C
	public static string GenerateKey(int skillID, int SkillLevel) { }

	// RVA: 0x4F2824C Offset: 0x4F2824C VA: 0x4F2824C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F27D0C Offset: 0x4F27D0C VA: 0x4F27D0C
	private string AttachColor(string sourceStr) { }

	// RVA: 0x4F286B4 Offset: 0x4F286B4 VA: 0x4F286B4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F28A10 Offset: 0x4F28A10 VA: 0x4F28A10
	public void .ctor() { }

	// RVA: 0x4F28AEC Offset: 0x4F28AEC VA: 0x4F28AEC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F28B38 Offset: 0x4F28B38 VA: 0x4F28B38
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F28B40 Offset: 0x4F28B40 VA: 0x4F28B40
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

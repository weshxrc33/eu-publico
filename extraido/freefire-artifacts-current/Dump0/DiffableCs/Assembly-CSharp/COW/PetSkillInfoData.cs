// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetSkillInfoData : CSVBaseData // TypeDefIndex: 11780
{

	// Fields
	public int SkillID; // 0x10
	public uint[] PetIDList; // 0x18
	public int SourceType; // 0x20
	public int SourcePetID; // 0x24

	// Methods

	// RVA: 0x4F278B8 Offset: 0x4F278B8 VA: 0x4F278B8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F27A58 Offset: 0x4F27A58 VA: 0x4F27A58 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F27AB4 Offset: 0x4F27AB4 VA: 0x4F27AB4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F27B94 Offset: 0x4F27B94 VA: 0x4F27B94
	public void .ctor() { }

	// RVA: 0x4F27C1C Offset: 0x4F27C1C VA: 0x4F27C1C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F27C24 Offset: 0x4F27C24 VA: 0x4F27C24
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F27C70 Offset: 0x4F27C70 VA: 0x4F27C70
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

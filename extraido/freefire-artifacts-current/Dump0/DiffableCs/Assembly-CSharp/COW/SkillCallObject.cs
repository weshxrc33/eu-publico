// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SkillCallObject : CSVBaseData, IGetId // TypeDefIndex: 11884
{

	// Fields
	public string param_json; // 0x10
	public string param_string; // 0x18
	public float param_1; // 0x20
	public float param_3; // 0x24
	public uint object_id; // 0x28
	public float param_2; // 0x2C
	public float param_4; // 0x30
	public uint object_type; // 0x34
	public float param_5; // 0x38
	public float param_6; // 0x3C

	// Methods

	// RVA: 0x501582C Offset: 0x501582C VA: 0x501582C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5015888 Offset: 0x5015888 VA: 0x5015888 Slot: 14
	public uint GetId() { }

	// RVA: 0x50158E0 Offset: 0x50158E0 VA: 0x50158E0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5015938 Offset: 0x5015938 VA: 0x5015938 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5015990 Offset: 0x5015990 VA: 0x5015990 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5015B44 Offset: 0x5015B44 VA: 0x5015B44
	public void .ctor() { }

	// RVA: 0x5015BCC Offset: 0x5015BCC VA: 0x5015BCC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5015C18 Offset: 0x5015C18 VA: 0x5015C18
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5015C20 Offset: 0x5015C20 VA: 0x5015C20
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5015C28 Offset: 0x5015C28 VA: 0x5015C28
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

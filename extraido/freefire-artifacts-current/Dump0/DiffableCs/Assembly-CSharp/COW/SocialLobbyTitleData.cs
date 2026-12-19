// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SocialLobbyTitleData : CSVBaseData, IGetId // TypeDefIndex: 11897
{

	// Fields
	public Vector3 LabelOffset; // 0x10
	public string LabelKey; // 0x20
	public uint ID; // 0x28
	public ResourceID Icon; // 0x2C

	// Methods

	// RVA: 0x5018A00 Offset: 0x5018A00 VA: 0x5018A00 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5018A5C Offset: 0x5018A5C VA: 0x5018A5C Slot: 14
	public uint GetId() { }

	// RVA: 0x5018AB4 Offset: 0x5018AB4 VA: 0x5018AB4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5018B0C Offset: 0x5018B0C VA: 0x5018B0C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5018B64 Offset: 0x5018B64 VA: 0x5018B64 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5018CA0 Offset: 0x5018CA0 VA: 0x5018CA0
	public void .ctor() { }

	// RVA: 0x5018D28 Offset: 0x5018D28 VA: 0x5018D28
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5018D74 Offset: 0x5018D74 VA: 0x5018D74
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5018D7C Offset: 0x5018D7C VA: 0x5018D7C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5018D84 Offset: 0x5018D84 VA: 0x5018D84
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

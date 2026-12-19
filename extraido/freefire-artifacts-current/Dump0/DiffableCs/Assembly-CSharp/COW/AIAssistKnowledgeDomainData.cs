// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIAssistKnowledgeDomainData : CSVBaseData, IGetId // TypeDefIndex: 11226
{

	// Fields
	public string[] KnowledgeDomain; // 0x10
	public uint ID; // 0x18

	// Methods

	// RVA: 0x43E103C Offset: 0x43E103C VA: 0x43E103C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E1098 Offset: 0x43E1098 VA: 0x43E1098 Slot: 14
	public uint GetId() { }

	// RVA: 0x43E10F0 Offset: 0x43E10F0 VA: 0x43E10F0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E1148 Offset: 0x43E1148 VA: 0x43E1148 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E11A0 Offset: 0x43E11A0 VA: 0x43E11A0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E123C Offset: 0x43E123C VA: 0x43E123C
	public void .ctor() { }

	// RVA: 0x43E12C4 Offset: 0x43E12C4 VA: 0x43E12C4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E1310 Offset: 0x43E1310 VA: 0x43E1310
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E1318 Offset: 0x43E1318 VA: 0x43E1318
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E1320 Offset: 0x43E1320 VA: 0x43E1320
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialSubGoal : CSVBaseData, IGetId // TypeDefIndex: 11954
{

	// Fields
	public string Coment; // 0x10
	public string TriggerDesc; // 0x18
	public uint AgentLink; // 0x20
	public uint TriggerType; // 0x24
	public uint ID; // 0x28

	// Methods

	// RVA: 0x50D7064 Offset: 0x50D7064 VA: 0x50D7064 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D70C0 Offset: 0x50D70C0 VA: 0x50D70C0 Slot: 14
	public uint GetId() { }

	// RVA: 0x50D7118 Offset: 0x50D7118 VA: 0x50D7118 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D7170 Offset: 0x50D7170 VA: 0x50D7170 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D71C8 Offset: 0x50D71C8 VA: 0x50D71C8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D72E0 Offset: 0x50D72E0 VA: 0x50D72E0
	public void .ctor() { }

	// RVA: 0x50D7368 Offset: 0x50D7368 VA: 0x50D7368
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D73B4 Offset: 0x50D73B4 VA: 0x50D73B4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D73BC Offset: 0x50D73BC VA: 0x50D73BC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D73C4 Offset: 0x50D73C4 VA: 0x50D73C4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

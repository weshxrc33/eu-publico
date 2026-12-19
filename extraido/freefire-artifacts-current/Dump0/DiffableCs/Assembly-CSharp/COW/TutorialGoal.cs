// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialGoal : CSVBaseData, IGetId // TypeDefIndex: 11951
{

	// Fields
	public string Title; // 0x10
	public uint[] SubGoal; // 0x18
	public uint ID; // 0x20

	// Methods

	// RVA: 0x50D6688 Offset: 0x50D6688 VA: 0x50D6688 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D66E4 Offset: 0x50D66E4 VA: 0x50D66E4 Slot: 14
	public uint GetId() { }

	// RVA: 0x50D673C Offset: 0x50D673C VA: 0x50D673C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D6794 Offset: 0x50D6794 VA: 0x50D6794 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D67EC Offset: 0x50D67EC VA: 0x50D67EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D68B4 Offset: 0x50D68B4 VA: 0x50D68B4
	public void .ctor() { }

	// RVA: 0x50D693C Offset: 0x50D693C VA: 0x50D693C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D6988 Offset: 0x50D6988 VA: 0x50D6988
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D6990 Offset: 0x50D6990 VA: 0x50D6990
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D6998 Offset: 0x50D6998 VA: 0x50D6998
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

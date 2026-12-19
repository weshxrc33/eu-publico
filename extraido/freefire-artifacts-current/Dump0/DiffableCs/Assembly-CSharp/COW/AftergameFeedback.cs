// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AftergameFeedback : CSVBaseData // TypeDefIndex: 11223
{

	// Fields
	public uint ID; // 0x10
	public int Type; // 0x14
	public string LabelKey; // 0x18
	public int Priority; // 0x20
	public ResourceID IconRes; // 0x24
	public int Global; // 0x28
	public string Desc; // 0x30

	// Methods

	// RVA: 0x43E04E4 Offset: 0x43E04E4 VA: 0x43E04E4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E0540 Offset: 0x43E0540 VA: 0x43E0540 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E06F4 Offset: 0x43E06F4 VA: 0x43E06F4
	public void .ctor() { }

	// RVA: 0x43E077C Offset: 0x43E077C VA: 0x43E077C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E07C8 Offset: 0x43E07C8 VA: 0x43E07C8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

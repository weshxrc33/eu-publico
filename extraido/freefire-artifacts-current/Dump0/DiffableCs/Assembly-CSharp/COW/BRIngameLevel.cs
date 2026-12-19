// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRIngameLevel : CSVBaseData // TypeDefIndex: 11299
{

	// Fields
	public string TailColorStr; // 0x10
	public string TailIcon; // 0x18
	public string[] GiveItems; // 0x20
	public string ShortKey; // 0x28
	public string Key; // 0x30
	public string HeadIcon; // 0x38
	public uint LoadoutID; // 0x40
	public uint ID; // 0x44
	public uint ShowHudTips; // 0x48
	public byte Level; // 0x4C
	public byte EXP; // 0x4D

	// Methods

	// RVA: 0x45142C4 Offset: 0x45142C4 VA: 0x45142C4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4514320 Offset: 0x4514320 VA: 0x4514320 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4514514 Offset: 0x4514514 VA: 0x4514514
	public void .ctor() { }

	// RVA: 0x451459C Offset: 0x451459C VA: 0x451459C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45145E8 Offset: 0x45145E8 VA: 0x45145E8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

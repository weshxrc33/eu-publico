// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StickerIngameSpecial : CSVBaseData, IGetId // TypeDefIndex: 11921
{

	// Fields
	public string Params; // 0x10
	public int StickerID; // 0x18
	public uint Type; // 0x1C

	// Methods

	// RVA: 0x50CE40C Offset: 0x50CE40C VA: 0x50CE40C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50CE468 Offset: 0x50CE468 VA: 0x50CE468 Slot: 14
	public uint GetId() { }

	// RVA: 0x50CE4C0 Offset: 0x50CE4C0 VA: 0x50CE4C0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50CE518 Offset: 0x50CE518 VA: 0x50CE518 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50CE570 Offset: 0x50CE570 VA: 0x50CE570 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50CE638 Offset: 0x50CE638 VA: 0x50CE638
	public void .ctor() { }

	// RVA: 0x50CE6C0 Offset: 0x50CE6C0 VA: 0x50CE6C0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50CE70C Offset: 0x50CE70C VA: 0x50CE70C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50CE714 Offset: 0x50CE714 VA: 0x50CE714
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50CE71C Offset: 0x50CE71C VA: 0x50CE71C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

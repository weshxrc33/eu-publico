// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSAbilityPointSetData : CSVBaseData, IGetId // TypeDefIndex: 11399
{

	// Fields
	public string BriefDesc; // 0x10
	public string DescTitle; // 0x18
	public string Desc; // 0x20
	public ResourceID IconRes; // 0x28
	public uint Type; // 0x2C
	public uint ID; // 0x30

	// Methods

	// RVA: 0x4759638 Offset: 0x4759638 VA: 0x4759638 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4759410 Offset: 0x4759410 VA: 0x4759410 Slot: 14
	public uint GetId() { }

	// RVA: 0x4759694 Offset: 0x4759694 VA: 0x4759694 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x47596EC Offset: 0x47596EC VA: 0x47596EC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4759744 Offset: 0x4759744 VA: 0x4759744 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x47598B4 Offset: 0x47598B4 VA: 0x47598B4
	public void .ctor() { }

	// RVA: 0x475993C Offset: 0x475993C VA: 0x475993C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4759988 Offset: 0x4759988 VA: 0x4759988
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4759990 Offset: 0x4759990 VA: 0x4759990
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4759998 Offset: 0x4759998 VA: 0x4759998
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopPlayerStartTag : CSVBaseData, IGetId // TypeDefIndex: 12121
{

	// Fields
	public int[] Select_1_Genre; // 0x10
	public int[] Select_2_Genre; // 0x18
	public int[] Select_2_Tag; // 0x20
	public string Select_2_Pic; // 0x28
	public string Select_2_Key; // 0x30
	public string Select_1_Key; // 0x38
	public int[] Select_1_Tag; // 0x40
	public string Select_1_Pic; // 0x48
	public int ID; // 0x50
	public int Weight; // 0x54

	// Methods

	// RVA: 0x533BB28 Offset: 0x533BB28 VA: 0x533BB28 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533BB84 Offset: 0x533BB84 VA: 0x533BB84 Slot: 14
	public uint GetId() { }

	// RVA: 0x533BBDC Offset: 0x533BBDC VA: 0x533BBDC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x533BC34 Offset: 0x533BC34 VA: 0x533BC34 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x533BC8C Offset: 0x533BC8C VA: 0x533BC8C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x533BE5C Offset: 0x533BE5C VA: 0x533BE5C
	public void .ctor() { }

	// RVA: 0x533BEE4 Offset: 0x533BEE4 VA: 0x533BEE4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533BF30 Offset: 0x533BF30 VA: 0x533BF30
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x533BF38 Offset: 0x533BF38 VA: 0x533BF38
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x533BF40 Offset: 0x533BF40 VA: 0x533BF40
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

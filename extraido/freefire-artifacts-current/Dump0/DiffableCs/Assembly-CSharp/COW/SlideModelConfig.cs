// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SlideModelConfig : CSVBaseData, IGetId // TypeDefIndex: 11887
{

	// Fields
	public uint id; // 0x10
	public string resIDName; // 0x18

	// Methods

	// RVA: 0x50169BC Offset: 0x50169BC VA: 0x50169BC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5016A18 Offset: 0x5016A18 VA: 0x5016A18 Slot: 14
	public uint GetId() { }

	// RVA: 0x5016A70 Offset: 0x5016A70 VA: 0x5016A70 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5016AC8 Offset: 0x5016AC8 VA: 0x5016AC8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5016B20 Offset: 0x5016B20 VA: 0x5016B20 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5016BC8 Offset: 0x5016BC8 VA: 0x5016BC8
	public void .ctor() { }

	// RVA: 0x5016C50 Offset: 0x5016C50 VA: 0x5016C50
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5016C9C Offset: 0x5016C9C VA: 0x5016C9C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5016CA4 Offset: 0x5016CA4 VA: 0x5016CA4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5016CAC Offset: 0x5016CAC VA: 0x5016CAC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

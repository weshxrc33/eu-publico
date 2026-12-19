// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSwitchBySightData : CSVBaseData, IGetId // TypeDefIndex: 12052
{

	// Fields
	public uint ID; // 0x10
	public uint ExchangeId; // 0x14
	public string KeyTxt; // 0x18
	public string FloatingKey; // 0x20
	public bool IsHost; // 0x28

	// Methods

	// RVA: 0x51A32EC Offset: 0x51A32EC VA: 0x51A32EC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A3348 Offset: 0x51A3348 VA: 0x51A3348 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A33A0 Offset: 0x51A33A0 VA: 0x51A33A0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51A3578 Offset: 0x51A3578 VA: 0x51A3578 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A368C Offset: 0x51A368C VA: 0x51A368C
	public void .ctor() { }

	// RVA: 0x51A3714 Offset: 0x51A3714 VA: 0x51A3714
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A3760 Offset: 0x51A3760 VA: 0x51A3760
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x51A3768 Offset: 0x51A3768 VA: 0x51A3768
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

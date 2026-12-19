// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponPropertyScore : CSVBaseData, IGetId // TypeDefIndex: 11344
{

	// Fields
	public uint WeaponID; // 0x10
	public string[] Update; // 0x18
	public string Information; // 0x20
	public uint[] ExceptScore; // 0x28
	public uint SpecialMode; // 0x30
	public uint[] SpecialWeaponID; // 0x38
	public uint CSPrice; // 0x40
	public string CSPriceDesc; // 0x48

	// Methods

	// RVA: 0x4627FF4 Offset: 0x4627FF4 VA: 0x4627FF4 Slot: 14
	public uint GetId() { }

	// RVA: 0x462804C Offset: 0x462804C VA: 0x462804C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x46280A8 Offset: 0x46280A8 VA: 0x46280A8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x462835C Offset: 0x462835C VA: 0x462835C
	public void .ctor() { }

	// RVA: 0x46283E4 Offset: 0x46283E4 VA: 0x46283E4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4628430 Offset: 0x4628430 VA: 0x4628430
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

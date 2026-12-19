// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChestChangeTextData : CSVBaseData, IGetId // TypeDefIndex: 11314
{

	// Fields
	public uint ChangeSkinType; // 0x10
	public uint TextType; // 0x14
	public string Color; // 0x18
	public string ColorStart; // 0x20
	public string ColorEnd; // 0x28
	public Vector3 ShadowPos; // 0x30
	public string ShadowColor; // 0x40
	public Vector3 OutlinePos; // 0x48
	public string OutlineColor; // 0x58
	public int Spacing; // 0x60

	// Methods

	// RVA: 0x451884C Offset: 0x451884C VA: 0x451884C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4518A10 Offset: 0x4518A10 VA: 0x4518A10 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4518A8C Offset: 0x4518A8C VA: 0x4518A8C Slot: 14
	public uint GetId() { }

	// RVA: 0x4518B88 Offset: 0x4518B88 VA: 0x4518B88 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4518C20 Offset: 0x4518C20 VA: 0x4518C20 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4518B24 Offset: 0x4518B24 VA: 0x4518B24
	public static uint GenerateKey(uint changeType, uint textType) { }

	// RVA: 0x4518CB8 Offset: 0x4518CB8 VA: 0x4518CB8
	public void .ctor() { }

	// RVA: 0x4518D40 Offset: 0x4518D40 VA: 0x4518D40
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x4518D48 Offset: 0x4518D48 VA: 0x4518D48
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4518D94 Offset: 0x4518D94 VA: 0x4518D94
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4518D9C Offset: 0x4518D9C VA: 0x4518D9C
	public int <>iFixBaseProxy_GetIntKey() { }
}

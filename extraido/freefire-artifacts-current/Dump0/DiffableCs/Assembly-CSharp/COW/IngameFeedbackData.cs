// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameFeedbackData : CSVBaseData, IGetId // TypeDefIndex: 11556
{

	// Fields
	public uint ID; // 0x10
	public int Type; // 0x14
	public int Category; // 0x18
	public ResourceID VFX1P; // 0x1C
	public ResourceID Sound1P; // 0x20
	public ResourceID VFX3P; // 0x24
	public ResourceID Sound3P; // 0x28
	public int BroadcastID; // 0x2C
	public string[] Parameters; // 0x30
	public string LabelKey; // 0x38
	public ResourceID[] IconRes; // 0x40
	public uint Priority; // 0x48
	public string Desc; // 0x50
	public ResourceID ReplayIcon; // 0x58
	public ResourceID EffectResName; // 0x5C

	// Methods

	// RVA: 0x49C7FF0 Offset: 0x49C7FF0 VA: 0x49C7FF0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C804C Offset: 0x49C804C VA: 0x49C804C Slot: 14
	public uint GetId() { }

	// RVA: 0x49C80A4 Offset: 0x49C80A4 VA: 0x49C80A4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49C836C Offset: 0x49C836C VA: 0x49C836C
	public void .ctor() { }

	// RVA: 0x49C83F4 Offset: 0x49C83F4 VA: 0x49C83F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C8440 Offset: 0x49C8440 VA: 0x49C8440
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorTriggerEffectData : CSVBaseData, IGetId // TypeDefIndex: 25062
{

	// Fields
	public uint EffectItemID; // 0x10
	public ResourceID ShowAnimResourceID; // 0x14
	public bool IsLoop; // 0x18
	public float IdleDuration; // 0x1C
	public int PreviewRotationY; // 0x20
	public bool IsShowInLobby; // 0x24

	// Methods

	// RVA: 0x459201C Offset: 0x459201C VA: 0x459201C Slot: 14
	public uint GetId() { }

	// RVA: 0x459207C Offset: 0x459207C VA: 0x459207C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x45920DC Offset: 0x45920DC VA: 0x45920DC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4592140 Offset: 0x4592140 VA: 0x4592140 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4592390 Offset: 0x4592390 VA: 0x4592390
	public void .ctor() { }

	// RVA: 0x459246C Offset: 0x459246C VA: 0x459246C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4592474 Offset: 0x4592474 VA: 0x4592474
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45924C0 Offset: 0x45924C0 VA: 0x45924C0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

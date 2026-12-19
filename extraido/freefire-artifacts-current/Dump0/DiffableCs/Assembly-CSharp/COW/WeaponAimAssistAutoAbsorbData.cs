// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponAimAssistAutoAbsorbData : CSVBaseData, IGetId // TypeDefIndex: 12024
{

	// Fields
	public uint[] auto_type; // 0x10
	public float[] max_range; // 0x18
	public uint scale_end_distance; // 0x20
	public uint scale_start_distance; // 0x24
	public uint obj_type; // 0x28
	public uint max_count; // 0x2C
	public float scale_param; // 0x30
	public float max_distance; // 0x34
	public uint priority_algorithm_space; // 0x38
	public uint weapon_id; // 0x3C

	// Methods

	// RVA: 0x519A2E4 Offset: 0x519A2E4 VA: 0x519A2E4 Slot: 14
	public uint GetId() { }

	// RVA: 0x519A33C Offset: 0x519A33C VA: 0x519A33C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519A394 Offset: 0x519A394 VA: 0x519A394 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519A3EC Offset: 0x519A3EC VA: 0x519A3EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519A58C Offset: 0x519A58C VA: 0x519A58C
	public void .ctor() { }

	// RVA: 0x519A614 Offset: 0x519A614 VA: 0x519A614
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519A61C Offset: 0x519A61C VA: 0x519A61C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519A624 Offset: 0x519A624 VA: 0x519A624
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

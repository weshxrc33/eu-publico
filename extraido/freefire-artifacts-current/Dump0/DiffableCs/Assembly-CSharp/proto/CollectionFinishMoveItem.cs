// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionFinishMoveItem // TypeDefIndex: 7323
{

	// Fields
	[ProtoMember(1)]
	public uint pre_finish_move_id; // 0x10
	[ProtoMember(2)]
	public uint cur_finish_move_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] random_finish_move_ids; // 0x18

	// Methods

	// RVA: 0x3A906C4 Offset: 0x3A906C4 VA: 0x3A906C4
	public void .ctor() { }
}

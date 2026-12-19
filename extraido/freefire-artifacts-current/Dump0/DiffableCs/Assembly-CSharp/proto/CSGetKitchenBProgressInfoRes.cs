// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetKitchenBProgressInfoRes // TypeDefIndex: 9266
{

	// Fields
	[ProtoMember(1)]
	public uint cur_npc_id; // 0x10
	[ProtoMember(2)]
	public uint cur_progress; // 0x14
	[ProtoMember(3)]
	public uint wish_point; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] claimed_progress; // 0x20

	// Methods

	// RVA: 0x3CB09CC Offset: 0x3CB09CC VA: 0x3CB09CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardInfoRes // TypeDefIndex: 9290
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint floor; // 0x14
	[ProtoMember(3)]
	public List<CustomCardInfo> cards; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] progress_info; // 0x20
	[ProtoMember(5)]
	public uint free_num; // 0x28
	[ProtoMember(6)]
	public bool receive_state; // 0x2C
	[ProtoMember(7)]
	public uint release_num; // 0x30
	[ProtoMember(8)]
	public uint give_num; // 0x34

	// Methods

	// RVA: 0x3CB107C Offset: 0x3CB107C VA: 0x3CB107C
	public void .ctor() { }
}

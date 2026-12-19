// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientActivityBingoInfoDesc : IMessage // TypeDefIndex: 7927
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public uint key_id; // 0x14
	[ProtoMember(3)]
	public uint init_key_num; // 0x18
	[ProtoMember(4)]
	public uint cost_key_num; // 0x1C
	[ProtoMember(5)]
	public uint cost_diamond; // 0x20
	[ProtoMember(6)]
	public long start_time; // 0x28
	[ProtoMember(7)]
	public long end_time; // 0x30

	// Methods

	// RVA: 0x3BA0808 Offset: 0x3BA0808 VA: 0x3BA0808
	public void .ctor() { }

	// RVA: 0x3BA0810 Offset: 0x3BA0810 VA: 0x3BA0810 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

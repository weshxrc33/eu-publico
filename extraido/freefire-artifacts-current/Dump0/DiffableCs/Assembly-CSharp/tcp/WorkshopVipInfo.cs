// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopVipInfo : IMessage // TypeDefIndex: 2394
{

	// Fields
	[ProtoMember(1)]
	public long start_time; // 0x10
	[ProtoMember(2)]
	public long end_time; // 0x18
	[ProtoMember(3)]
	public uint vip_type; // 0x20
	[ProtoMember(4)]
	public uint subscribe_type; // 0x24
	[ProtoMember(5)]
	public long try_renew_at; // 0x28

	// Methods

	// RVA: 0x2314E38 Offset: 0x2314E38 VA: 0x2314E38
	public void .ctor() { }

	// RVA: 0x2314E40 Offset: 0x2314E40 VA: 0x2314E40 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

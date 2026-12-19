// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopVipInfo // TypeDefIndex: 7128
{

	// Fields
	[ProtoMember(1)]
	public long start_time; // 0x10
	[ProtoMember(2)]
	public long end_time; // 0x18
	[ProtoMember(3)]
	public EWorkshop.VIPType vip_type; // 0x20
	[ProtoMember(4)]
	public EWorkshop.VIPType subscribe_type; // 0x24
	[ProtoMember(5)]
	public long try_renew_at; // 0x28

	// Methods

	// RVA: 0x3A8D3BC Offset: 0x3A8D3BC VA: 0x3A8D3BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawClanLuckyBagReq // TypeDefIndex: 7989
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public ulong bag_id; // 0x18
	[ProtoMember(4)]
	public uint level; // 0x20
	[ProtoMember(6)]
	public long created_at; // 0x28
	[ProtoMember(7)]
	public ulong creater_id; // 0x30

	// Methods

	// RVA: 0x3BA2E98 Offset: 0x3BA2E98 VA: 0x3BA2E98
	public void .ctor() { }
}

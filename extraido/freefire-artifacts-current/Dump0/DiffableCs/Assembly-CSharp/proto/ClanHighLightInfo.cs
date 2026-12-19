// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanHighLightInfo // TypeDefIndex: 8027
{

	// Fields
	[ProtoMember(1)]
	public EClan.HighLightType high_light_type; // 0x10
	[ProtoMember(2)]
	public ulong member_id; // 0x18
	[ProtoMember(3)]
	public uint like_num; // 0x20
	[ProtoMember(4)]
	public bool liked; // 0x24
	[ProtoMember(5)]
	public long update_at; // 0x28
	[ProtoMember(6)]
	public uint content; // 0x30

	// Methods

	// RVA: 0x3BA4128 Offset: 0x3BA4128 VA: 0x3BA4128
	public void .ctor() { }
}

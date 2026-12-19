// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChummyState // TypeDefIndex: 7165
{

	// Fields
	[ProtoMember(1)]
	public ulong chummy_id; // 0x10
	[ProtoMember(2)]
	public EChummy.MultiRelationType multi_relation_type; // 0x18
	[ProtoMember(3)]
	public uint intimacy; // 0x1C
	[ProtoMember(4)]
	public long create_at; // 0x20
	[ProtoMember(5)]
	public EChummy.RelationState state; // 0x28
	[ProtoMember(6)]
	public EChummy.Role role; // 0x2C
	[ProtoMember(7)]
	public long state_update_at; // 0x30

	// Methods

	// RVA: 0x3A8DA34 Offset: 0x3A8DA34 VA: 0x3A8DA34
	public void .ctor() { }
}

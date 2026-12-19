// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomCreateRuleRes // TypeDefIndex: 10299
{

	// Fields
	[ProtoMember(1)]
	public List<RoomCreateRuleDropDesc> room_create_rule_drops; // 0x10
	[ProtoMember(2)]
	public List<RoomCreateRuleDesc> room_create_rules; // 0x18
	[ProtoMember(3)]
	public List<RoomCSZoneConfigDesc> room_cs_zone_config; // 0x20
	[ProtoMember(4)]
	public List<RoomRecommendTagDesc> room_recommend_tags; // 0x28

	// Methods

	// RVA: 0x3DC137C Offset: 0x3DC137C VA: 0x3DC137C
	public void .ctor() { }
}

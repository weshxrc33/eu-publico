// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFollowRes // TypeDefIndex: 8964
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic info; // 0x10
	[ProtoMember(2)]
	public uint remaining_play_count; // 0x18
	[ProtoMember(3)]
	public uint remaining_follow_capacity; // 0x1C
	[ProtoMember(4)]
	public WorkshopCreatorStats creator_stats; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string fail_info; // 0x28

	// Methods

	// RVA: 0x3CA6170 Offset: 0x3CA6170 VA: 0x3CA6170
	public void .ctor() { }
}

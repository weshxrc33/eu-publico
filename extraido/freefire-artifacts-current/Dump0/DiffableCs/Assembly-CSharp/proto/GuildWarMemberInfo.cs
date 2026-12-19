// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarMemberInfo : IComparable<GuildWarMemberInfo> // TypeDefIndex: 6716
{

	// Fields
	[ProtoMember(1)]
	public ulong member_id; // 0x10
	[ProtoMember(2)]
	public uint round_id; // 0x18
	[ProtoMember(3)]
	public uint guild_war_point; // 0x1C

	// Methods

	// RVA: 0x3A85C0C Offset: 0x3A85C0C VA: 0x3A85C0C
	public void .ctor() { }

	// RVA: 0x3A85C14 Offset: 0x3A85C14 VA: 0x3A85C14 Slot: 4
	public int CompareTo(GuildWarMemberInfo other) { }
}

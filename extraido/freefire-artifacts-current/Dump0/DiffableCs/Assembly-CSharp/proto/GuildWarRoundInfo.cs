// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarRoundInfo : IComparable<GuildWarRoundInfo> // TypeDefIndex: 6718
{

	// Fields
	[ProtoMember(1)]
	public uint round_id; // 0x10
	[ProtoMember(2)]
	public uint point; // 0x14

	// Methods

	// RVA: 0x3A85CDC Offset: 0x3A85CDC VA: 0x3A85CDC
	public void .ctor() { }

	// RVA: 0x3A85CE4 Offset: 0x3A85CE4 VA: 0x3A85CE4 Slot: 4
	public int CompareTo(GuildWarRoundInfo other) { }
}

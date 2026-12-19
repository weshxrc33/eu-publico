// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MapProtectionDesc : IMessage // TypeDefIndex: 10984
{

	// Fields
	[ProtoMember(1)]
	public long start_time; // 0x10
	[ProtoMember(2)]
	public long end_time; // 0x18
	[ProtoMember(3)]
	public uint match_mode; // 0x20
	[ProtoMember(4)]
	public uint map_id; // 0x24
	[ProtoMember(5)]
	public uint match_count; // 0x28

	// Methods

	// RVA: 0x40ADFF4 Offset: 0x40ADFF4 VA: 0x40ADFF4
	public void .ctor() { }

	// RVA: 0x40ADFFC Offset: 0x40ADFFC VA: 0x40ADFFC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponExpLevelDesc : IMessage // TypeDefIndex: 10769
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public uint downer_bound; // 0x14
	[ProtoMember(3)]
	public uint upper_bound; // 0x18
	[ProtoMember(4)]
	public uint cycle_level_diff; // 0x1C
	[ProtoMember(5)]
	public bool is_v1_max_level; // 0x20
	[ProtoMember(6)]
	public uint addition; // 0x24

	// Methods

	// RVA: 0x3FC1874 Offset: 0x3FC1874 VA: 0x3FC1874
	public void .ctor() { }

	// RVA: 0x3FC187C Offset: 0x3FC187C VA: 0x3FC187C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

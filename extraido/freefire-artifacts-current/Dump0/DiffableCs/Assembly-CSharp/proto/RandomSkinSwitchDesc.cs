// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RandomSkinSwitchDesc : IMessage // TypeDefIndex: 10812
{

	// Fields
	[ProtoMember(1)]
	public bool is_open; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	public uint collection_type; // 0x18

	// Methods

	// RVA: 0x3FC51D8 Offset: 0x3FC51D8 VA: 0x3FC51D8
	public void .ctor() { }

	// RVA: 0x3FC51E0 Offset: 0x3FC51E0 VA: 0x3FC51E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

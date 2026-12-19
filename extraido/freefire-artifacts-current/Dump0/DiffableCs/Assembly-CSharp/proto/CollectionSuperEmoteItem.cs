// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionSuperEmoteItem // TypeDefIndex: 7321
{

	// Fields
	[ProtoMember(1)]
	public uint pre_super_emote_id; // 0x10
	[ProtoMember(2)]
	public uint cur_super_emote_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] random_emote_ids; // 0x18

	// Methods

	// RVA: 0x3A906B4 Offset: 0x3A906B4 VA: 0x3A906B4
	public void .ctor() { }
}

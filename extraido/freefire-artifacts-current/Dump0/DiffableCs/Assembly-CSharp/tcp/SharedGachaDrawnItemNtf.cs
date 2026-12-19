// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SharedGachaDrawnItemNtf // TypeDefIndex: 2222
{

	// Fields
	[ProtoMember(1)]
	public ulong shared_gacha_id; // 0x10
	[ProtoMember(2)]
	public uint pool_version; // 0x18
	[ProtoMember(3)]
	public List<SharedGachaPoolItemInfo> pool_item_list; // 0x20
	[ProtoMember(4)]
	public List<SharedGachaHistoryInfo> drawn_items; // 0x28
	[ProtoMember(5)]
	public float pity_item_init_prob; // 0x30
	[ProtoMember(6)]
	public float pity_item_current_prob; // 0x34

	// Methods

	// RVA: 0x220E30C Offset: 0x220E30C VA: 0x220E30C
	public void .ctor() { }
}

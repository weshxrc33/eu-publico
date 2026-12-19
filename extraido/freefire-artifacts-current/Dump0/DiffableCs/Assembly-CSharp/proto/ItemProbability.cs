// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ItemProbability // TypeDefIndex: 6799
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public Item item; // 0x18
	[ProtoMember(3)]
	public uint probability; // 0x20
	[ProtoMember(4)]
	public uint jackpot_id; // 0x24

	// Methods

	// RVA: 0x3A87774 Offset: 0x3A87774 VA: 0x3A87774
	public void .ctor() { }
}

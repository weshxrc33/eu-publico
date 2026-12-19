// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChestMultiPrice : IMessage // TypeDefIndex: 10410
{

	// Fields
	[ProtoMember(1)]
	public uint ten_num; // 0x10
	[ProtoMember(2)]
	public uint ten_price; // 0x14
	[ProtoMember(3)]
	public uint limit_num_ten; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] limit_price_ten; // 0x20
	[ProtoMember(5)]
	public uint exchange_ten_num; // 0x28
	[ProtoMember(6)]
	public uint exchange_ten_num2; // 0x2C

	// Methods

	// RVA: 0x3EC2B44 Offset: 0x3EC2B44 VA: 0x3EC2B44
	public void .ctor() { }

	// RVA: 0x3EC2B4C Offset: 0x3EC2B4C VA: 0x3EC2B4C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeItemPrice // TypeDefIndex: 10409
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] exchange_item_id_list; // 0x10
	[ProtoMember(2)]
	public uint exchange_once_num; // 0x18
	[ProtoMember(3)]
	public uint exchange_ten_num; // 0x1C

	// Methods

	// RVA: 0x3EC2B3C Offset: 0x3EC2B3C VA: 0x3EC2B3C
	public void .ctor() { }
}

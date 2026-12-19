// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeCurrencyDesc : IMessage // TypeDefIndex: 10437
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	public uint subtype; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string website; // 0x20

	// Methods

	// RVA: 0x3EC525C Offset: 0x3EC525C VA: 0x3EC525C
	public void .ctor() { }

	// RVA: 0x3EC52C0 Offset: 0x3EC52C0 VA: 0x3EC52C0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

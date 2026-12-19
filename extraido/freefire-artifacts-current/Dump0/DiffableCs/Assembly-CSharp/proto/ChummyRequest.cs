// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChummyRequest // TypeDefIndex: 7164
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic applicant_info; // 0x10
	[ProtoMember(2)]
	public long request_time; // 0x18
	[ProtoMember(3)]
	public uint multi_relation_type; // 0x20
	[ProtoMember(4)]
	public uint request_type; // 0x24

	// Methods

	// RVA: 0x3A8DA2C Offset: 0x3A8DA2C VA: 0x3A8DA2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FourSymbolsSignInDesc // TypeDefIndex: 10659
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint start_time; // 0x14
	[ProtoMember(3)]
	public uint end_time; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] weight; // 0x20
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x28

	// Methods

	// RVA: 0x3FBD20C Offset: 0x3FBD20C VA: 0x3FBD20C
	public void .ctor() { }
}

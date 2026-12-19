// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomCardGoodRateDesc // TypeDefIndex: 10516
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public AwardDesc award; // 0x18
	[ProtoMember(4)]
	public uint probability; // 0x20
	[ProtoMember(5)]
	public uint drop_limit; // 0x24
	[ProtoMember(6)]
	public uint odd_probability; // 0x28
	[ProtoMember(7)]
	public uint even_probability; // 0x2C

	// Methods

	// RVA: 0x3FB7874 Offset: 0x3FB7874 VA: 0x3FB7874
	public void .ctor() { }
}

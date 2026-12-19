// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PhoneNumControlDesc : IMessage // TypeDefIndex: 10482
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string area_code; // 0x18
	[ProtoMember(3)]
	public uint num_down; // 0x20
	[ProtoMember(4)]
	public uint num_up; // 0x24
	[DefaultValue("")]
	[ProtoMember(5)]
	public string country_code; // 0x28
	[ProtoMember(6)]
	public uint daily_limit; // 0x30

	// Methods

	// RVA: 0x3EC81B8 Offset: 0x3EC81B8 VA: 0x3EC81B8
	public void .ctor() { }

	// RVA: 0x3EC822C Offset: 0x3EC822C VA: 0x3EC822C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

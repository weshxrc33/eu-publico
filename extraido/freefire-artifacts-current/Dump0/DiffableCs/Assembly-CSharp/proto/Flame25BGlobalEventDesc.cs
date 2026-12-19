// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BGlobalEventDesc // TypeDefIndex: 11029
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint event_type; // 0x14
	[ProtoMember(4)]
	public uint event_value; // 0x18
	[ProtoMember(5)]
	public uint max_count; // 0x1C
	[ProtoMember(6)]
	public uint default_like_count; // 0x20
	[DefaultValue("")]
	[ProtoMember(7)]
	public string event_key; // 0x28

	// Methods

	// RVA: 0x40B03D4 Offset: 0x40B03D4 VA: 0x40B03D4
	public void .ctor() { }
}

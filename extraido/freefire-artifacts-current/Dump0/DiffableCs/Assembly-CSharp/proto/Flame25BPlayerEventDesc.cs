// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BPlayerEventDesc // TypeDefIndex: 11028
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint event_type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string event_key; // 0x18
	[ProtoMember(4)]
	public uint event_value; // 0x20
	[ProtoMember(5)]
	public bool is_mul_value; // 0x24

	// Methods

	// RVA: 0x40B0370 Offset: 0x40B0370 VA: 0x40B0370
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CallbackProcessDesc // TypeDefIndex: 10459
{

	// Fields
	[ProtoMember(1)]
	public uint callback_id; // 0x10
	[ProtoMember(2)]
	public uint process_id; // 0x14
	[ProtoMember(3)]
	public uint callback_value; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string award_cdn; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string award_cdn2; // 0x30

	// Methods

	// RVA: 0x3EC650C Offset: 0x3EC650C VA: 0x3EC650C
	public void .ctor() { }
}

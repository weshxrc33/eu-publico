// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SkinTimelineDesc : IMessage // TypeDefIndex: 10244
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string res_conf1; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string res_conf2; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string res_conf3; // 0x28
	[ProtoMember(6)]
	public long start_time; // 0x30
	[ProtoMember(7)]
	public long end_time; // 0x38

	// Methods

	// RVA: 0x3DBD12C Offset: 0x3DBD12C VA: 0x3DBD12C
	public void .ctor() { }

	// RVA: 0x3DBD1B0 Offset: 0x3DBD1B0 VA: 0x3DBD1B0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AgePolicyPreCheckDesc : IMessage // TypeDefIndex: 11071
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string ip; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string minor_policy; // 0x20
	[ProtoMember(4)]
	public uint minimum_version_ios; // 0x28
	[ProtoMember(5)]
	public uint minimum_version_andriod; // 0x2C

	// Methods

	// RVA: 0x40B1C44 Offset: 0x40B1C44 VA: 0x40B1C44
	public void .ctor() { }

	// RVA: 0x40B1CC8 Offset: 0x40B1CC8 VA: 0x40B1CC8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

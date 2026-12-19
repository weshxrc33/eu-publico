// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityTemplateDesc : IMessage // TypeDefIndex: 11127
{

	// Fields
	[ProtoMember(1)]
	public uint group_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string config_key; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string param1; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string param2; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string param3; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string param4; // 0x40

	// Methods

	// RVA: 0x41B210C Offset: 0x41B210C VA: 0x41B210C
	public void .ctor() { }

	// RVA: 0x41B21C0 Offset: 0x41B21C0 VA: 0x41B21C0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

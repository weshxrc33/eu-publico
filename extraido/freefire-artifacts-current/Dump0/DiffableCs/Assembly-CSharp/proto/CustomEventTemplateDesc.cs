// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventTemplateDesc : IMessage // TypeDefIndex: 10504
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string config_key; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string param1; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string param2; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string param3; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string param4; // 0x38

	// Methods

	// RVA: 0x3FB6B94 Offset: 0x3FB6B94 VA: 0x3FB6B94
	public void .ctor() { }

	// RVA: 0x3FB6C38 Offset: 0x3FB6C38 VA: 0x3FB6C38 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

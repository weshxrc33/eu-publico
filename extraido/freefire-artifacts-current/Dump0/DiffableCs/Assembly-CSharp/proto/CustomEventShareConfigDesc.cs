// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventShareConfigDesc // TypeDefIndex: 10513
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint assist_value_limit; // 0x14
	[ProtoMember(3)]
	public uint assist_value_amount; // 0x18
	[ProtoMember(4)]
	public uint token_id; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string title_key; // 0x20
	[ProtoMember(6)]
	public uint information_limit; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string information_key; // 0x30

	// Methods

	// RVA: 0x3FB7530 Offset: 0x3FB7530 VA: 0x3FB7530
	public void .ctor() { }
}

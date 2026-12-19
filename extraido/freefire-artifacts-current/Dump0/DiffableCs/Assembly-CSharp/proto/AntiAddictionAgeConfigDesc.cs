// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiAddictionAgeConfigDesc : IMessage // TypeDefIndex: 10487
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string age; // 0x10
	[ProtoMember(2)]
	public uint age_index; // 0x18
	[ProtoMember(3)]
	public bool parent_control; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string content_key; // 0x20

	// Methods

	// RVA: 0x3FB5324 Offset: 0x3FB5324 VA: 0x3FB5324
	public void .ctor() { }

	// RVA: 0x3FB5398 Offset: 0x3FB5398 VA: 0x3FB5398 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PreviewWebDesc : IMessage // TypeDefIndex: 10249
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string web_icon; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string web_url; // 0x28

	// Methods

	// RVA: 0x3DBD4A0 Offset: 0x3DBD4A0 VA: 0x3DBD4A0
	public void .ctor() { }

	// RVA: 0x3DBD524 Offset: 0x3DBD524 VA: 0x3DBD524 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

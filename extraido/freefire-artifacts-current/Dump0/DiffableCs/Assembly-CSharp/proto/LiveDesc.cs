// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LiveDesc : IMessage // TypeDefIndex: 10615
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string tab_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string web_link; // 0x20
	[ProtoMember(4)]
	public List<LivePopupDesc> live_popup; // 0x28

	// Methods

	// RVA: 0x3FBAE28 Offset: 0x3FBAE28 VA: 0x3FBAE28
	public void .ctor() { }

	// RVA: 0x3FBAEF0 Offset: 0x3FBAEF0 VA: 0x3FBAEF0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

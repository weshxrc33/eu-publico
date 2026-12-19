// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ExternalIconInfo : IMessage // TypeDefIndex: 2365
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string external_icon; // 0x10
	[ProtoMember(2)]
	public EExternalIcon.Status status; // 0x18
	[ProtoMember(3)]
	public EExternalIcon.ShowType show_type; // 0x1C

	// Methods

	// RVA: 0x2313A70 Offset: 0x2313A70 VA: 0x2313A70
	public void .ctor() { }

	// RVA: 0x2313AD4 Offset: 0x2313AD4 VA: 0x2313AD4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExternalIconInfo : IMessage // TypeDefIndex: 7238
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string external_icon; // 0x10
	[ProtoMember(2)]
	public EAccount.ExternalIconStatus status; // 0x18
	[ProtoMember(3)]
	public EAccount.ExternalIconShowType show_type; // 0x1C

	// Methods

	// RVA: 0x3A8EB3C Offset: 0x3A8EB3C VA: 0x3A8EB3C
	public void .ctor() { }

	// RVA: 0x3A8EBA0 Offset: 0x3A8EBA0 VA: 0x3A8EBA0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

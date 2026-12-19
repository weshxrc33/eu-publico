// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EsportsWebLinkDesc : IMessage // TypeDefIndex: 11133
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string web_link; // 0x18

	// Methods

	// RVA: 0x41B2AC8 Offset: 0x41B2AC8 VA: 0x41B2AC8
	public void .ctor() { }

	// RVA: 0x41B2B2C Offset: 0x41B2B2C VA: 0x41B2B2C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

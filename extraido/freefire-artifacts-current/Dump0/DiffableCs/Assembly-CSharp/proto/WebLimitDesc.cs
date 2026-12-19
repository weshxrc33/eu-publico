// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebLimitDesc : IMessage // TypeDefIndex: 10988
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string host; // 0x10
	[ProtoMember(2)]
	public uint limit_type; // 0x18

	// Methods

	// RVA: 0x40AE698 Offset: 0x40AE698 VA: 0x40AE698
	public void .ctor() { }

	// RVA: 0x40AE6FC Offset: 0x40AE6FC VA: 0x40AE6FC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EventPushParamDesc : IMessage // TypeDefIndex: 10862
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint intimacy_threshold; // 0x18

	// Methods

	// RVA: 0x40A87A8 Offset: 0x40A87A8 VA: 0x40A87A8
	public void .ctor() { }

	// RVA: 0x40A880C Offset: 0x40A880C VA: 0x40A880C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

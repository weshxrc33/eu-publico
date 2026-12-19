// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ReleaseVersion : IMessage // TypeDefIndex: 8303
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string name; // 0x10
	[ProtoMember(2)]
	public long start_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20

	// Methods

	// RVA: 0x3BB32E0 Offset: 0x3BB32E0 VA: 0x3BB32E0
	public void .ctor() { }

	// RVA: 0x3BB3344 Offset: 0x3BB3344 VA: 0x3BB3344 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

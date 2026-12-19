// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RegionIDMapping : IMessage // TypeDefIndex: 6818
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string region; // 0x18

	// Methods

	// RVA: 0x3A87868 Offset: 0x3A87868 VA: 0x3A87868
	public void .ctor() { }

	// RVA: 0x3A878CC Offset: 0x3A878CC VA: 0x3A878CC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

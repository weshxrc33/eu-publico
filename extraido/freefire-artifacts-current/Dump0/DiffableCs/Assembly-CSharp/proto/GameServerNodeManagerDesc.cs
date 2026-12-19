// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameServerNodeManagerDesc : IMessage // TypeDefIndex: 10488
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string node_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string server_ip; // 0x20
	[ProtoMember(4)]
	public bool is_default; // 0x28
	[ProtoMember(5)]
	public uint warn_capacity; // 0x2C
	[ProtoMember(6)]
	[DefaultValue("")]
	public string lock_region; // 0x30

	// Methods

	// RVA: 0x3FB5468 Offset: 0x3FB5468 VA: 0x3FB5468
	public void .ctor() { }

	// RVA: 0x3FB54FC Offset: 0x3FB54FC VA: 0x3FB54FC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

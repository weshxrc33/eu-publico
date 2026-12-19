// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AppIconRegionDesc : IMessage // TypeDefIndex: 10935
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string icon; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string desc; // 0x20
	[ProtoMember(4)]
	public uint type; // 0x28
	[ProtoMember(5)]
	public long start_time; // 0x30
	[ProtoMember(6)]
	public long end_time; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string region; // 0x40

	// Methods

	// RVA: 0x40AC448 Offset: 0x40AC448 VA: 0x40AC448
	public void .ctor() { }

	// RVA: 0x40AC4CC Offset: 0x40AC4CC VA: 0x40AC4CC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

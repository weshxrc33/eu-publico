// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Chaos24BPeriodDesc // TypeDefIndex: 10882
{

	// Fields
	[ProtoMember(1)]
	public uint period; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] play_event_ids; // 0x18
	[ProtoMember(3)]
	public List<string> formula; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30

	// Methods

	// RVA: 0x40A960C Offset: 0x40A960C VA: 0x40A960C
	public void .ctor() { }
}

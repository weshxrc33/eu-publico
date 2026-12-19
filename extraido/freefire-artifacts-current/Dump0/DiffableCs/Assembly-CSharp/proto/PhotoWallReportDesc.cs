// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PhotoWallReportDesc : IMessage // TypeDefIndex: 10767
{

	// Fields
	[ProtoMember(1)]
	public uint punish_reported_limit; // 0x10
	[ProtoMember(2)]
	public uint ban_duration; // 0x14
	[ProtoMember(3)]
	public uint daily_report_limit; // 0x18

	// Methods

	// RVA: 0x3FC17C8 Offset: 0x3FC17C8 VA: 0x3FC17C8
	public void .ctor() { }

	// RVA: 0x3FC17D0 Offset: 0x3FC17D0 VA: 0x3FC17D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

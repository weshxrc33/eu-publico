// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FestivalAttendanceItem // TypeDefIndex: 7908
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint signed; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public uint drop_max_num; // 0x20

	// Methods

	// RVA: 0x3B9E494 Offset: 0x3B9E494 VA: 0x3B9E494
	public void .ctor() { }
}

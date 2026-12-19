// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AttendanceItem // TypeDefIndex: 7907
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint signed; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public bool is_big_prize; // 0x20

	// Methods

	// RVA: 0x3B9E408 Offset: 0x3B9E408 VA: 0x3B9E408
	public void .ctor() { }
}

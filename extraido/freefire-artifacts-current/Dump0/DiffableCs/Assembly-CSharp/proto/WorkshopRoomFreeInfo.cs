// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopRoomFreeInfo // TypeDefIndex: 7067
{

	// Fields
	[ProtoMember(1)]
	public bool free_forever; // 0x10
	[ProtoMember(2)]
	public bool limit_open; // 0x11
	[ProtoMember(3)]
	public uint general_times; // 0x14
	[ProtoMember(4)]
	public uint init_general_times; // 0x18
	[ProtoMember(5)]
	public long next_refresh_time; // 0x20

	// Methods

	// RVA: 0x3A8B340 Offset: 0x3A8B340 VA: 0x3A8B340
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSetOccupationSelectReq // TypeDefIndex: 9415
{

	// Fields
	[ProtoMember(3)]
	public ulong group_id; // 0x10
	[ProtoMember(4)]
	public ulong room_id; // 0x18
	[ProtoMember(5)]
	public List<CSSetOccupationSelectReq.SelectInfo> select_list; // 0x20

	// Methods

	// RVA: 0x3DAB4E0 Offset: 0x3DAB4E0 VA: 0x3DAB4E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectInfo // TypeDefIndex: 9414
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public uint occupation_id; // 0x18
	[ProtoMember(4)]
	public uint extend_val; // 0x1C

	// Methods

	// RVA: 0x3DAB56C Offset: 0x3DAB56C VA: 0x3DAB56C
	public void .ctor() { }
}

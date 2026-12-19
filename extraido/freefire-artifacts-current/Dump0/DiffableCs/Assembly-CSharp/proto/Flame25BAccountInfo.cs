// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BAccountInfo // TypeDefIndex: 9788
{

	// Fields
	[ProtoMember(1)]
	public Flame25BAccountInfo.Flame25BPrivateAccountInfo private_info; // 0x10
	[ProtoMember(2)]
	public Flame25BPublicAccountInfo public_info; // 0x18
	[ProtoMember(3)]
	public List<Flame25BAccountInfo.Flame25BDailyProgress> daily_progresses; // 0x20
	[ProtoMember(4)]
	public List<Flame25BAccountInfo.Flame25BLikeEvent> like_events; // 0x28

	// Methods

	// RVA: 0x3DB3190 Offset: 0x3DB3190 VA: 0x3DB3190
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BPrivateAccountInfo // TypeDefIndex: 9785
{

	// Fields
	[ProtoMember(1)]
	public uint choose_pose_id; // 0x10
	[ProtoMember(2)]
	public uint daily_like_total; // 0x14
	[ProtoMember(3)]
	public long update_like_time; // 0x18
	[ProtoMember(4)]
	public uint max_progress; // 0x20
	[ProtoMember(5)]
	public long update_progress_time; // 0x28
	[ProtoMember(6)]
	public bool is_use_loading; // 0x30
	[ProtoMember(7)]
	public uint reach_progress; // 0x34
	[ProtoMember(8)]
	public bool is_init; // 0x38
	[ProtoMember(9)]
	public uint match_progress; // 0x3C
	[ProtoMember(10)]
	public uint like_progress; // 0x40

	// Methods

	// RVA: 0x3DB3270 Offset: 0x3DB3270 VA: 0x3DB3270
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BLikeEvent // TypeDefIndex: 9786
{

	// Fields
	[ProtoMember(1)]
	public ulong event_serial_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public long like_time; // 0x20

	// Methods

	// RVA: 0x3DB3278 Offset: 0x3DB3278 VA: 0x3DB3278
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BDailyProgress // TypeDefIndex: 9787
{

	// Fields
	[ProtoMember(1)]
	public long update_time; // 0x10
	[ProtoMember(2)]
	public uint progress; // 0x18

	// Methods

	// RVA: 0x3DB3280 Offset: 0x3DB3280 VA: 0x3DB3280
	public void .ctor() { }
}

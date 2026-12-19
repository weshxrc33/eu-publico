// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TenthSpecialSysDesc : IMessage // TypeDefIndex: 11158
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(11)]
	public bool activity_enabled; // 0x14
	[ProtoMember(12)]
	public uint pregrant_level; // 0x18
	[ProtoMember(13)]
	public long activity_start_time; // 0x20
	[ProtoMember(14)]
	public long activity_end_time; // 0x28
	[ProtoMember(15)]
	public List<TenthSpecialSysDesc.ItemInfo> item_list; // 0x30
	[ProtoMember(16)]
	public uint bind_activity_id; // 0x38
	[ProtoMember(21)]
	public bool pregrant_enabled; // 0x3C
	[ProtoMember(22)]
	public long pregrant_start_time; // 0x40
	[ProtoMember(23)]
	public long pregrant_end_time; // 0x48
	[ProtoMember(24)]
	public double pregrant_rate; // 0x50
	[ProtoMember(25)]
	public uint pregrant_burst; // 0x58
	[ProtoMember(31)]
	public bool pregrant_cleanup_enabled; // 0x5C
	[ProtoMember(32)]
	public long pregrant_cleanup_start_time; // 0x60
	[ProtoMember(33)]
	public long pregrant_cleanup_end_time; // 0x68
	[ProtoMember(34)]
	public long last_login_cutoff_time; // 0x70

	// Methods

	// RVA: 0x41B3924 Offset: 0x41B3924 VA: 0x41B3924
	public void .ctor() { }

	// RVA: 0x41B39B0 Offset: 0x41B39B0 VA: 0x41B39B0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ItemInfo : IMessage // TypeDefIndex: 11157
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint item_amount; // 0x14

	// Methods

	// RVA: 0x41B3CE4 Offset: 0x41B3CE4 VA: 0x41B3CE4
	public void .ctor() { }

	// RVA: 0x41B3CEC Offset: 0x41B3CEC VA: 0x41B3CEC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

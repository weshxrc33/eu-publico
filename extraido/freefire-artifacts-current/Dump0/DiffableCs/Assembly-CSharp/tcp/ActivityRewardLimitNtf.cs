// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ActivityRewardLimitNtf // TypeDefIndex: 1583
{

	// Fields
	[ProtoMember(1)]
	public List<ActivityRewardLimitNtf.LimitInfo> limit_infos; // 0x10

	// Methods

	// RVA: 0x2200910 Offset: 0x2200910 VA: 0x2200910
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class LimitInfo // TypeDefIndex: 1582
{

	// Fields
	[ProtoMember(1)]
	public uint limit_id; // 0x10
	[ProtoMember(2)]
	public uint total_amount; // 0x14
	[ProtoMember(3)]
	public uint week_amount; // 0x18
	[ProtoMember(4)]
	public uint month_amount; // 0x1C
	[ProtoMember(5)]
	public long update_time; // 0x20

	// Methods

	// RVA: 0x220099C Offset: 0x220099C VA: 0x220099C
	public void .ctor() { }
}

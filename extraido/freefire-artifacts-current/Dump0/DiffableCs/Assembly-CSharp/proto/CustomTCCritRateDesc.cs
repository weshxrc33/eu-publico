// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomTCCritRateDesc // TypeDefIndex: 10524
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint active_level; // 0x14
	[ProtoMember(3)]
	public uint no_crit_rate; // 0x18
	[ProtoMember(4)]
	public uint crit_rate_total; // 0x1C
	[ProtoMember(5)]
	public List<CustomTCCritRateDesc.CritRateInfo> crit_rates; // 0x20
	[ProtoMember(6)]
	public uint piece; // 0x28

	// Methods

	// RVA: 0x3FB7A34 Offset: 0x3FB7A34 VA: 0x3FB7A34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CritRateInfo // TypeDefIndex: 10523
{

	// Fields
	[ProtoMember(1)]
	public uint multiple; // 0x10
	[ProtoMember(2)]
	public uint begin; // 0x14
	[ProtoMember(3)]
	public uint end; // 0x18

	// Methods

	// RVA: 0x3FB7AC0 Offset: 0x3FB7AC0 VA: 0x3FB7AC0
	public void .ctor() { }
}

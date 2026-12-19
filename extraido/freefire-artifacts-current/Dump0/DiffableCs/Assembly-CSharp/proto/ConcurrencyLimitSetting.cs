// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ConcurrencyLimitSetting // TypeDefIndex: 11126
{

	// Fields
	[ProtoMember(1)]
	public ConcurrencyLimitSetting.Handler handler_name; // 0x10
	[ProtoMember(2)]
	public uint worker_count; // 0x14
	[ProtoMember(3)]
	public uint data_channel_length; // 0x18
	[ProtoMember(4)]
	public uint process_rate; // 0x1C
	[ProtoMember(5)]
	public uint process_burst; // 0x20
	[ProtoMember(6)]
	public uint process_cnt_per_worker; // 0x24

	// Methods

	// RVA: 0x41B2104 Offset: 0x41B2104 VA: 0x41B2104
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Handler // TypeDefIndex: 11125
{

	// Fields
	public int value__; // 0x0
	public const ConcurrencyLimitSetting.Handler None = 0;
	public const ConcurrencyLimitSetting.Handler LBS_BatchRemoveCoordinates = 1;
}

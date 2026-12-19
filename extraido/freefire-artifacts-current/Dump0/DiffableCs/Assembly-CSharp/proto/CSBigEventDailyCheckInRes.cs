// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBigEventDailyCheckInRes // TypeDefIndex: 9143
{

	// Fields
	[ProtoMember(1)]
	public bool is_success; // 0x10
	[ProtoMember(2)]
	public long check_time; // 0x18
	[ProtoMember(3)]
	public uint accumulated_days; // 0x20
	[ProtoMember(4)]
	public bool is_check_today; // 0x24
	[ProtoMember(5)]
	public ExchangeChangeData award; // 0x28

	// Methods

	// RVA: 0x3CACC94 Offset: 0x3CACC94 VA: 0x3CACC94
	public void .ctor() { }
}

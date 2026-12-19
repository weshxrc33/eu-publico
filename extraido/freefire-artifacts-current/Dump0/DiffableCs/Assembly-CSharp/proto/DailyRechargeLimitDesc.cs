// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DailyRechargeLimitDesc : IMessage // TypeDefIndex: 10486
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public EAntiAddiction.AgeState age; // 0x18
	[ProtoMember(3)]
	public uint daily_recharge_limit; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string refresh; // 0x20

	// Methods

	// RVA: 0x3FB51E0 Offset: 0x3FB51E0 VA: 0x3FB51E0
	public void .ctor() { }

	// RVA: 0x3FB5254 Offset: 0x3FB5254 VA: 0x3FB5254 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

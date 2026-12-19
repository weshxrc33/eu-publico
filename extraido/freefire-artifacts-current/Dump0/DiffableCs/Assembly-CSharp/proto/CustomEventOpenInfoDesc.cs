// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventOpenInfoDesc : IMessage // TypeDefIndex: 10502
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint template_id; // 0x14
	[ProtoMember(3)]
	public ECustomEvent.EventState event_state; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string start_time; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string end_time; // 0x28
	[ProtoMember(6)]
	public uint start_timestamp; // 0x30
	[ProtoMember(7)]
	public uint end_timestamp; // 0x34
	[ProtoMember(8)]
	[DefaultValue("")]
	public string cdn_url; // 0x38
	[ProtoMember(9)]
	public uint type; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string effect_res; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string mask_cdn_url; // 0x50
	[ProtoMember(12)]
	[DefaultValue("")]
	public string event_mission_url; // 0x58
	[ProtoMember(13)]
	[DefaultValue("")]
	public string est_start_time; // 0x60
	[ProtoMember(14)]
	public uint est_start_timestamp; // 0x68
	public uint LocateType; // 0x6C

	// Methods

	// RVA: 0x3FB66C4 Offset: 0x3FB66C4 VA: 0x3FB66C4
	public void .ctor() { }

	// RVA: 0x3FB6790 Offset: 0x3FB6790 VA: 0x3FB6790
	private void OnConstructor() { }

	// RVA: 0x3FB6798 Offset: 0x3FB6798 VA: 0x3FB6798 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

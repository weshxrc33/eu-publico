// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFAntiConfigDesc : IMessage // TypeDefIndex: 10597
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool enable; // 0x18
	[ProtoMember(3)]
	public bool hpe_enable; // 0x19
	[ProtoMember(4)]
	public bool ffi_enable; // 0x1A
	[ProtoMember(5)]
	public bool mtp_lite_data_enable; // 0x1B
	[ProtoMember(6)]
	public bool ffm_enable; // 0x1C
	[ProtoMember(7)]
	public bool ffo_enable; // 0x1D

	// Methods

	// RVA: 0x3FBA214 Offset: 0x3FBA214 VA: 0x3FBA214
	public void .ctor() { }

	// RVA: 0x3FBA278 Offset: 0x3FBA278 VA: 0x3FBA278 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

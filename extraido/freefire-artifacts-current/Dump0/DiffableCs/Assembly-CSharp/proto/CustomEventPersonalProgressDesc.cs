// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventPersonalProgressDesc // TypeDefIndex: 10512
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint progress_id; // 0x14
	[ProtoMember(3)]
	public uint token_amount; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3FB74A4 Offset: 0x3FB74A4 VA: 0x3FB74A4
	public void .ctor() { }
}

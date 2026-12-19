// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSActivityTriggerReq // TypeDefIndex: 7916
{

	// Fields
	[ProtoMember(1)]
	public uint event_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] optional_download_id; // 0x20
	[ProtoMember(5)]
	public uint activity_id; // 0x28
	[ProtoMember(6)]
	public CommonShare share_data; // 0x30

	// Methods

	// RVA: 0x3BA01D0 Offset: 0x3BA01D0 VA: 0x3BA01D0
	public void .ctor() { }
}

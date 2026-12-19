// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSMicMuteAccusationCountReq // TypeDefIndex: 9080
{

	// Fields
	[ProtoMember(1)]
	public List<MicMuteAccusationCount> accusation_counts; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string noti_region; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string ban_type; // 0x20

	// Methods

	// RVA: 0x3CAB77C Offset: 0x3CAB77C VA: 0x3CAB77C
	public void .ctor() { }
}

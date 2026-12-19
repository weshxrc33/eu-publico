// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAccusationCountReq // TypeDefIndex: 8789
{

	// Fields
	[ProtoMember(1)]
	public List<AccusationCount> accusation_counts; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string noti_region; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string lock_region; // 0x20

	// Methods

	// RVA: 0x3CA1B74 Offset: 0x3CA1B74 VA: 0x3CA1B74
	public void .ctor() { }
}

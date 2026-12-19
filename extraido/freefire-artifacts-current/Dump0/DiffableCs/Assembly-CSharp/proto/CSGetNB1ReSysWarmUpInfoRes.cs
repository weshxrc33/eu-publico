// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB1ReSysWarmUpInfoRes // TypeDefIndex: 10097
{

	// Fields
	[ProtoMember(1)]
	public NB1ReSysWarmUpSettingDesc settings; // 0x10
	[ProtoMember(2)]
	public bool has_token; // 0x18
	[ProtoMember(3)]
	public bool has_final_reward; // 0x19
	[ProtoMember(4)]
	public List<BigEventProgressAwardDesc> nb1_progress_award_desc; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string claimed_date; // 0x28

	// Methods

	// RVA: 0x3DBA55C Offset: 0x3DBA55C VA: 0x3DBA55C
	public void .ctor() { }
}

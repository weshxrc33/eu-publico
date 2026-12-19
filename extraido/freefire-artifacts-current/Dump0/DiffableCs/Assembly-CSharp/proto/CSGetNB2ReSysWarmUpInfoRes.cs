// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB2ReSysWarmUpInfoRes // TypeDefIndex: 10123
{

	// Fields
	[ProtoMember(1)]
	public NB2ReSysSettingDesc settings; // 0x10
	[ProtoMember(2)]
	public bool has_token; // 0x18
	[ProtoMember(3)]
	public bool has_final_reward; // 0x19
	[ProtoMember(4)]
	public List<BigEventProgressAwardDesc> nb2_progress_award_desc; // 0x20
	[ProtoMember(5)]
	public long claimed_date; // 0x28
	[ProtoMember(6)]
	public uint choose_id; // 0x30

	// Methods

	// RVA: 0x3DBABE8 Offset: 0x3DBABE8 VA: 0x3DBABE8
	public void .ctor() { }
}

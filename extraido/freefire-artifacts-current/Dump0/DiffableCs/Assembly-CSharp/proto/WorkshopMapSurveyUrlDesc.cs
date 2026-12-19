// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopMapSurveyUrlDesc // TypeDefIndex: 10832
{

	// Fields
	[ProtoMember(1)]
	public uint survey_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string include_map_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string survey_url; // 0x28
	[ProtoMember(5)]
	public long shelf_timestamp; // 0x30
	[ProtoMember(6)]
	public long under_timestamp; // 0x38

	// Methods

	// RVA: 0x40A6AB4 Offset: 0x40A6AB4 VA: 0x40A6AB4
	public void .ctor() { }
}

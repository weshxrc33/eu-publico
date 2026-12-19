// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameplaySurveyDesc // TypeDefIndex: 10865
{

	// Fields
	[ProtoMember(1)]
	public uint survey_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x20
	[ProtoMember(4)]
	public uint map_id; // 0x24
	[DefaultValue("")]
	[ProtoMember(5)]
	public string survey_url; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string shelf_time; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string under_time; // 0x38
	[ProtoMember(8)]
	public long shelf_time_stamp; // 0x40
	[ProtoMember(9)]
	public long under_time_stamp; // 0x48

	// Methods

	// RVA: 0x40A895C Offset: 0x40A895C VA: 0x40A895C
	public void .ctor() { }
}

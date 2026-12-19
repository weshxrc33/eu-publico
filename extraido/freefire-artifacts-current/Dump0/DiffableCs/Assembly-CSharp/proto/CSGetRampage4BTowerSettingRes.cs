// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRampage4BTowerSettingRes // TypeDefIndex: 9135
{

	// Fields
	[ProtoMember(1)]
	public List<Rampage4BTowerDesc> rampage4b_tower; // 0x10
	[ProtoMember(2)]
	public List<Rampage4BTowerStoryDesc> rampage4b_tower_story; // 0x18
	[ProtoMember(3)]
	public Rampage4BTowerGoSettingShow tower_go_setting; // 0x20
	[ProtoMember(4)]
	public List<Rampage4BTowerProgressSettingDesc> process_setting; // 0x28
	[ProtoMember(5)]
	public List<Rampage4BTowerWeather> tower_weather; // 0x30

	// Methods

	// RVA: 0x3CACA50 Offset: 0x3CACA50 VA: 0x3CACA50
	public void .ctor() { }
}

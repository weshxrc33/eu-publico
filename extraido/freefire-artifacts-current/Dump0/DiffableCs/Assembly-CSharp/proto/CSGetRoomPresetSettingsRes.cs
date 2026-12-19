// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRoomPresetSettingsRes // TypeDefIndex: 7545
{

	// Fields
	[ProtoMember(1)]
	public List<RoomPresetSetting> preset_settings; // 0x10
	[ProtoMember(2)]
	public List<RoomPresetFriendUsage> friend_usages; // 0x18
	[ProtoMember(3)]
	public List<RoomSwitchDesc> room_switches; // 0x20
	[ProtoMember(4)]
	public List<RoomRecommendTagDesc> room_recommend_tags; // 0x28

	// Methods

	// RVA: 0x3A946CC Offset: 0x3A946CC VA: 0x3A946CC
	public void .ctor() { }
}

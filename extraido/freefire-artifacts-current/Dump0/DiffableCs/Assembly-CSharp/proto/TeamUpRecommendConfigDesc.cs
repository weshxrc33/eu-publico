// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamUpRecommendConfigDesc : IMessage // TypeDefIndex: 10618
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint group_mode; // 0x14
	[ProtoMember(3)]
	public double kd; // 0x18
	[ProtoMember(4)]
	public double head_shot; // 0x20
	[ProtoMember(5)]
	public double win_rate; // 0x28
	[ProtoMember(6)]
	public uint invite_resp_check_threshold; // 0x30
	[ProtoMember(7)]
	public double invite_resp_refuse_rate; // 0x38

	// Methods

	// RVA: 0x3FBB250 Offset: 0x3FBB250 VA: 0x3FBB250
	public void .ctor() { }

	// RVA: 0x3FBB258 Offset: 0x3FBB258 VA: 0x3FBB258 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

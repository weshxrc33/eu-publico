// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RankingStatsSummary : IMessage // TypeDefIndex: 2302
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint group_mode; // 0x14
	[ProtoMember(3)]
	public float kd; // 0x18
	[ProtoMember(4)]
	public float head_short; // 0x1C
	[ProtoMember(5)]
	public float win_rate; // 0x20

	// Methods

	// RVA: 0x220FB60 Offset: 0x220FB60 VA: 0x220FB60
	public void .ctor() { }

	// RVA: 0x220FB68 Offset: 0x220FB68 VA: 0x220FB68 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

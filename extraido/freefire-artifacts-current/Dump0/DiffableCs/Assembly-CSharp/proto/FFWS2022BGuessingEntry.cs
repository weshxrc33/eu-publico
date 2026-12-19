// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWS2022BGuessingEntry // TypeDefIndex: 9225
{

	// Fields
	[ProtoMember(1)]
	public uint entry_id; // 0x10
	[ProtoMember(2)]
	public uint ai_guess_id; // 0x14
	[ProtoMember(3)]
	public uint player_guess_id; // 0x18
	[ProtoMember(4)]
	public ELimitedEvent.FFWSGuessingAwardStatus award_status; // 0x1C

	// Methods

	// RVA: 0x3CAFCD8 Offset: 0x3CAFCD8 VA: 0x3CAFCD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchmakingBlacklistParamDesc : IMessage // TypeDefIndex: 10466
{

	// Fields
	[ProtoMember(1)]
	public uint duration; // 0x10
	[ProtoMember(2)]
	public uint max_count; // 0x14
	[ProtoMember(3)]
	public bool is_open; // 0x18
	[ProtoMember(4)]
	public uint prime_additional_count; // 0x1C

	// Methods

	// RVA: 0x3EC6B80 Offset: 0x3EC6B80 VA: 0x3EC6B80
	public void .ctor() { }

	// RVA: 0x3EC6B88 Offset: 0x3EC6B88 VA: 0x3EC6B88 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

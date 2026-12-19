// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSGuessingAwardDesc // TypeDefIndex: 10626
{

	// Fields
	[ProtoMember(1)]
	public uint session; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.FFWSGuessingAwardType award_enum; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public uint guessing_entries; // 0x20

	// Methods

	// RVA: 0x3FBB680 Offset: 0x3FBB680 VA: 0x3FBB680
	public void .ctor() { }
}

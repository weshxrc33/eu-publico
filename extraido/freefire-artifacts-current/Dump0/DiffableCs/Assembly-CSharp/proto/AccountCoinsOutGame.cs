// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountCoinsOutGame : IMessage // TypeDefIndex: 7799
{

	// Fields
	[ProtoMember(1)]
	public uint coins_weekly; // 0x10
	[ProtoMember(2)]
	public long next_refresh_time; // 0x18

	// Methods

	// RVA: 0x3A9CBBC Offset: 0x3A9CBBC VA: 0x3A9CBBC
	public void .ctor() { }

	// RVA: 0x3A9CBC4 Offset: 0x3A9CBC4 VA: 0x3A9CBC4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

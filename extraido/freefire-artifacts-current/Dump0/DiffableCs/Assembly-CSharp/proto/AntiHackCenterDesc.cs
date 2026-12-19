// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiHackCenterDesc : IMessage // TypeDefIndex: 10344
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string link; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string ban_list_url; // 0x28

	// Methods

	// RVA: 0x3EBB958 Offset: 0x3EBB958 VA: 0x3EBB958
	public void .ctor() { }

	// RVA: 0x3EBB9DC Offset: 0x3EBB9DC VA: 0x3EBB9DC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

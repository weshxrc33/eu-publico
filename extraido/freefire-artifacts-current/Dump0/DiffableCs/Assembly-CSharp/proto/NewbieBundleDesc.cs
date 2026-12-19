// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewbieBundleDesc : IMessage // TypeDefIndex: 10301
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint store_id; // 0x18

	// Methods

	// RVA: 0x3DC1578 Offset: 0x3DC1578 VA: 0x3DC1578
	public void .ctor() { }

	// RVA: 0x3DC15DC Offset: 0x3DC15DC VA: 0x3DC15DC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

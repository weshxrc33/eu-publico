// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ResourceDownloadInfo // TypeDefIndex: 7112
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public uint map_id; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x1C
	[ProtoMember(4)]
	public WorkshopMatchmakingRule matchmaking_rule; // 0x20

	// Methods

	// RVA: 0x3A8CCFC Offset: 0x3A8CCFC VA: 0x3A8CCFC
	public void .ctor() { }
}

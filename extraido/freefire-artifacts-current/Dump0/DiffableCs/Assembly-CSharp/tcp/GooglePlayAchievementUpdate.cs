// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GooglePlayAchievementUpdate // TypeDefIndex: 1780
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string gp_id; // 0x18
	[ProtoMember(3)]
	public uint delta_progress; // 0x20
	[ProtoMember(4)]
	public uint current_progress; // 0x24

	// Methods

	// RVA: 0x22026CC Offset: 0x22026CC VA: 0x22026CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GooglePlayAchievementUpdateNtf // TypeDefIndex: 1779
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string player_id; // 0x18
	[ProtoMember(3)]
	public List<GooglePlayAchievementUpdate> updates; // 0x20

	// Methods

	// RVA: 0x2202614 Offset: 0x2202614 VA: 0x2202614
	public void .ctor() { }
}

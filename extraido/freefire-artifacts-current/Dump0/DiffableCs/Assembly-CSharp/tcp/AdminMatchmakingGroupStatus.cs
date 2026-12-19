// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AdminMatchmakingGroupStatus // TypeDefIndex: 1992
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public long create_time_stamp; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string create_time; // 0x20

	// Methods

	// RVA: 0x220B068 Offset: 0x220B068 VA: 0x220B068
	public void .ctor() { }
}

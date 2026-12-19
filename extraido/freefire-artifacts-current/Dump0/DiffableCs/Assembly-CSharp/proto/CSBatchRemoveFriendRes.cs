// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchRemoveFriendRes // TypeDefIndex: 8113
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] removee_list; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string noti_region; // 0x20

	// Methods

	// RVA: 0x3BA6C34 Offset: 0x3BA6C34 VA: 0x3BA6C34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomPresetFriendUsage // TypeDefIndex: 7547
{

	// Fields
	[ProtoMember(1)]
	public uint system_preset_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] friend_account_ids; // 0x18

	// Methods

	// RVA: 0x3A948E0 Offset: 0x3A948E0 VA: 0x3A948E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StreamerSettingsInfo // TypeDefIndex: 7478
{

	// Fields
	[ProtoMember(1)]
	public bool mask_enabled; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public List<EFriend.StreamerBlockedType> blocked_types; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] allowed_account_ids; // 0x20
	[ProtoMember(4)]
	public bool teammate_mask_enabled; // 0x28

	// Methods

	// RVA: 0x3A93740 Offset: 0x3A93740 VA: 0x3A93740
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateStreamerSettingsInfoReq // TypeDefIndex: 10215
{

	// Fields
	[ProtoMember(1)]
	public bool mask_enabled; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public List<EFriend.StreamerBlockedType> blocked_types; // 0x18
	[ProtoMember(3)]
	public bool teammate_mask_enabled; // 0x20

	// Methods

	// RVA: 0x3DBC1F8 Offset: 0x3DBC1F8 VA: 0x3DBC1F8
	public void .ctor() { }
}

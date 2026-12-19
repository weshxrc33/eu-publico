// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class JSSysCollectionSettingDesc // TypeDefIndex: 11140
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string unlock_image; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string lock_image; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string unlock_key; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string lock_key; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string share_image; // 0x38

	// Methods

	// RVA: 0x41B2EC0 Offset: 0x41B2EC0 VA: 0x41B2EC0
	public void .ctor() { }
}

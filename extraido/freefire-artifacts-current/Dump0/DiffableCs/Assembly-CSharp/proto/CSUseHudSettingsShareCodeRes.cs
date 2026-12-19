// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUseHudSettingsShareCodeRes // TypeDefIndex: 9527
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string version; // 0x10
	[ProtoMember(2)]
	public byte[] hud_settings; // 0x18
	[ProtoMember(3)]
	public ulong share_author_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string share_author_name; // 0x28

	// Methods

	// RVA: 0x3DADEE0 Offset: 0x3DADEE0 VA: 0x3DADEE0
	public void .ctor() { }
}

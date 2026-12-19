// Dll : Assembly-CSharp.dll
// Namespace: COW
[ProtoContract]
public class HudConfigs // TypeDefIndex: 24771
{

	// Fields
	[ProtoMember(1)]
	public int hud_grenade_dir; // 0x10
	[ProtoMember(2)]
	public int hud_grenade_dir2; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string hud_configs_json; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string release_version; // 0x20
	[ProtoMember(5)]
	public bool is_nortch_screen; // 0x28
	[ProtoMember(6)]
	public float screen_width; // 0x2C
	[ProtoMember(7)]
	public float screen_height; // 0x30
	[ProtoMember(8)]
	public float NGUI_screen_width; // 0x34
	[ProtoMember(9)]
	public float NGUI_screen_height; // 0x38
	[ProtoMember(10)]
	public bool contain_sensitivity; // 0x3C
	[ProtoMember(11)]
	public float sensitivity; // 0x40
	[ProtoMember(12)]
	public float ScopeSensitivity1x; // 0x44
	[ProtoMember(13)]
	public float ScopeSensitivity2x; // 0x48
	[ProtoMember(14)]
	public float ScopeSensitivity4x; // 0x4C
	[ProtoMember(15)]
	public float ScopeSensitivity8x; // 0x50
	[ProtoMember(16)]
	public float AuxAimSensitivity; // 0x54
	[ProtoMember(17)]
	public byte[] hud_configs_zip; // 0x58
	internal string m_CachedHudConfigsJson; // 0x60

	// Methods

	// RVA: 0x44DE3E4 Offset: 0x44DE3E4 VA: 0x44DE3E4
	public void .ctor() { }
}

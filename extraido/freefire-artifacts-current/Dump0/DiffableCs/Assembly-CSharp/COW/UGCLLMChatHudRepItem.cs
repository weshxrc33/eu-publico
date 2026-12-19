// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLLMChatHudRepItem // TypeDefIndex: 14036
{

	// Fields
	public const int PROP_ID_ISVISIBLE = -416000;
	public const int PROP_ID_BINDPERSONA = -416001;
	public const int PROP_ID_OFFSET = -416002;
	public const int PROP_ID_HEIGHTSCALE = -416003;
	public const int PROP_ID_SHOWSYSTEMREPLY = -416004;
	public const int PROP_ID_PERSONANICKNAME = -416005;
	public const int PROP_ID_PERSONAAVATAR = -416006;
	public const int PROP_ID_USERNICKNAME = -416007;
	public const int PROP_ID_USERAVATAR = -416008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnIsVisibleChangeEvent; // 0x18
	public Action<string> OnBindPersonaChangeEvent; // 0x20
	public Action<Vector2> OnOffsetChangeEvent; // 0x28
	public Action<float> OnHeightScaleChangeEvent; // 0x30
	public Action<bool> OnShowSystemReplyChangeEvent; // 0x38
	public Action<string> OnPersonaNickNameChangeEvent; // 0x40
	public Action<string> OnPersonaAvatarChangeEvent; // 0x48
	public Action<string> OnUserNickNameChangeEvent; // 0x50
	public Action<string> OnUserAvatarChangeEvent; // 0x58
	[CompilerGenerated]
	private bool <IsVisible>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <BindPersona>k__BackingField; // 0x68
	[CompilerGenerated]
	private Vector2 <Offset>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <HeightScale>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <ShowSystemReply>k__BackingField; // 0x7C
	[CompilerGenerated]
	private string <PersonaNickName>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <PersonaAvatar>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UserNickName>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <UserAvatar>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA0

	// Properties
	public bool IsVisible { get; set; }
	public string BindPersona { get; set; }
	public Vector2 Offset { get; set; }
	public float HeightScale { get; set; }
	public bool ShowSystemReply { get; set; }
	public string PersonaNickName { get; set; }
	public string PersonaAvatar { get; set; }
	public string UserNickName { get; set; }
	public string UserAvatar { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7252A74 Offset: 0x7252A74 VA: 0x7252A74
	public bool get_IsVisible() { }

	[CompilerGenerated]
	// RVA: 0x7252A7C Offset: 0x7252A7C VA: 0x7252A7C
	private void set_IsVisible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7252A84 Offset: 0x7252A84 VA: 0x7252A84
	public string get_BindPersona() { }

	[CompilerGenerated]
	// RVA: 0x7252A8C Offset: 0x7252A8C VA: 0x7252A8C
	private void set_BindPersona(string value) { }

	[CompilerGenerated]
	// RVA: 0x7252A94 Offset: 0x7252A94 VA: 0x7252A94
	public Vector2 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7252A9C Offset: 0x7252A9C VA: 0x7252A9C
	private void set_Offset(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x7252AA4 Offset: 0x7252AA4 VA: 0x7252AA4
	public float get_HeightScale() { }

	[CompilerGenerated]
	// RVA: 0x7252AAC Offset: 0x7252AAC VA: 0x7252AAC
	private void set_HeightScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x7252AB4 Offset: 0x7252AB4 VA: 0x7252AB4
	public bool get_ShowSystemReply() { }

	[CompilerGenerated]
	// RVA: 0x7252ABC Offset: 0x7252ABC VA: 0x7252ABC
	private void set_ShowSystemReply(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7252AC4 Offset: 0x7252AC4 VA: 0x7252AC4
	public string get_PersonaNickName() { }

	[CompilerGenerated]
	// RVA: 0x7252ACC Offset: 0x7252ACC VA: 0x7252ACC
	private void set_PersonaNickName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7252AD4 Offset: 0x7252AD4 VA: 0x7252AD4
	public string get_PersonaAvatar() { }

	[CompilerGenerated]
	// RVA: 0x7252ADC Offset: 0x7252ADC VA: 0x7252ADC
	private void set_PersonaAvatar(string value) { }

	[CompilerGenerated]
	// RVA: 0x7252AE4 Offset: 0x7252AE4 VA: 0x7252AE4
	public string get_UserNickName() { }

	[CompilerGenerated]
	// RVA: 0x7252AEC Offset: 0x7252AEC VA: 0x7252AEC
	private void set_UserNickName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7252AF4 Offset: 0x7252AF4 VA: 0x7252AF4
	public string get_UserAvatar() { }

	[CompilerGenerated]
	// RVA: 0x7252AFC Offset: 0x7252AFC VA: 0x7252AFC
	private void set_UserAvatar(string value) { }

	[CompilerGenerated]
	// RVA: 0x7252B04 Offset: 0x7252B04 VA: 0x7252B04
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7252B0C Offset: 0x7252B0C VA: 0x7252B0C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7252B14 Offset: 0x7252B14 VA: 0x7252B14
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7252DFC Offset: 0x7252DFC VA: 0x7252DFC
	public void OnDestroy() { }

	// RVA: 0x7252F74 Offset: 0x7252F74 VA: 0x7252F74
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPersonaRepItem // TypeDefIndex: 14067
{

	// Fields
	public const int PROP_ID_PERSONAID = -415000;
	public const int PROP_ID_PERSONANICKNAME = -415001;
	public const int PROP_ID_PERSONAAVATAR = -415002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnPersonaIDChangeEvent; // 0x18
	public Action<string> OnPersonaNickNameChangeEvent; // 0x20
	public Action<string> OnPersonaAvatarChangeEvent; // 0x28
	[CompilerGenerated]
	private string <PersonaID>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <PersonaNickName>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <PersonaAvatar>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public string PersonaID { get; set; }
	public string PersonaNickName { get; set; }
	public string PersonaAvatar { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7778CE0 Offset: 0x7778CE0 VA: 0x7778CE0
	public string get_PersonaID() { }

	[CompilerGenerated]
	// RVA: 0x7778CE8 Offset: 0x7778CE8 VA: 0x7778CE8
	private void set_PersonaID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7778CF0 Offset: 0x7778CF0 VA: 0x7778CF0
	public string get_PersonaNickName() { }

	[CompilerGenerated]
	// RVA: 0x7778CF8 Offset: 0x7778CF8 VA: 0x7778CF8
	private void set_PersonaNickName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7778D00 Offset: 0x7778D00 VA: 0x7778D00
	public string get_PersonaAvatar() { }

	[CompilerGenerated]
	// RVA: 0x7778D08 Offset: 0x7778D08 VA: 0x7778D08
	private void set_PersonaAvatar(string value) { }

	[CompilerGenerated]
	// RVA: 0x7778D10 Offset: 0x7778D10 VA: 0x7778D10
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7778D18 Offset: 0x7778D18 VA: 0x7778D18
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7778D20 Offset: 0x7778D20 VA: 0x7778D20
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7778F10 Offset: 0x7778F10 VA: 0x7778F10
	public void OnDestroy() { }

	// RVA: 0x7779028 Offset: 0x7779028 VA: 0x7779028
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

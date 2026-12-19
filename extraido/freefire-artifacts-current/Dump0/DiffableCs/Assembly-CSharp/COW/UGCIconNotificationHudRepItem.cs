// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCIconNotificationHudRepItem // TypeDefIndex: 14021
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1029000;
	public const int PROP_ID_ICONSPRITENAME = -1029001;
	public const int PROP_ID_BGICONSPRITENAME = -1029002;
	public const int PROP_ID_DESCRIPTION = -1029003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnIconSpriteNameChangeEvent; // 0x20
	public Action<string> OnBgIconSpriteNameChangeEvent; // 0x28
	public Action<string> OnDescriptionChangeEvent; // 0x30
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <IconSpriteName>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <BgIconSpriteName>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <Description>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public bool OpenState { get; set; }
	public string IconSpriteName { get; set; }
	public string BgIconSpriteName { get; set; }
	public string Description { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724E6EC Offset: 0x724E6EC VA: 0x724E6EC
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x724E6F4 Offset: 0x724E6F4 VA: 0x724E6F4
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724E6FC Offset: 0x724E6FC VA: 0x724E6FC
	public string get_IconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x724E704 Offset: 0x724E704 VA: 0x724E704
	private void set_IconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x724E70C Offset: 0x724E70C VA: 0x724E70C
	public string get_BgIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x724E714 Offset: 0x724E714 VA: 0x724E714
	private void set_BgIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x724E71C Offset: 0x724E71C VA: 0x724E71C
	public string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x724E724 Offset: 0x724E724 VA: 0x724E724
	private void set_Description(string value) { }

	[CompilerGenerated]
	// RVA: 0x724E72C Offset: 0x724E72C VA: 0x724E72C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724E734 Offset: 0x724E734 VA: 0x724E734
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724E73C Offset: 0x724E73C VA: 0x724E73C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724E950 Offset: 0x724E950 VA: 0x724E950
	public void OnDestroy() { }

	// RVA: 0x724EA78 Offset: 0x724EA78 VA: 0x724EA78
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

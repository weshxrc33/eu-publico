// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCOpeningBannerHudRepItem // TypeDefIndex: 14064
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1011000;
	public const int PROP_ID_ICONSPRITENAME = -1011001;
	public const int PROP_ID_THEMECOLOR = -1011002;
	public const int PROP_ID_LOCSWITCH = -1011003;
	public const int PROP_ID_TITLETEXT = -1011004;
	public const int PROP_ID_DESCTEXT = -1011005;
	public const int PROP_ID_ICON = -1011006;
	public const int PROP_ID_MAXPROGRESS = -1011007;
	public const int PROP_ID_CURPROGRESS = -1011008;
	public const int PROP_ID_PROGRESSICON = -1011009;
	public const int PROP_ID_PROGRESSICONSPRITENAME = -1011010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnIconSpriteNameChangeEvent; // 0x20
	public Action<int> OnThemeColorChangeEvent; // 0x28
	public Action<bool> OnLocSwitchChangeEvent; // 0x30
	public Action<string> OnTitleTextChangeEvent; // 0x38
	public Action<string> OnDescTextChangeEvent; // 0x40
	public Action<string> OnIconChangeEvent; // 0x48
	public Action<int> OnMaxProgressChangeEvent; // 0x50
	public Action<int> OnCurProgressChangeEvent; // 0x58
	public Action<string> OnProgressIconChangeEvent; // 0x60
	public Action<string> OnProgressIconSpriteNameChangeEvent; // 0x68
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <IconSpriteName>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <ThemeColor>k__BackingField; // 0x80
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x84
	[CompilerGenerated]
	private string <TitleText>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <DescText>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <Icon>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <MaxProgress>k__BackingField; // 0xA0
	[CompilerGenerated]
	private int <CurProgress>k__BackingField; // 0xA4
	[CompilerGenerated]
	private string <ProgressIcon>k__BackingField; // 0xA8
	[CompilerGenerated]
	private string <ProgressIconSpriteName>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB8

	// Properties
	public bool OpenState { get; set; }
	public string IconSpriteName { get; set; }
	public int ThemeColor { get; set; }
	public bool LocSwitch { get; set; }
	public string TitleText { get; set; }
	public string DescText { get; set; }
	public string Icon { get; set; }
	public int MaxProgress { get; set; }
	public int CurProgress { get; set; }
	public string ProgressIcon { get; set; }
	public string ProgressIconSpriteName { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7777A0C Offset: 0x7777A0C VA: 0x7777A0C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7777A14 Offset: 0x7777A14 VA: 0x7777A14
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7777A1C Offset: 0x7777A1C VA: 0x7777A1C
	public string get_IconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x7777A24 Offset: 0x7777A24 VA: 0x7777A24
	private void set_IconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777A2C Offset: 0x7777A2C VA: 0x7777A2C
	public int get_ThemeColor() { }

	[CompilerGenerated]
	// RVA: 0x7777A34 Offset: 0x7777A34 VA: 0x7777A34
	private void set_ThemeColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x7777A3C Offset: 0x7777A3C VA: 0x7777A3C
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x7777A44 Offset: 0x7777A44 VA: 0x7777A44
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7777A4C Offset: 0x7777A4C VA: 0x7777A4C
	public string get_TitleText() { }

	[CompilerGenerated]
	// RVA: 0x7777A54 Offset: 0x7777A54 VA: 0x7777A54
	private void set_TitleText(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777A5C Offset: 0x7777A5C VA: 0x7777A5C
	public string get_DescText() { }

	[CompilerGenerated]
	// RVA: 0x7777A64 Offset: 0x7777A64 VA: 0x7777A64
	private void set_DescText(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777A6C Offset: 0x7777A6C VA: 0x7777A6C
	public string get_Icon() { }

	[CompilerGenerated]
	// RVA: 0x7777A74 Offset: 0x7777A74 VA: 0x7777A74
	private void set_Icon(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777A7C Offset: 0x7777A7C VA: 0x7777A7C
	public int get_MaxProgress() { }

	[CompilerGenerated]
	// RVA: 0x7777A84 Offset: 0x7777A84 VA: 0x7777A84
	private void set_MaxProgress(int value) { }

	[CompilerGenerated]
	// RVA: 0x7777A8C Offset: 0x7777A8C VA: 0x7777A8C
	public int get_CurProgress() { }

	[CompilerGenerated]
	// RVA: 0x7777A94 Offset: 0x7777A94 VA: 0x7777A94
	private void set_CurProgress(int value) { }

	[CompilerGenerated]
	// RVA: 0x7777A9C Offset: 0x7777A9C VA: 0x7777A9C
	public string get_ProgressIcon() { }

	[CompilerGenerated]
	// RVA: 0x7777AA4 Offset: 0x7777AA4 VA: 0x7777AA4
	private void set_ProgressIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777AAC Offset: 0x7777AAC VA: 0x7777AAC
	public string get_ProgressIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x7777AB4 Offset: 0x7777AB4 VA: 0x7777AB4
	private void set_ProgressIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7777ABC Offset: 0x7777ABC VA: 0x7777ABC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7777AC4 Offset: 0x7777AC4 VA: 0x7777AC4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7777ACC Offset: 0x7777ACC VA: 0x7777ACC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7777E0C Offset: 0x7777E0C VA: 0x7777E0C
	public void OnDestroy() { }

	// RVA: 0x7777FA4 Offset: 0x7777FA4 VA: 0x7777FA4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

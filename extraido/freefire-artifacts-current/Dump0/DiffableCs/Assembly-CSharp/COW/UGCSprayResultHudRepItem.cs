// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSprayResultHudRepItem // TypeDefIndex: 14123
{

	// Fields
	public const int PROP_ID_LEFTCOLOR = -252000;
	public const int PROP_ID_LEFTICON = -252001;
	public const int PROP_ID_LEFTTEXT = -252002;
	public const int PROP_ID_LEFTSCORETEXT = -252003;
	public const int PROP_ID_RIGHTCOLOR = -252004;
	public const int PROP_ID_RIGHTICON = -252005;
	public const int PROP_ID_RIGHTTEXT = -252006;
	public const int PROP_ID_RIGHTSCORETEXT = -252007;
	public const int PROP_ID_PROGRESS = -252008;
	public const int PROP_ID_LOCSWITCH = -252009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLeftColorChangeEvent; // 0x18
	public Action<string> OnLeftIconChangeEvent; // 0x20
	public Action<string> OnLeftTextChangeEvent; // 0x28
	public Action<string> OnLeftScoreTextChangeEvent; // 0x30
	public Action<int> OnRightColorChangeEvent; // 0x38
	public Action<string> OnRightIconChangeEvent; // 0x40
	public Action<string> OnRightTextChangeEvent; // 0x48
	public Action<string> OnRightScoreTextChangeEvent; // 0x50
	public Action<float> OnProgressChangeEvent; // 0x58
	public Action<bool> OnLocSwitchChangeEvent; // 0x60
	[CompilerGenerated]
	private int <LeftColor>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <LeftIcon>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <LeftText>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <LeftScoreText>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <RightColor>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <RightIcon>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <RightText>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <RightScoreText>k__BackingField; // 0xA0
	[CompilerGenerated]
	private float <Progress>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0xAC
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB0

	// Properties
	public int LeftColor { get; set; }
	public string LeftIcon { get; set; }
	public string LeftText { get; set; }
	public string LeftScoreText { get; set; }
	public int RightColor { get; set; }
	public string RightIcon { get; set; }
	public string RightText { get; set; }
	public string RightScoreText { get; set; }
	public float Progress { get; set; }
	public bool LocSwitch { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A1A44 Offset: 0x77A1A44 VA: 0x77A1A44
	public int get_LeftColor() { }

	[CompilerGenerated]
	// RVA: 0x77A1A4C Offset: 0x77A1A4C VA: 0x77A1A4C
	private void set_LeftColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A1A54 Offset: 0x77A1A54 VA: 0x77A1A54
	public string get_LeftIcon() { }

	[CompilerGenerated]
	// RVA: 0x77A1A5C Offset: 0x77A1A5C VA: 0x77A1A5C
	private void set_LeftIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A1A64 Offset: 0x77A1A64 VA: 0x77A1A64
	public string get_LeftText() { }

	[CompilerGenerated]
	// RVA: 0x77A1A6C Offset: 0x77A1A6C VA: 0x77A1A6C
	private void set_LeftText(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A1A74 Offset: 0x77A1A74 VA: 0x77A1A74
	public string get_LeftScoreText() { }

	[CompilerGenerated]
	// RVA: 0x77A1A7C Offset: 0x77A1A7C VA: 0x77A1A7C
	private void set_LeftScoreText(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A1A84 Offset: 0x77A1A84 VA: 0x77A1A84
	public int get_RightColor() { }

	[CompilerGenerated]
	// RVA: 0x77A1A8C Offset: 0x77A1A8C VA: 0x77A1A8C
	private void set_RightColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A1A94 Offset: 0x77A1A94 VA: 0x77A1A94
	public string get_RightIcon() { }

	[CompilerGenerated]
	// RVA: 0x77A1A9C Offset: 0x77A1A9C VA: 0x77A1A9C
	private void set_RightIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A1AA4 Offset: 0x77A1AA4 VA: 0x77A1AA4
	public string get_RightText() { }

	[CompilerGenerated]
	// RVA: 0x77A1AAC Offset: 0x77A1AAC VA: 0x77A1AAC
	private void set_RightText(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A1AB4 Offset: 0x77A1AB4 VA: 0x77A1AB4
	public string get_RightScoreText() { }

	[CompilerGenerated]
	// RVA: 0x77A1ABC Offset: 0x77A1ABC VA: 0x77A1ABC
	private void set_RightScoreText(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A1AC4 Offset: 0x77A1AC4 VA: 0x77A1AC4
	public float get_Progress() { }

	[CompilerGenerated]
	// RVA: 0x77A1ACC Offset: 0x77A1ACC VA: 0x77A1ACC
	private void set_Progress(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A1AD4 Offset: 0x77A1AD4 VA: 0x77A1AD4
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A1ADC Offset: 0x77A1ADC VA: 0x77A1ADC
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A1AE4 Offset: 0x77A1AE4 VA: 0x77A1AE4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A1AEC Offset: 0x77A1AEC VA: 0x77A1AEC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A1AF4 Offset: 0x77A1AF4 VA: 0x77A1AF4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A1E04 Offset: 0x77A1E04 VA: 0x77A1E04
	public void OnDestroy() { }

	// RVA: 0x77A1F8C Offset: 0x77A1F8C VA: 0x77A1F8C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

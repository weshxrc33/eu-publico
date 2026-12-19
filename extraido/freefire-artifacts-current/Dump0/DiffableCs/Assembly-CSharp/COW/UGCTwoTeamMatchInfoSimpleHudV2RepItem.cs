// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamMatchInfoSimpleHudV2RepItem // TypeDefIndex: 14150
{

	// Fields
	public const int PROP_ID_OPENSTATE = -442000;
	public const int PROP_ID_LEFTSCORE = -442001;
	public const int PROP_ID_RIGHTSCORE = -442002;
	public const int PROP_ID_LEFTALIVECOUNT = -442003;
	public const int PROP_ID_RIGHTALIVECOUNT = -442004;
	public const int PROP_ID_LEFTDEADCOUNT = -442005;
	public const int PROP_ID_RIGHTDEADCOUNT = -442006;
	public const int PROP_ID_LEFTALIVEICON = -442007;
	public const int PROP_ID_RIGHTALIVEICON = -442008;
	public const int PROP_ID_LEFTDEADICON = -442009;
	public const int PROP_ID_RIGHTDEADICON = -442010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnLeftScoreChangeEvent; // 0x20
	public Action<int> OnRightScoreChangeEvent; // 0x28
	public Action<int> OnLeftAliveCountChangeEvent; // 0x30
	public Action<int> OnRightAliveCountChangeEvent; // 0x38
	public Action<int> OnLeftDeadCountChangeEvent; // 0x40
	public Action<int> OnRightDeadCountChangeEvent; // 0x48
	public Action<string> OnLeftAliveIconChangeEvent; // 0x50
	public Action<string> OnRightAliveIconChangeEvent; // 0x58
	public Action<string> OnLeftDeadIconChangeEvent; // 0x60
	public Action<string> OnRightDeadIconChangeEvent; // 0x68
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <LeftScore>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <RightScore>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <LeftAliveCount>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <RightAliveCount>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <LeftDeadCount>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <RightDeadCount>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <LeftAliveIcon>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <RightAliveIcon>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <LeftDeadIcon>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <RightDeadIcon>k__BackingField; // 0xA8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB0

	// Properties
	public bool OpenState { get; set; }
	public int LeftScore { get; set; }
	public int RightScore { get; set; }
	public int LeftAliveCount { get; set; }
	public int RightAliveCount { get; set; }
	public int LeftDeadCount { get; set; }
	public int RightDeadCount { get; set; }
	public string LeftAliveIcon { get; set; }
	public string RightAliveIcon { get; set; }
	public string LeftDeadIcon { get; set; }
	public string RightDeadIcon { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77ACECC Offset: 0x77ACECC VA: 0x77ACECC
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77ACED4 Offset: 0x77ACED4 VA: 0x77ACED4
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77ACEDC Offset: 0x77ACEDC VA: 0x77ACEDC
	public int get_LeftScore() { }

	[CompilerGenerated]
	// RVA: 0x77ACEE4 Offset: 0x77ACEE4 VA: 0x77ACEE4
	private void set_LeftScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77ACEEC Offset: 0x77ACEEC VA: 0x77ACEEC
	public int get_RightScore() { }

	[CompilerGenerated]
	// RVA: 0x77ACEF4 Offset: 0x77ACEF4 VA: 0x77ACEF4
	private void set_RightScore(int value) { }

	[CompilerGenerated]
	// RVA: 0x77ACEFC Offset: 0x77ACEFC VA: 0x77ACEFC
	public int get_LeftAliveCount() { }

	[CompilerGenerated]
	// RVA: 0x77ACF04 Offset: 0x77ACF04 VA: 0x77ACF04
	private void set_LeftAliveCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF0C Offset: 0x77ACF0C VA: 0x77ACF0C
	public int get_RightAliveCount() { }

	[CompilerGenerated]
	// RVA: 0x77ACF14 Offset: 0x77ACF14 VA: 0x77ACF14
	private void set_RightAliveCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF1C Offset: 0x77ACF1C VA: 0x77ACF1C
	public int get_LeftDeadCount() { }

	[CompilerGenerated]
	// RVA: 0x77ACF24 Offset: 0x77ACF24 VA: 0x77ACF24
	private void set_LeftDeadCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF2C Offset: 0x77ACF2C VA: 0x77ACF2C
	public int get_RightDeadCount() { }

	[CompilerGenerated]
	// RVA: 0x77ACF34 Offset: 0x77ACF34 VA: 0x77ACF34
	private void set_RightDeadCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF3C Offset: 0x77ACF3C VA: 0x77ACF3C
	public string get_LeftAliveIcon() { }

	[CompilerGenerated]
	// RVA: 0x77ACF44 Offset: 0x77ACF44 VA: 0x77ACF44
	private void set_LeftAliveIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF4C Offset: 0x77ACF4C VA: 0x77ACF4C
	public string get_RightAliveIcon() { }

	[CompilerGenerated]
	// RVA: 0x77ACF54 Offset: 0x77ACF54 VA: 0x77ACF54
	private void set_RightAliveIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF5C Offset: 0x77ACF5C VA: 0x77ACF5C
	public string get_LeftDeadIcon() { }

	[CompilerGenerated]
	// RVA: 0x77ACF64 Offset: 0x77ACF64 VA: 0x77ACF64
	private void set_LeftDeadIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF6C Offset: 0x77ACF6C VA: 0x77ACF6C
	public string get_RightDeadIcon() { }

	[CompilerGenerated]
	// RVA: 0x77ACF74 Offset: 0x77ACF74 VA: 0x77ACF74
	private void set_RightDeadIcon(string value) { }

	[CompilerGenerated]
	// RVA: 0x77ACF7C Offset: 0x77ACF7C VA: 0x77ACF7C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77ACF84 Offset: 0x77ACF84 VA: 0x77ACF84
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77ACF8C Offset: 0x77ACF8C VA: 0x77ACF8C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AD2AC Offset: 0x77AD2AC VA: 0x77AD2AC
	public void OnDestroy() { }

	// RVA: 0x77AD444 Offset: 0x77AD444 VA: 0x77AD444
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

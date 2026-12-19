// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCSRoundResultHudRepItem // TypeDefIndex: 13960
{

	// Fields
	public const int PROP_ID_LEFTCOLOR = -371000;
	public const int PROP_ID_RIGHTCOLOR = -371001;
	public const int PROP_ID_LEFTSCORE = -371002;
	public const int PROP_ID_RIGHTSCORE = -371003;
	public const int PROP_ID_LEFTSCOREAFTER = -371004;
	public const int PROP_ID_RIGHTSCOREAFTER = -371005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLeftColorChangeEvent; // 0x18
	public Action<int> OnRightColorChangeEvent; // 0x20
	public Action<string> OnLeftScoreChangeEvent; // 0x28
	public Action<string> OnRightScoreChangeEvent; // 0x30
	public Action<string> OnLeftScoreAfterChangeEvent; // 0x38
	public Action<string> OnRightScoreAfterChangeEvent; // 0x40
	[CompilerGenerated]
	private int <LeftColor>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <RightColor>k__BackingField; // 0x4C
	[CompilerGenerated]
	private string <LeftScore>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <RightScore>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <LeftScoreAfter>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <RightScoreAfter>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public int LeftColor { get; set; }
	public int RightColor { get; set; }
	public string LeftScore { get; set; }
	public string RightScore { get; set; }
	public string LeftScoreAfter { get; set; }
	public string RightScoreAfter { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC5F7C Offset: 0x6FC5F7C VA: 0x6FC5F7C
	public int get_LeftColor() { }

	[CompilerGenerated]
	// RVA: 0x6FC5F84 Offset: 0x6FC5F84 VA: 0x6FC5F84
	private void set_LeftColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5F8C Offset: 0x6FC5F8C VA: 0x6FC5F8C
	public int get_RightColor() { }

	[CompilerGenerated]
	// RVA: 0x6FC5F94 Offset: 0x6FC5F94 VA: 0x6FC5F94
	private void set_RightColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5F9C Offset: 0x6FC5F9C VA: 0x6FC5F9C
	public string get_LeftScore() { }

	[CompilerGenerated]
	// RVA: 0x6FC5FA4 Offset: 0x6FC5FA4 VA: 0x6FC5FA4
	private void set_LeftScore(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5FAC Offset: 0x6FC5FAC VA: 0x6FC5FAC
	public string get_RightScore() { }

	[CompilerGenerated]
	// RVA: 0x6FC5FB4 Offset: 0x6FC5FB4 VA: 0x6FC5FB4
	private void set_RightScore(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5FBC Offset: 0x6FC5FBC VA: 0x6FC5FBC
	public string get_LeftScoreAfter() { }

	[CompilerGenerated]
	// RVA: 0x6FC5FC4 Offset: 0x6FC5FC4 VA: 0x6FC5FC4
	private void set_LeftScoreAfter(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5FCC Offset: 0x6FC5FCC VA: 0x6FC5FCC
	public string get_RightScoreAfter() { }

	[CompilerGenerated]
	// RVA: 0x6FC5FD4 Offset: 0x6FC5FD4 VA: 0x6FC5FD4
	private void set_RightScoreAfter(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC5FDC Offset: 0x6FC5FDC VA: 0x6FC5FDC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC5FE4 Offset: 0x6FC5FE4 VA: 0x6FC5FE4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC5FEC Offset: 0x6FC5FEC VA: 0x6FC5FEC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC6258 Offset: 0x6FC6258 VA: 0x6FC6258
	public void OnDestroy() { }

	// RVA: 0x6FC63A0 Offset: 0x6FC63A0 VA: 0x6FC63A0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCEradicateZoneRepItem // TypeDefIndex: 13975
{

	// Fields
	public const int PROP_ID_STARTTIME = -392000;
	public const int PROP_ID_SHRINKTIME = -392001;
	public const int PROP_ID_DAMAGETIMESPAN = -392002;
	public const int PROP_ID_DAMAGEVALUE = -392003;
	public const int PROP_ID_PLAYERS = -392004;
	public const int PROP_ID_CLOSETIME = -392005;
	public const int PROP_ID_GROUPID = -392006;
	public const int PROP_ID_STARTRADIUS = -392007;
	public const int PROP_ID_ISEND = -392008;
	public const int PROP_ID_STATE = -392009;
	public const int PROP_ID_SHRINKENDTIME = -392010;
	public const int PROP_ID_EFFECTCOLOR = -392011;
	public const int PROP_ID_ENDRADIUS = -392012;
	public const int PROP_ID_STARTSHRINKTIME = -392013;
	public const int PROP_ID_DAMAGETIMEINTERVAL = -392014;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnStartTimeChangeEvent; // 0x18
	public Action<int> OnShrinkTimeChangeEvent; // 0x20
	public Action<float> OnDamageTimeSpanChangeEvent; // 0x28
	public Action<int> OnDamageValueChangeEvent; // 0x30
	public Action<List<object>> OnPlayersChangeEvent; // 0x38
	public Action<int> OnCloseTimeChangeEvent; // 0x40
	public Action<int> OnGroupIDChangeEvent; // 0x48
	public Action<float> OnStartRadiusChangeEvent; // 0x50
	public Action<bool> OnIsEndChangeEvent; // 0x58
	public Action<int> OnStateChangeEvent; // 0x60
	public Action<int> OnShrinkEndTimeChangeEvent; // 0x68
	public Action<int> OnEffectColorChangeEvent; // 0x70
	public Action<float> OnEndRadiusChangeEvent; // 0x78
	public Action<int> OnStartShrinkTimeChangeEvent; // 0x80
	public Action<int> OnDamageTimeIntervalChangeEvent; // 0x88
	[CompilerGenerated]
	private int <StartTime>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <ShrinkTime>k__BackingField; // 0x94
	[CompilerGenerated]
	private float <DamageTimeSpan>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <DamageValue>k__BackingField; // 0x9C
	[CompilerGenerated]
	private List<object> <Players>k__BackingField; // 0xA0
	[CompilerGenerated]
	private int <CloseTime>k__BackingField; // 0xA8
	[CompilerGenerated]
	private int <GroupID>k__BackingField; // 0xAC
	[CompilerGenerated]
	private float <StartRadius>k__BackingField; // 0xB0
	[CompilerGenerated]
	private bool <IsEnd>k__BackingField; // 0xB4
	[CompilerGenerated]
	private int <State>k__BackingField; // 0xB8
	[CompilerGenerated]
	private int <ShrinkEndTime>k__BackingField; // 0xBC
	[CompilerGenerated]
	private int <EffectColor>k__BackingField; // 0xC0
	[CompilerGenerated]
	private float <EndRadius>k__BackingField; // 0xC4
	[CompilerGenerated]
	private int <StartShrinkTime>k__BackingField; // 0xC8
	[CompilerGenerated]
	private int <DamageTimeInterval>k__BackingField; // 0xCC
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xD0

	// Properties
	public int StartTime { get; set; }
	public int ShrinkTime { get; set; }
	public float DamageTimeSpan { get; set; }
	public int DamageValue { get; set; }
	public List<object> Players { get; set; }
	public int CloseTime { get; set; }
	public int GroupID { get; set; }
	public float StartRadius { get; set; }
	public bool IsEnd { get; set; }
	public int State { get; set; }
	public int ShrinkEndTime { get; set; }
	public int EffectColor { get; set; }
	public float EndRadius { get; set; }
	public int StartShrinkTime { get; set; }
	public int DamageTimeInterval { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCB670 Offset: 0x6FCB670 VA: 0x6FCB670
	public int get_StartTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCB678 Offset: 0x6FCB678 VA: 0x6FCB678
	private void set_StartTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB680 Offset: 0x6FCB680 VA: 0x6FCB680
	public int get_ShrinkTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCB688 Offset: 0x6FCB688 VA: 0x6FCB688
	private void set_ShrinkTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB690 Offset: 0x6FCB690 VA: 0x6FCB690
	public float get_DamageTimeSpan() { }

	[CompilerGenerated]
	// RVA: 0x6FCB698 Offset: 0x6FCB698 VA: 0x6FCB698
	private void set_DamageTimeSpan(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB6A0 Offset: 0x6FCB6A0 VA: 0x6FCB6A0
	public int get_DamageValue() { }

	[CompilerGenerated]
	// RVA: 0x6FCB6A8 Offset: 0x6FCB6A8 VA: 0x6FCB6A8
	private void set_DamageValue(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB6B0 Offset: 0x6FCB6B0 VA: 0x6FCB6B0
	public List<object> get_Players() { }

	[CompilerGenerated]
	// RVA: 0x6FCB6B8 Offset: 0x6FCB6B8 VA: 0x6FCB6B8
	private void set_Players(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB6C0 Offset: 0x6FCB6C0 VA: 0x6FCB6C0
	public int get_CloseTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCB6C8 Offset: 0x6FCB6C8 VA: 0x6FCB6C8
	private void set_CloseTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB6D0 Offset: 0x6FCB6D0 VA: 0x6FCB6D0
	public int get_GroupID() { }

	[CompilerGenerated]
	// RVA: 0x6FCB6D8 Offset: 0x6FCB6D8 VA: 0x6FCB6D8
	private void set_GroupID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB6E0 Offset: 0x6FCB6E0 VA: 0x6FCB6E0
	public float get_StartRadius() { }

	[CompilerGenerated]
	// RVA: 0x6FCB6E8 Offset: 0x6FCB6E8 VA: 0x6FCB6E8
	private void set_StartRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB6F0 Offset: 0x6FCB6F0 VA: 0x6FCB6F0
	public bool get_IsEnd() { }

	[CompilerGenerated]
	// RVA: 0x6FCB6F8 Offset: 0x6FCB6F8 VA: 0x6FCB6F8
	private void set_IsEnd(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB700 Offset: 0x6FCB700 VA: 0x6FCB700
	public int get_State() { }

	[CompilerGenerated]
	// RVA: 0x6FCB708 Offset: 0x6FCB708 VA: 0x6FCB708
	private void set_State(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB710 Offset: 0x6FCB710 VA: 0x6FCB710
	public int get_ShrinkEndTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCB718 Offset: 0x6FCB718 VA: 0x6FCB718
	private void set_ShrinkEndTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB720 Offset: 0x6FCB720 VA: 0x6FCB720
	public int get_EffectColor() { }

	[CompilerGenerated]
	// RVA: 0x6FCB728 Offset: 0x6FCB728 VA: 0x6FCB728
	private void set_EffectColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB730 Offset: 0x6FCB730 VA: 0x6FCB730
	public float get_EndRadius() { }

	[CompilerGenerated]
	// RVA: 0x6FCB738 Offset: 0x6FCB738 VA: 0x6FCB738
	private void set_EndRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB740 Offset: 0x6FCB740 VA: 0x6FCB740
	public int get_StartShrinkTime() { }

	[CompilerGenerated]
	// RVA: 0x6FCB748 Offset: 0x6FCB748 VA: 0x6FCB748
	private void set_StartShrinkTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB750 Offset: 0x6FCB750 VA: 0x6FCB750
	public int get_DamageTimeInterval() { }

	[CompilerGenerated]
	// RVA: 0x6FCB758 Offset: 0x6FCB758 VA: 0x6FCB758
	private void set_DamageTimeInterval(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB760 Offset: 0x6FCB760 VA: 0x6FCB760
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCB768 Offset: 0x6FCB768 VA: 0x6FCB768
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCB770 Offset: 0x6FCB770 VA: 0x6FCB770
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCBAE4 Offset: 0x6FCBAE4 VA: 0x6FCBAE4
	public void OnDestroy() { }

	// RVA: 0x6FCBCBC Offset: 0x6FCBCBC VA: 0x6FCBCBC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

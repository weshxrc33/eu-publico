// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSoundEntityRepItem // TypeDefIndex: 14118
{

	// Fields
	public const int PROP_ID_SOUNDTYPE = -335000;
	public const int PROP_ID_REPEATTIMES = -335001;
	public const int PROP_ID_VOLUME = -335002;
	public const int PROP_ID_MAXDISTANCE = -335003;
	public const int PROP_ID_MINDISTANCE = -335004;
	public const int PROP_ID_IS3D = -335005;
	public const int PROP_ID_PRIORITY = -335006;
	public const int PROP_ID_STARTTIME = -335007;
	public const int PROP_ID_STATE = -335008;
	public const int PROP_ID_PLAYEDTIME = -335009;
	public const int PROP_ID_SPEED = -335010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnSoundTypeChangeEvent; // 0x18
	public Action<int> OnRepeatTimesChangeEvent; // 0x20
	public Action<int> OnVolumeChangeEvent; // 0x28
	public Action<float> OnMaxDistanceChangeEvent; // 0x30
	public Action<float> OnMinDistanceChangeEvent; // 0x38
	public Action<bool> OnIs3DChangeEvent; // 0x40
	public Action<int> OnPriorityChangeEvent; // 0x48
	public Action<float> OnStartTimeChangeEvent; // 0x50
	public Action<int> OnStateChangeEvent; // 0x58
	public Action<int> OnPlayedTimeChangeEvent; // 0x60
	public Action<float> OnSpeedChangeEvent; // 0x68
	[CompilerGenerated]
	private string <SoundType>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <RepeatTimes>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <Volume>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <MaxDistance>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <MinDistance>k__BackingField; // 0x84
	[CompilerGenerated]
	private bool <Is3D>k__BackingField; // 0x88
	[CompilerGenerated]
	private int <Priority>k__BackingField; // 0x8C
	[CompilerGenerated]
	private float <StartTime>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <State>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <PlayedTime>k__BackingField; // 0x98
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x9C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA0

	// Properties
	public string SoundType { get; set; }
	public int RepeatTimes { get; set; }
	public int Volume { get; set; }
	public float MaxDistance { get; set; }
	public float MinDistance { get; set; }
	public bool Is3D { get; set; }
	public int Priority { get; set; }
	public float StartTime { get; set; }
	public int State { get; set; }
	public int PlayedTime { get; set; }
	public float Speed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A01DC Offset: 0x77A01DC VA: 0x77A01DC
	public string get_SoundType() { }

	[CompilerGenerated]
	// RVA: 0x77A01E4 Offset: 0x77A01E4 VA: 0x77A01E4
	private void set_SoundType(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A01EC Offset: 0x77A01EC VA: 0x77A01EC
	public int get_RepeatTimes() { }

	[CompilerGenerated]
	// RVA: 0x77A01F4 Offset: 0x77A01F4 VA: 0x77A01F4
	private void set_RepeatTimes(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A01FC Offset: 0x77A01FC VA: 0x77A01FC
	public int get_Volume() { }

	[CompilerGenerated]
	// RVA: 0x77A0204 Offset: 0x77A0204 VA: 0x77A0204
	private void set_Volume(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A020C Offset: 0x77A020C VA: 0x77A020C
	public float get_MaxDistance() { }

	[CompilerGenerated]
	// RVA: 0x77A0214 Offset: 0x77A0214 VA: 0x77A0214
	private void set_MaxDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A021C Offset: 0x77A021C VA: 0x77A021C
	public float get_MinDistance() { }

	[CompilerGenerated]
	// RVA: 0x77A0224 Offset: 0x77A0224 VA: 0x77A0224
	private void set_MinDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A022C Offset: 0x77A022C VA: 0x77A022C
	public bool get_Is3D() { }

	[CompilerGenerated]
	// RVA: 0x77A0234 Offset: 0x77A0234 VA: 0x77A0234
	private void set_Is3D(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A023C Offset: 0x77A023C VA: 0x77A023C
	public int get_Priority() { }

	[CompilerGenerated]
	// RVA: 0x77A0244 Offset: 0x77A0244 VA: 0x77A0244
	private void set_Priority(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A024C Offset: 0x77A024C VA: 0x77A024C
	public float get_StartTime() { }

	[CompilerGenerated]
	// RVA: 0x77A0254 Offset: 0x77A0254 VA: 0x77A0254
	private void set_StartTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A025C Offset: 0x77A025C VA: 0x77A025C
	public int get_State() { }

	[CompilerGenerated]
	// RVA: 0x77A0264 Offset: 0x77A0264 VA: 0x77A0264
	private void set_State(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A026C Offset: 0x77A026C VA: 0x77A026C
	public int get_PlayedTime() { }

	[CompilerGenerated]
	// RVA: 0x77A0274 Offset: 0x77A0274 VA: 0x77A0274
	private void set_PlayedTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A027C Offset: 0x77A027C VA: 0x77A027C
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x77A0284 Offset: 0x77A0284 VA: 0x77A0284
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A028C Offset: 0x77A028C VA: 0x77A028C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A0294 Offset: 0x77A0294 VA: 0x77A0294
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A029C Offset: 0x77A029C VA: 0x77A029C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A0580 Offset: 0x77A0580 VA: 0x77A0580
	public void OnDestroy() { }

	// RVA: 0x77A0718 Offset: 0x77A0718 VA: 0x77A0718
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

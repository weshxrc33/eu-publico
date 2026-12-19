// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLandmineObjRepItem // TypeDefIndex: 14028
{

	// Fields
	public const int PROP_ID_TRIGGERTIME = -234000;
	public const int PROP_ID_CANSELFTRIGGER = -234001;
	public const int PROP_ID_CANTEAMTRIGGER = -234002;
	public const int PROP_ID_CANVEHICLETRIGGER = -234003;
	public const int PROP_ID_LIFETIME = -234004;
	public const int PROP_ID_CANBEATTACKED = -234005;
	public const int PROP_ID_MAXHP = -234006;
	public const int PROP_ID_RATIOSELF = -234007;
	public const int PROP_ID_RATIOTEAMMATE = -234008;
	public const int PROP_ID_RATIOVEHICLE = -234009;
	public const int PROP_ID_HP = -234010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnTriggerTimeChangeEvent; // 0x18
	public Action<bool> OnCanSelfTriggerChangeEvent; // 0x20
	public Action<bool> OnCanTeamTriggerChangeEvent; // 0x28
	public Action<bool> OnCanVehicleTriggerChangeEvent; // 0x30
	public Action<bool> OnCanBeAttackedChangeEvent; // 0x38
	public Action<float> OnRatioSelfChangeEvent; // 0x40
	public Action<float> OnRatioTeammateChangeEvent; // 0x48
	public Action<float> OnRatioVehicleChangeEvent; // 0x50
	[CompilerGenerated]
	private float <TriggerTime>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <CanSelfTrigger>k__BackingField; // 0x5C
	[CompilerGenerated]
	private bool <CanTeamTrigger>k__BackingField; // 0x5D
	[CompilerGenerated]
	private bool <CanVehicleTrigger>k__BackingField; // 0x5E
	[CompilerGenerated]
	private bool <CanBeAttacked>k__BackingField; // 0x5F
	[CompilerGenerated]
	private float <RatioSelf>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <RatioTeammate>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <RatioVehicle>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public float TriggerTime { get; set; }
	public bool CanSelfTrigger { get; set; }
	public bool CanTeamTrigger { get; set; }
	public bool CanVehicleTrigger { get; set; }
	public bool CanBeAttacked { get; set; }
	public float RatioSelf { get; set; }
	public float RatioTeammate { get; set; }
	public float RatioVehicle { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72506F8 Offset: 0x72506F8 VA: 0x72506F8
	public float get_TriggerTime() { }

	[CompilerGenerated]
	// RVA: 0x7250700 Offset: 0x7250700 VA: 0x7250700
	private void set_TriggerTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x7250708 Offset: 0x7250708 VA: 0x7250708
	public bool get_CanSelfTrigger() { }

	[CompilerGenerated]
	// RVA: 0x7250710 Offset: 0x7250710 VA: 0x7250710
	private void set_CanSelfTrigger(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7250718 Offset: 0x7250718 VA: 0x7250718
	public bool get_CanTeamTrigger() { }

	[CompilerGenerated]
	// RVA: 0x7250720 Offset: 0x7250720 VA: 0x7250720
	private void set_CanTeamTrigger(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7250728 Offset: 0x7250728 VA: 0x7250728
	public bool get_CanVehicleTrigger() { }

	[CompilerGenerated]
	// RVA: 0x7250730 Offset: 0x7250730 VA: 0x7250730
	private void set_CanVehicleTrigger(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7250738 Offset: 0x7250738 VA: 0x7250738
	public bool get_CanBeAttacked() { }

	[CompilerGenerated]
	// RVA: 0x7250740 Offset: 0x7250740 VA: 0x7250740
	private void set_CanBeAttacked(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7250748 Offset: 0x7250748 VA: 0x7250748
	public float get_RatioSelf() { }

	[CompilerGenerated]
	// RVA: 0x7250750 Offset: 0x7250750 VA: 0x7250750
	private void set_RatioSelf(float value) { }

	[CompilerGenerated]
	// RVA: 0x7250758 Offset: 0x7250758 VA: 0x7250758
	public float get_RatioTeammate() { }

	[CompilerGenerated]
	// RVA: 0x7250760 Offset: 0x7250760 VA: 0x7250760
	private void set_RatioTeammate(float value) { }

	[CompilerGenerated]
	// RVA: 0x7250768 Offset: 0x7250768 VA: 0x7250768
	public float get_RatioVehicle() { }

	[CompilerGenerated]
	// RVA: 0x7250770 Offset: 0x7250770 VA: 0x7250770
	private void set_RatioVehicle(float value) { }

	[CompilerGenerated]
	// RVA: 0x7250778 Offset: 0x7250778 VA: 0x7250778
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7250780 Offset: 0x7250780 VA: 0x7250780
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7250788 Offset: 0x7250788 VA: 0x7250788
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72509F0 Offset: 0x72509F0 VA: 0x72509F0
	public void OnDestroy() { }

	// RVA: 0x7250B58 Offset: 0x7250B58 VA: 0x7250B58
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

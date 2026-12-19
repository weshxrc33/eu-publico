// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSwingGunRepItem // TypeDefIndex: 14127
{

	// Fields
	public const int PROP_ID_TOWSPEED = -241000;
	public const int PROP_ID_SWINGSPEED = -241001;
	public const int PROP_ID_OPENTOW = -241002;
	public const int PROP_ID_OPENSWING = -241003;
	public const int PROP_ID_TARGETOBJECT = -241004;
	public const int PROP_ID_LEAVEACCELERATION = -241005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnTowSpeedChangeEvent; // 0x18
	public Action<float> OnSwingSpeedChangeEvent; // 0x20
	public Action<bool> OnOpenTowChangeEvent; // 0x28
	public Action<bool> OnOpenSwingChangeEvent; // 0x30
	public Action<string> OnTargetObjectChangeEvent; // 0x38
	public Action<float> OnLeaveAccelerationChangeEvent; // 0x40
	[CompilerGenerated]
	private float <TowSpeed>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <SwingSpeed>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <OpenTow>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <OpenSwing>k__BackingField; // 0x51
	[CompilerGenerated]
	private string <TargetObject>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <LeaveAcceleration>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public float TowSpeed { get; set; }
	public float SwingSpeed { get; set; }
	public bool OpenTow { get; set; }
	public bool OpenSwing { get; set; }
	public string TargetObject { get; set; }
	public float LeaveAcceleration { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A311C Offset: 0x77A311C VA: 0x77A311C
	public float get_TowSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77A3124 Offset: 0x77A3124 VA: 0x77A3124
	private void set_TowSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A312C Offset: 0x77A312C VA: 0x77A312C
	public float get_SwingSpeed() { }

	[CompilerGenerated]
	// RVA: 0x77A3134 Offset: 0x77A3134 VA: 0x77A3134
	private void set_SwingSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A313C Offset: 0x77A313C VA: 0x77A313C
	public bool get_OpenTow() { }

	[CompilerGenerated]
	// RVA: 0x77A3144 Offset: 0x77A3144 VA: 0x77A3144
	private void set_OpenTow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A314C Offset: 0x77A314C VA: 0x77A314C
	public bool get_OpenSwing() { }

	[CompilerGenerated]
	// RVA: 0x77A3154 Offset: 0x77A3154 VA: 0x77A3154
	private void set_OpenSwing(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A315C Offset: 0x77A315C VA: 0x77A315C
	public string get_TargetObject() { }

	[CompilerGenerated]
	// RVA: 0x77A3164 Offset: 0x77A3164 VA: 0x77A3164
	private void set_TargetObject(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A316C Offset: 0x77A316C VA: 0x77A316C
	public float get_LeaveAcceleration() { }

	[CompilerGenerated]
	// RVA: 0x77A3174 Offset: 0x77A3174 VA: 0x77A3174
	private void set_LeaveAcceleration(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A317C Offset: 0x77A317C VA: 0x77A317C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A3184 Offset: 0x77A3184 VA: 0x77A3184
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A318C Offset: 0x77A318C VA: 0x77A318C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A33BC Offset: 0x77A33BC VA: 0x77A33BC
	public void OnDestroy() { }

	// RVA: 0x77A3504 Offset: 0x77A3504 VA: 0x77A3504
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}

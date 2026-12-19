// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudReviveFlyingPetAimTargetController : UIBaseController // TypeDefIndex: 21929
{

	// Fields
	private UIHudReviveFlyingPetAimTargetView m_View; // 0xB0
	private UIHudReviveFlyingPetAimTargetController.Cfg m_Cfg; // 0xB8
	[CompilerGenerated]
	private HMGPJFPFGNN <AimedTargetId>k__BackingField; // 0xC0

	// Properties
	public HMGPJFPFGNN AimedTargetId { get; set; }

	// Methods

	// RVA: 0x3868804 Offset: 0x3868804 VA: 0x3868804
	public static ResourceID GetResourceID() { }

	// RVA: 0x38688B0 Offset: 0x38688B0 VA: 0x38688B0 Slot: 26
	protected override void OnUIInit() { }

	[CompilerGenerated]
	// RVA: 0x3868A4C Offset: 0x3868A4C VA: 0x3868A4C
	public HMGPJFPFGNN get_AimedTargetId() { }

	[CompilerGenerated]
	// RVA: 0x3868A60 Offset: 0x3868A60 VA: 0x3868A60
	private void set_AimedTargetId(HMGPJFPFGNN value) { }

	// RVA: 0x3868A74 Offset: 0x3868A74 VA: 0x3868A74
	public void SetCfg(UIHudReviveFlyingPetAimTargetController.Cfg cfg) { }

	// RVA: 0x3868B8C Offset: 0x3868B8C VA: 0x3868B8C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3868CE4 Offset: 0x3868CE4 VA: 0x3868CE4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3868D50 Offset: 0x3868D50 VA: 0x3868D50 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3868BF8 Offset: 0x3868BF8 VA: 0x3868BF8
	private void ClearTarget() { }

	// RVA: 0x3868DBC Offset: 0x3868DBC VA: 0x3868DBC
	public void OnLateUpdate() { }

	// RVA: 0x38698E4 Offset: 0x38698E4 VA: 0x38698E4
	public void .ctor() { }

	// RVA: 0x386999C Offset: 0x386999C VA: 0x386999C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38699A4 Offset: 0x38699A4 VA: 0x38699A4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38699AC Offset: 0x38699AC VA: 0x38699AC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38699B4 Offset: 0x38699B4 VA: 0x38699B4
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Cfg // TypeDefIndex: 21928
{

	// Fields
	[CompilerGenerated]
	private float <X>k__BackingField; // 0x10
	[CompilerGenerated]
	private float <Y>k__BackingField; // 0x14
	[CompilerGenerated]
	private float <MaxTargetDistance>k__BackingField; // 0x18

	// Properties
	public float X { get; set; }
	public float Y { get; set; }
	public float MaxTargetDistance { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x38699BC Offset: 0x38699BC VA: 0x38699BC
	public float get_X() { }

	[CompilerGenerated]
	// RVA: 0x38699C4 Offset: 0x38699C4 VA: 0x38699C4
	private void set_X(float value) { }

	[CompilerGenerated]
	// RVA: 0x38699CC Offset: 0x38699CC VA: 0x38699CC
	public float get_Y() { }

	[CompilerGenerated]
	// RVA: 0x38699D4 Offset: 0x38699D4 VA: 0x38699D4
	private void set_Y(float value) { }

	[CompilerGenerated]
	// RVA: 0x38699DC Offset: 0x38699DC VA: 0x38699DC
	public float get_MaxTargetDistance() { }

	[CompilerGenerated]
	// RVA: 0x38699E4 Offset: 0x38699E4 VA: 0x38699E4
	private void set_MaxTargetDistance(float value) { }

	// RVA: 0x38699EC Offset: 0x38699EC VA: 0x38699EC
	public void .ctor(float x, float y, float maxTargetDistance) { }

	// RVA: 0x38697BC Offset: 0x38697BC VA: 0x38697BC
	public bool IsValid() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFPPSettingController : UISettingContentBase // TypeDefIndex: 19073
{

	// Fields
	private readonly float MIN_ACCURATE_FIRE_TIME; // 0xBC
	private readonly float MAX_ACCURATE_FIRE_TIME; // 0xC0
	private readonly float MAX_Y_CYCLE; // 0xC4
	private readonly float MAX_Z_CYCLE; // 0xC8
	private readonly float MAX_Y_FACTOR; // 0xCC
	private readonly float MAX_Z_FACTOR; // 0xD0
	private readonly float MAX_X_Rotation; // 0xD4
	private readonly float MAX_Z_Rotation; // 0xD8
	private readonly float MaxRotationSpeed; // 0xDC
	private readonly float MAX_X_RecoilBackward; // 0xE0
	private readonly float MAX_Z_RecoilBackward; // 0xE4
	private readonly float Max_RecoilBackwardSpeed; // 0xE8
	private readonly float MAX_MoveJoyStickAngle; // 0xEC
	private readonly float MAX_PreMoveJoyStickAngle; // 0xF0
	private readonly float MAX_TwoToOneScreenLength; // 0xF4
	private readonly float MAX_FourToThreeScreenLength; // 0xF8
	private readonly float MAX_SmallTwoToOneScreenLength; // 0xFC
	private readonly float MAX_SmallFourToThreeScreenLength; // 0x100
	private readonly float MaxCameraMaxfireRotateAngle; // 0x104
	private readonly float MaxCameraFireRotateTime; // 0x108
	private readonly float MaxCameraMaxfireZoomOffset; // 0x10C
	private readonly float MaxCameraFireZoomTime; // 0x110
	private readonly float MaxHeadKillEffectScale; // 0x114
	private readonly float MaxChangeGunTraceLen; // 0x118
	private readonly float MaxRunSpeed; // 0x11C
	private readonly float MAX_StandYOffset; // 0x120
	private readonly float MAX_CrouchYOffset; // 0x124
	private readonly float MAX_CreepYOffset; // 0x128
	private readonly float MAX_StandZOffset; // 0x12C
	private readonly float MAX_CrouchZOffset; // 0x130
	private readonly float MAX_CreepZOffset; // 0x134
	private readonly float MAX_IceWallChangeDisLenRatio; // 0x138
	private Dictionary<string, FPPSettingSliderConfig> m_SliderSetting; // 0x140
	private UISlider m_InputSlider; // 0x148
	private float m_MinValue; // 0x150
	private float m_MaxValue; // 0x154
	private UIFPPSettingView m_View; // 0x158

	// Methods

	// RVA: 0x2A0F528 Offset: 0x2A0F528 VA: 0x2A0F528
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A0F5D4 Offset: 0x2A0F5D4 VA: 0x2A0F5D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A11580 Offset: 0x2A11580 VA: 0x2A11580
	private float GetSettingValue(FPPSettingSliderConfig config) { }

	// RVA: 0x2A1172C Offset: 0x2A1172C VA: 0x2A1172C
	private void RefreshSliderValue(FPPSettingSliderConfig config, float finalValue) { }

	// RVA: 0x2A11B00 Offset: 0x2A11B00 VA: 0x2A11B00
	private void OnBtnRecoilClick() { }

	// RVA: 0x2A11BE4 Offset: 0x2A11BE4 VA: 0x2A11BE4
	private void OnBtnSightClick() { }

	// RVA: 0x2A11CC8 Offset: 0x2A11CC8 VA: 0x2A11CC8
	private void OnBtnCameraDamageEffectClick() { }

	// RVA: 0x2A11DAC Offset: 0x2A11DAC VA: 0x2A11DAC
	private void OnBtnRotationClick() { }

	// RVA: 0x2A11E90 Offset: 0x2A11E90 VA: 0x2A11E90
	private void OnBtnFireSmokeClick() { }

	// RVA: 0x2A11F74 Offset: 0x2A11F74 VA: 0x2A11F74
	private void OnBtnHitEffectClick() { }

	// RVA: 0x2A12058 Offset: 0x2A12058 VA: 0x2A12058
	private void OnBtnBulletClick() { }

	// RVA: 0x2A1213C Offset: 0x2A1213C VA: 0x2A1213C
	private void OnBtnElectricZoneClick() { }

	// RVA: 0x2A12220 Offset: 0x2A12220 VA: 0x2A12220
	private void OnBtnSpeedUpClick() { }

	// RVA: 0x2A12304 Offset: 0x2A12304 VA: 0x2A12304
	private void OnBtnFootStepClick() { }

	// RVA: 0x2A11A68 Offset: 0x2A11A68 VA: 0x2A11A68
	private void SetCurInputSlider(UISlider slider, float minValue, float maxValue) { }

	// RVA: 0x2A123E8 Offset: 0x2A123E8 VA: 0x2A123E8
	private void OnBtnInputOkClick() { }

	// RVA: 0x2A1251C Offset: 0x2A1251C VA: 0x2A1251C
	private void OnBtnChangeGunTraceClick() { }

	// RVA: 0x2A12600 Offset: 0x2A12600 VA: 0x2A12600
	private void OnChangeWeaponBindBtnClick() { }

	// RVA: 0x2A11434 Offset: 0x2A11434 VA: 0x2A11434
	private void RefreshBindTypeLabel() { }

	// RVA: 0x2A126D0 Offset: 0x2A126D0 VA: 0x2A126D0
	public void .ctor() { }

	// RVA: 0x2A127B4 Offset: 0x2A127B4 VA: 0x2A127B4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 19072
{

	// Fields
	public FPPSettingSliderConfig config; // 0x10
	public UIFPPSettingController <>4__this; // 0x18

	// Methods

	// RVA: 0x2A11578 Offset: 0x2A11578 VA: 0x2A11578
	public void .ctor() { }

	// RVA: 0x2A127BC Offset: 0x2A127BC VA: 0x2A127BC
	internal void <OnUIInit>b__0() { }
}

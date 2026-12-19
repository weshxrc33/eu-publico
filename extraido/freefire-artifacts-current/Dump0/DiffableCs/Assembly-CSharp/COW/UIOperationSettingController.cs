// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIOperationSettingController : UISettingContentBase // TypeDefIndex: 19111
{

	// Fields
	private UIOperationSettingView m_View; // 0xC0
	private OperationSettingInfo m_SettingInfo; // 0xC8
	private bool NeedRescrollCor; // 0xD0
	private Dictionary<int, UICommonSettingContentShortController> m_CtrlDict; // 0xD8
	private Dictionary<int, CommonSettingContentData> m_DataDict; // 0xE0
	private UIModelSetting m_Model; // 0xE8
	private readonly List<int> m_Val10; // 0xF0
	private readonly List<int> m_Val01; // 0xF8
	private readonly List<string> m_Key; // 0x100

	// Methods

	// RVA: 0x2A3843C Offset: 0x2A3843C VA: 0x2A3843C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A384E8 Offset: 0x2A384E8 VA: 0x2A384E8 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A38744 Offset: 0x2A38744 VA: 0x2A38744 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A39C30 Offset: 0x2A39C30 VA: 0x2A39C30
	public void ShowDefaultCDN() { }

	// RVA: 0x2A39D4C Offset: 0x2A39D4C VA: 0x2A39D4C
	private void Start() { }

	[IteratorStateMachine]
	// RVA: 0x2A39DC0 Offset: 0x2A39DC0 VA: 0x2A39DC0
	private IEnumerator RefreshScroll() { }

	// RVA: 0x2A39A58 Offset: 0x2A39A58 VA: 0x2A39A58
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A39E74 Offset: 0x2A39E74 VA: 0x2A39E74 Slot: 57
	protected override void InitSettingInfo() { }

	// RVA: 0x2A3A328 Offset: 0x2A3A328 VA: 0x2A3A328 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A38C08 Offset: 0x2A38C08 VA: 0x2A38C08
	private CommonSettingContentData CreateShotBlockData() { }

	// RVA: 0x2A3C020 Offset: 0x2A3C020 VA: 0x2A3C020
	private void ResetShotBlockToDefault() { }

	// RVA: 0x2A39328 Offset: 0x2A39328 VA: 0x2A39328
	private CommonSettingContentData CreateAccessibilityBlockData() { }

	// RVA: 0x2A3D2D8 Offset: 0x2A3D2D8 VA: 0x2A3D2D8
	private void ResetAccessibilityBlockToDefault() { }

	// RVA: 0x2A39608 Offset: 0x2A39608 VA: 0x2A39608
	private CommonSettingContentData CreateGrenadeBlockData() { }

	// RVA: 0x2A3E540 Offset: 0x2A3E540 VA: 0x2A3E540
	private void ResetGrenadeBlockToDefault() { }

	// RVA: 0x2A39788 Offset: 0x2A39788 VA: 0x2A39788
	private CommonSettingContentData CreateMoveBlockData() { }

	// RVA: 0x2A3F7A4 Offset: 0x2A3F7A4 VA: 0x2A3F7A4
	private void ResetMoveBlockToDefault() { }

	// RVA: 0x2A3BE94 Offset: 0x2A3BE94 VA: 0x2A3BE94
	private InGameSettingItemDataToggleBtns CreateCommonSettingToggleData(string CommonPrefKey, string leftLabelKey, List<int> valList, List<string> togglesKeyList, int defalutValue = 0, Action tipBtnClickCallBack, string newLabelPrefKey, Action OnCommonToggleChanged, uint subType = 0) { }

	// RVA: 0x2A3D460 Offset: 0x2A3D460 VA: 0x2A3D460
	private InGameSettingItemDataToggleBtns CreateGrenadeSlotData() { }

	// RVA: 0x2A3D8E8 Offset: 0x2A3D8E8 VA: 0x2A3D8E8
	private InGameSettingItemDataToggleBtns CreateSmartIceWallData() { }

	// RVA: 0x2A3E0C0 Offset: 0x2A3E0C0 VA: 0x2A3E0C0
	private InGameSettingItemDataToggleBtns CreateSmartIceWallShowData() { }

	// RVA: 0x2A3DCE0 Offset: 0x2A3DCE0 VA: 0x2A3DCE0
	private InGameSettingItemDataToggleBtns CreateSmartIceWallAutoChangeBackWeaponData() { }

	// RVA: 0x2A3F2B0 Offset: 0x2A3F2B0 VA: 0x2A3F2B0
	private InGameSettingItemDataToggleBtns CreateFastMethodData() { }

	// RVA: 0x2A3EFB8 Offset: 0x2A3EFB8 VA: 0x2A3EFB8
	private InGameSettingItemDataToggleBtns CreateMovingJoystickModeData() { }

	// RVA: 0x2A3F708 Offset: 0x2A3F708 VA: 0x2A3F708
	private VehicleOperationSettingData CreateVehicleDriveMethodData() { }

	// RVA: 0x2A3C854 Offset: 0x2A3C854 VA: 0x2A3C854
	private InGameSettingItemDataToggleBtns CreateAutoSwitchWeaponData() { }

	// RVA: 0x2A3C4EC Offset: 0x2A3C4EC VA: 0x2A3C4EC
	private InGameSettingItemDataToggleBtns CreateUseAuxAimData() { }

	// RVA: 0x2A3C144 Offset: 0x2A3C144 VA: 0x2A3C144
	private InGameSettingItemDataToggleBtns CreateCrossHairReloadData() { }

	// RVA: 0x2A3CBBC Offset: 0x2A3CBBC VA: 0x2A3CBBC
	private InGameSettingItemDataToggleBtns CreateHUDButtonHintData() { }

	// RVA: 0x2A3CF5C Offset: 0x2A3CF5C VA: 0x2A3CF5C
	private InGameSettingItemDataToggleBtns CreateShowCdTimeTxtData() { }

	// RVA: 0x2A3F8B8 Offset: 0x2A3F8B8 VA: 0x2A3F8B8
	private int GetGrenadeSlotSelectBtn() { }

	// RVA: 0x2A3F97C Offset: 0x2A3F97C VA: 0x2A3F97C
	private int GetSmartIceWallSelectBtn() { }

	// RVA: 0x2A3FA34 Offset: 0x2A3FA34 VA: 0x2A3FA34
	private int GetSmartIceWallShowSelectBtn() { }

	// RVA: 0x2A3FAEC Offset: 0x2A3FAEC VA: 0x2A3FAEC
	private int GetSmartIceWallChangeBackWeaponBtn() { }

	// RVA: 0x2A3FBA4 Offset: 0x2A3FBA4 VA: 0x2A3FBA4
	private int GetFastMethodSelectBtn() { }

	// RVA: 0x2A3FC54 Offset: 0x2A3FC54 VA: 0x2A3FC54
	private int GetMovingJoystickModeSelectBtn() { }

	// RVA: 0x2A3FCF8 Offset: 0x2A3FCF8 VA: 0x2A3FCF8
	private int GetAutoSwitchWeaponSelectBtn() { }

	// RVA: 0x2A3FDB0 Offset: 0x2A3FDB0 VA: 0x2A3FDB0
	private int GetUseAuxAimSelectBtn() { }

	// RVA: 0x2A3FE74 Offset: 0x2A3FE74 VA: 0x2A3FE74
	private int GetCrossHairReloadSelectBtn() { }

	// RVA: 0x2A3FF2C Offset: 0x2A3FF2C VA: 0x2A3FF2C
	private int GetHUDButtonHintSelectBtn() { }

	// RVA: 0x2A3FFE4 Offset: 0x2A3FFE4 VA: 0x2A3FFE4
	private int GetShowCdTimeTxtSetting() { }

	// RVA: 0x2A38580 Offset: 0x2A38580 VA: 0x2A38580
	private void RefreshBtnsState() { }

	// RVA: 0x2A3EB54 Offset: 0x2A3EB54 VA: 0x2A3EB54
	private void OnGrenadeSlotClick(int value) { }

	// RVA: 0x2A3EE78 Offset: 0x2A3EE78 VA: 0x2A3EE78
	private bool IsGrenadeSoloSet() { }

	// RVA: 0x2A3EEE4 Offset: 0x2A3EEE4 VA: 0x2A3EEE4
	private bool IsSmartGrenadeSet() { }

	// RVA: 0x2A400DC Offset: 0x2A400DC VA: 0x2A400DC
	private bool OnGrenadeSlotSet(int value) { }

	// RVA: 0x2A3EA64 Offset: 0x2A3EA64 VA: 0x2A3EA64
	private bool GrenadeSlotIsEnable() { }

	// RVA: 0x2A40340 Offset: 0x2A40340 VA: 0x2A40340
	private void SetSmartIceWallShowMode(bool enable) { }

	// RVA: 0x2A40408 Offset: 0x2A40408 VA: 0x2A40408
	private void SetSmartIceWallChangeBackWeapon(bool enable) { }

	// RVA: 0x2A404D0 Offset: 0x2A404D0 VA: 0x2A404D0
	private void OnSmartIceWallSwitchClick(bool enable) { }

	// RVA: 0x2A408EC Offset: 0x2A408EC VA: 0x2A408EC
	private void OnFastMethodClick(int value) { }

	// RVA: 0x2A409CC Offset: 0x2A409CC VA: 0x2A409CC
	private void OnMovingJoystickModeClick(int value) { }

	// RVA: 0x2A40A94 Offset: 0x2A40A94 VA: 0x2A40A94
	private void OnMovingJoystickModeChanged() { }

	// RVA: 0x2A40B58 Offset: 0x2A40B58 VA: 0x2A40B58
	private void OnAutoSwitchWeaponClick(bool value) { }

	// RVA: 0x2A40C20 Offset: 0x2A40C20 VA: 0x2A40C20
	private void OnSmartIceWallShowSwitchClick(bool value) { }

	// RVA: 0x2A40F94 Offset: 0x2A40F94 VA: 0x2A40F94
	private void OnSmartIceWallAutoChangeBackWeaponClick(bool value) { }

	// RVA: 0x2A411C4 Offset: 0x2A411C4 VA: 0x2A411C4
	private void OnUseAuxAimClick(int value) { }

	// RVA: 0x2A4128C Offset: 0x2A4128C VA: 0x2A4128C
	private void OnCrossHairReloadClick(int value) { }

	// RVA: 0x2A41354 Offset: 0x2A41354 VA: 0x2A41354
	private void OnHUDButtonHintClick(int value) { }

	// RVA: 0x2A4147C Offset: 0x2A4147C VA: 0x2A4147C
	private void ChangeCDTimeTxtSetting(bool value) { }

	// RVA: 0x2A41544 Offset: 0x2A41544 VA: 0x2A41544 Slot: 60
	public override void ResetToDefault() { }

	// RVA: 0x2A415D0 Offset: 0x2A415D0 VA: 0x2A415D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A41AB8 Offset: 0x2A41AB8 VA: 0x2A41AB8
	private void <CreateGrenadeSlotData>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41AC0 Offset: 0x2A41AC0 VA: 0x2A41AC0
	private void <CreateGrenadeSlotData>b__29_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41AC8 Offset: 0x2A41AC8 VA: 0x2A41AC8
	private void <CreateSmartIceWallData>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41AD0 Offset: 0x2A41AD0 VA: 0x2A41AD0
	private void <CreateSmartIceWallData>b__30_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41AD8 Offset: 0x2A41AD8 VA: 0x2A41AD8
	private void <CreateSmartIceWallShowData>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41AE0 Offset: 0x2A41AE0 VA: 0x2A41AE0
	private void <CreateSmartIceWallShowData>b__31_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41AE8 Offset: 0x2A41AE8 VA: 0x2A41AE8
	private void <CreateSmartIceWallAutoChangeBackWeaponData>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41AF0 Offset: 0x2A41AF0 VA: 0x2A41AF0
	private void <CreateSmartIceWallAutoChangeBackWeaponData>b__32_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41AF8 Offset: 0x2A41AF8 VA: 0x2A41AF8
	private void <CreateFastMethodData>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41B00 Offset: 0x2A41B00 VA: 0x2A41B00
	private void <CreateFastMethodData>b__33_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41B08 Offset: 0x2A41B08 VA: 0x2A41B08
	private void <CreateFastMethodData>b__33_2() { }

	[CompilerGenerated]
	// RVA: 0x2A41B10 Offset: 0x2A41B10 VA: 0x2A41B10
	private void <CreateAutoSwitchWeaponData>b__36_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41B18 Offset: 0x2A41B18 VA: 0x2A41B18
	private void <CreateAutoSwitchWeaponData>b__36_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41B20 Offset: 0x2A41B20 VA: 0x2A41B20
	private void <CreateUseAuxAimData>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41B28 Offset: 0x2A41B28 VA: 0x2A41B28
	private void <CreateUseAuxAimData>b__37_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41B30 Offset: 0x2A41B30 VA: 0x2A41B30
	private void <CreateCrossHairReloadData>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41B38 Offset: 0x2A41B38 VA: 0x2A41B38
	private void <CreateCrossHairReloadData>b__38_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41B40 Offset: 0x2A41B40 VA: 0x2A41B40
	private void <CreateHUDButtonHintData>b__39_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41B48 Offset: 0x2A41B48 VA: 0x2A41B48
	private void <CreateHUDButtonHintData>b__39_1() { }

	[CompilerGenerated]
	// RVA: 0x2A41B50 Offset: 0x2A41B50 VA: 0x2A41B50
	private void <CreateShowCdTimeTxtData>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x2A41B58 Offset: 0x2A41B58 VA: 0x2A41B58
	private void <CreateShowCdTimeTxtData>b__40_1() { }

	// RVA: 0x2A41B60 Offset: 0x2A41B60 VA: 0x2A41B60
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2A41B68 Offset: 0x2A41B68 VA: 0x2A41B68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A41B70 Offset: 0x2A41B70 VA: 0x2A41B70
	public void <>iFixBaseProxy_InitSettingInfo() { }

	// RVA: 0x2A41B78 Offset: 0x2A41B78 VA: 0x2A41B78
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2A41B80 Offset: 0x2A41B80 VA: 0x2A41B80
	public void <>iFixBaseProxy_ResetToDefault() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperationSettingKey // TypeDefIndex: 19108
{

	// Fields
	public int value__; // 0x0
	public const UIOperationSettingController.OperationSettingKey AimAssist = 0;
	public const UIOperationSettingController.OperationSettingKey LeftShot = 1;
	public const UIOperationSettingController.OperationSettingKey ChangeGun = 2;
	public const UIOperationSettingController.OperationSettingKey Reload = 3;
	public const UIOperationSettingController.OperationSettingKey SniperMode = 4;
	public const UIOperationSettingController.OperationSettingKey GrenadeSlot = 5;
	public const UIOperationSettingController.OperationSettingKey SmartIceWall = 6;
	public const UIOperationSettingController.OperationSettingKey VehicleControlMode = 7;
	public const UIOperationSettingController.OperationSettingKey AutoSliding = 8;
	public const UIOperationSettingController.OperationSettingKey FastMethod = 9;
	public const UIOperationSettingController.OperationSettingKey AutoPickup = 10;
	public const UIOperationSettingController.OperationSettingKey AutoSwitchWeapon = 11;
	public const UIOperationSettingController.OperationSettingKey UseAuxAim = 12;
	public const UIOperationSettingController.OperationSettingKey UseAuxAimParachute = 13;
	public const UIOperationSettingController.OperationSettingKey UseAuxAimDash = 14;
	public const UIOperationSettingController.OperationSettingKey UseAuxAimDrive = 15;
	public const UIOperationSettingController.OperationSettingKey CrossHairReload = 16;
	public const UIOperationSettingController.OperationSettingKey SmartIceWallZeroShow = 17;
	public const UIOperationSettingController.OperationSettingKey HitArmorHint = 18;
	public const UIOperationSettingController.OperationSettingKey SmartIceWallAutoChangeBackWeapon = 19;
	public const UIOperationSettingController.OperationSettingKey HUDButtonHint = 20;
	public const UIOperationSettingController.OperationSettingKey ShowCDTimeTxt = 21;
	public const UIOperationSettingController.OperationSettingKey MovingJoystickMode = 22;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingBlock // TypeDefIndex: 19109
{

	// Fields
	public int value__; // 0x0
	public const UIOperationSettingController.SettingBlock Shot = 0;
	public const UIOperationSettingController.SettingBlock Accessibility = 1;
	public const UIOperationSettingController.SettingBlock Grenade = 2;
	public const UIOperationSettingController.SettingBlock Move = 3;
	public const UIOperationSettingController.SettingBlock Real60Frame = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19110
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIOperationSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A41B88 Offset: 0x2A41B88 VA: 0x2A41B88
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A41BB4 Offset: 0x2A41BB4 VA: 0x2A41BB4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A41BB8 Offset: 0x2A41BB8 VA: 0x2A41BB8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A41D04 Offset: 0x2A41D04 VA: 0x2A41D04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A41D0C Offset: 0x2A41D0C VA: 0x2A41D0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A41D4C Offset: 0x2A41D4C VA: 0x2A41D4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

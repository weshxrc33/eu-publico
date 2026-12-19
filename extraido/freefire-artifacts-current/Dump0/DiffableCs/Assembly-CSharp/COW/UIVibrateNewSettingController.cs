// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVibrateNewSettingController : UISettingContentBase // TypeDefIndex: 23809
{

	// Fields
	private UIVibrateNewSettingView m_View; // 0xC0
	private Dictionary<int, UICommonSettingContentController> m_CtrlDict; // 0xC8
	private Dictionary<int, CommonSettingContentData> m_DataDict; // 0xD0
	private UIModelSetting m_Model; // 0xD8
	private readonly List<int> m_Val10; // 0xE0
	private readonly List<int> m_Val01; // 0xE8
	private readonly List<string> m_Key; // 0xF0

	// Methods

	// RVA: 0x4115798 Offset: 0x4115798 VA: 0x4115798
	public static ResourceID GetResourceID() { }

	// RVA: 0x4115844 Offset: 0x4115844 VA: 0x4115844 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x4115A74 Offset: 0x4115A74 VA: 0x4115A74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41169B4 Offset: 0x41169B4 VA: 0x41169B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4116A64 Offset: 0x4116A64 VA: 0x4116A64
	private void Start() { }

	[IteratorStateMachine]
	// RVA: 0x4116AD8 Offset: 0x4116AD8 VA: 0x4116AD8
	private IEnumerator RefreshScroll() { }

	// RVA: 0x4116880 Offset: 0x4116880 VA: 0x4116880
	private void ResetScrollViewWidth() { }

	// RVA: 0x41158B0 Offset: 0x41158B0 VA: 0x41158B0
	private void RefreshBtnsState() { }

	// RVA: 0x4116088 Offset: 0x4116088 VA: 0x4116088
	private CommonSettingContentData CreateEnemyBlockData() { }

	// RVA: 0x4115F84 Offset: 0x4115F84 VA: 0x4115F84
	private bool ShowEnemyBlock() { }

	// RVA: 0x411626C Offset: 0x411626C VA: 0x411626C
	private CommonSettingContentData CreateInteractionBlockData() { }

	// RVA: 0x411662C Offset: 0x411662C VA: 0x411662C
	private CommonSettingContentData CreateVechicleBlockData() { }

	// RVA: 0x41164E8 Offset: 0x41164E8 VA: 0x41164E8
	private bool ShowVechicleBlockData() { }

	// RVA: 0x4116BB4 Offset: 0x4116BB4 VA: 0x4116BB4
	private CommonSettingItemDataToggleBtns CreateFootStepsData() { }

	// RVA: 0x4116F1C Offset: 0x4116F1C VA: 0x4116F1C
	private CommonSettingItemDataToggleBtns CreateGunShootsData() { }

	// RVA: 0x41172C4 Offset: 0x41172C4 VA: 0x41172C4
	private CommonSettingItemDataToggleBtns CreateTakingDamageData() { }

	// RVA: 0x411762C Offset: 0x411762C VA: 0x411762C
	private CommonSettingItemDataToggleBtns CreateWeaponVibrationData() { }

	// RVA: 0x4118060 Offset: 0x4118060 VA: 0x4118060
	private CommonSettingItemDataToggleBtns CreateDrivingData() { }

	// RVA: 0x41183C8 Offset: 0x41183C8 VA: 0x41183C8
	private CommonSettingItemDataToggleBtns CreateInVehicleDamageData() { }

	// RVA: 0x4118730 Offset: 0x4118730 VA: 0x4118730
	private CommonSettingItemDataToggleBtns CreateCollisionData() { }

	// RVA: 0x4117CF8 Offset: 0x4117CF8 VA: 0x4117CF8
	private CommonSettingItemDataToggleBtns CreateRouletteData() { }

	// RVA: 0x4117990 Offset: 0x4117990 VA: 0x4117990
	private CommonSettingItemDataToggleBtns CreatePickUpItemData() { }

	// RVA: 0x4118A98 Offset: 0x4118A98 VA: 0x4118A98
	private int GetFootStepsSelectBtn() { }

	// RVA: 0x4118B40 Offset: 0x4118B40 VA: 0x4118B40
	private int GetGunShootsSelectBtn() { }

	// RVA: 0x4118BE8 Offset: 0x4118BE8 VA: 0x4118BE8
	private int GetTakingDamageSelectBtn() { }

	// RVA: 0x4118C90 Offset: 0x4118C90 VA: 0x4118C90
	private int GetWeaponVibrationSelectBtn() { }

	// RVA: 0x4118D54 Offset: 0x4118D54 VA: 0x4118D54
	private int GetDrivingSelectBtn() { }

	// RVA: 0x4118DFC Offset: 0x4118DFC VA: 0x4118DFC
	private int GetInVehicleDamageSelectBtn() { }

	// RVA: 0x4118EA4 Offset: 0x4118EA4 VA: 0x4118EA4
	private int GetCollisionSelectBtn() { }

	// RVA: 0x4118F4C Offset: 0x4118F4C VA: 0x4118F4C
	private int GetRouletteSelectBtn() { }

	// RVA: 0x4118FF4 Offset: 0x4118FF4 VA: 0x4118FF4
	private int GetPickUpItemSelectBtn() { }

	// RVA: 0x411909C Offset: 0x411909C VA: 0x411909C
	private void OnFootStepsClick(int value) { }

	// RVA: 0x41191A8 Offset: 0x41191A8 VA: 0x41191A8
	private void OnGunShootsClick(int value) { }

	// RVA: 0x41192B4 Offset: 0x41192B4 VA: 0x41192B4
	private void OnTakingDamageClick(int value) { }

	// RVA: 0x41193C0 Offset: 0x41193C0 VA: 0x41193C0
	private void OnWeaponVibrationClick(int value) { }

	// RVA: 0x4119494 Offset: 0x4119494 VA: 0x4119494
	private void OnDrivingClick(int value) { }

	// RVA: 0x41195A0 Offset: 0x41195A0 VA: 0x41195A0
	private void OnInVehicleDamageClick(int value) { }

	// RVA: 0x41196AC Offset: 0x41196AC VA: 0x41196AC
	private void OnCollisionClick(int value) { }

	// RVA: 0x41197B8 Offset: 0x41197B8 VA: 0x41197B8
	private void OnVisibleVoice_GunFireHintClicked() { }

	// RVA: 0x4119AF4 Offset: 0x4119AF4 VA: 0x4119AF4
	private void OnRouletteClick(int value) { }

	// RVA: 0x4119C00 Offset: 0x4119C00 VA: 0x4119C00
	private void OnPickUpItemClick(int value) { }

	// RVA: 0x4119D0C Offset: 0x4119D0C VA: 0x4119D0C Slot: 60
	public override void ResetToDefault() { }

	// RVA: 0x4119E5C Offset: 0x4119E5C VA: 0x4119E5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x411A33C Offset: 0x411A33C VA: 0x411A33C
	private void <CreateFootStepsData>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x411A344 Offset: 0x411A344 VA: 0x411A344
	private void <CreateFootStepsData>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x411A34C Offset: 0x411A34C VA: 0x411A34C
	private void <CreateGunShootsData>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x411A354 Offset: 0x411A354 VA: 0x411A354
	private void <CreateGunShootsData>b__22_1() { }

	[CompilerGenerated]
	// RVA: 0x411A35C Offset: 0x411A35C VA: 0x411A35C
	private void <CreateTakingDamageData>b__23_0() { }

	[CompilerGenerated]
	// RVA: 0x411A364 Offset: 0x411A364 VA: 0x411A364
	private void <CreateTakingDamageData>b__23_1() { }

	[CompilerGenerated]
	// RVA: 0x411A36C Offset: 0x411A36C VA: 0x411A36C
	private void <CreateWeaponVibrationData>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x411A374 Offset: 0x411A374 VA: 0x411A374
	private void <CreateWeaponVibrationData>b__24_1() { }

	[CompilerGenerated]
	// RVA: 0x411A37C Offset: 0x411A37C VA: 0x411A37C
	private void <CreateDrivingData>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x411A384 Offset: 0x411A384 VA: 0x411A384
	private void <CreateDrivingData>b__25_1() { }

	[CompilerGenerated]
	// RVA: 0x411A38C Offset: 0x411A38C VA: 0x411A38C
	private void <CreateInVehicleDamageData>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x411A394 Offset: 0x411A394 VA: 0x411A394
	private void <CreateInVehicleDamageData>b__26_1() { }

	[CompilerGenerated]
	// RVA: 0x411A39C Offset: 0x411A39C VA: 0x411A39C
	private void <CreateCollisionData>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x411A3A4 Offset: 0x411A3A4 VA: 0x411A3A4
	private void <CreateCollisionData>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x411A3AC Offset: 0x411A3AC VA: 0x411A3AC
	private void <CreateRouletteData>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x411A3B4 Offset: 0x411A3B4 VA: 0x411A3B4
	private void <CreateRouletteData>b__28_1() { }

	[CompilerGenerated]
	// RVA: 0x411A3BC Offset: 0x411A3BC VA: 0x411A3BC
	private void <CreatePickUpItemData>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x411A3C4 Offset: 0x411A3C4 VA: 0x411A3C4
	private void <CreatePickUpItemData>b__29_1() { }

	// RVA: 0x411A3CC Offset: 0x411A3CC VA: 0x411A3CC
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x411A3D4 Offset: 0x411A3D4 VA: 0x411A3D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x411A3DC Offset: 0x411A3DC VA: 0x411A3DC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x411A3E4 Offset: 0x411A3E4 VA: 0x411A3E4
	public void <>iFixBaseProxy_ResetToDefault() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingBlock // TypeDefIndex: 23807
{

	// Fields
	public int value__; // 0x0
	public const UIVibrateNewSettingController.SettingBlock Enemy = 0;
	public const UIVibrateNewSettingController.SettingBlock Interaction = 1;
	public const UIVibrateNewSettingController.SettingBlock Weapon = 2;
	public const UIVibrateNewSettingController.SettingBlock Vechicle = 3;
	public const UIVibrateNewSettingController.SettingBlock Feedback = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23808
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVibrateNewSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4116B88 Offset: 0x4116B88 VA: 0x4116B88
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x411A3EC Offset: 0x411A3EC VA: 0x411A3EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x411A3F0 Offset: 0x411A3F0 VA: 0x411A3F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x411A4DC Offset: 0x411A4DC VA: 0x411A4DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x411A4E4 Offset: 0x411A4E4 VA: 0x411A4E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x411A524 Offset: 0x411A524 VA: 0x411A524 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

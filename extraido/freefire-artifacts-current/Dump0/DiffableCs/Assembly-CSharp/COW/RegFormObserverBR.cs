// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RegFormObserverBR : RegFormCallback.IRegFormObserver // TypeDefIndex: 26476
{

	// Fields
	private bool m_IsBeforeLogin; // 0x10
	private bool _Shown; // 0x11
	private bool m_PlayerRefresh; // 0x12
	private bool m_IsOnlyGetVerificationInfo; // 0x13
	private uint m_SettingVerificationInfoRequestVersion; // 0x14
	private bool m_IsSkipped; // 0x18
	private bool m_ReAuth; // 0x19

	// Properties
	public bool IsOnlyGetVerificationInfo { get; }
	public bool IsTRSettingVerificationInfoRequest { get; }

	// Methods

	// RVA: 0x4A41114 Offset: 0x4A41114 VA: 0x4A41114
	public void .ctor(bool isBeforeLogin, bool playerRefresh, bool isOnlyGetVerificationInfo = false, bool reauth = false, uint settingVerificationInfoRequestVersion = 0) { }

	// RVA: 0x4A41174 Offset: 0x4A41174 VA: 0x4A41174
	public void UpdateParams(bool isBeforeLogin, bool playerRefresh, bool isOnlyGetVerificationInfo = false, bool reauth = false) { }

	// RVA: 0x4A41210 Offset: 0x4A41210 VA: 0x4A41210
	public bool get_IsOnlyGetVerificationInfo() { }

	// RVA: 0x4A41268 Offset: 0x4A41268 VA: 0x4A41268
	public bool get_IsTRSettingVerificationInfoRequest() { }

	// RVA: 0x4A412EC Offset: 0x4A412EC VA: 0x4A412EC Slot: 6
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnClosed(int closeType) { }

	// RVA: 0x4A4151C Offset: 0x4A4151C VA: 0x4A4151C Slot: 4
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnCompleted(RegFormCallback.Result ret) { }

	// RVA: 0x4A41588 Offset: 0x4A41588 VA: 0x4A41588
	private void HandleCompleted(RegFormCallback.Result ret) { }

	// RVA: 0x4A41700 Offset: 0x4A41700 VA: 0x4A41700 Slot: 5
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnShown() { }

	// RVA: 0x4A41910 Offset: 0x4A41910 VA: 0x4A41910 Slot: 7
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnTimeoutBeforeShown(int elapsedMs) { }

	// RVA: 0x4A4197C Offset: 0x4A4197C VA: 0x4A4197C Slot: 8
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnTimeoutAfterClosed(int elapsedMs) { }

	// RVA: 0x4A419E8 Offset: 0x4A419E8 VA: 0x4A419E8 Slot: 9
	public void OnGetUserVerificationInfo(RegFormCallback.VerificationInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26474
{

	// Fields
	public static readonly RegFormObserverBR.<>c <>9; // 0x0
	public static Action <>9__15_1; // 0x8

	// Methods

	// RVA: 0x4A41EA4 Offset: 0x4A41EA4 VA: 0x4A41EA4
	private static void .cctor() { }

	// RVA: 0x4A41F08 Offset: 0x4A41F08 VA: 0x4A41F08
	public void .ctor() { }

	// RVA: 0x4A41F10 Offset: 0x4A41F10 VA: 0x4A41F10
	internal void <HandleCompleted>b__15_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 26475
{

	// Fields
	public RegFormObserverBR <>4__this; // 0x10
	public RegFormCallback.Result ret; // 0x18

	// Methods

	// RVA: 0x4A416F8 Offset: 0x4A416F8 VA: 0x4A416F8
	public void .ctor() { }

	// RVA: 0x4A41F90 Offset: 0x4A41F90 VA: 0x4A41F90
	internal void <HandleCompleted>b__0() { }
}

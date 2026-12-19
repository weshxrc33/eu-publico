// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeGachaNoPrimeTipsController : UIBaseController // TypeDefIndex: 23031
{

	// Fields
	private UIPrimeGachaNoPrimeTipsView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private EGachaPrimeLimitedTipsStyle m_CurrentStyle; // 0xC0
	private static string LockIconSpriteName; // 0x0
	private string m_PrimeGachaUnlockLvStr; // 0xC8
	private ulong m_EndTime; // 0xD0
	private uint m_DelayCall; // 0xD8
	private Action m_CountDownFinishedCallBack; // 0xE0
	private StringBuilder m_ClickString; // 0xE8
	public EPrimeLogStyle m_PrimeLogStyle; // 0xF0

	// Methods

	// RVA: 0x3D85B10 Offset: 0x3D85B10 VA: 0x3D85B10
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D85BBC Offset: 0x3D85BBC VA: 0x3D85BBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D85FA8 Offset: 0x3D85FA8 VA: 0x3D85FA8
	private void InitBuildV2GoPosString() { }

	// RVA: 0x3D8613C Offset: 0x3D8613C VA: 0x3D8613C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D861A0 Offset: 0x3D861A0 VA: 0x3D861A0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D86204 Offset: 0x3D86204 VA: 0x3D86204 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(1)]
	// RVA: 0x3D8634C Offset: 0x3D8634C VA: 0x3D8634C
	public void SetViewData(EGachaPrimeLimitedTipsStyle style, ClientChestType chestInfo, Action onCountDownFinished) { }

	[IDTag(0)]
	// RVA: 0x3D8640C Offset: 0x3D8640C VA: 0x3D8640C
	public void SetViewData(EGachaPrimeLimitedTipsStyle style, long primeStartTime, long startTimeStamp, Action onCountDownFinished) { }

	// RVA: 0x3D86EA0 Offset: 0x3D86EA0 VA: 0x3D86EA0
	private void OnCountDownFinished() { }

	// RVA: 0x3D86F14 Offset: 0x3D86F14 VA: 0x3D86F14 Slot: 40
	public override void Hide() { }

	// RVA: 0x3D86B3C Offset: 0x3D86B3C VA: 0x3D86B3C
	private void RefreshCountDownText() { }

	// RVA: 0x3D86270 Offset: 0x3D86270 VA: 0x3D86270
	public void Cancel() { }

	// RVA: 0x3D86F80 Offset: 0x3D86F80 VA: 0x3D86F80
	public bool IsDuringCountDown() { }

	// RVA: 0x3D86FE0 Offset: 0x3D86FE0 VA: 0x3D86FE0
	public void SetPrimeLogStyle(EPrimeLogStyle style) { }

	// RVA: 0x3D87040 Offset: 0x3D87040 VA: 0x3D87040
	private void OnGotoBtnClick() { }

	// RVA: 0x3D87170 Offset: 0x3D87170 VA: 0x3D87170 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3D871DC Offset: 0x3D871DC VA: 0x3D871DC
	public void .ctor() { }

	// RVA: 0x3D87264 Offset: 0x3D87264 VA: 0x3D87264
	private static void .cctor() { }

	// RVA: 0x3D872D0 Offset: 0x3D872D0 VA: 0x3D872D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D872D8 Offset: 0x3D872D8 VA: 0x3D872D8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D872E0 Offset: 0x3D872E0 VA: 0x3D872E0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D872E8 Offset: 0x3D872E8 VA: 0x3D872E8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3D872F0 Offset: 0x3D872F0 VA: 0x3D872F0
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3D872F8 Offset: 0x3D872F8 VA: 0x3D872F8
	public void <>iFixBaseProxy_OnDestroy() { }
}

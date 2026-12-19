// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeGachaCountDownController : UIBaseController // TypeDefIndex: 23028
{

	// Fields
	private ulong m_EndTime; // 0xB0
	private UIPrimeGachaCountDownView m_View; // 0xB8
	private MutableString m_CountDownString; // 0xC0
	private EGachaPrimeCountDownStyle m_CurrentStyle; // 0xC8
	private Action m_CountDownFinishedCallBack; // 0xD0
	private uint m_DelayCall; // 0xD8

	// Methods

	// RVA: 0x3D84EB8 Offset: 0x3D84EB8 VA: 0x3D84EB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D84F6C Offset: 0x3D84F6C VA: 0x3D84F6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D85140 Offset: 0x3D85140 VA: 0x3D85140 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D851A4 Offset: 0x3D851A4 VA: 0x3D851A4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D852EC Offset: 0x3D852EC VA: 0x3D852EC Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(1)]
	// RVA: 0x3D85358 Offset: 0x3D85358 VA: 0x3D85358
	public void SetViewData(EGachaPrimeCountDownStyle style, ClientChestType chestInfo, Action onCountDownFinished) { }

	[IDTag(0)]
	// RVA: 0x3D853F0 Offset: 0x3D853F0 VA: 0x3D853F0
	public void SetViewData(EGachaPrimeCountDownStyle style, long primeStartTime, long startTimeStamp, Action onCountDownFinished) { }

	// RVA: 0x3D85884 Offset: 0x3D85884 VA: 0x3D85884
	public string NowCountDownTimeStr(ulong endTime) { }

	// RVA: 0x3D85658 Offset: 0x3D85658 VA: 0x3D85658
	private void RefreshCountDownText() { }

	// RVA: 0x3D85994 Offset: 0x3D85994 VA: 0x3D85994
	private void OnCountDownFinished() { }

	// RVA: 0x3D85210 Offset: 0x3D85210 VA: 0x3D85210
	public void Cancel() { }

	// RVA: 0x3D85A08 Offset: 0x3D85A08 VA: 0x3D85A08
	public bool IsDuringCountDown() { }

	// RVA: 0x3D85A68 Offset: 0x3D85A68 VA: 0x3D85A68
	public void .ctor() { }

	// RVA: 0x3D85AF0 Offset: 0x3D85AF0 VA: 0x3D85AF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D85AF8 Offset: 0x3D85AF8 VA: 0x3D85AF8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D85B00 Offset: 0x3D85B00 VA: 0x3D85B00
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D85B08 Offset: 0x3D85B08 VA: 0x3D85B08
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

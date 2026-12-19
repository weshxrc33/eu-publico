// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlatformMapsExposure : MonoBehaviour // TypeDefIndex: 19516
{

	// Fields
	[SerializeField]
	private UIWidget m_Widget; // 0x20
	private UINavigationUtil.UINavigationFrom m_From; // 0x28
	private string m_FromInfo; // 0x30
	private string m_WorkshopCode; // 0x38
	private UIPopupWindowController m_AllowedPopup; // 0x40
	private bool m_IsRecording; // 0x48
	private long m_StartTimestampMs; // 0x50
	private bool m_AppPaused; // 0x58

	// Methods

	// RVA: 0x2C0C038 Offset: 0x2C0C038 VA: 0x2C0C038
	public void SetExposureContext(UINavigationUtil.UINavigationFrom from, string workshopCode, string fromInfo, UIPopupWindowController allowedPopup) { }

	// RVA: 0x2C0C258 Offset: 0x2C0C258 VA: 0x2C0C258
	public void SetWidget(UIWidget widget) { }

	// RVA: 0x2C0C34C Offset: 0x2C0C34C VA: 0x2C0C34C
	public void ClearExposureContext() { }

	// RVA: 0x2C0C41C Offset: 0x2C0C41C VA: 0x2C0C41C
	public static void BindActivityReward(GameObject target, UIWidget widget, UINavigationUtil.UINavigationFrom from, ClientActivityDesc activityDesc, uint gosPos, string subGosPos) { }

	// RVA: 0x2C0C648 Offset: 0x2C0C648 VA: 0x2C0C648
	public static void ClearActivityReward(GameObject target) { }

	// RVA: 0x2C0C774 Offset: 0x2C0C774 VA: 0x2C0C774
	private void LateUpdate() { }

	// RVA: 0x2C0C9C4 Offset: 0x2C0C9C4 VA: 0x2C0C9C4
	private void OnApplicationPause(bool pause) { }

	// RVA: 0x2C0CA48 Offset: 0x2C0CA48 VA: 0x2C0CA48
	private void OnApplicationFocus(bool focus) { }

	// RVA: 0x2C0CACC Offset: 0x2C0CACC VA: 0x2C0CACC
	private void OnDisable() { }

	// RVA: 0x2C0CB2C Offset: 0x2C0CB2C VA: 0x2C0CB2C
	private void OnDestroy() { }

	// RVA: 0x2C0C830 Offset: 0x2C0C830 VA: 0x2C0C830
	private bool IsExposureVisible() { }

	// RVA: 0x2C0CB8C Offset: 0x2C0CB8C VA: 0x2C0CB8C
	private bool IsBlockedByForeignPopup() { }

	// RVA: 0x2C0C958 Offset: 0x2C0C958 VA: 0x2C0C958
	private void StartRecording() { }

	// RVA: 0x2C0C194 Offset: 0x2C0C194 VA: 0x2C0C194
	private void StopAndFlush() { }

	// RVA: 0x2C0CCD4 Offset: 0x2C0CCD4 VA: 0x2C0CCD4
	private static long NowMs() { }

	// RVA: 0x2C0CD78 Offset: 0x2C0CD78 VA: 0x2C0CD78
	public void .ctor() { }
}

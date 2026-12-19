// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterBigEventTemplateController : UIBaseController // TypeDefIndex: 18885
{

	// Fields
	private UIUGCCenterBigEventTemplateView m_View; // 0xB0
	private UICountDownController m_BigEventTemplateCountDownCtrl; // 0xB8
	private UINewDownloadInfoController m_BigEventTemplateEntranceDownloadCtrl; // 0xC0
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xC8
	private float m_NextCheckTime; // 0xD0
	private ResourceID m_BigEventTemplateEntranceEffectVFXResID; // 0xD4
	private GameObject m_BigEventTemplateEntranceEffectVFXGO; // 0xD8
	private EBigEventTemplateUseType m_TemplateUseType; // 0xE0
	private UIUGCCenterBigEventTemplateController.EntranceLocation m_EntranceLocation; // 0xE4

	// Methods

	// RVA: 0x292FF40 Offset: 0x292FF40 VA: 0x292FF40
	public static ResourceID GetResourceID() { }

	// RVA: 0x292FFEC Offset: 0x292FFEC VA: 0x292FFEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29302C4 Offset: 0x29302C4 VA: 0x29302C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2930418 Offset: 0x2930418 VA: 0x2930418
	private void OnClickBtnBigEventTemplate() { }

	// RVA: 0x29305AC Offset: 0x29305AC VA: 0x29305AC
	private void InitBtnBigEventTemplateClickSound() { }

	// RVA: 0x2930698 Offset: 0x2930698 VA: 0x2930698
	public void UpdateBigEventTemplateEntrance(int entranceLocation) { }

	// RVA: 0x2930E68 Offset: 0x2930E68 VA: 0x2930E68
	public void RefreshRedTips() { }

	// RVA: 0x2930F58 Offset: 0x2930F58 VA: 0x2930F58
	public void RefreshTemplateBigEventEntranceDownloadState() { }

	// RVA: 0x293130C Offset: 0x293130C VA: 0x293130C
	private void FixedUpdate() { }

	// RVA: 0x29315E8 Offset: 0x29315E8 VA: 0x29315E8
	public void SetTemplateUseType(EBigEventTemplateUseType useType) { }

	// RVA: 0x2931650 Offset: 0x2931650 VA: 0x2931650
	public void .ctor() { }

	// RVA: 0x2931720 Offset: 0x2931720 VA: 0x2931720
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2931728 Offset: 0x2931728 VA: 0x2931728
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EntranceLocation // TypeDefIndex: 18883
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterBigEventTemplateController.EntranceLocation None = 0;
	public const UIUGCCenterBigEventTemplateController.EntranceLocation BigEvent = 1;
	public const UIUGCCenterBigEventTemplateController.EntranceLocation RevBtn = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18884
{

	// Fields
	public static readonly UIUGCCenterBigEventTemplateController.<>c <>9; // 0x0
	public static OnFinished <>9__15_0; // 0x8

	// Methods

	// RVA: 0x2931730 Offset: 0x2931730 VA: 0x2931730
	private static void .cctor() { }

	// RVA: 0x2931794 Offset: 0x2931794 VA: 0x2931794
	public void .ctor() { }

	// RVA: 0x293179C Offset: 0x293179C VA: 0x293179C
	internal void <UpdateBigEventTemplateEntrance>b__15_0() { }
}

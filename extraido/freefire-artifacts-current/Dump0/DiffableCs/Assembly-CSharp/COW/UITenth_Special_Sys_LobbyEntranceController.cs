// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_LobbyEntranceController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15253
{

	// Fields
	private UITenth_Special_Sys_LobbyEntranceView m_View; // 0xB0
	private UIModelTenth_Special_Sys m_Model; // 0xB8
	private UIModelActivity m_ModelActivity; // 0xC0
	private UIModelUser m_ModelUser; // 0xC8
	private UITipsNormalController m_RedPointTipV2Controller; // 0xD0
	private UICountDownController m_CountDownCtrl; // 0xD8
	private uint m_BannerShowKey; // 0xE0
	private uint m_BannerHideKey; // 0xE4

	// Methods

	// RVA: 0x18FC054 Offset: 0x18FC054 VA: 0x18FC054
	public static ResourceID GetResourceID() { }

	// RVA: 0x18FC100 Offset: 0x18FC100 VA: 0x18FC100 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18FCC7C Offset: 0x18FCC7C VA: 0x18FCC7C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x18FCD14 Offset: 0x18FCD14 VA: 0x18FCD14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18FC8F8 Offset: 0x18FC8F8 VA: 0x18FC8F8
	public void RefreshEntrance() { }

	// RVA: 0x18FCE10 Offset: 0x18FCE10 VA: 0x18FCE10
	private void RefreshRedPoint() { }

	// RVA: 0x18FC558 Offset: 0x18FC558 VA: 0x18FC558
	private void InitRedPointTipV2Controller() { }

	// RVA: 0x18FCF70 Offset: 0x18FCF70 VA: 0x18FCF70
	public bool CanShowIntroContainer() { }

	// RVA: 0x18FD028 Offset: 0x18FD028 VA: 0x18FD028
	public bool ShowIntroContainer() { }

	// RVA: 0x18FC850 Offset: 0x18FC850 VA: 0x18FC850
	public void ResetIntroContainer() { }

	// RVA: 0x18FD0E8 Offset: 0x18FD0E8 VA: 0x18FD0E8
	public void ShowBanner() { }

	// RVA: 0x18FD338 Offset: 0x18FD338 VA: 0x18FD338
	private void PlayBanner() { }

	// RVA: 0x18FD5EC Offset: 0x18FD5EC VA: 0x18FD5EC
	private void HideBannerContainer() { }

	// RVA: 0x18FD67C Offset: 0x18FD67C VA: 0x18FD67C
	public void ResetCountdownBubbleContainer(bool isShow) { }

	// RVA: 0x18FD708 Offset: 0x18FD708 VA: 0x18FD708
	private void OnBtnEntranceClick() { }

	// RVA: 0x18FD8D4 Offset: 0x18FD8D4 VA: 0x18FD8D4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18FDA54 Offset: 0x18FDA54 VA: 0x18FDA54 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x18FDB1C Offset: 0x18FDB1C VA: 0x18FDB1C
	public void .ctor() { }

	// RVA: 0x18FDBA4 Offset: 0x18FDBA4 VA: 0x18FDBA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18FDBAC Offset: 0x18FDBAC VA: 0x18FDBAC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x18FDBB4 Offset: 0x18FDBB4 VA: 0x18FDBB4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15252
{

	// Fields
	public static readonly UITenth_Special_Sys_LobbyEntranceController.<>c <>9; // 0x0
	public static OnFinished <>9__12_0; // 0x8

	// Methods

	// RVA: 0x18FDBBC Offset: 0x18FDBBC VA: 0x18FDBBC
	private static void .cctor() { }

	// RVA: 0x18FDC20 Offset: 0x18FDC20 VA: 0x18FDC20
	public void .ctor() { }

	// RVA: 0x18FDC28 Offset: 0x18FDC28 VA: 0x18FDC28
	internal void <RefreshEntrance>b__12_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityEighthSignetContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15318
{

	// Fields
	private UIActivityEighthSignetContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private ActivityGroupDesc m_Descs; // 0xC0
	private List<UIActivityEighthSignetItemContentController> m_EighthSignetCtrlList; // 0xC8
	public const uint CDN_UNSHARE_BG = 20250001;
	public const uint CDN_SHARE_BG = 20250002;
	public const uint CDN_PROGRESS_BG = 20250003;
	public const uint CDN_PROGRESS_FG = 20250004;
	public const uint CDN_PROGRESS_Dot = 20250005;
	public const uint CDN_PROGRESS_THUMB = 20250006;
	public const uint CDN_SHARE_ICON = 20250015;
	public const uint CDN_SHARE_TITLE = 20250020;
	private List<float> m_TargetProgressBarValues; // 0xD0
	private int m_LoadCdnCount; // 0xD8
	private uint m_DailyStartShowKey; // 0xDC
	private int m_SignetShowBar; // 0xE0
	private UIStandardTabArrowRemakeController m_TabCtrl; // 0xE8
	private UIStandardArrowTopTabController m_TopCtrl; // 0xF0
	private bool m_IsShareClickBtn; // 0xF8
	private uint m_SignetNormalNum; // 0xFC
	private uint m_SignetNormalActiveNum; // 0x100
	private uint m_SignetEggActiveNum; // 0x104
	protected UIMaleAvatar m_Avatar; // 0x108
	protected Vector3 m_AvatarPosition; // 0x110
	protected Vector3 m_AvatarPreparePosition; // 0x11C
	protected Vector3 m_AvatarRotation; // 0x128
	protected Vector3 m_AvatarScale; // 0x134
	private GameObject m_GoMixCamera; // 0x140
	private uint m_RoleShareShowKey; // 0x148
	private UICommonGuideController m_CommonGuideCtrl; // 0x150
	private UITutorialIndicatorHandController m_IndicatorHandCtrl; // 0x158
	private uint m_SignetGuideDelayID; // 0x160
	private UIActivityEighthSignetItemController m_SignetItemCtrl; // 0x168
	private uint m_HideGuideDelayID; // 0x170

	// Methods

	// RVA: 0x1932CC4 Offset: 0x1932CC4 VA: 0x1932CC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1932D68 Offset: 0x1932D68 VA: 0x1932D68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19330AC Offset: 0x19330AC VA: 0x19330AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19333DC Offset: 0x19333DC VA: 0x19333DC Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1934770 Offset: 0x1934770 VA: 0x1934770 Slot: 65
	public override void Reload() { }

	// RVA: 0x19335B4 Offset: 0x19335B4 VA: 0x19335B4
	private void UpdateTapData() { }

	// RVA: 0x193355C Offset: 0x193355C VA: 0x193355C
	private void UpdateIntroData() { }

	// RVA: 0x1934D5C Offset: 0x1934D5C VA: 0x1934D5C
	private void RefreshCountDownState() { }

	// RVA: 0x1934050 Offset: 0x1934050 VA: 0x1934050
	protected void InitCDN() { }

	// RVA: 0x1935318 Offset: 0x1935318 VA: 0x1935318
	protected string GetCdnUrl(uint subTypeId) { }

	// RVA: 0x1935488 Offset: 0x1935488 VA: 0x1935488
	private bool LoadImageFromUrl(UINetworkTexture uINetworkTexture, string strUrl) { }

	// RVA: 0x1935630 Offset: 0x1935630 VA: 0x1935630
	private void OnShareCdnSuccessCallback() { }

	// RVA: 0x1935694 Offset: 0x1935694 VA: 0x1935694
	private void RefershShareBtn() { }

	// RVA: 0x1935848 Offset: 0x1935848 VA: 0x1935848 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1935CA4 Offset: 0x1935CA4 VA: 0x1935CA4 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1934994 Offset: 0x1934994 VA: 0x1934994
	private void UpdateProgressLabel() { }

	// RVA: 0x1935DB0 Offset: 0x1935DB0 VA: 0x1935DB0
	private void OnShowFirstProgressBar() { }

	// RVA: 0x19360A8 Offset: 0x19360A8 VA: 0x19360A8
	private GameObject GetProgressDotUIFX() { }

	// RVA: 0x1936160 Offset: 0x1936160 VA: 0x1936160
	private void UpdateMissNum() { }

	// RVA: 0x19362C0 Offset: 0x19362C0 VA: 0x19362C0
	private void RefreshShareInfo() { }

	// RVA: 0x1935968 Offset: 0x1935968 VA: 0x1935968
	private void RefreshShareEggInfo() { }

	// RVA: 0x1936750 Offset: 0x1936750 VA: 0x1936750
	private void OnClickShareBtn() { }

	// RVA: 0x1936498 Offset: 0x1936498 VA: 0x1936498
	protected void OnShowShareView() { }

	// RVA: 0x19367E4 Offset: 0x19367E4 VA: 0x19367E4
	private void OnShareClose() { }

	// RVA: 0x1936838 Offset: 0x1936838 VA: 0x1936838 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x1936914 Offset: 0x1936914 VA: 0x1936914
	private void SendEventShareLog(bool success, uint platform) { }

	// RVA: 0x193699C Offset: 0x193699C VA: 0x193699C
	private void SendLimitedEventShareLog(uint id, uint platform, uint pageId, uint type, bool success) { }

	// RVA: 0x1936B34 Offset: 0x1936B34 VA: 0x1936B34 Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x1936BF4 Offset: 0x1936BF4 VA: 0x1936BF4 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x1936CB4 Offset: 0x1936CB4 VA: 0x1936CB4
	private void SetShareView(bool visible) { }

	// RVA: 0x19371BC Offset: 0x19371BC VA: 0x19371BC Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1937224 Offset: 0x1937224 VA: 0x1937224 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1933C54 Offset: 0x1933C54 VA: 0x1933C54
	private void InitShareView() { }

	// RVA: 0x193728C Offset: 0x193728C VA: 0x193728C
	private void CreateAvatar() { }

	// RVA: 0x1937A9C Offset: 0x1937A9C VA: 0x1937A9C
	protected void PlayRoleAnim() { }

	// RVA: 0x19376F8 Offset: 0x19376F8 VA: 0x19376F8
	private void InitAvatarAndCamera() { }

	// RVA: 0x1937C24 Offset: 0x1937C24 VA: 0x1937C24
	protected void SetCameraFovAccordingToResolution(Camera camera) { }

	// RVA: 0x1937070 Offset: 0x1937070 VA: 0x1937070
	public void ShowRoleAvater(bool visible) { }

	// RVA: 0x1937D54 Offset: 0x1937D54 VA: 0x1937D54
	public bool GetSightItemFingerItem(ref UIActivityEighthSignetItemController signetItemCtrl) { }

	// RVA: 0x1935724 Offset: 0x1935724 VA: 0x1935724
	private void CheckShowGuide() { }

	// RVA: 0x19380CC Offset: 0x19380CC VA: 0x19380CC
	public void OnShowGuide() { }

	// RVA: 0x1933184 Offset: 0x1933184 VA: 0x1933184
	public void HideGuide() { }

	// RVA: 0x19385C4 Offset: 0x19385C4 VA: 0x19385C4
	public void UpdateDepth(UIBaseController ctrl, int depth) { }

	// RVA: 0x19387A4 Offset: 0x19387A4 VA: 0x19387A4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1938A4C Offset: 0x1938A4C VA: 0x1938A4C
	private void <PlayRoleAnim>b__65_0() { }

	[CompilerGenerated]
	// RVA: 0x1938AA0 Offset: 0x1938AA0 VA: 0x1938AA0
	private void <CheckShowGuide>b__75_0() { }

	// RVA: 0x1938C40 Offset: 0x1938C40 VA: 0x1938C40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1938C48 Offset: 0x1938C48 VA: 0x1938C48
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1938C50 Offset: 0x1938C50 VA: 0x1938C50
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1938CAC Offset: 0x1938CAC VA: 0x1938CAC
	public void <>iFixBaseProxy_Reload() { }

	// RVA: 0x1938D00 Offset: 0x1938D00 VA: 0x1938D00
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x1938D08 Offset: 0x1938D08 VA: 0x1938D08
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x1938D10 Offset: 0x1938D10 VA: 0x1938D10
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }

	// RVA: 0x1938D18 Offset: 0x1938D18 VA: 0x1938D18
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1938D20 Offset: 0x1938D20 VA: 0x1938D20
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EighthSignetItemList // TypeDefIndex: 15314
{

	// Fields
	public uint index; // 0x10
	public ulong startTime; // 0x18
	public ulong endTime; // 0x20
	public List<ClientActivityDesc> EighthSignetItemDatas; // 0x28
	public List<ClientActivityDesc> EighthSignetSpecialItemDatas; // 0x30

	// Methods

	// RVA: 0x1934D4C Offset: 0x1934D4C VA: 0x1934D4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SignetTapType // TypeDefIndex: 15315
{

	// Fields
	public int value__; // 0x0
	public const UIActivityEighthSignetContentController.SignetTapType Left = 1;
	public const UIActivityEighthSignetContentController.SignetTapType Big = 2;
	public const UIActivityEighthSignetContentController.SignetTapType Mid = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 15316
{

	// Fields
	public uint subTypeId; // 0x10

	// Methods

	// RVA: 0x1935628 Offset: 0x1935628 VA: 0x1935628
	public void .ctor() { }

	// RVA: 0x1938D28 Offset: 0x1938D28 VA: 0x1938D28
	internal bool <GetCdnUrl>b__0(AdvertDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 15317
{

	// Fields
	public float targetBarValue; // 0x10
	public UIActivityEighthSignetContentController <>4__this; // 0x18
	public float tempBarDuration; // 0x20

	// Methods

	// RVA: 0x19360A0 Offset: 0x19360A0 VA: 0x19360A0
	public void .ctor() { }

	// RVA: 0x1938D4C Offset: 0x1938D4C VA: 0x1938D4C
	internal void <OnShowFirstProgressBar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityEighthSignetItemContentController : UIActivityContentController // TypeDefIndex: 15322
{

	// Fields
	public const uint CDN_SIGNET_LEFT_CONTENT_BG = 20250009;
	public const uint CDN_SIGNET_LEFT_CONTENT_MASK_BG = 20250010;
	public const uint CDN_SIGNET_MID_CONTENT_BG = 20250013;
	public const uint CDN_SIGNET_MID_CONTENT_MASK_BG = 20250014;
	public const uint CDN_SIGNET_RIGHT_CONTENT_BG = 20250011;
	public const uint CDN_SIGNET_RIGHT_CONTENT_MASK_BG = 20250012;
	public const uint CDN_SIGNET_LEFT_CONTENT_COMPLETE_BG = 20250016;
	public const uint CDN_SIGNET_MID_CONTENT_COMPLETE_BG = 20250017;
	public const uint CDN_SIGNET_RIGHT_CONTENT_COMPLETE_BG = 20250018;
	public const uint CDN_SIGNET_CONTENT_TITLE = 20250019;
	private UIActivityEighthSignetItemContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	protected UIActivityEighthSignetItemContentController.State m_State; // 0xC0
	private UIActivityEighthSignetContentController.EighthSignetItemList m_Data; // 0xC8
	private uint m_FirstStartShowKey; // 0xD0
	private List<UIActivityEighthSignetItemController> m_EightSigenItemCtrlList; // 0xD8
	private int m_LoadCdnCount; // 0xE0

	// Methods

	// RVA: 0x1938EC8 Offset: 0x1938EC8 VA: 0x1938EC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1938F6C Offset: 0x1938F6C VA: 0x1938F6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1937F04 Offset: 0x1937F04 VA: 0x1937F04
	public bool GetSightItemFingerItem(ref UIActivityEighthSignetItemController signetItemCtrl) { }

	// RVA: 0x19396C8 Offset: 0x19396C8 VA: 0x19396C8 Slot: 70
	protected virtual void OnShowMaskTips() { }

	// RVA: 0x19397A8 Offset: 0x19397A8 VA: 0x19397A8 Slot: 71
	protected virtual void OnShowOpenAnim() { }

	// RVA: 0x19399D8 Offset: 0x19399D8 VA: 0x19399D8 Slot: 72
	public virtual UIActivityEighthSignetContentController.EighthSignetItemList GetData() { }

	// RVA: 0x1935D58 Offset: 0x1935D58 VA: 0x1935D58
	public UIActivityEighthSignetItemContentController.State GetState() { }

	// RVA: 0x1939A30 Offset: 0x1939A30 VA: 0x1939A30 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1939B48 Offset: 0x1939B48 VA: 0x1939B48 Slot: 65
	public override void Reload() { }

	// RVA: 0x1939D98 Offset: 0x1939D98 VA: 0x1939D98
	protected void UpdateShowData() { }

	// RVA: 0x193A11C Offset: 0x193A11C VA: 0x193A11C
	protected ClientActivityDesc GetEightSpecialItemData(ClientActivityDesc desc) { }

	// RVA: 0x193A330 Offset: 0x193A330 VA: 0x193A330
	private bool CheckActivityPreId(uint sortId, ulong value) { }

	// RVA: 0x1939808 Offset: 0x1939808 VA: 0x1939808
	protected void UpdateState() { }

	// RVA: 0x193991C Offset: 0x193991C VA: 0x193991C
	protected void UpdateViewState() { }

	// RVA: 0x193A3AC Offset: 0x193A3AC VA: 0x193A3AC
	protected void ShowUnOpen() { }

	// RVA: 0x193A804 Offset: 0x193A804 VA: 0x193A804
	protected void ShowOpening() { }

	// RVA: 0x193A598 Offset: 0x193A598 VA: 0x193A598
	protected void ShowCanOpen() { }

	// RVA: 0x193A9F8 Offset: 0x193A9F8 VA: 0x193A9F8
	protected void ShowClosed() { }

	// RVA: 0x193AB1C Offset: 0x193AB1C VA: 0x193AB1C
	protected void UpdateChildDepth(Transform trans, int depth) { }

	// RVA: 0x1939238 Offset: 0x1939238 VA: 0x1939238
	protected void InitCDN() { }

	// RVA: 0x193AC98 Offset: 0x193AC98 VA: 0x193AC98
	protected string GetCdnUrl(uint subTypeId) { }

	// RVA: 0x193AE08 Offset: 0x193AE08 VA: 0x193AE08
	private bool LoadImageFromUrl(UINetworkTexture uINetworkTexture, string strUrl) { }

	// RVA: 0x193AFB0 Offset: 0x193AFB0 VA: 0x193AFB0
	private void OnShareCdnSuccessCallback() { }

	// RVA: 0x1932A48 Offset: 0x1932A48 VA: 0x1932A48 Slot: 73
	public virtual bool NeedShowFirstUIFX() { }

	// RVA: 0x1932AF8 Offset: 0x1932AF8 VA: 0x1932AF8 Slot: 74
	protected virtual uint GetCDNContentBgType() { }

	// RVA: 0x1932BB0 Offset: 0x1932BB0 VA: 0x1932BB0 Slot: 75
	protected virtual uint GetCDNMaskBgType() { }

	// RVA: 0x1932C68 Offset: 0x1932C68 VA: 0x1932C68 Slot: 76
	protected virtual uint GetCDNContentCompleteBgType() { }

	// RVA: 0x193290C Offset: 0x193290C VA: 0x193290C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x193B010 Offset: 0x193B010 VA: 0x193B010
	private void <ShowCanOpen>b__34_0() { }

	// RVA: 0x193B158 Offset: 0x193B158 VA: 0x193B158
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x193B160 Offset: 0x193B160 VA: 0x193B160
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x193B1BC Offset: 0x193B1BC VA: 0x193B1BC
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum State // TypeDefIndex: 15319
{

	// Fields
	public int value__; // 0x0
	public const UIActivityEighthSignetItemContentController.State UnOpen = 0;
	public const UIActivityEighthSignetItemContentController.State CanOpen = 1;
	public const UIActivityEighthSignetItemContentController.State Opening = 2;
	public const UIActivityEighthSignetItemContentController.State Closed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 15320
{

	// Fields
	public uint TapIndex; // 0x10
	public uint ItemIndex; // 0x14
	public ClientActivityDesc EighthSignetDatas; // 0x18
	public ClientActivityDesc EighthSignetSpecialData; // 0x20

	// Methods

	// RVA: 0x193A114 Offset: 0x193A114 VA: 0x193A114
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 15321
{

	// Fields
	public uint subTypeId; // 0x10

	// Methods

	// RVA: 0x193AFA8 Offset: 0x193AFA8 VA: 0x193AFA8
	public void .ctor() { }

	// RVA: 0x193B210 Offset: 0x193B210 VA: 0x193B210
	internal bool <GetCdnUrl>b__0(AdvertDesc e) { }
}

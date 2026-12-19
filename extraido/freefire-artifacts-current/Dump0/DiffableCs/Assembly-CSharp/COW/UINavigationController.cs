// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINavigationController : UIBaseNavigationController // TypeDefIndex: 22784
{

	// Fields
	protected UINavigationTopbarViewData m_TopbarViewData; // 0xD0
	protected bool m_TopbarViewDataShowBeforeScreenShot; // 0xD8
	public static List<Type> m_DontRecordTimeList; // 0x0
	public ulong m_StartShowTime; // 0xE0
	public int m_ShowTime; // 0xE8
	public ulong m_StartPauseTime; // 0xF0
	public int m_PauseTime; // 0xF8
	protected bool isDataInited; // 0xFC
	protected UINavigationController.BGInfo m_bgInfo; // 0x100
	private GameObject m_NewVaultBGVFX; // 0x108
	private GameObject m_SubBgObject; // 0x110
	private GameObject m_bgEffectGo; // 0x118
	private ResourceID m_bgEffectResId; // 0x120

	// Methods

	// RVA: 0x3C587F0 Offset: 0x3C587F0 VA: 0x3C587F0 Slot: 63
	protected virtual void AvatarCameraStateChange(UINavigationData navigationData) { }

	// RVA: 0x3C588C8 Offset: 0x3C588C8 VA: 0x3C588C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C58A34 Offset: 0x3C58A34 VA: 0x3C58A34 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C58A90 Offset: 0x3C58A90 VA: 0x3C58A90
	protected void SetChatBtn(bool status) { }

	// RVA: 0x3C58BC4 Offset: 0x3C58BC4 VA: 0x3C58BC4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3C5A1B4 Offset: 0x3C5A1B4 VA: 0x3C5A1B4 Slot: 64
	protected virtual void OnWaitDataReady() { }

	// RVA: 0x3C5A220 Offset: 0x3C5A220 VA: 0x3C5A220 Slot: 65
	protected virtual void PlayFrontEndBGM() { }

	// RVA: 0x3C5A360 Offset: 0x3C5A360 VA: 0x3C5A360 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3C5A6E0 Offset: 0x3C5A6E0 VA: 0x3C5A6E0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C5A8E0 Offset: 0x3C5A8E0 VA: 0x3C5A8E0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C5AB64 Offset: 0x3C5AB64 VA: 0x3C5AB64 Slot: 66
	protected virtual void OnSendShowTimeEvent(ref string eventLogKey, ref EventLogger.EventPageDetentionTime eventLog) { }

	// RVA: 0x3C5ABD4 Offset: 0x3C5ABD4 VA: 0x3C5ABD4
	private void OnApplicationPauseEvent(bool pause) { }

	// RVA: 0x3C5AD1C Offset: 0x3C5AD1C VA: 0x3C5AD1C
	protected void OnDataReady() { }

	// RVA: 0x3C5ADB8 Offset: 0x3C5ADB8 VA: 0x3C5ADB8 Slot: 67
	protected virtual void OnOnDataReady() { }

	// RVA: 0x3C5AE24 Offset: 0x3C5AE24 VA: 0x3C5AE24
	public UITexture GetBG() { }

	[IDTag(3)]
	// RVA: 0x3C59DE0 Offset: 0x3C59DE0 VA: 0x3C59DE0
	public void SetBG(UINavigationController.BGInfo bgInfo) { }

	// RVA: 0x3C5B03C Offset: 0x3C5B03C VA: 0x3C5B03C
	public void SetMallMiddleBG(int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true) { }

	[IDTag(2)]
	// RVA: 0x3C5B140 Offset: 0x3C5B140 VA: 0x3C5B140 Slot: 68
	public virtual void SetBG(ResourceID bgRes, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true) { }

	[IDTag(0)]
	// RVA: 0x3C5B350 Offset: 0x3C5B350 VA: 0x3C5B350 Slot: 69
	public virtual void SetBG(string url, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true, uint endTime = 520093696) { }

	[IDTag(1)]
	// RVA: 0x3C5B4E0 Offset: 0x3C5B4E0 VA: 0x3C5B4E0
	public void SetBG(AdType adType, uint subType = 0, int width = 0, int height = 0, bool isFliphHorizontally = false, bool needResetLocalScale = true) { }

	// RVA: 0x3C5AF28 Offset: 0x3C5AF28 VA: 0x3C5AF28
	public void SetBGActive(bool active) { }

	// RVA: 0x3C5B7CC Offset: 0x3C5B7CC VA: 0x3C5B7CC
	public void ClearBGUrl() { }

	[IDTag(0)]
	// RVA: 0x3C5B860 Offset: 0x3C5B860 VA: 0x3C5B860
	public void ShowBgEffect(ResourceID resID, Vector3 offset, Vector3 scale, string targetLayer) { }

	[IDTag(1)]
	// RVA: 0x3C5BD24 Offset: 0x3C5BD24 VA: 0x3C5BD24
	public void ShowBgEffect() { }

	// RVA: 0x3C5BE00 Offset: 0x3C5BE00 VA: 0x3C5BE00
	public void HideBgEffect() { }

	// RVA: 0x3C5A07C Offset: 0x3C5A07C VA: 0x3C5A07C
	public void DestroyBgEffect() { }

	// RVA: 0x3C59F90 Offset: 0x3C59F90 VA: 0x3C59F90
	public void SetNewVaultBGVFXActive(bool active) { }

	// RVA: 0x3C5A954 Offset: 0x3C5A954 VA: 0x3C5A954
	public void DestroyNewVaultBGVFX() { }

	// RVA: 0x3C5BED4 Offset: 0x3C5BED4 VA: 0x3C5BED4
	public Transform GetNewVaultBGVFXTransform() { }

	// RVA: 0x3C5BFB0 Offset: 0x3C5BFB0 VA: 0x3C5BFB0
	public void SetNewVaultBGVFX(ResourceID resID, Vector2 offset, Vector2 scale) { }

	// RVA: 0x3C5969C Offset: 0x3C5969C VA: 0x3C5969C
	public void SetSubBGActive(bool active) { }

	// RVA: 0x3C5C2B8 Offset: 0x3C5C2B8 VA: 0x3C5C2B8
	public UINetworkTexture GetSubGameNetWorkTextureInfo(Vector2 offset, Vector2 scale, int left = 0, int right = 0, int top = 0, int bottom = 0) { }

	// RVA: 0x3C5AA5C Offset: 0x3C5AA5C VA: 0x3C5AA5C
	public void DestroySubBg() { }

	// RVA: 0x3C5C670 Offset: 0x3C5C670 VA: 0x3C5C670 Slot: 70
	protected virtual bool NeedRecoverSubBgActivOnNavigationShowed() { }

	// RVA: 0x3C5C6C4 Offset: 0x3C5C6C4 VA: 0x3C5C6C4
	public void SetSubBG(string url, Vector2 offset, Vector2 scale, int left = 0, int right = 0, int top = 0, int bottom = 0, uint endTime = 520094212) { }

	// RVA: 0x3C5CAD8 Offset: 0x3C5CAD8 VA: 0x3C5CAD8
	public void SetSubBGWithCamera(string url, Vector3 UIRootItemPos, Vector2 scale) { }

	// RVA: 0x3C5CF1C Offset: 0x3C5CF1C VA: 0x3C5CF1C Slot: 71
	protected virtual bool NeedWaitDataReady() { }

	// RVA: 0x3C5CF70 Offset: 0x3C5CF70 VA: 0x3C5CF70 Slot: 72
	public virtual EFrontendBGMType GetBGMType() { }

	// RVA: 0x3C5CFC8 Offset: 0x3C5CFC8 VA: 0x3C5CFC8 Slot: 73
	public virtual List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3C5D020 Offset: 0x3C5D020 VA: 0x3C5D020 Slot: 74
	public virtual bool OverwriteBackButtonLogic() { }

	// RVA: 0x3C5D074 Offset: 0x3C5D074 VA: 0x3C5D074
	public void OnBackButtonClick() { }

	// RVA: 0x3C5D154 Offset: 0x3C5D154 VA: 0x3C5D154 Slot: 75
	public virtual bool IgnoreEsc() { }

	// RVA: 0x3C5D1B0 Offset: 0x3C5D1B0 VA: 0x3C5D1B0 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3C5D2C4 Offset: 0x3C5D2C4 VA: 0x3C5D2C4
	protected void HideAllNavigation() { }

	// RVA: 0x3C5D3D8 Offset: 0x3C5D3D8 VA: 0x3C5D3D8
	protected void ShowAllNavigation() { }

	// RVA: 0x3C5D50C Offset: 0x3C5D50C VA: 0x3C5D50C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3C5D570 Offset: 0x3C5D570 VA: 0x3C5D570 Slot: 76
	protected virtual void OnHelpButtonClick() { }

	// RVA: 0x3C5D5C4 Offset: 0x3C5D5C4 VA: 0x3C5D5C4
	public void NaviPageReposition() { }

	// RVA: 0x3C5D640 Offset: 0x3C5D640 VA: 0x3C5D640
	public void .ctor() { }

	// RVA: 0x3C5D8FC Offset: 0x3C5D8FC VA: 0x3C5D8FC
	private static void .cctor() { }

	// RVA: 0x3C5DB8C Offset: 0x3C5DB8C VA: 0x3C5DB8C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C5DB94 Offset: 0x3C5DB94 VA: 0x3C5DB94
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3C5DB9C Offset: 0x3C5DB9C VA: 0x3C5DB9C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3C5DBA4 Offset: 0x3C5DBA4 VA: 0x3C5DBA4
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3C5DBAC Offset: 0x3C5DBAC VA: 0x3C5DBAC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3C5DBB4 Offset: 0x3C5DBB4 VA: 0x3C5DBB4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C5DBBC Offset: 0x3C5DBBC VA: 0x3C5DBBC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BGInfo // TypeDefIndex: 22783
{

	// Fields
	public ResourceID bgResID; // 0x10
	public string bgURL; // 0x18
	public bool isFliphHorizontally; // 0x20
	public bool needResetLocalScale; // 0x21

	// Methods

	// RVA: 0x3C5D880 Offset: 0x3C5D880 VA: 0x3C5D880
	public void .ctor() { }
}

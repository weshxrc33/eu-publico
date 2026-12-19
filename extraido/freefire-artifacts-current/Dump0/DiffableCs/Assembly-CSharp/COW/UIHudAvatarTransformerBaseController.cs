// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudAvatarTransformerBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 24445
{

	// Fields
	protected UIHudAvatarTransformerBaseView m_BaseView; // 0xB0
	protected TransformData m_transformData; // 0xB8
	private ResourceID m_CurPlayingResID; // 0xC0
	protected CSSharedItemData m_ItemData; // 0xC8
	private bool m_IsTransformBtnEventRegistered; // 0xD0
	private UINewDownloadInfoController m_DownloaderCtrl; // 0xD8

	// Methods

	// RVA: 0x43B8978 Offset: 0x43B8978 VA: 0x43B8978 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x43B91EC Offset: 0x43B91EC VA: 0x43B91EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x43B9250 Offset: 0x43B9250 VA: 0x43B9250
	public void Init(uint transformerId) { }

	// RVA: 0x43B9588 Offset: 0x43B9588 VA: 0x43B9588
	public void InitForSocialLobby(uint transformerId) { }

	// RVA: 0x43B92C0 Offset: 0x43B92C0 VA: 0x43B92C0
	private void InitInternal(uint transformerId, bool needShowTutorial) { }

	// RVA: 0x43B96A4 Offset: 0x43B96A4 VA: 0x43B96A4
	private void OnEnable() { }

	// RVA: 0x43B95F8 Offset: 0x43B95F8 VA: 0x43B95F8
	protected void RefreshView() { }

	// RVA: 0x43B8C78 Offset: 0x43B8C78 VA: 0x43B8C78 Slot: 58
	protected virtual void RefreshTransformerSprite() { }

	// RVA: 0x43B9704 Offset: 0x43B9704 VA: 0x43B9704 Slot: 59
	protected virtual void RefreshTransformerVFX() { }

	// RVA: 0x43B9884 Offset: 0x43B9884 VA: 0x43B9884 Slot: 60
	protected virtual void UpdateDownloadStatus() { }

	// RVA: 0x43BA008 Offset: 0x43BA008 VA: 0x43BA008
	private void OnTryTransform() { }

	// RVA: 0x43BA5C0 Offset: 0x43BA5C0 VA: 0x43BA5C0
	public void TryTransformByHotkey() { }

	// RVA: 0x43B9188 Offset: 0x43B9188 VA: 0x43B9188 Slot: 61
	protected virtual EAvatarModelIngameType GetTargetTransformType(EAvatarModelIngameType curAvatarModelType) { }

	// RVA: 0x43BA3C8 Offset: 0x43BA3C8 VA: 0x43BA3C8
	private void OnBtnTransform(EAvatarModelIngameType targetTransformType) { }

	// RVA: 0x43BA620 Offset: 0x43BA620 VA: 0x43BA620
	private bool ValidateTransformConditions(EAvatarModelIngameType targetTransformType) { }

	// RVA: 0x43BAE24 Offset: 0x43BAE24 VA: 0x43BAE24
	private bool TryShowSocialLobbyDownloadPopup() { }

	// RVA: 0x43B9C4C Offset: 0x43B9C4C VA: 0x43B9C4C
	private List<ResourceID> GetNeedDownloadRes() { }

	// RVA: 0x43B9D98 Offset: 0x43B9D98 VA: 0x43B9D98
	private void OpenOrRefreshDownloader(List<ResourceID> needDownloadRes) { }

	// RVA: 0x43B9A64 Offset: 0x43B9A64 VA: 0x43B9A64
	private void RefreshDownloadSprite(bool showDownloadIcon) { }

	// RVA: 0x43B9B64 Offset: 0x43B9B64 VA: 0x43B9B64
	private void CloseDownloader() { }

	// RVA: 0x43BB204 Offset: 0x43BB204 VA: 0x43BB204 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x43BB36C Offset: 0x43BB36C VA: 0x43BB36C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x43BA7AC Offset: 0x43BA7AC VA: 0x43BA7AC
	private UIHudAvatarTransformerBaseController.TransformConfig GetTransformConfig(EAvatarModelIngameType targetTransformType, EAvatarModelIngameType curTransformType) { }

	// RVA: 0x43BAACC Offset: 0x43BAACC VA: 0x43BAACC
	private void ExecuteTransform(Player localPlayer, UIHudAvatarTransformerBaseController.TransformConfig config) { }

	// RVA: 0x43BA23C Offset: 0x43BA23C VA: 0x43BA23C
	private bool IsPlayingTransformAnim() { }

	// RVA: 0x43BB0B0 Offset: 0x43BB0B0 VA: 0x43BB0B0
	private bool isCanChange() { }

	// RVA: 0x43B9094 Offset: 0x43B9094 VA: 0x43B9094
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x43BB408 Offset: 0x43BB408 VA: 0x43BB408
	private void <OpenOrRefreshDownloader>b__24_0() { }

	// RVA: 0x43BB40C Offset: 0x43BB40C VA: 0x43BB40C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x43BB414 Offset: 0x43BB414 VA: 0x43BB414
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TransformConfig // TypeDefIndex: 24443
{

	// Fields
	public ResourceID BeforeAnimationId; // 0x10
	public ResourceID AfterAnimationId; // 0x14
	public ResourceID SoundEffectId; // 0x18
	public EAvatarTransform BeforeStep; // 0x1C
	public EAvatarTransform AfterStep; // 0x20
	public EAvatarModelIngameType TargetModelType; // 0x24

	// Methods

	// RVA: 0x43BB3F8 Offset: 0x43BB3F8 VA: 0x43BB3F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 24444
{

	// Fields
	public UIHudAvatarTransformerBaseController <>4__this; // 0x10
	public UIHudAvatarTransformerBaseController.TransformConfig config; // 0x18
	public Player localPlayer; // 0x20
	public ConditionAction.ActionHandler <>9__1; // 0x28

	// Methods

	// RVA: 0x43BB400 Offset: 0x43BB400 VA: 0x43BB400
	public void .ctor() { }

	// RVA: 0x43BB41C Offset: 0x43BB41C VA: 0x43BB41C
	internal void <ExecuteTransform>b__0() { }

	// RVA: 0x43BB57C Offset: 0x43BB57C VA: 0x43BB57C
	internal bool <ExecuteTransform>b__1() { }
}

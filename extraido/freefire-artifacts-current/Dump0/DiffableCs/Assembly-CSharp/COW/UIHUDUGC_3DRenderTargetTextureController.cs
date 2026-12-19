// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UIHUDUGC_3DRenderTargetTextureController : UIHUDUGC_TextureController // TypeDefIndex: 19552
{

	// Fields
	private static readonly Regex PrefabIDPattern; // 0x0
	private UGCHud3DRenderTargetTextureRepItem m_RenderCmpt; // 0xD0
	private UGCHud3DRenderTargetTexture m_Display; // 0xD8
	private UGCHud3DRenderTargetTextureContainer m_Container; // 0xE0
	private UGCHud3DRenderTargetTextureManager m_Manager; // 0xE8
	private UGCHud3DRenderTargetTextureManager.Reservation m_Reservation; // 0xF0
	private UGCRuntime m_Runtime; // 0xF8
	private UGCGameObjectManager m_GameObjects; // 0x100
	private UIHUDUGC_3DRenderTargetTextureController.Content m_Content; // 0x108
	private UIHUDUGC_3DRenderTargetTextureController.Content m_PendingContent; // 0x110
	private Coroutine m_PrefabRetry; // 0x118
	private string m_ResourceID; // 0x120
	private uint m_LoadGeneration; // 0x128
	private Vector2 m_InitialResolution; // 0x12C
	private bool m_HasSyncedResolution; // 0x134
	private bool m_Stopped; // 0x135
	private static readonly List<UGCLevelObjectCustom> s_AvatarScratch; // 0x8

	// Properties
	protected override bool UsesTextureResource { get; }

	// Methods

	// RVA: 0x2C27BF8 Offset: 0x2C27BF8 VA: 0x2C27BF8 Slot: 34
	protected override bool get_UsesTextureResource() { }

	// RVA: 0x2C27C54 Offset: 0x2C27C54 VA: 0x2C27C54 Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2C280F4 Offset: 0x2C280F4 VA: 0x2C280F4
	private bool EnsureContainer() { }

	// RVA: 0x2C28880 Offset: 0x2C28880 VA: 0x2C28880 Slot: 33
	public override void DynamicCreateWidget(Transform parent) { }

	// RVA: 0x2C28C44 Offset: 0x2C28C44 VA: 0x2C28C44 Slot: 30
	public override void BindWidget(UGCHudWidget widget) { }

	// RVA: 0x2C28FFC Offset: 0x2C28FFC VA: 0x2C28FFC Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2C2915C Offset: 0x2C2915C VA: 0x2C2915C
	private void OnScaleChanged(Vector3 value) { }

	// RVA: 0x2C29278 Offset: 0x2C29278 VA: 0x2C29278
	private void OnRotationChanged(Vector3 value) { }

	// RVA: 0x2C29394 Offset: 0x2C29394 VA: 0x2C29394
	private void OnPositionChanged(Vector3 value) { }

	// RVA: 0x2C294B0 Offset: 0x2C294B0 VA: 0x2C294B0
	private void OnRealtimeChanged(bool value) { }

	// RVA: 0x2C27FD8 Offset: 0x2C27FD8 VA: 0x2C27FD8
	private void OnResolutionChanged(Vector2 value) { }

	// RVA: 0x2C28458 Offset: 0x2C28458 VA: 0x2C28458
	private bool IsCurrent(uint generation) { }

	// RVA: 0x2C295A4 Offset: 0x2C295A4 VA: 0x2C295A4
	private void OnResourceChanged(string resourceID) { }

	// RVA: 0x2C2A08C Offset: 0x2C2A08C VA: 0x2C2A08C
	private void LoadPrefabEntity(string resourceID, uint generation) { }

	[IteratorStateMachine]
	// RVA: 0x2C2A704 Offset: 0x2C2A704 VA: 0x2C2A704
	private IEnumerator RetryPrefabNextFrame(string resourceID, uint generation) { }

	// RVA: 0x2C2A8F0 Offset: 0x2C2A8F0 VA: 0x2C2A8F0
	private void TryCommitPrefab(UIHUDUGC_3DRenderTargetTextureController.Content content, uint generation) { }

	// RVA: 0x2C2ADCC Offset: 0x2C2ADCC VA: 0x2C2ADCC
	private void OnResourceLoaded(uint generation, string resourceID, bool success, UGCGameObject resource) { }

	// RVA: 0x2C2B1FC Offset: 0x2C2B1FC VA: 0x2C2B1FC
	private void OnResourceReloaded(UGCResource resource) { }

	// RVA: 0x2C2B60C Offset: 0x2C2B60C VA: 0x2C2B60C
	private void PrepareInstance(GameObject instance) { }

	// RVA: 0x2C2AB04 Offset: 0x2C2AB04 VA: 0x2C2AB04
	private void CommitContent(UIHUDUGC_3DRenderTargetTextureController.Content content, uint generation) { }

	// RVA: 0x2C2BEE0 Offset: 0x2C2BEE0 VA: 0x2C2BEE0
	private void RegisterEffectChanges(UIHUDUGC_3DRenderTargetTextureController.Content content, string entityID, IUGCModuleTransform transformModule) { }

	// RVA: 0x2C2C264 Offset: 0x2C2C264 VA: 0x2C2C264
	private void OnEffectTypeChanged(string value) { }

	// RVA: 0x2C2BA1C Offset: 0x2C2BA1C VA: 0x2C2BA1C
	private void SubscribeAvatarChanges(UIHUDUGC_3DRenderTargetTextureController.Content content) { }

	// RVA: 0x2C2B824 Offset: 0x2C2B824 VA: 0x2C2B824
	private void UnsubscribeAvatarChanges(UIHUDUGC_3DRenderTargetTextureController.Content content) { }

	// RVA: 0x2C2C354 Offset: 0x2C2C354 VA: 0x2C2C354
	private void OnContentVisualChanged() { }

	// RVA: 0x2C29E8C Offset: 0x2C29E8C VA: 0x2C29E8C
	private void SetCreatedEntity(UGCLogicEntity entity) { }

	// RVA: 0x2C2BD84 Offset: 0x2C2BD84 VA: 0x2C2BD84
	private static void DestroyInstance(GameObject instance) { }

	// RVA: 0x2C29AEC Offset: 0x2C29AEC VA: 0x2C29AEC
	private void ReleaseContent(UIHUDUGC_3DRenderTargetTextureController.Content content) { }

	// RVA: 0x2C299E0 Offset: 0x2C299E0 VA: 0x2C299E0
	private void CancelPendingContent() { }

	// RVA: 0x2C285A8 Offset: 0x2C285A8 VA: 0x2C285A8
	private void StopRendering() { }

	// RVA: 0x2C2C6BC Offset: 0x2C2C6BC VA: 0x2C2C6BC Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2C2A650 Offset: 0x2C2A650 VA: 0x2C2A650
	private void ResourceLoadFailed(uint generation, string message, Exception exception) { }

	// RVA: 0x2C28AA4 Offset: 0x2C28AA4 VA: 0x2C28AA4
	private void Log(string message, Exception exception) { }

	// RVA: 0x2C2C888 Offset: 0x2C2C888 VA: 0x2C2C888
	public void .ctor() { }

	// RVA: 0x2C2C890 Offset: 0x2C2C890 VA: 0x2C2C890
	private static void .cctor() { }

	// RVA: 0x2C2C980 Offset: 0x2C2C980 VA: 0x2C2C980
	public bool <>iFixBaseProxy_get_UsesTextureResource() { }

	// RVA: 0x2C2C988 Offset: 0x2C2C988 VA: 0x2C2C988
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2C2C990 Offset: 0x2C2C990 VA: 0x2C2C990
	public void <>iFixBaseProxy_DynamicCreateWidget(Transform P0) { }

	// RVA: 0x2C2C998 Offset: 0x2C2C998 VA: 0x2C2C998
	public void <>iFixBaseProxy_BindWidget(UGCHudWidget P0) { }

	// RVA: 0x2C2C9A0 Offset: 0x2C2C9A0 VA: 0x2C2C9A0
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }

	// RVA: 0x2C2C9A8 Offset: 0x2C2C9A8 VA: 0x2C2C9A8
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Content // TypeDefIndex: 19548
{

	// Fields
	public string ResourceID; // 0x10
	public UGCGameObject Resource; // 0x18
	public GameObject Instance; // 0x20
	public int OriginalLayer; // 0x28
	public string EntityID; // 0x30
	public UGCLogicEntity Entity; // 0x38
	public Action<GameObject> OnAdded; // 0x40
	public Action<GameObject> OnRemoved; // 0x48
	public readonly List<UGCEffectEntityRepItem> Effects; // 0x50
	public readonly List<UGCLevelObjectCustom> AvatarObjects; // 0x58
	public bool ResourceSubscribed; // 0x60
	public bool Released; // 0x61

	// Methods

	// RVA: 0x2C2A7E4 Offset: 0x2C2A7E4 VA: 0x2C2A7E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 19549
{

	// Fields
	public UIHUDUGC_3DRenderTargetTextureController <>4__this; // 0x10
	public uint generation; // 0x18
	public string resourceID; // 0x20

	// Methods

	// RVA: 0x2C299D8 Offset: 0x2C299D8 VA: 0x2C299D8
	public void .ctor() { }

	// RVA: 0x2C2C9B0 Offset: 0x2C2C9B0 VA: 0x2C2C9B0
	internal void <OnResourceChanged>b__0(bool success, UGCGameObject resource) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 19550
{

	// Fields
	public UIHUDUGC_3DRenderTargetTextureController.Content content; // 0x10
	public UIHUDUGC_3DRenderTargetTextureController <>4__this; // 0x18
	public uint generation; // 0x20

	// Methods

	// RVA: 0x2C2A6FC Offset: 0x2C2A6FC VA: 0x2C2A6FC
	public void .ctor() { }

	// RVA: 0x2C2C9DC Offset: 0x2C2C9DC VA: 0x2C2C9DC
	internal void <LoadPrefabEntity>b__0(GameObject obj) { }

	// RVA: 0x2C2CC3C Offset: 0x2C2CC3C VA: 0x2C2CC3C
	internal void <LoadPrefabEntity>b__1(GameObject obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RetryPrefabNextFrame>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19551
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGC_3DRenderTargetTextureController <>4__this; // 0x20
	public uint generation; // 0x28
	public string resourceID; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2C2A8C4 Offset: 0x2C2A8C4 VA: 0x2C2A8C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2C2CD70 Offset: 0x2C2CD70 VA: 0x2C2CD70 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2C2CD74 Offset: 0x2C2CD74 VA: 0x2C2CD74 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2C2CEEC Offset: 0x2C2CEEC VA: 0x2C2CEEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2C2CEF4 Offset: 0x2C2CEF4 VA: 0x2C2CEF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2C2CF34 Offset: 0x2C2CF34 VA: 0x2C2CF34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

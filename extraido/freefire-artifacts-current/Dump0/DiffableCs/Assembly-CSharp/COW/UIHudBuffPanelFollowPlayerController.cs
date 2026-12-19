// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBuffPanelFollowPlayerController : UIHudNameBaseController // TypeDefIndex: 21193
{

	// Fields
	private const int CommonDisplaySlotCount = 3;
	private const float HeadUIFollowOffset = 0.4;
	private const float BuffReferenceDistance = 2.45;
	private const float BuffReferenceFieldOfView = 60;
	private const float BuffMinDisplayScale = 0.1;
	private UIHudBuffPanelFollowPlayerView m_View; // 0x108
	private HMGPJFPFGNN m_PlayerID; // 0x110
	private Player m_Player; // 0x128
	private bool m_IsAskingClose; // 0x130
	private bool m_HasScaleLog; // 0x131
	private float m_LastScaleLogTime; // 0x134
	private float m_LastLoggedScale; // 0x138
	private float m_LastLoggedDepth; // 0x13C
	private float m_LastLoggedProjectionY; // 0x140
	private float m_LastLoggedBodyMul; // 0x144
	private float m_LastLoggedHeadMul; // 0x148
	private Vector3 m_CachedTargetPosition; // 0x14C
	private int m_CachedTargetFrame; // 0x158
	private uint m_BindingVersion; // 0x15C
	private Func<bool> m_CanShowAdminAbuseUIFX; // 0x160
	private bool m_ReuseProjection; // 0x168
	private bool m_HasProjection; // 0x169
	private float m_ProjectionScale; // 0x16C
	private bool m_ProjectionVisible; // 0x170
	private bool m_LastLoggedScaleVisible; // 0x171
	private int m_LastLoggedScaleCamera; // 0x174
	private readonly UIHudBuffPanelFollowPlayerController.EffectSlotWithLifeCycle m_SpecialSlot; // 0x178
	private readonly UIHudBuffPanelFollowPlayerController.EffectSlotWithLifeCycle[] m_CommonSlots; // 0x180
	private readonly Dictionary<uint, float> m_NextAllowedShowTime; // 0x188

	// Methods

	// RVA: 0x344A500 Offset: 0x344A500 VA: 0x344A500
	public static ResourceID GetResourceID() { }

	// RVA: 0x344A5B4 Offset: 0x344A5B4 VA: 0x344A5B4 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x344A610 Offset: 0x344A610 VA: 0x344A610 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x344A914 Offset: 0x344A914 VA: 0x344A914 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x344ACDC Offset: 0x344ACDC VA: 0x344ACDC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x344A7F4 Offset: 0x344A7F4 VA: 0x344A7F4
	private void BindSlots() { }

	// RVA: 0x344AFFC Offset: 0x344AFFC VA: 0x344AFFC
	private void AskClose() { }

	// RVA: 0x344B0D4 Offset: 0x344B0D4 VA: 0x344B0D4 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x344B2BC Offset: 0x344B2BC VA: 0x344B2BC Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x344B3C0 Offset: 0x344B3C0 VA: 0x344B3C0
	private void Update() { }

	// RVA: 0x344B478 Offset: 0x344B478 VA: 0x344B478
	private void UpdateEffects() { }

	// RVA: 0x344BEC8 Offset: 0x344BEC8 VA: 0x344BEC8 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x344C43C Offset: 0x344C43C VA: 0x344C43C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x344C4AC Offset: 0x344C4AC VA: 0x344C4AC Slot: 35
	protected override void OnVisibilityByPosChanged(bool visibility) { }

	// RVA: 0x344C538 Offset: 0x344C538 VA: 0x344C538 Slot: 16
	protected override void OnSuspend() { }

	// RVA: 0x344C5A8 Offset: 0x344C5A8 VA: 0x344C5A8
	private void OnDisable() { }

	// RVA: 0x344C60C Offset: 0x344C60C VA: 0x344C60C
	private bool CanShowAdminAbuseUIFX() { }

	// RVA: 0x344C748 Offset: 0x344C748 VA: 0x344C748
	private void RefreshAdminAbuseProjection() { }

	// RVA: 0x344BFA0 Offset: 0x344BFA0 VA: 0x344BFA0
	private void ClearAdminAbuseEffects(bool force) { }

	// RVA: 0x344CD14 Offset: 0x344CD14 VA: 0x344CD14
	public bool BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x344CF10 Offset: 0x344CF10 VA: 0x344CF10
	public void UnbindPlayer() { }

	// RVA: 0x344AA10 Offset: 0x344AA10 VA: 0x344AA10
	private void ResetForReuse() { }

	// RVA: 0x344B1E8 Offset: 0x344B1E8 VA: 0x344B1E8
	private bool IsBindPlayerInvalid() { }

	// RVA: 0x344D374 Offset: 0x344D374 VA: 0x344D374
	public void ShowUIFXFollowPlayer(EKCBOCOCOPC displayType) { }

	[IDTag(2)]
	// RVA: 0x344DF54 Offset: 0x344DF54 VA: 0x344DF54
	public void ShowCustomUIFXFollowPlayer(ResourceID resourceID, float lifeTime, ResourceID buffIconResID) { }

	[IDTag(1)]
	// RVA: 0x344E084 Offset: 0x344E084 VA: 0x344E084
	public void ShowCustomUIFXFollowPlayer(ResourceID resourceID, float lifeTime, ResourceID buffIconResID, string buffValueText) { }

	// RVA: 0x344EB40 Offset: 0x344EB40 VA: 0x344EB40
	public UIHudBuffPanelFollowPlayerController.AdminAbuseUIFXRequest RequestAdminAbuseUIFXFollowPlayer(ResourceID resourceID, float lifeTime, ResourceID buffIconResID, string buffValueText = "", bool qualifyThunderboltOnly = false, float thunderboltEndTime = 0) { }

	[IDTag(0)]
	// RVA: 0x344E12C Offset: 0x344E12C VA: 0x344E12C
	private void ShowCustomUIFXFollowPlayer(ResourceID resourceID, float lifeTime, ResourceID buffIconResID, string buffValueText, UIHudBuffPanelFollowPlayerController.AdminAbuseUIFXRequest request, bool qualifyThunderboltOnly = false) { }

	[IDTag(1)]
	// RVA: 0x344FEE4 Offset: 0x344FEE4 VA: 0x344FEE4
	private void AlignBuffIconToFollowAnchor(UIHudBuffPanelFollowPlayerController.EffectSlotWithLifeCycle slot) { }

	// RVA: 0x344C904 Offset: 0x344C904 VA: 0x344C904
	private float CalculateBuffDisplayScale() { }

	// RVA: 0x3450188 Offset: 0x3450188 VA: 0x3450188
	private void LogBuffDisplayScale(Camera camera, float depth, float projectionY, float scale, string reason) { }

	[IDTag(0)]
	// RVA: 0x344FF50 Offset: 0x344FF50 VA: 0x344FF50
	private void AlignBuffIconToFollowAnchor(UIHudBuffPanelFollowPlayerController.EffectSlotWithLifeCycle slot, float scale) { }

	// RVA: 0x344C308 Offset: 0x344C308 VA: 0x344C308
	private void AlignAdminAbuseBuffIcons() { }

	// RVA: 0x344F2DC Offset: 0x344F2DC VA: 0x344F2DC
	private bool IsAdminAbuseBuffUIFX(ResourceID resourceID) { }

	// RVA: 0x344EF68 Offset: 0x344EF68 VA: 0x344EF68
	private void LogAdminAbuseUIFX(string stage, ResourceID resourceID, string detail) { }

	// RVA: 0x344CF84 Offset: 0x344CF84 VA: 0x344CF84
	private void LogAdminAbuseHUD(string stage, string detail) { }

	// RVA: 0x344D83C Offset: 0x344D83C VA: 0x344D83C
	private bool IsSameTypeStillShowing(EKCBOCOCOPC displayType) { }

	// RVA: 0x344DE34 Offset: 0x344DE34 VA: 0x344DE34
	private void PlaySFX(EKCBOCOCOPC displayType) { }

	// RVA: 0x3451218 Offset: 0x3451218 VA: 0x3451218
	public void ClearDisplayType(EKCBOCOCOPC displayType) { }

	// RVA: 0x344D220 Offset: 0x344D220 VA: 0x344D220
	private void HideAllDisplayEffects() { }

	// RVA: 0x344B8E4 Offset: 0x344B8E4 VA: 0x344B8E4
	private void HideSpecialSlot() { }

	// RVA: 0x34513D4 Offset: 0x34513D4 VA: 0x34513D4
	private void HideCommonSlots() { }

	// RVA: 0x344F4BC Offset: 0x344F4BC VA: 0x344F4BC
	private int FindCommonSlotToShow() { }

	// RVA: 0x344DC88 Offset: 0x344DC88 VA: 0x344DC88
	private void MoveCommonSlotToLastChild(int slotIndex) { }

	// RVA: 0x344D2B8 Offset: 0x344D2B8 VA: 0x344D2B8
	private void ResetSlotChildIdx() { }

	// RVA: 0x344BB44 Offset: 0x344BB44 VA: 0x344BB44
	private void ClearCommonDisplaySlot(int slotIndex) { }

	// RVA: 0x344D970 Offset: 0x344D970 VA: 0x344D970
	private UIHudBuffPanelFollowPlayerController.EffectSlotWithLifeCycle FindSlot(EKCBOCOCOPC displayType, out int commonSlotIndex) { }

	// RVA: 0x344B5F0 Offset: 0x344B5F0 VA: 0x344B5F0
	private bool HasActiveDisplayType() { }

	// RVA: 0x344BDCC Offset: 0x344BDCC VA: 0x344BDCC
	private void RepositionCommonGrid() { }

	// RVA: 0x3451AF4 Offset: 0x3451AF4 VA: 0x3451AF4
	private bool IsArmorBreakDisplayType(EKCBOCOCOPC displayType) { }

	// RVA: 0x344D5F4 Offset: 0x344D5F4 VA: 0x344D5F4
	private ResourceID GetUIFXFollowPlayerResourceID(EKCBOCOCOPC displayType) { }

	// RVA: 0x344D7CC Offset: 0x344D7CC VA: 0x344D7CC
	private float GetUIFXFollowPlayerLifeTime(EKCBOCOCOPC displayType) { }

	// RVA: 0x344DBBC Offset: 0x344DBBC VA: 0x344DBBC
	private float GetUIFXFollowPlayerCooldown(EKCBOCOCOPC displayType) { }

	// RVA: 0x3451B5C Offset: 0x3451B5C VA: 0x3451B5C
	public void .ctor() { }

	// RVA: 0x3451E8C Offset: 0x3451E8C VA: 0x3451E8C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3451E94 Offset: 0x3451E94 VA: 0x3451E94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3451E9C Offset: 0x3451E9C VA: 0x3451E9C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3451EA4 Offset: 0x3451EA4 VA: 0x3451EA4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3451EAC Offset: 0x3451EAC VA: 0x3451EAC
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x3451EB4 Offset: 0x3451EB4 VA: 0x3451EB4
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x3451EBC Offset: 0x3451EBC VA: 0x3451EBC
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x3451EC4 Offset: 0x3451EC4 VA: 0x3451EC4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3451ECC Offset: 0x3451ECC VA: 0x3451ECC
	public void <>iFixBaseProxy_OnVisibilityByPosChanged(bool P0) { }

	// RVA: 0x3451ED4 Offset: 0x3451ED4 VA: 0x3451ED4
	public void <>iFixBaseProxy_OnSuspend() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AdminAbuseUIFXRequest // TypeDefIndex: 21190
{

	// Fields
	private readonly UIHudBuffPanelFollowPlayerController m_Owner; // 0x10
	private readonly Player m_Player; // 0x18
	private readonly HGLGCJPLLHH m_Match; // 0x20
	private readonly Transform m_UIParent; // 0x28
	private readonly UIInGameScene m_Scene; // 0x30
	private readonly UIPanel m_ThunderPanel; // 0x38
	private readonly float m_ThunderEndTime; // 0x40
	private Camera m_ThunderGameCamera; // 0x48
	private FollowCamera m_ThunderFollowCamera; // 0x50
	private UIPanel m_Panel; // 0x58
	private readonly uint m_BindingVersion; // 0x60
	private bool m_Accepted; // 0x64
	private bool m_Rejected; // 0x65
	private bool m_ThunderboltRejected; // 0x66
	public readonly float StartTime; // 0x68
	public readonly float EndTime; // 0x6C
	public readonly Func<bool> Validator; // 0x70
	public readonly Func<bool> ThunderboltValidator; // 0x78

	// Properties
	public float RemainingLifetime { get; }

	// Methods

	// RVA: 0x3451EDC Offset: 0x3451EDC VA: 0x3451EDC
	public float get_RemainingLifetime() { }

	// RVA: 0x344EC50 Offset: 0x344EC50 VA: 0x344EC50
	internal void .ctor(UIHudBuffPanelFollowPlayerController owner, float lifetime, float thunderEndTime) { }

	// RVA: 0x344FAF4 Offset: 0x344FAF4 VA: 0x344FAF4
	internal void Accept() { }

	// RVA: 0x344F9DC Offset: 0x344F9DC VA: 0x344F9DC
	internal void SetPanel(UIPanel panel) { }

	// RVA: 0x344FA9C Offset: 0x344FA9C VA: 0x344FA9C
	internal void AllowOcclusionExemptThunderbolt() { }

	// RVA: 0x344EEFC Offset: 0x344EEFC VA: 0x344EEFC
	internal void Reject(bool occluded) { }

	// RVA: 0x3451F58 Offset: 0x3451F58 VA: 0x3451F58
	internal void End(bool expired) { }

	// RVA: 0x3451FC4 Offset: 0x3451FC4 VA: 0x3451FC4
	public bool IsValid() { }

	// RVA: 0x34521C4 Offset: 0x34521C4 VA: 0x34521C4
	public bool CanShowThunderbolt() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EffectSlotWithLifeCycle // TypeDefIndex: 21192
{

	// Fields
	public VFXCreateHelper Helper; // 0x10
	public UISprite BuffIcon; // 0x18
	public UILabel BuffValue; // 0x20
	private int m_OriginChildIdx; // 0x28
	private Vector3 m_OriginBuffIconLocalPosition; // 0x2C
	private Vector3 m_OriginHelperLocalScale; // 0x38
	private float m_OriginBuffIconAlpha; // 0x44
	private float m_OriginBuffValueAlpha; // 0x48
	private AnimatedAlpha m_BuffIconAnimatedAlpha; // 0x50
	private bool m_DistanceVisible; // 0x58
	private Renderer[] m_EffectRenderers; // 0x60
	private bool[] m_OriginRendererEnabled; // 0x68
	public int ChildIdx; // 0x70
	public EKCBOCOCOPC DisplayType; // 0x74
	public float DestroyTime; // 0x78
	public bool IsAvaliable; // 0x7C
	public bool ShouldAlignBuffIconToFollowAnchor; // 0x7D
	private ResourceID m_CurrentResourceID; // 0x80
	private bool m_EffectStarted; // 0x84
	private int m_EffectStartedFrame; // 0x88
	private ParticleSystem[] m_EffectParticles; // 0x90
	private ResourceID m_PendingBuffIconResID; // 0x98
	private string m_PendingBuffValueText; // 0xA0
	private Func<bool> m_CanShow; // 0xA8
	private bool m_RequestRejected; // 0xB0
	private Func<bool> m_RequestValidator; // 0xB8
	public UIHudBuffPanelFollowPlayerController.AdminAbuseUIFXRequest LinkedRequest; // 0xC0
	private AdminAbuseIconLoader.AsyncSpriteBinding m_BuffIconBinding; // 0xC8
	private uint m_BuffIconVersion; // 0xD0
	private bool m_BuffIconReady; // 0xD4

	// Properties
	public bool IsVisibilityManaged { get; }
	public ResourceID CurrentResourceID { get; }

	// Methods

	// RVA: 0x344CB90 Offset: 0x344CB90 VA: 0x344CB90
	public bool get_IsVisibilityManaged() { }

	// RVA: 0x344F69C Offset: 0x344F69C VA: 0x344F69C
	public bool IsPanelVisible() { }

	// RVA: 0x344F7DC Offset: 0x344F7DC VA: 0x344F7DC
	public UIPanel ResolvePanel() { }

	// RVA: 0x344CBF0 Offset: 0x344CBF0 VA: 0x344CBF0
	public bool IsRequestValid() { }

	// RVA: 0x3451448 Offset: 0x3451448 VA: 0x3451448
	public ResourceID get_CurrentResourceID() { }

	// RVA: 0x344AD58 Offset: 0x344AD58 VA: 0x344AD58
	public void Bind(VFXCreateHelper helper, UISprite buffIcon, UILabel buffValue) { }

	// RVA: 0x344DA84 Offset: 0x344DA84 VA: 0x344DA84
	public void Show(EKCBOCOCOPC displayType, ResourceID resourceID, float lifeTime) { }

	// RVA: 0x344FB54 Offset: 0x344FB54 VA: 0x344FB54
	public void ShowCustom(ResourceID resourceID, float lifeTime, ResourceID buffIconResID, bool renderBehindBuffIcon, string buffValueText, Func<bool> canShow) { }

	// RVA: 0x34514A0 Offset: 0x34514A0 VA: 0x34514A0
	public void Clear() { }

	// RVA: 0x344B6D4 Offset: 0x344B6D4 VA: 0x344B6D4
	public bool IsExpired(float now) { }

	// RVA: 0x3452C38 Offset: 0x3452C38 VA: 0x3452C38
	private void TryStartBuffDisplay(float now) { }

	// RVA: 0x3451924 Offset: 0x3451924 VA: 0x3451924
	public void RefreshChildIdx() { }

	// RVA: 0x3451984 Offset: 0x3451984 VA: 0x3451984
	public void ResetChildIdx() { }

	// RVA: 0x345271C Offset: 0x345271C VA: 0x345271C
	private static int GetChildIdx(VFXCreateHelper helper) { }

	// RVA: 0x3452B20 Offset: 0x3452B20 VA: 0x3452B20
	private void SetBuffValueText(string text) { }

	// RVA: 0x34537D8 Offset: 0x34537D8 VA: 0x34537D8
	private void RefreshBuffValueVisibility() { }

	// RVA: 0x3451068 Offset: 0x3451068 VA: 0x3451068
	public void UpdateBuffValuePosition() { }

	// RVA: 0x3450F54 Offset: 0x3450F54 VA: 0x3450F54
	public void SetDisplayScale(float scale) { }

	// RVA: 0x345339C Offset: 0x345339C VA: 0x345339C
	private void SetDistanceVisible(bool visible) { }

	// RVA: 0x34531AC Offset: 0x34531AC VA: 0x34531AC
	private void SetBuffAlpha(bool visible) { }

	// RVA: 0x3452F70 Offset: 0x3452F70 VA: 0x3452F70
	private UIEffectWidget[] ResumeSuspendedEffectWidgets() { }

	// RVA: 0x3452844 Offset: 0x3452844 VA: 0x3452844
	private void SetBuffIcon(ResourceID buffIconResID) { }

	// RVA: 0x3451D80 Offset: 0x3451D80 VA: 0x3451D80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34538F0 Offset: 0x34538F0 VA: 0x34538F0
	private float <ShowCustom>b__36_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 21191
{

	// Fields
	public uint version; // 0x10
	public UIHudBuffPanelFollowPlayerController.EffectSlotWithLifeCycle <>4__this; // 0x18

	// Methods

	// RVA: 0x34538F8 Offset: 0x34538F8 VA: 0x34538F8
	public void .ctor() { }

	// RVA: 0x3453900 Offset: 0x3453900 VA: 0x3453900
	internal bool <SetBuffIcon>b__0() { }

	// RVA: 0x345394C Offset: 0x345394C VA: 0x345394C
	internal void <SetBuffIcon>b__1(bool success) { }
}

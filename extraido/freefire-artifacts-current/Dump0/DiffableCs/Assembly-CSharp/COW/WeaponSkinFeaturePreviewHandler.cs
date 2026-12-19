// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSkinFeaturePreviewHandler // TypeDefIndex: 24321
{

	// Fields
	private IWeaponSkinFeaturePreviewContext m_Context; // 0x10
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x18
	private UIMaleAvatar m_ManagedAvatar; // 0x20
	private List<GameObject> m_BackEffects; // 0x28
	private WeaponSkinData m_SkinDataForBackEffect; // 0x30
	private int m_Weapon2DSoundLoop; // 0x38
	private GameObject m_FireSoundAudioSource; // 0x40
	private uint m_FireSoundPreviewSkinID; // 0x48
	private bool m_IsFireSoundEventRegistered; // 0x4C
	private bool m_LastKillAnimTransformApplied; // 0x4D
	private Vector3 m_SavedAvatarLocalPos; // 0x50
	private Quaternion m_SavedAvatarLocalRot; // 0x5C
	private Vector3 m_SavedAvatarLocalScale; // 0x6C
	private bool m_FinalShotCameraRectApplied; // 0x78
	private Rect m_SavedFinalShotCameraRect; // 0x7C

	// Methods

	// RVA: 0x434115C Offset: 0x434115C VA: 0x434115C
	public void .ctor(IWeaponSkinFeaturePreviewContext context) { }

	// RVA: 0x4341254 Offset: 0x4341254 VA: 0x4341254
	public void RefreshFeatureView(uint weaponSkinID, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x4342B98 Offset: 0x4342B98 VA: 0x4342B98
	private static void OpenPrivilegePreviewWindow(uint weaponSkinID, int weaponSkinFeature) { }

	[IteratorStateMachine]
	// RVA: 0x4347F2C Offset: 0x4347F2C VA: 0x4347F2C
	private static IEnumerator SelectPrivilegeItemAfterInit(UIChangeWeaponPreviewMainController ctrl, int weaponSkinFeature) { }

	// RVA: 0x4342A30 Offset: 0x4342A30 VA: 0x4342A30
	private bool ShouldOpenPrivilegePreviewWindow(WeaponSkinFeature weaponSkinFeature, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4342F40 Offset: 0x4342F40 VA: 0x4342F40
	private void HandleAnnouncementAdd(uint weaponSkinID, WeaponSkinData weaponSkinData, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x4343780 Offset: 0x4343780 VA: 0x4343780
	private void HandleEmoteObtain(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4343C78 Offset: 0x4343C78 VA: 0x4343C78
	private void HandleReloadWeaponSound(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x43440C8 Offset: 0x43440C8 VA: 0x43440C8
	private void HandleReloadAnim(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x43444F4 Offset: 0x43444F4 VA: 0x43444F4
	private void HandleMeleeModelModify(uint weaponSkinID) { }

	// RVA: 0x4344868 Offset: 0x4344868 VA: 0x4344868
	private void HandleMeleeFiringEffectAdd(uint weaponSkinID, WeaponSkinData weaponSkinData, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x4344ED4 Offset: 0x4344ED4 VA: 0x4344ED4
	private void HandleEffectTriggerAnim(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4345450 Offset: 0x4345450 VA: 0x4345450
	private void HandleLastKillAnim(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4345F88 Offset: 0x4345F88 VA: 0x4345F88
	private void HandleChangeAppearance(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4346124 Offset: 0x4346124 VA: 0x4346124
	private void HandleMultiAppearance(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x43462C4 Offset: 0x43462C4 VA: 0x43462C4
	private void HandleFinishMove(WeaponSkinData weaponSkinData) { }

	// RVA: 0x43464D4 Offset: 0x43464D4 VA: 0x43464D4
	private void HandleChangeWeaponSound(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4346964 Offset: 0x4346964 VA: 0x4346964
	private void HandleChangeWeaponAnim(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4346E04 Offset: 0x4346E04 VA: 0x4346E04
	private void HandleKillUIFX(uint weaponSkinID) { }

	// RVA: 0x43473DC Offset: 0x43473DC VA: 0x43473DC
	private void HandleBackEffect(uint weaponSkinID, WeaponSkinData weaponSkinData, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x434856C Offset: 0x434856C VA: 0x434856C
	private void SetBackEffect(UIStatedAvatar s) { }

	// RVA: 0x43426B0 Offset: 0x43426B0 VA: 0x43426B0
	private void ClearBackEffects() { }

	// RVA: 0x43480C0 Offset: 0x43480C0 VA: 0x43480C0
	private void ApplyFinalShotCameraRect(FinalShotPreviewConfig config) { }

	// RVA: 0x4342478 Offset: 0x4342478 VA: 0x4342478
	private void RestoreFinalShotCameraRect() { }

	// RVA: 0x4348B24 Offset: 0x4348B24 VA: 0x4348B24
	public void CleanupPrivilegeResources() { }

	// RVA: 0x4348F00 Offset: 0x4348F00 VA: 0x4348F00
	public void Cleanup() { }

	// RVA: 0x4347FF0 Offset: 0x4347FF0 VA: 0x4347FF0
	private bool IsDualWeild(WeaponSkinData data) { }

	// RVA: 0x4348514 Offset: 0x4348514 VA: 0x4348514
	private bool IsLoopKillNotify() { }

	// RVA: 0x4345E04 Offset: 0x4345E04 VA: 0x4345E04
	private void RegisterFireSoundEvent(uint weaponSkinID) { }

	// RVA: 0x4348DDC Offset: 0x4348DDC VA: 0x4348DDC
	private void UnregisterFireSoundEvent() { }

	// RVA: 0x4349328 Offset: 0x4349328 VA: 0x4349328
	private void OnPlayFireSound() { }

	// RVA: 0x43479C4 Offset: 0x43479C4 VA: 0x43479C4
	private void HandleSightReskin(uint weaponSkinID, WeaponSkinData weaponSkinData) { }

	// RVA: 0x4347C50 Offset: 0x4347C50 VA: 0x4347C50
	private void HandleHUDHitEffectAdd(WeaponSkinData weaponSkinData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectPrivilegeItemAfterInit>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24320
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChangeWeaponPreviewMainController ctrl; // 0x20
	public int weaponSkinFeature; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x436E190 Offset: 0x436E190 VA: 0x436E190
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x436E1BC Offset: 0x436E1BC VA: 0x436E1BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x436E1C0 Offset: 0x436E1C0 VA: 0x436E1C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x436E248 Offset: 0x436E248 VA: 0x436E248 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x436E250 Offset: 0x436E250 VA: 0x436E250 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x436E290 Offset: 0x436E290 VA: 0x436E290 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

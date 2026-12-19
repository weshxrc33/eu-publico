// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewPrivilegeShowContainerController : UIBaseController, IClothTriggerEffectPreviewContext // TypeDefIndex: 20512
{

	// Fields
	private UIFrontEndPreviewPrivilegeShowContainerView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private uint m_ItemId; // 0xC0
	private uint m_ShowPrivilgeDataID; // 0xC4
	private List<uint> m_ShowPrivilgeDataIDs; // 0xC8
	private UIFrontEndPreviewPrivilegeShowContainerController.EPrivilegeType m_ShowPrivilgeType; // 0xD0
	private int m_Height; // 0xD4
	private const float m_AutoScrollShowTime = 2;
	private const float m_ShowLoopPrivilegeTime = 10;
	private UICenterOnChild m_WrapCenter; // 0xD8
	private int m_NextShowIndex; // 0xE0
	private int m_CurrentShowIndex; // 0xE4
	private List<UIFrontEndPreviewPrivilegeShowItemController> m_ItemCtrls; // 0xE8
	private List<UIFrontEndPreviewPrivilegeShowItemController> m_ExpandedItemCtrls; // 0xF0
	private bool m_IsExpanded; // 0xF8
	private bool m_IsShowingSelectedPrivilegeOnly; // 0xF9
	private bool m_IsShowingPrivilegePreview; // 0xFA
	private bool m_IsInlinePrivilegePreviewActive; // 0xFB
	private UIClickMask m_UIClickMask; // 0x100
	private const int SMALLCELLHEIGHT = 46;
	private int m_CellWidth; // 0x108
	private const int m_MaxShowCount = 4;
	private bool m_IsScrollRunning; // 0x10C
	private int m_ActiveItemCount; // 0x110
	private Coroutine m_AutoScrollCoroutine; // 0x118
	private uint m_DelayCallStopShowPrivilege; // 0x120
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x128
	private FrontEndPreviewPrivilegeContextAdapter m_PrivilegeContextAdapter; // 0x130
	private Vector3 m_TableOriginVector; // 0x138
	private uint m_ClothOrBundleId; // 0x144
	private bool m_IsFemaleAvatar; // 0x148
	private PreviewShowItemParams m_SavedPreviewParams; // 0x14C
	private uint m_SavedClothesSetID; // 0x158
	private PreviewShowAvatarParams m_SavedAvatarParams; // 0x160
	private ClothTriggerEffectPreviewHandler m_ClothTriggerEffectPreviewHandler; // 0x1B8

	// Properties
	private FrontEndPreviewComponent COW.IClothTriggerEffectPreviewContext.FrontEndPreviewComponent { get; }
	private uint COW.IClothTriggerEffectPreviewContext.ClothOrBundleId { get; set; }
	private uint COW.IClothTriggerEffectPreviewContext.ClothesSetID { get; }
	private bool COW.IClothTriggerEffectPreviewContext.IsFemaleAvatar { get; set; }

	// Methods

	// RVA: 0x30E37D0 Offset: 0x30E37D0 VA: 0x30E37D0
	public void CleanupPreviousItemHandler() { }

	// RVA: 0x30E3BB4 Offset: 0x30E3BB4 VA: 0x30E3BB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x30E3C68 Offset: 0x30E3C68 VA: 0x30E3C68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30E4168 Offset: 0x30E4168 VA: 0x30E4168
	public int GetHeight() { }

	// RVA: 0x30E41C0 Offset: 0x30E41C0 VA: 0x30E41C0
	public uint GetItemId() { }

	// RVA: 0x30E4218 Offset: 0x30E4218 VA: 0x30E4218
	private void OnFinished() { }

	// RVA: 0x30E427C Offset: 0x30E427C VA: 0x30E427C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x30E4414 Offset: 0x30E4414 VA: 0x30E4414
	public void SetData(uint itemId, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x30E4778 Offset: 0x30E4778 VA: 0x30E4778
	private void RefreshQualityBg() { }

	// RVA: 0x30E5D08 Offset: 0x30E5D08 VA: 0x30E5D08
	private void InitItemCtrlsOriginalPos() { }

	[IteratorStateMachine]
	// RVA: 0x30E436C Offset: 0x30E436C VA: 0x30E436C
	private IEnumerator StartAutoScroll() { }

	// RVA: 0x30E5ED8 Offset: 0x30E5ED8 VA: 0x30E5ED8
	private void OnArrowBtnClick() { }

	// RVA: 0x30E620C Offset: 0x30E620C VA: 0x30E620C
	private void OnShowExpandedMenu() { }

	// RVA: 0x30E5FE4 Offset: 0x30E5FE4 VA: 0x30E5FE4
	private void OnCloseExpandedMenu(bool startAutoScroll = true) { }

	// RVA: 0x30E73FC Offset: 0x30E73FC VA: 0x30E73FC
	private ResourceID GetTriggerEffectAnimResourceID(uint triggerID) { }

	// RVA: 0x30E7A68 Offset: 0x30E7A68 VA: 0x30E7A68
	private float GetAnimationClipDuration(ResourceID animResID) { }

	// RVA: 0x30E7CEC Offset: 0x30E7CEC VA: 0x30E7CEC
	private float GetReturnDelayTime(UIFrontEndPreviewPrivilegeShowContainerController.EPrivilegeType privilegeType, uint privilegeDataID) { }

	// RVA: 0x30E7E64 Offset: 0x30E7E64 VA: 0x30E7E64
	private bool HasMultiStateCloth(uint itemId) { }

	// RVA: 0x30E8110 Offset: 0x30E8110 VA: 0x30E8110
	private void RestorePreviousPreviewState() { }

	// RVA: 0x30E8318 Offset: 0x30E8318 VA: 0x30E8318
	private void OnShowFullScreenPreview(UiShowFullScreenPreviewContext ctx) { }

	// RVA: 0x30E85AC Offset: 0x30E85AC VA: 0x30E85AC
	private void OnClosePrivilegePreview() { }

	// RVA: 0x30E38D4 Offset: 0x30E38D4 VA: 0x30E38D4
	private void CleanupInlinePrivilegePreviewResources(bool clearPreviewModelAndCache) { }

	// RVA: 0x30E8448 Offset: 0x30E8448 VA: 0x30E8448
	private void ReturnToIdle() { }

	// RVA: 0x30E88B4 Offset: 0x30E88B4 VA: 0x30E88B4
	private void OnCloseExpandedMenuFromMask() { }

	// RVA: 0x30E89A8 Offset: 0x30E89A8 VA: 0x30E89A8
	private void OnCloseExpandedMenuShowPrivilege() { }

	// RVA: 0x30E8A9C Offset: 0x30E8A9C VA: 0x30E8A9C
	public void OnWeaponPrivilegeClick(uint featureId) { }

	// RVA: 0x30E912C Offset: 0x30E912C VA: 0x30E912C
	public void OnTriggerEffectClick(uint triggerID) { }

	// RVA: 0x30E4A2C Offset: 0x30E4A2C VA: 0x30E4A2C
	private void ShowWeaponPrivilege() { }

	// RVA: 0x30E5140 Offset: 0x30E5140 VA: 0x30E5140
	private void ShowTriggerEffect() { }

	// RVA: 0x30E9854 Offset: 0x30E9854 VA: 0x30E9854
	private void TryMergeKillAndBeKilled(List<uint> effectTriggerIDs) { }

	// RVA: 0x30E9D60 Offset: 0x30E9D60 VA: 0x30E9D60
	private void TryMergeKillAndKnockDown(List<uint> effectTriggerIDs) { }

	// RVA: 0x30EA434 Offset: 0x30EA434 VA: 0x30EA434 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30EA544 Offset: 0x30EA544 VA: 0x30EA544 Slot: 56
	private FrontEndPreviewComponent COW.IClothTriggerEffectPreviewContext.get_FrontEndPreviewComponent() { }

	// RVA: 0x30EA5A4 Offset: 0x30EA5A4 VA: 0x30EA5A4 Slot: 57
	private uint COW.IClothTriggerEffectPreviewContext.get_ClothOrBundleId() { }

	// RVA: 0x30EA604 Offset: 0x30EA604 VA: 0x30EA604 Slot: 58
	private void COW.IClothTriggerEffectPreviewContext.set_ClothOrBundleId(uint value) { }

	// RVA: 0x30EA66C Offset: 0x30EA66C VA: 0x30EA66C Slot: 59
	private uint COW.IClothTriggerEffectPreviewContext.get_ClothesSetID() { }

	// RVA: 0x30EA6CC Offset: 0x30EA6CC VA: 0x30EA6CC Slot: 60
	private bool COW.IClothTriggerEffectPreviewContext.get_IsFemaleAvatar() { }

	// RVA: 0x30EA72C Offset: 0x30EA72C VA: 0x30EA72C Slot: 61
	private void COW.IClothTriggerEffectPreviewContext.set_IsFemaleAvatar(bool value) { }

	// RVA: 0x30EA794 Offset: 0x30EA794 VA: 0x30EA794 Slot: 62
	private void COW.IClothTriggerEffectPreviewContext.SwtichEffectAvatarPreview(bool isAvatarPreview) { }

	// RVA: 0x30EA82C Offset: 0x30EA82C VA: 0x30EA82C Slot: 63
	private void COW.IClothTriggerEffectPreviewContext.RefreshPreview(uint clothID, int clothEffectTriggerID, bool refreshNow, EPrivilegePreviewType privilegePreviewType) { }

	// RVA: 0x30E8E28 Offset: 0x30E8E28 VA: 0x30E8E28
	private void ShowSelectedWeaponPrivilegeOnly(uint featureId) { }

	// RVA: 0x30E9550 Offset: 0x30E9550 VA: 0x30E9550
	private void ShowSelectedTriggerEffectOnly(uint triggerID) { }

	// RVA: 0x30E8678 Offset: 0x30E8678 VA: 0x30E8678
	private void RestoreOriginalPrivilegeList() { }

	// RVA: 0x30EA9E8 Offset: 0x30EA9E8 VA: 0x30EA9E8
	public void .ctor() { }

	// RVA: 0x30EAB6C Offset: 0x30EAB6C VA: 0x30EAB6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30EAB74 Offset: 0x30EAB74 VA: 0x30EAB74
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x30EAB7C Offset: 0x30EAB7C VA: 0x30EAB7C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPrivilegeType // TypeDefIndex: 20508
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewPrivilegeShowContainerController.EPrivilegeType None = 0;
	public const UIFrontEndPreviewPrivilegeShowContainerController.EPrivilegeType WeaponPrivilege = 1;
	public const UIFrontEndPreviewPrivilegeShowContainerController.EPrivilegeType TriggerEffect = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 20509
{

	// Fields
	public uint featureId; // 0x10

	// Methods

	// RVA: 0x30EA9D8 Offset: 0x30EA9D8 VA: 0x30EA9D8
	public void .ctor() { }

	// RVA: 0x30EAB84 Offset: 0x30EAB84 VA: 0x30EAB84
	internal bool <ShowSelectedWeaponPrivilegeOnly>b__0(UIFrontEndPreviewPrivilegeShowItemController item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 20510
{

	// Fields
	public uint triggerID; // 0x10

	// Methods

	// RVA: 0x30EA9E0 Offset: 0x30EA9E0 VA: 0x30EA9E0
	public void .ctor() { }

	// RVA: 0x30EAC78 Offset: 0x30EAC78 VA: 0x30EAC78
	internal bool <ShowSelectedTriggerEffectOnly>b__0(UIFrontEndPreviewPrivilegeShowItemController item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartAutoScroll>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20511
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFrontEndPreviewPrivilegeShowContainerController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30E5EAC Offset: 0x30E5EAC VA: 0x30E5EAC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30EAD6C Offset: 0x30EAD6C VA: 0x30EAD6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30EAD70 Offset: 0x30EAD70 VA: 0x30EAD70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30EAED8 Offset: 0x30EAED8 VA: 0x30EAED8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30EAEE0 Offset: 0x30EAEE0 VA: 0x30EAEE0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30EAF20 Offset: 0x30EAF20 VA: 0x30EAF20 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

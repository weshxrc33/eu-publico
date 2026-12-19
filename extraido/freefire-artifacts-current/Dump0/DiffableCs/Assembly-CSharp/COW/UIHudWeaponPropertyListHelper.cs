// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudWeaponPropertyListHelper // TypeDefIndex: 22284
{

	// Fields
	private static readonly uint[] DEFAULT_SCORE_IDS; // 0x0
	private readonly uint[] m_ScoreIds; // 0x10
	private readonly ResourceID m_PropertyItemResId; // 0x18
	private readonly Transform m_PropertyItemParent; // 0x20
	private readonly Action m_OnLayoutChanged; // 0x28
	private readonly List<UIHudWeaponPropertyItemView> m_PropertyItemCtrls; // 0x30
	private readonly List<uint> m_PropertyItemTicketIds; // 0x38
	private uint m_RefreshVersion; // 0x40
	private JLKLCBKGBAO m_CurrentWeaponData; // 0x48
	private bool m_ShowBeforeReinforced; // 0x50
	private bool m_IsReinforced; // 0x51
	private bool m_SuppressLayoutNotify; // 0x52
	private int m_PendingCreateCount; // 0x54

	// Methods

	// RVA: 0x3A0A784 Offset: 0x3A0A784 VA: 0x3A0A784
	public void .ctor(ResourceID propertyItemResId, Transform propertyItemParent, Action onLayoutChanged) { }

	[IDTag(1)]
	// RVA: 0x3A0A978 Offset: 0x3A0A978 VA: 0x3A0A978
	public void RefreshWeaponPropertyList(JLKLCBKGBAO weaponData) { }

	[IDTag(0)]
	// RVA: 0x3A0A9EC Offset: 0x3A0A9EC VA: 0x3A0A9EC
	public void RefreshWeaponPropertyList(JLKLCBKGBAO weaponData, bool showBeforeReinforced, bool isReinforced) { }

	// RVA: 0x3A0B98C Offset: 0x3A0B98C VA: 0x3A0B98C
	private bool EnsureItemUnderParent(GameObject propertyItem) { }

	// RVA: 0x3A0BC9C Offset: 0x3A0BC9C VA: 0x3A0BC9C
	private void OnCreateResolved() { }

	// RVA: 0x3A0BD54 Offset: 0x3A0BD54 VA: 0x3A0BD54
	private void NotifyLayoutChanged() { }

	// RVA: 0x3A0B720 Offset: 0x3A0B720 VA: 0x3A0B720
	private void EnsurePropertyItemCount() { }

	// RVA: 0x3A0B5B8 Offset: 0x3A0B5B8 VA: 0x3A0B5B8
	private void UpdateEffectiveScoreIds(JLKLCBKGBAO weaponData) { }

	// RVA: 0x3A0B854 Offset: 0x3A0B854 VA: 0x3A0B854
	private string GetPropertyName(EWeaponScoreID scoreId) { }

	// RVA: 0x3A0BBA8 Offset: 0x3A0BBA8 VA: 0x3A0BBA8
	private void RefreshSinglePropertyItem(UIHudWeaponPropertyItemView ctrl, JLKLCBKGBAO weaponData, EWeaponScoreID scoreId, string propertyName) { }

	// RVA: 0x3A0BF04 Offset: 0x3A0BF04 VA: 0x3A0BF04
	public void CancelPendingCreates() { }

	// RVA: 0x3A0B0B0 Offset: 0x3A0B0B0 VA: 0x3A0B0B0
	public void ClearWeaponPropertyList(bool needClearItem) { }

	// RVA: 0x3A0C130 Offset: 0x3A0C130 VA: 0x3A0C130
	public void RefreshWeaponReinforcedIcons(bool showBeforeReinforced, bool isReinforced) { }

	// RVA: 0x3A0BDD0 Offset: 0x3A0BDD0 VA: 0x3A0BDD0
	private void RefreshSingleReinforcedIcon(UIHudWeaponPropertyItemView ctrl, JLKLCBKGBAO weaponData, EWeaponScoreID scoreId) { }

	// RVA: 0x3A0C44C Offset: 0x3A0C44C VA: 0x3A0C44C
	private bool IsWeaponMatchedReinforceAttachment(JLKLCBKGBAO weaponData, uint attachmentItemId, HIBNAJHCNIM expectedSlot) { }

	// RVA: 0x3A0C2C4 Offset: 0x3A0C2C4 VA: 0x3A0C2C4
	private bool IsReinforceAffectScore(JLKLCBKGBAO weaponData, EWeaponScoreID scoreId) { }

	// RVA: 0x3A0C628 Offset: 0x3A0C628 VA: 0x3A0C628
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 22282
{

	// Fields
	public UIHudWeaponPropertyListHelper <>4__this; // 0x10
	public uint refreshVersion; // 0x18
	public JLKLCBKGBAO weaponData; // 0x20

	// Methods

	// RVA: 0x3A0B0A8 Offset: 0x3A0B0A8 VA: 0x3A0B0A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 22283
{

	// Fields
	public int propertyIndex; // 0x10
	public EWeaponScoreID scoreId; // 0x14
	public string propertyName; // 0x18
	public UIHudWeaponPropertyListHelper.<>c__DisplayClass15_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x3A0B84C Offset: 0x3A0B84C VA: 0x3A0B84C
	public void .ctor() { }

	// RVA: 0x3A0C6C4 Offset: 0x3A0C6C4 VA: 0x3A0C6C4
	internal void <RefreshWeaponPropertyList>b__0(uint ticket, bool success, Object obj) { }
}

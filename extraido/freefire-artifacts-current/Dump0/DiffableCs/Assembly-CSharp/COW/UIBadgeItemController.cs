// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBadgeItemController : UIBaseController // TypeDefIndex: 19819
{

	// Fields
	private UIBadgeItemView m_View; // 0xB0
	public BadgeItemState State; // 0xB8
	private uint m_BadgeItemId; // 0xBC
	private UIModelClan m_ModelClan; // 0xC0
	private ClanIconType m_Type; // 0xC8

	// Methods

	// RVA: 0x2D809E4 Offset: 0x2D809E4 VA: 0x2D809E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D80A90 Offset: 0x2D80A90 VA: 0x2D80A90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D80E10 Offset: 0x2D80E10 VA: 0x2D80E10
	public void SetBadgeType(ClanIconType type) { }

	// RVA: 0x2D80F44 Offset: 0x2D80F44 VA: 0x2D80F44
	public void SetClanBadgeItemId(uint id) { }

	// RVA: 0x2D80FA4 Offset: 0x2D80FA4 VA: 0x2D80FA4
	public void SetBadgeLockState(uint unlockLv) { }

	// RVA: 0x2D8114C Offset: 0x2D8114C VA: 0x2D8114C
	public void SetSprite(string ResName) { }

	// RVA: 0x2D812E8 Offset: 0x2D812E8 VA: 0x2D812E8
	public void SetExpireTime(ulong expireTime) { }

	// RVA: 0x2D814AC Offset: 0x2D814AC VA: 0x2D814AC
	private void OnSelectBadge() { }

	// RVA: 0x2D81574 Offset: 0x2D81574 VA: 0x2D81574
	public void SetBadgeSelectState(bool HasSelect) { }

	// RVA: 0x2D80D28 Offset: 0x2D80D28 VA: 0x2D80D28
	public void SetBadgeNormalState() { }

	// RVA: 0x2D815E8 Offset: 0x2D815E8 VA: 0x2D815E8
	public void SetBadgeUsingState(bool HasUsing) { }

	// RVA: 0x2D8165C Offset: 0x2D8165C VA: 0x2D8165C
	public void SetBadgeSpecialEffect() { }

	// RVA: 0x2D816C8 Offset: 0x2D816C8 VA: 0x2D816C8
	public void SetCustomBadge(string url) { }

	// RVA: 0x2D81814 Offset: 0x2D81814 VA: 0x2D81814
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D8189C Offset: 0x2D8189C VA: 0x2D8189C
	private void <SetExpireTime>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x2D81A58 Offset: 0x2D81A58 VA: 0x2D81A58
	private bool <SetExpireTime>b__11_1(ClanBadgeItemInfo item) { }

	// RVA: 0x2D81A7C Offset: 0x2D81A7C VA: 0x2D81A7C
	public void <>iFixBaseProxy_OnUIInit() { }
}

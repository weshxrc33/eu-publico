// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorItemInfo : IEventContext // TypeDefIndex: 19274
{

	// Fields
	private TailorUnlockDesc m_TailorUnlockDesc; // 0x10
	private bool m_IsPlaceHolder; // 0x18
	private uint m_ItemID; // 0x1C
	private TailorItemInfo.ETailorItemType m_ItemType; // 0x20

	// Properties
	public TailorUnlockDesc TailorUnlockDesc { get; }
	public bool IsPlaceHolder { get; }
	public uint ItemID { get; }
	public TailorItemInfo.ETailorItemType ItemType { get; }

	// Methods

	// RVA: 0x2B239F8 Offset: 0x2B239F8 VA: 0x2B239F8
	public TailorUnlockDesc get_TailorUnlockDesc() { }

	// RVA: 0x2B23568 Offset: 0x2B23568 VA: 0x2B23568
	public bool get_IsPlaceHolder() { }

	// RVA: 0x2B236B4 Offset: 0x2B236B4 VA: 0x2B236B4
	public uint get_ItemID() { }

	// RVA: 0x2B235C8 Offset: 0x2B235C8 VA: 0x2B235C8
	public TailorItemInfo.ETailorItemType get_ItemType() { }

	// RVA: 0x2B23A58 Offset: 0x2B23A58 VA: 0x2B23A58
	public void .ctor(uint ID, bool isPlaceHolder, TailorItemInfo.ETailorItemType tailorItemType, TailorUnlockDesc tailorUnlockDesc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETailorItemType // TypeDefIndex: 19273
{

	// Fields
	public int value__; // 0x0
	public const TailorItemInfo.ETailorItemType Bundle = 0;
	public const TailorItemInfo.ETailorItemType BaseCloth = 1;
	public const TailorItemInfo.ETailorItemType BundleCloth = 2;
	public const TailorItemInfo.ETailorItemType SingleCloth = 3;
	public const TailorItemInfo.ETailorItemType Collection = 4;
	public const TailorItemInfo.ETailorItemType SpecialEffects = 5;
}

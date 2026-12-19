// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTakeTurnsShopRoundItemBaseController : UIBaseController // TypeDefIndex: 16691
{

	// Methods

	// RVA: 0x1EEA078 Offset: 0x1EEA078 VA: 0x1EEA078
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EEA124 Offset: 0x1EEA124 VA: 0x1EEA124 Slot: 56
	public virtual void SetView(UIHudTakeTurnsShopRoundItemBaseController.ERoundType roundType, int curRound, DIINFKAPPLN roundState) { }

	// RVA: 0x1EEA1A4 Offset: 0x1EEA1A4 VA: 0x1EEA1A4 Slot: 57
	public virtual void PlayScaleAnim(bool enlarge) { }

	// RVA: 0x1EEA208 Offset: 0x1EEA208 VA: 0x1EEA208 Slot: 58
	public virtual void SetScale(bool enlarge) { }

	// RVA: 0x1EEA26C Offset: 0x1EEA26C VA: 0x1EEA26C Slot: 59
	public virtual void SetBuffIcon() { }

	// RVA: 0x1EEA2C8 Offset: 0x1EEA2C8 VA: 0x1EEA2C8 Slot: 60
	public virtual void SetViewLW(int round, bool v, List<byte> chooserTeamIds) { }

	// RVA: 0x1EEA348 Offset: 0x1EEA348 VA: 0x1EEA348 Slot: 61
	public virtual void SetRoundView(int curRound, int itemRound) { }

	// RVA: 0x1EEA3C0 Offset: 0x1EEA3C0 VA: 0x1EEA3C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERoundType // TypeDefIndex: 16690
{

	// Fields
	public int value__; // 0x0
	public const UIHudTakeTurnsShopRoundItemBaseController.ERoundType Self = 0;
	public const UIHudTakeTurnsShopRoundItemBaseController.ERoundType Opponent = 1;
	public const UIHudTakeTurnsShopRoundItemBaseController.ERoundType Final = 2;
}

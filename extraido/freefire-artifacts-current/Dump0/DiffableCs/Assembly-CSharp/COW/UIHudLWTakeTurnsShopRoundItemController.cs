// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLWTakeTurnsShopRoundItemController : UIHudTakeTurnsShopRoundItemBaseController // TypeDefIndex: 17605
{

	// Fields
	private UIHudLWTakeTurnsShopRoundItemView m_View; // 0xB0
	private StringBuilder m_Timer; // 0xB8
	private int mSeconds; // 0xC0
	private uint sec; // 0xC4
	private bool m_NeedShowTime; // 0xC8

	// Methods

	// RVA: 0x2380180 Offset: 0x2380180 VA: 0x2380180
	public static ResourceID GetResourceID() { }

	// RVA: 0x238022C Offset: 0x238022C VA: 0x238022C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23803EC Offset: 0x23803EC VA: 0x23803EC Slot: 56
	public override void SetView(UIHudTakeTurnsShopRoundItemBaseController.ERoundType roundType, int curRound, DIINFKAPPLN roundState) { }

	// RVA: 0x238046C Offset: 0x238046C VA: 0x238046C Slot: 60
	public override void SetViewLW(int curRound, bool finial, List<byte> chooserTeamIds) { }

	// RVA: 0x2380880 Offset: 0x2380880 VA: 0x2380880 Slot: 61
	public override void SetRoundView(int curRound, int itemRound) { }

	// RVA: 0x23809D4 Offset: 0x23809D4 VA: 0x23809D4 Slot: 57
	public override void PlayScaleAnim(bool enlarge) { }

	// RVA: 0x2380A38 Offset: 0x2380A38 VA: 0x2380A38 Slot: 58
	public override void SetScale(bool enlarge) { }

	// RVA: 0x2380A9C Offset: 0x2380A9C VA: 0x2380A9C Slot: 59
	public override void SetBuffIcon() { }

	// RVA: 0x2380AF8 Offset: 0x2380AF8 VA: 0x2380AF8
	private void Update() { }

	// RVA: 0x2380D44 Offset: 0x2380D44 VA: 0x2380D44
	public void .ctor() { }

	// RVA: 0x2380D4C Offset: 0x2380D4C VA: 0x2380D4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2380D54 Offset: 0x2380D54 VA: 0x2380D54
	public void <>iFixBaseProxy_SetView(UIHudTakeTurnsShopRoundItemBaseController.ERoundType P0, int P1, DIINFKAPPLN P2) { }

	// RVA: 0x2380D5C Offset: 0x2380D5C VA: 0x2380D5C
	public void <>iFixBaseProxy_SetViewLW(int P0, bool P1, List<byte> P2) { }

	// RVA: 0x2380D64 Offset: 0x2380D64 VA: 0x2380D64
	public void <>iFixBaseProxy_SetRoundView(int P0, int P1) { }

	// RVA: 0x2380D6C Offset: 0x2380D6C VA: 0x2380D6C
	public void <>iFixBaseProxy_PlayScaleAnim(bool P0) { }

	// RVA: 0x2380D74 Offset: 0x2380D74 VA: 0x2380D74
	public void <>iFixBaseProxy_SetScale(bool P0) { }

	// RVA: 0x2380D7C Offset: 0x2380D7C VA: 0x2380D7C
	public void <>iFixBaseProxy_SetBuffIcon() { }
}

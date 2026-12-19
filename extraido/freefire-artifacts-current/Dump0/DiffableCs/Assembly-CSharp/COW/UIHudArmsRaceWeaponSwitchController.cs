// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudArmsRaceWeaponSwitchController : UIHudWeaponSwitchController // TypeDefIndex: 15899
{

	// Fields
	private int m_CurLevel; // 0xF8
	private bool m_IsInitedNextWeapons; // 0xFC
	private const int NextWeaponsCount = 2;
	private List<UIHUDArmsRaceNextWeaponsController> m_NextWeaponControllers; // 0x100

	// Methods

	// RVA: 0x1B394B8 Offset: 0x1B394B8 VA: 0x1B394B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B39564 Offset: 0x1B39564 VA: 0x1B39564 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B3998C Offset: 0x1B3998C VA: 0x1B3998C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x1B399E0 Offset: 0x1B399E0 VA: 0x1B399E0
	private void OnGameArmsListCome() { }

	// RVA: 0x1B39C9C Offset: 0x1B39C9C VA: 0x1B39C9C
	private void OnPlayerARMLevelUpdate(int value) { }

	// RVA: 0x1B39A54 Offset: 0x1B39A54 VA: 0x1B39A54
	private void UpdateNextWeapons() { }

	// RVA: 0x1B39D00 Offset: 0x1B39D00 VA: 0x1B39D00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1B39E90 Offset: 0x1B39E90 VA: 0x1B39E90
	public void .ctor() { }

	// RVA: 0x1B39F1C Offset: 0x1B39F1C VA: 0x1B39F1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B39F24 Offset: 0x1B39F24 VA: 0x1B39F24
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x1B39F2C Offset: 0x1B39F2C VA: 0x1B39F2C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

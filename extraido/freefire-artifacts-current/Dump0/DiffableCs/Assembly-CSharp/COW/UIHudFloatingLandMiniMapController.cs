// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFloatingLandMiniMapController : UIBaseController // TypeDefIndex: 21384
{

	// Fields
	private UIHudFloatingLandMiniMapView m_View; // 0xB0
	private LevelFloatingLand m_floatingLand; // 0xB8
	private Player m_localPlayer; // 0xC0
	private Vector3 m_landPos; // 0xC8
	private Vector2 m_landScale; // 0xD4
	private Dictionary<uint, GameObject> m_teammateObjs; // 0xE0
	private Dictionary<uint, UIHudFloatingLandMiniMapController.EnemyCtrl> m_enemyObjs; // 0xE8
	private List<UIHudFloatingLandMiniMapController.ColorDrumCtrl> m_colorDrums; // 0xF0

	// Methods

	// RVA: 0x3514780 Offset: 0x3514780 VA: 0x3514780
	public static ResourceID GetResourceID() { }

	// RVA: 0x351482C Offset: 0x351482C VA: 0x351482C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x351545C Offset: 0x351545C VA: 0x351545C
	private void OnMapBtnClick() { }

	// RVA: 0x35156A0 Offset: 0x35156A0 VA: 0x35156A0
	private void Update() { }

	// RVA: 0x3515360 Offset: 0x3515360 VA: 0x3515360
	public Vector2 ProjectToMapOffset(Vector3 pos) { }

	// RVA: 0x35160B8 Offset: 0x35160B8 VA: 0x35160B8
	public Quaternion ProjectToAngel(Vector3 forward) { }

	// RVA: 0x3516288 Offset: 0x3516288 VA: 0x3516288 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3516560 Offset: 0x3516560 VA: 0x3516560
	private void OnSomeoneFiring(GEvent param) { }

	// RVA: 0x3516AA4 Offset: 0x3516AA4 VA: 0x3516AA4
	private void OnDetectiveMarkEnemy(UiDetectiveMarkenemyContext ctx) { }

	// RVA: 0x3517010 Offset: 0x3517010 VA: 0x3517010
	private void OnHideFloatingLand() { }

	// RVA: 0x3517084 Offset: 0x3517084 VA: 0x3517084 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x3517238 Offset: 0x3517238 VA: 0x3517238
	private void OnMatchEnd() { }

	// RVA: 0x35172AC Offset: 0x35172AC VA: 0x35172AC
	public void .ctor() { }

	// RVA: 0x3517334 Offset: 0x3517334 VA: 0x3517334
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x351733C Offset: 0x351733C VA: 0x351733C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3517344 Offset: 0x3517344 VA: 0x3517344
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EnemyCtrl : MonoBehaviour // TypeDefIndex: 21381
{

	// Fields
	private float m_showDuration; // 0x20

	// Methods

	// RVA: 0x3516A14 Offset: 0x3516A14 VA: 0x3516A14
	public void Show(float duration) { }

	// RVA: 0x351734C Offset: 0x351734C VA: 0x351734C
	private void Update() { }

	// RVA: 0x3517400 Offset: 0x3517400 VA: 0x3517400
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ColorDrumCtrl // TypeDefIndex: 21382
{

	// Fields
	private GameObject m_obj; // 0x10
	private LevelFloatingLandColorDrums m_drum; // 0x18

	// Methods

	// RVA: 0x351540C Offset: 0x351540C VA: 0x351540C
	public void .ctor(GameObject obj, LevelFloatingLandColorDrums drum) { }

	// RVA: 0x3516208 Offset: 0x3516208 VA: 0x3516208
	public void Update() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DetectEnemyCtrl : MonoBehaviour // TypeDefIndex: 21383
{

	// Fields
	private float m_showDuration; // 0x20

	// Methods

	// RVA: 0x3516F80 Offset: 0x3516F80 VA: 0x3516F80
	public void Show(float duration) { }

	// RVA: 0x3517408 Offset: 0x3517408 VA: 0x3517408
	private void Update() { }

	// RVA: 0x351750C Offset: 0x351750C VA: 0x351750C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBarrageLauncher : UIBaseController // TypeDefIndex: 19827
{

	// Fields
	public Transform StartPos; // 0xB0
	public Transform EndPos; // 0xB8
	public float FlyingTime; // 0xC0
	public bool Paused; // 0xC4
	public float FirstLauncherDelayMax; // 0xC8
	public float FirstLauncherDelayMin; // 0xCC
	public float YRandomRange; // 0xD0
	private bool m_AxisReady; // 0xD4
	private bool m_VelocityReady; // 0xD5
	private Dictionary<uint, UIBarrageItemPool> m_UIBarrageItemPoolDic; // 0xD8

	// Properties
	public bool ConfigReady { get; }

	// Methods

	// RVA: 0x2D84224 Offset: 0x2D84224 VA: 0x2D84224
	public bool get_ConfigReady() { }

	// RVA: 0x2D836A8 Offset: 0x2D836A8 VA: 0x2D836A8
	public void InitControllerTypes(HashSet<int> types, bool isPaused = false) { }

	// RVA: 0x2D8239C Offset: 0x2D8239C VA: 0x2D8239C
	public bool LaunchNew(BarrageData data) { }

	// RVA: 0x2D83920 Offset: 0x2D83920 VA: 0x2D83920
	public void InitConfig() { }

	// RVA: 0x2D82820 Offset: 0x2D82820 VA: 0x2D82820
	public void ForceHideAllBarrage() { }

	// RVA: 0x2D84930 Offset: 0x2D84930 VA: 0x2D84930
	private void Update() { }

	// RVA: 0x2D84744 Offset: 0x2D84744 VA: 0x2D84744
	private bool GetAxisDirection() { }

	// RVA: 0x2D84D6C Offset: 0x2D84D6C VA: 0x2D84D6C
	private bool IsInBarrageArea(Vector3 localPos) { }

	// RVA: 0x2D84868 Offset: 0x2D84868 VA: 0x2D84868
	private bool CalculVelocity() { }

	// RVA: 0x2D842E8 Offset: 0x2D842E8 VA: 0x2D842E8
	private UIBarrageItemBaseController OpenBarrageItem(BarrageData data) { }

	// RVA: 0x2D85008 Offset: 0x2D85008 VA: 0x2D85008
	private void MoveBarrageItem(UIBarrageItemBaseController item) { }

	// RVA: 0x2D849B0 Offset: 0x2D849B0 VA: 0x2D849B0
	private void RefreshBarrages() { }

	// RVA: 0x2D851A4 Offset: 0x2D851A4 VA: 0x2D851A4
	public void .ctor() { }
}

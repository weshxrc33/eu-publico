// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSRoundDragonMapObject // TypeDefIndex: 24463
{

	// Fields
	private LevelCSRoundDragon m_Dragon; // 0x10
	public GameObject DragonObject; // 0x18
	private Transform m_MapContainer; // 0x20
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x28

	// Methods

	// RVA: 0x43CAFC8 Offset: 0x43CAFC8 VA: 0x43CAFC8
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43CB030 Offset: 0x43CB030 VA: 0x43CB030
	public void OnUIInit(Transform container, GameObject dragon) { }

	// RVA: 0x43CB0D0 Offset: 0x43CB0D0 VA: 0x43CB0D0
	internal void OnCSRoundDragonCreate(LevelCSRoundDragon dragon) { }

	// RVA: 0x43CB1C8 Offset: 0x43CB1C8 VA: 0x43CB1C8
	public void OnCSRoundDragonRecycle(object[] data) { }

	// RVA: 0x43CB2E0 Offset: 0x43CB2E0 VA: 0x43CB2E0
	public void UpdateDragonPosition(bool updateInterval = false) { }

	// RVA: 0x43CB468 Offset: 0x43CB468 VA: 0x43CB468
	public bool IsSelf(uint dragonID) { }

	// RVA: 0x43CB564 Offset: 0x43CB564 VA: 0x43CB564
	public bool IsRecycled() { }

	// RVA: 0x43CB618 Offset: 0x43CB618 VA: 0x43CB618
	public void .ctor() { }
}

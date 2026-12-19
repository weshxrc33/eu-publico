// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class SearchMapObject // TypeDefIndex: 24472
{

	// Fields
	private Player m_LocalPlayer; // 0x10
	private uint m_SearchInterval; // 0x18
	private uint m_MyLastVehicleID; // 0x1C
	private MiniMapVehicleHorse m_MyLastVehicle; // 0x20
	private Dictionary<uint, MiniMapVehicleHorse> m_VehicleMap; // 0x28
	private Queue<MiniMapVehicleHorse> m_VehiclePool; // 0x30
	private MiniMapVehicleHorse m_VehicleClone; // 0x38
	private Queue<UITeamGatherPointMapIconController> m_TeamGatherPointPool; // 0x40
	private Dictionary<uint, UITeamGatherPointMapIconController> m_TeamGatherPointMap; // 0x48
	private Transform m_TeamGatherPointSpawnPos; // 0x50
	private Dictionary<uint, UISprite> m_LuckyDrawBoxMap; // 0x58
	private readonly List<uint> m_ExpiredLuckyDrawBoxIDs; // 0x60
	private Dictionary<uint, UIHudGeneralConstructionMapItemController> m_generalMapItemTrackMap; // 0x68
	private Queue<UISprite> m_LuckyDrawBoxPool; // 0x70
	private UISprite m_LuckyDrawBoxClone; // 0x78
	private Vector3 m_IconScale; // 0x80
	private Quaternion m_IconRotation; // 0x8C
	private Color m_LastVehicleColor; // 0x9C
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xB0
	private SearchMapObject.IsPositionValid m_IsPositionValidCheck; // 0xB8

	// Methods

	// RVA: 0x43D1870 Offset: 0x43D1870 VA: 0x43D1870
	public void .ctor() { }

	// RVA: 0x43D1BB8 Offset: 0x43D1BB8 VA: 0x43D1BB8
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx, SearchMapObject.IsPositionValid valid) { }

	// RVA: 0x43D1C4C Offset: 0x43D1C4C VA: 0x43D1C4C
	private void OnShowLastVehicleByLocalPlayer(GEvent data) { }

	// RVA: 0x43D241C Offset: 0x43D241C VA: 0x43D241C
	public void InitSearchObject(MiniMapVehicleHorse vehicle, UISprite luckyDrawBox, Transform teamGatherPoint) { }

	// RVA: 0x43D2704 Offset: 0x43D2704 VA: 0x43D2704
	public void StartSearch() { }

	// RVA: 0x43D2864 Offset: 0x43D2864 VA: 0x43D2864
	private void SeachAround() { }

	// RVA: 0x43D2B38 Offset: 0x43D2B38 VA: 0x43D2B38
	private void ClearExpiredVehicleSprite() { }

	// RVA: 0x43D47B0 Offset: 0x43D47B0 VA: 0x43D47B0
	private void RefreshMyLastVehicle() { }

	// RVA: 0x43D2ED0 Offset: 0x43D2ED0 VA: 0x43D2ED0
	private void SearchNearestVehicle() { }

	// RVA: 0x43D22A4 Offset: 0x43D22A4 VA: 0x43D22A4
	private void RemoveVehicleFromMap(uint vehicleObjectID) { }

	// RVA: 0x43D5408 Offset: 0x43D5408 VA: 0x43D5408
	private void OnVehicleExploded(Vehicle ctx) { }

	// RVA: 0x43D4AD8 Offset: 0x43D4AD8 VA: 0x43D4AD8
	private void SearchTeamGatherPoint() { }

	// RVA: 0x43D56E0 Offset: 0x43D56E0 VA: 0x43D56E0
	private void OnTeamGatherPointStateChanged(UiOnteamgatherpointStatechangeContext ctx) { }

	// RVA: 0x43D55B0 Offset: 0x43D55B0 VA: 0x43D55B0
	private void RemoveTeamGatherPointMapIcon(uint objectID) { }

	// RVA: 0x43D3790 Offset: 0x43D3790 VA: 0x43D3790
	private void SearchLuckyBox() { }

	// RVA: 0x43D4468 Offset: 0x43D4468 VA: 0x43D4468
	private void SearchPantherTruck() { }

	// RVA: 0x43D5BBC Offset: 0x43D5BBC VA: 0x43D5BBC
	public void TrackOrDeleteElement(UIHudGeneralConstructionMapItemController ctrl, bool track) { }

	// RVA: 0x43D5D20 Offset: 0x43D5D20 VA: 0x43D5D20
	public void SetElementRotation(Quaternion rotation) { }

	// RVA: 0x43D633C Offset: 0x43D633C VA: 0x43D633C
	public void SetElementScale(Vector3 iconScale) { }

	// RVA: 0x43D68B0 Offset: 0x43D68B0 VA: 0x43D68B0
	public void Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IsPositionValid : MulticastDelegate // TypeDefIndex: 24471
{

	// Methods

	// RVA: 0x43D774C Offset: 0x43D774C VA: 0x43D774C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x43D77F0 Offset: 0x43D77F0 VA: 0x43D77F0 Slot: 13
	public virtual bool Invoke(Vector3 pos, bool delete);

	// RVA: 0x43D7804 Offset: 0x43D7804 VA: 0x43D7804 Slot: 14
	public virtual IAsyncResult BeginInvoke(Vector3 pos, bool delete, AsyncCallback callback, object object);

	// RVA: 0x43D78EC Offset: 0x43D78EC VA: 0x43D78EC Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

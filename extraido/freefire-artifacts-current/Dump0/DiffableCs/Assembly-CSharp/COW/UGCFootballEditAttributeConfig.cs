// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Football", fileName = "UGCFootballEditAttributeConfig")]
public class UGCFootballEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 14209
{

	// Fields
	[Header("<----Football Radius---->")]
	public string RadiusKey; // 0x18
	public float RadiusMaxValue; // 0x20
	public float RadiusMinValue; // 0x24
	public float RadiusDefaultValue; // 0x28
	public float RadiusStep; // 0x2C
	[Header("<---- Coefficient of friction ---->")]
	public string FrictionKey; // 0x30
	public float FrictionMaxValue; // 0x38
	public float FrictionMinValue; // 0x3C
	public float FrictionDefaultValue; // 0x40
	public float FrictionStep; // 0x44
	[Header("<---- Coefficient of friction (impact) ---->")]
	public string FrictionRushKey; // 0x48
	public float FrictionRushMaxValue; // 0x50
	public float FrictionRushMinValue; // 0x54
	public float FrictionRushDefaultValue; // 0x58
	public float FrictionRushStep; // 0x5C
	[Header("<---- Minimum hitting angle ---->")]
	public string ShootAngleMinKey; // 0x60
	public float ShootAngleMinMaxValue; // 0x68
	public float ShootAngleMinMinValue; // 0x6C
	public float ShootAngleMinDefaultValue; // 0x70
	public float ShootAngleMinStep; // 0x74
	[Header("<---- High shot minimum hitting angle ---->")]
	public string HighShootAngleMinKey; // 0x78
	public float HighShootAngleMinMaxValue; // 0x80
	public float HighShootAngleMinMinValue; // 0x84
	public float HighShootAngleMinDefaultValue; // 0x88
	public float HighShootAngleMinStep; // 0x8C
	[Header("<---- Reset time ---->")]
	public string HideTimeKey; // 0x90
	public float HideTimeMaxValue; // 0x98
	public float HideTimeMinValue; // 0x9C
	public float HideTimeDefaultValue; // 0xA0
	public float HideTimeStep; // 0xA4

	// Methods

	// RVA: 0x77C2B0C Offset: 0x77C2B0C VA: 0x77C2B0C
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectFootBall sceneEditObject) { }

	// RVA: 0x77C3324 Offset: 0x77C3324 VA: 0x77C3324 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x77C3380 Offset: 0x77C3380 VA: 0x77C3380 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x77C3484 Offset: 0x77C3484 VA: 0x77C3484 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77C361C Offset: 0x77C361C VA: 0x77C361C
	private void SetAttributeData(SceneEditObjectFootBall football, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77C38AC Offset: 0x77C38AC VA: 0x77C38AC
	public void .ctor() { }

	// RVA: 0x77C38B4 Offset: 0x77C38B4 VA: 0x77C38B4
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetDefaultUIData() { }

	// RVA: 0x77C38BC Offset: 0x77C38BC VA: 0x77C38BC
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetSceneEditObjectUIData(SceneEditObjectBase P0) { }

	// RVA: 0x77C38C4 Offset: 0x77C38C4 VA: 0x77C38C4
	public void <>iFixBaseProxy_ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase P0, List<ItemEditAttributeCacheValueBase> P1) { }
}

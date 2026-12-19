// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelConveyerCreater : MonoBehaviour // TypeDefIndex: 35447
{

	// Fields
	[Header("In Game Use")]
	public float StartMoment; // 0x20
	[Header("Quick Create Platform")]
	public int MaxPlatformNum; // 0x24
	public GameObject PlatformPrefab; // 0x28
	public Transform PlatformRoot; // 0x30
	public GameObject EmptyPointPrefab; // 0x38
	public Transform PointRoot; // 0x40
	public float TimeScalePara; // 0x48
	public List<GameObject> CacheList; // 0x50
	public List<LevelConveyerPlatform> PlatformList; // 0x58
	public List<GameObject> CachePointList; // 0x60
	public bool IsDebug; // 0x68
	[Header("For Fill Platform Para")]
	public float DirectSpeed; // 0x6C
	public float EdgeAngle; // 0x70
	public float EdgeOffset; // 0x74
	public Transform StartPoint; // 0x78
	public Transform EndPoint; // 0x80
	public Transform[] RectPoints; // 0x88
	public List<Transform> EdgePoints; // 0x90
	public Transform[] CentrePoints; // 0x98
	public float EdgeLength; // 0xA0
	public float EdgeMoveTime; // 0xA4
	public float EdgeSpeed; // 0xA8
	public float PerRoundTime; // 0xAC
	public float[] MoveTimeArray; // 0xB0

	// Methods

	// RVA: 0x62976C8 Offset: 0x62976C8 VA: 0x62976C8
	private void Start() { }

	// RVA: 0x6297B78 Offset: 0x6297B78 VA: 0x6297B78
	private Transform ODMOFMHMKCN() { }

	// RVA: 0x6297D0C Offset: 0x6297D0C VA: 0x6297D0C
	public void OnDrawGizmos() { }

	// RVA: 0x6297858 Offset: 0x6297858 VA: 0x6297858
	public void ChangeTriggerSizeForHippo() { }

	// RVA: 0x6299274 Offset: 0x6299274 VA: 0x6299274
	public void .ctor() { }
}

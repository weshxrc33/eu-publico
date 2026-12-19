// Dll : Assembly-CSharp.dll
// Namespace: 
public class LevelFlowConfig : MonoBehaviour // TypeDefIndex: 66
{

	// Fields
	public int LevelID; // 0x20
	public LIHNIPCJFEN LevelFinishType; // 0x24
	public float LevelTimeMinute; // 0x28
	public float LevelScore; // 0x2C
	[Header("RankScoreConifg-----------------------------")]
	public List<RankScore> RankScoreConifg; // 0x30
	[Header("LevelPlayerStartPoints-----------------------------")]
	public List<Transform> LevelPlayerStartPoints; // 0x38
	[Header("FinishTriggers-----------------------------")]
	public List<Collider> FinishTriggers; // 0x40
	[Header("KillZones-----------------------------")]
	public List<Collider> KillZones; // 0x48
	[Header("CheckPointTriggers-----------------------------")]
	public List<Collider> CheckPointTriggers; // 0x50

	// Methods

	// RVA: 0x15453F8 Offset: 0x15453F8 VA: 0x15453F8
	public void .ctor() { }
}

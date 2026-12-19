// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TrainingShootTargetArea : MonoBehaviour // TypeDefIndex: 13653
{

	// Fields
	public static TrainingShootTargetArea Instance; // 0x0
	public Transform[] areas; // 0x20
	public GameObject AirWall; // 0x28
	private TrainingShootTargetArea.BornArea[] bornAreas; // 0x30
	public Transform NormalTargetPos; // 0x38
	public Transform CanBeKilledTargetPos; // 0x40

	// Methods

	// RVA: 0x64DB4DC Offset: 0x64DB4DC VA: 0x64DB4DC
	private void Start() { }

	// RVA: 0x64DB870 Offset: 0x64DB870 VA: 0x64DB870
	private void OnDestroy() { }

	// RVA: 0x64DB8FC Offset: 0x64DB8FC VA: 0x64DB8FC
	public TrainingShootTargetArea.BornArea GetBornArea(uint value) { }

	// RVA: 0x64DB978 Offset: 0x64DB978 VA: 0x64DB978
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BornArea // TypeDefIndex: 13652
{

	// Fields
	public List<Transform> points; // 0x10

	// Methods

	// RVA: 0x64DB7E4 Offset: 0x64DB7E4 VA: 0x64DB7E4
	public void .ctor() { }
}

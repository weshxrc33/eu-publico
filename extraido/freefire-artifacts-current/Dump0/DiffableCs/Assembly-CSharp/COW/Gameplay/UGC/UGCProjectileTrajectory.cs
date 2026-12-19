// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCProjectileTrajectory : MonoBehaviour // TypeDefIndex: 33007
{

	// Fields
	private string m_EntityID; // 0x20
	private Vector3 m_StartPoint; // 0x28
	private Vector3 m_InitialVelocity; // 0x34
	private float m_CustomGravity; // 0x40
	private float m_DragCoefficient; // 0x44
	private Vector3 m_Acceleration; // 0x48
	private float m_DurationTimeS; // 0x54
	private List<object> m_LayerMask; // 0x58
	private string m_CustomMaterial; // 0x60
	private float m_Width; // 0x68
	private UGCProjectileTrajectoryRepItem m_RepItem; // 0x70
	private LineRenderer m_LineRenderer; // 0x78
	private UGCMaterial m_MaterialRes; // 0x80

	// Methods

	// RVA: 0x57F5C6C Offset: 0x57F5C6C VA: 0x57F5C6C
	public static UGCProjectileTrajectory Create(string entityID) { }

	// RVA: 0x57F63D0 Offset: 0x57F63D0 VA: 0x57F63D0
	public void OnDestroy() { }

	// RVA: 0x57F6524 Offset: 0x57F6524 VA: 0x57F6524
	private void ReleaseMaterialResource() { }

	// RVA: 0x57F65A8 Offset: 0x57F65A8 VA: 0x57F65A8
	private void OnStartPointChangeEvent(Vector3 startPoint) { }

	// RVA: 0x57F6FB0 Offset: 0x57F6FB0 VA: 0x57F6FB0
	private void OnInitialVelocityChangeEvent(Vector3 initialVelocity) { }

	// RVA: 0x57F7048 Offset: 0x57F7048 VA: 0x57F7048
	private void OnCustomGravityChangeEvent(float customGravity) { }

	// RVA: 0x57F70C0 Offset: 0x57F70C0 VA: 0x57F70C0
	private void OnDragCoefficientChangeEvent(float dragCoefficient) { }

	// RVA: 0x57F7138 Offset: 0x57F7138 VA: 0x57F7138
	private void OnAccelerationChangeEvent(Vector3 acceleration) { }

	// RVA: 0x57F71D0 Offset: 0x57F71D0 VA: 0x57F71D0
	private void OnDurationTimeMSChangeEvent(int durationTimeMS) { }

	// RVA: 0x57F7264 Offset: 0x57F7264 VA: 0x57F7264
	private void OnLayerMaskChangeEvent(List<object> layerMask) { }

	// RVA: 0x57F72DC Offset: 0x57F72DC VA: 0x57F72DC
	private void OnCustomMaterialChangeEvent(string customMaterial) { }

	// RVA: 0x57F7354 Offset: 0x57F7354 VA: 0x57F7354
	private void OnWidthChangeEvent(float width) { }

	// RVA: 0x57F6640 Offset: 0x57F6640 VA: 0x57F6640
	private void UpdateProjectileTrajectory() { }

	// RVA: 0x57F74A8 Offset: 0x57F74A8 VA: 0x57F74A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 33006
{

	// Fields
	public UGCProjectileTrajectory <>4__this; // 0x10
	public string materialUUID; // 0x18

	// Methods

	// RVA: 0x57F73E4 Offset: 0x57F73E4 VA: 0x57F73E4
	public void .ctor() { }

	// RVA: 0x57F74B0 Offset: 0x57F74B0 VA: 0x57F74B0
	internal void <UpdateProjectileTrajectory>b__0(bool succ, UGCMaterial resObj) { }
}

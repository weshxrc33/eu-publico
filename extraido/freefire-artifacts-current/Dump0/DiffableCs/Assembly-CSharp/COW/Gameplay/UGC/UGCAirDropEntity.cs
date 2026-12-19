// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAirDropEntity : MonoBehaviour // TypeDefIndex: 32982
{

	// Fields
	private UGCAirDropRepItem m_AirDropRepItem; // 0x20
	private UGCTransformRepItem m_TransformRepItem; // 0x28
	private GameObject m_SceneAirDropBar; // 0x30

	// Properties
	private Vector3 m_LocalPos { get; }
	private Quaternion m_LocalRot { get; }

	// Methods

	// RVA: 0x57CF454 Offset: 0x57CF454 VA: 0x57CF454
	private Vector3 get_m_LocalPos() { }

	// RVA: 0x57CF504 Offset: 0x57CF504 VA: 0x57CF504
	private Quaternion get_m_LocalRot() { }

	// RVA: 0x57CF5B4 Offset: 0x57CF5B4 VA: 0x57CF5B4
	public void LoadAirDropFlag() { }

	// RVA: 0x57CF7F4 Offset: 0x57CF7F4 VA: 0x57CF7F4
	private void OnDestroy() { }

	// RVA: 0x57CF944 Offset: 0x57CF944 VA: 0x57CF944
	private void AirDropStateChangeEvent(int value) { }

	// RVA: 0x57CFA78 Offset: 0x57CFA78 VA: 0x57CFA78
	private void LocalPositionChangeEvent(Vector3 vector) { }

	// RVA: 0x57CFBA0 Offset: 0x57CFBA0 VA: 0x57CFBA0
	private void LocalRotationQChangeEvent(Quaternion quaternion) { }

	// RVA: 0x57CFCD4 Offset: 0x57CFCD4 VA: 0x57CFCD4
	public static UGCAirDropEntity Create(string entityID) { }

	// RVA: 0x57CFFD8 Offset: 0x57CFFD8 VA: 0x57CFFD8
	public void .ctor() { }
}

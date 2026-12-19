// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHighlight : MonoBehaviour // TypeDefIndex: 32989
{

	// Fields
	private List<Renderer> m_MeshRenders; // 0x20
	private Dictionary<Renderer, Material[]> m_OriginalMats; // 0x28
	private Material m_ReplaceMat; // 0x30
	private bool m_HasInited; // 0x38
	private bool m_HasHighligted; // 0x39
	private bool m_IsAlwaysHighlight; // 0x3A

	// Methods

	// RVA: 0x57E0158 Offset: 0x57E0158 VA: 0x57E0158
	public void ResetHighlight() { }

	// RVA: 0x57E0388 Offset: 0x57E0388 VA: 0x57E0388
	public void SetHighlight() { }

	// RVA: 0x57E0CA4 Offset: 0x57E0CA4 VA: 0x57E0CA4
	public void SetIsAlwaysHighlight(bool isAlwaysHighlight) { }

	// RVA: 0x57E0AC4 Offset: 0x57E0AC4 VA: 0x57E0AC4
	private void GetReplaceMat() { }

	// RVA: 0x57E0658 Offset: 0x57E0658 VA: 0x57E0658
	private void InitMeshInfo() { }

	// RVA: 0x57E0D20 Offset: 0x57E0D20 VA: 0x57E0D20
	public void .ctor() { }
}

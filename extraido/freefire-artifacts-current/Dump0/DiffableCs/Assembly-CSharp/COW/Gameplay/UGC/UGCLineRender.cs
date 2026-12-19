// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLineRender : MonoBehaviour // TypeDefIndex: 32993
{

	// Fields
	private string m_EntityID; // 0x20
	private List<Vector3> m_Points; // 0x28
	private string m_CustomMaterial; // 0x30
	private float m_Width; // 0x38
	private UGCLineRenderEntityRepItem m_RepItem; // 0x40
	private LineRenderer m_LineRenderer; // 0x48
	private UGCMaterial m_MaterialRes; // 0x50

	// Methods

	// RVA: 0x57E2528 Offset: 0x57E2528 VA: 0x57E2528
	public static UGCLineRender Create(string entityID) { }

	// RVA: 0x57E2880 Offset: 0x57E2880 VA: 0x57E2880
	public void OnDestroy() { }

	// RVA: 0x57E29D4 Offset: 0x57E29D4 VA: 0x57E29D4
	private void ReleaseMaterialResource() { }

	// RVA: 0x57E2A58 Offset: 0x57E2A58 VA: 0x57E2A58
	private void OnPointsChangeEvent(List<object> points) { }

	// RVA: 0x57E2EE0 Offset: 0x57E2EE0 VA: 0x57E2EE0
	private void OnCustomMaterialChangeEvent(string customMaterial) { }

	// RVA: 0x57E2F58 Offset: 0x57E2F58 VA: 0x57E2F58
	private void OnWidthChangeEvent(float width) { }

	// RVA: 0x57E2BE0 Offset: 0x57E2BE0 VA: 0x57E2BE0
	private void UpdateLineRender() { }

	// RVA: 0x57E2FD8 Offset: 0x57E2FD8 VA: 0x57E2FD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32991
{

	// Fields
	public static readonly UGCLineRender.<>c <>9; // 0x0
	public static Converter<object, Vector3> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x57E2FE0 Offset: 0x57E2FE0 VA: 0x57E2FE0
	private static void .cctor() { }

	// RVA: 0x57E3044 Offset: 0x57E3044 VA: 0x57E3044
	public void .ctor() { }

	// RVA: 0x57E304C Offset: 0x57E304C VA: 0x57E304C
	internal Vector3 <OnPointsChangeEvent>b__10_0(object p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 32992
{

	// Fields
	public UGCLineRender <>4__this; // 0x10
	public string materialUUID; // 0x18

	// Methods

	// RVA: 0x57E2FD0 Offset: 0x57E2FD0 VA: 0x57E2FD0
	public void .ctor() { }

	// RVA: 0x57E30C4 Offset: 0x57E30C4 VA: 0x57E30C4
	internal void <UpdateLineRender>b__0(bool succ, UGCMaterial resObj) { }
}

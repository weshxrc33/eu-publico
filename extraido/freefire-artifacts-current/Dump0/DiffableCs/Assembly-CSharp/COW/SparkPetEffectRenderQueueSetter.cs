// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetEffectRenderQueueSetter : MonoBehaviour // TypeDefIndex: 15934
{

	// Fields
	[Header("Effect Root Objects")]
	public GameObject[] effectRoots; // 0x20
	[Header("RenderQueue Settings")]
	public int baseRenderQueue; // 0x28
	public bool applyOnStart; // 0x2C
	private bool m_HasApplied; // 0x2D
	private List<SparkPetEffectRenderQueueSetter.RendererQueueInfo> m_QueueInfoList; // 0x30

	// Methods

	// RVA: 0x1B500B4 Offset: 0x1B500B4 VA: 0x1B500B4
	private void Start() { }

	// RVA: 0x1B5012C Offset: 0x1B5012C VA: 0x1B5012C
	public void ApplyRenderQueue() { }

	// RVA: 0x1B50744 Offset: 0x1B50744 VA: 0x1B50744
	public void SetEffectRoots(GameObject[] roots) { }

	// RVA: 0x1B507B4 Offset: 0x1B507B4 VA: 0x1B507B4
	public void ResetState() { }

	// RVA: 0x1B5080C Offset: 0x1B5080C VA: 0x1B5080C
	public void ForceApply() { }

	// RVA: 0x1B508A4 Offset: 0x1B508A4 VA: 0x1B508A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RendererQueueInfo // TypeDefIndex: 15932
{

	// Fields
	public Material material; // 0x10
	public int originalQueue; // 0x18

	// Methods

	// RVA: 0x1B5073C Offset: 0x1B5073C VA: 0x1B5073C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15933
{

	// Fields
	public static readonly SparkPetEffectRenderQueueSetter.<>c <>9; // 0x0
	public static Comparison<SparkPetEffectRenderQueueSetter.RendererQueueInfo> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x1B508BC Offset: 0x1B508BC VA: 0x1B508BC
	private static void .cctor() { }

	// RVA: 0x1B50920 Offset: 0x1B50920 VA: 0x1B50920
	public void .ctor() { }

	// RVA: 0x1B50928 Offset: 0x1B50928 VA: 0x1B50928
	internal int <ApplyRenderQueue>b__7_0(SparkPetEffectRenderQueueSetter.RendererQueueInfo a, SparkPetEffectRenderQueueSetter.RendererQueueInfo b) { }
}

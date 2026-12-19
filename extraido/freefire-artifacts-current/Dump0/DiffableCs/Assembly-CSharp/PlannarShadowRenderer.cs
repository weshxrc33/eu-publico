// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlannarShadowRenderer : MonoBehaviour // TypeDefIndex: 753
{

	// Fields
	public CommandBuffer commandBuffer; // 0x20
	public Camera drawCamera; // 0x28
	public bool inconsistentCamera; // 0x30
	public PlannarShadowRenderer.OnPLShadowContainerChanged onContainerChanged; // 0x38

	// Methods

	// RVA: 0x6FAF15C Offset: 0x6FAF15C VA: 0x6FAF15C
	private void OnEnable() { }

	// RVA: 0x6FAF208 Offset: 0x6FAF208 VA: 0x6FAF208
	private void OnDisable() { }

	// RVA: 0x6FAF2B4 Offset: 0x6FAF2B4 VA: 0x6FAF2B4
	private void OnDestroy() { }

	// RVA: 0x6FAF334 Offset: 0x6FAF334 VA: 0x6FAF334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnPLShadowContainerChanged : MulticastDelegate // TypeDefIndex: 752
{

	// Methods

	// RVA: 0x6FAF5E8 Offset: 0x6FAF5E8 VA: 0x6FAF5E8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6FAF6FC Offset: 0x6FAF6FC VA: 0x6FAF6FC Slot: 13
	public virtual void Invoke(PlannarShadowRenderer shadowRenderer, bool isAdd);

	// RVA: 0x6FAF710 Offset: 0x6FAF710 VA: 0x6FAF710 Slot: 14
	public virtual IAsyncResult BeginInvoke(PlannarShadowRenderer shadowRenderer, bool isAdd, AsyncCallback callback, object object);

	// RVA: 0x6FAF7D4 Offset: 0x6FAF7D4 VA: 0x6FAF7D4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

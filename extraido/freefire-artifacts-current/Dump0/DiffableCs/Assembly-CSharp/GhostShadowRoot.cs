// Dll : Assembly-CSharp.dll
// Namespace: 
public class GhostShadowRoot : MonoBehaviour // TypeDefIndex: 294
{

	// Fields
	public GhostShadowRoot.onEffectFinsih OnEffectFinish; // 0x20
	[HideInInspector]
	public List<GhostShadowEffect> GhostEffectList; // 0x28
	[HideInInspector]
	public float EndTime; // 0x30
	private bool bActive; // 0x34

	// Properties
	public bool IsActive { get; }

	// Methods

	// RVA: 0x1FDA2DC Offset: 0x1FDA2DC VA: 0x1FDA2DC
	public bool get_IsActive() { }

	// RVA: 0x1FD9B7C Offset: 0x1FD9B7C VA: 0x1FD9B7C
	public void Active(float endTime) { }

	// RVA: 0x1FDA2E4 Offset: 0x1FDA2E4 VA: 0x1FDA2E4
	private void Update() { }

	// RVA: 0x1FD9D70 Offset: 0x1FD9D70 VA: 0x1FD9D70
	public void DisActive() { }

	// RVA: 0x1FDA424 Offset: 0x1FDA424 VA: 0x1FDA424
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class onEffectFinsih : MulticastDelegate // TypeDefIndex: 293
{

	// Methods

	// RVA: 0x1FD9B8C Offset: 0x1FD9B8C VA: 0x1FD9B8C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FDA508 Offset: 0x1FDA508 VA: 0x1FDA508 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1FDA51C Offset: 0x1FDA51C VA: 0x1FDA51C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1FDA574 Offset: 0x1FDA574 VA: 0x1FDA574 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LightNode_Shadow : PlanarShadowNode // TypeDefIndex: 817
{

	// Fields
	public Light m_light; // 0x20
	public LightNode_Shadow.LightNodeActiveChanged OnLightNodeChanged; // 0x28

	// Properties
	public Light light { get; set; }

	// Methods

	// RVA: 0x6FBB648 Offset: 0x6FBB648 VA: 0x6FBB648
	public Light get_light() { }

	// RVA: 0x6FBB650 Offset: 0x6FBB650 VA: 0x6FBB650
	public void set_light(Light value) { }

	// RVA: 0x6FBB754 Offset: 0x6FBB754 VA: 0x6FBB754 Slot: 6
	protected override void OnEnableDisable(bool isActive) { }

	// RVA: 0x6FBB678 Offset: 0x6FBB678 VA: 0x6FBB678
	private void Init() { }

	// RVA: 0x6FBB778 Offset: 0x6FBB778 VA: 0x6FBB778 Slot: 7
	protected override void OnDestroy() { }

	// RVA: 0x6FBB854 Offset: 0x6FBB854 VA: 0x6FBB854
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LightNodeActiveChanged : MulticastDelegate // TypeDefIndex: 816
{

	// Methods

	// RVA: 0x6FBBB08 Offset: 0x6FBBB08 VA: 0x6FBBB08
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6FBBC1C Offset: 0x6FBBC1C VA: 0x6FBBC1C Slot: 13
	public virtual void Invoke(LightNode_Shadow node, bool active);

	// RVA: 0x6FBBC30 Offset: 0x6FBBC30 VA: 0x6FBBC30 Slot: 14
	public virtual IAsyncResult BeginInvoke(LightNode_Shadow node, bool active, AsyncCallback callback, object object);

	// RVA: 0x6FBBCF4 Offset: 0x6FBBCF4 VA: 0x6FBBCF4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

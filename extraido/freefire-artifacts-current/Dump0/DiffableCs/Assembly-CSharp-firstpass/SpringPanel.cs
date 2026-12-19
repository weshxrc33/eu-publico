// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[RequireComponent(313649400499433700000000000000000000)]
[AddComponentMenu(Include = , Exclude = , mDeIceWallInside = , , ItemMaterialNode1_NoAlpha = , major = , Instrument = , None = )]
public class SpringPanel : MonoBehaviour // TypeDefIndex: 41635
{

	// Fields
	public static SpringPanel current; // 0x0
	public Vector3 target; // 0x20
	public float strength; // 0x2C
	public SpringPanel.OnFinished onFinished; // 0x30
	private UIPanel mPanel; // 0x38
	private Transform mTrans; // 0x40
	private UIScrollView mDrag; // 0x48

	// Methods

	// RVA: 0x14C5A14 Offset: 0x14C5A14 VA: 0x14C5A14
	private void Start() { }

	// RVA: 0x14C5AC4 Offset: 0x14C5AC4 VA: 0x14C5AC4
	private void Update() { }

	// RVA: 0x14C5AF4 Offset: 0x14C5AF4 VA: 0x14C5AF4 Slot: 4
	protected virtual void AdvanceTowardsPosition() { }

	// RVA: 0x14C5D3C Offset: 0x14C5D3C VA: 0x14C5D3C
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength) { }

	// RVA: 0x14C5E64 Offset: 0x14C5E64 VA: 0x14C5E64
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnFinished : MulticastDelegate // TypeDefIndex: 41634
{

	// Methods

	// RVA: 0x14C5F34 Offset: 0x14C5F34 VA: 0x14C5F34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14C5FD4 Offset: 0x14C5FD4 VA: 0x14C5FD4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x14C5FE8 Offset: 0x14C5FE8 VA: 0x14C5FE8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14C6040 Offset: 0x14C6040 VA: 0x14C6040 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

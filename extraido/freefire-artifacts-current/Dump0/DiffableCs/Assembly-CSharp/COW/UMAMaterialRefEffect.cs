// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UMAMaterialRefEffect : MonoBehaviour // TypeDefIndex: 32055
{

	// Fields
	private UMAMaterialRefEffect.Callback m_Callback; // 0x20
	protected HashSet<int> m_HoldOnType; // 0x28
	[HideInInspector]
	public Dictionary<int, MaterialRef> m_MaterialRefs; // 0x30
	protected List<UMAMaterialRefEffect.MonoBehaviourWithWardrobeType> m_Behaviours; // 0x38
	protected Renderer m_Renderer; // 0x40
	private Dictionary<int, int> m_TriggerEventId2Type; // 0x48

	// Methods

	// RVA: 0x54C36A0 Offset: 0x54C36A0 VA: 0x54C36A0
	public void AddTargets(int type, MaterialRef matRef) { }

	// RVA: 0x54C3804 Offset: 0x54C3804 VA: 0x54C3804
	public void CleanAllAnim() { }

	// RVA: 0x54C3AAC Offset: 0x54C3AAC VA: 0x54C3AAC
	public void CleanAnim(int type) { }

	// RVA: 0x54C3C10 Offset: 0x54C3C10 VA: 0x54C3C10
	public void ShowAnim(int type, bool addCall = false) { }

	// RVA: 0x54C4128 Offset: 0x54C4128 VA: 0x54C4128
	private void FindUMARenderer() { }

	// RVA: 0x54C4264 Offset: 0x54C4264 VA: 0x54C4264
	private void AddTargetComponent(int type, MaterialRef materialRef, Material[] mats) { }

	// RVA: 0x54C4F18 Offset: 0x54C4F18 VA: 0x54C4F18
	public void ShowAllAnim() { }

	// RVA: 0x54C4BD8 Offset: 0x54C4BD8 VA: 0x54C4BD8
	private bool FindMatchedMaterial(Material[] mats, string shaderName, string mainTextureName, out Material mat, out int materialIndex) { }

	// RVA: 0x54C5204 Offset: 0x54C5204 VA: 0x54C5204
	public void UpdateEffectVisiblityMaterial(int type, bool vis, bool reverse) { }

	[IDTag(0)]
	// RVA: 0x54C5290 Offset: 0x54C5290 VA: 0x54C5290
	public void UpdateEffectVisibility(int type, bool vis = true, bool simpleAct = true, bool reverse = false) { }

	[IDTag(1)]
	// RVA: 0x54C571C Offset: 0x54C571C VA: 0x54C571C
	public void UpdateEffectVisibility(bool vis = true) { }

	// RVA: 0x54C5AE0 Offset: 0x54C5AE0 VA: 0x54C5AE0
	public bool CheckTargetsExist(int type) { }

	// RVA: 0x54C5B90 Offset: 0x54C5B90 VA: 0x54C5B90
	public void RemoveTargets(int type, bool resetToForward) { }

	// RVA: 0x54C5CF8 Offset: 0x54C5CF8 VA: 0x54C5CF8
	public void Clear(int type) { }

	// RVA: 0x54C5E24 Offset: 0x54C5E24 VA: 0x54C5E24
	public void AddHoldOnType(int type) { }

	// RVA: 0x54C5EC4 Offset: 0x54C5EC4 VA: 0x54C5EC4
	public void RemoveHoldOnType(int type) { }

	// RVA: 0x54C5F64 Offset: 0x54C5F64 VA: 0x54C5F64
	public void AddEventDelegate(UMAMaterialRefEffect.Callback call) { }

	// RVA: 0x54C5FCC Offset: 0x54C5FCC VA: 0x54C5FCC
	private void OnStartPlay(TweenProperty tween) { }

	// RVA: 0x54C61D4 Offset: 0x54C61D4 VA: 0x54C61D4
	private void OnFinishPlay(TweenProperty tween) { }

	// RVA: 0x54C612C Offset: 0x54C612C VA: 0x54C612C
	private void PlayEffect(bool isStart, bool forward, int type) { }

	// RVA: 0x54C6334 Offset: 0x54C6334 VA: 0x54C6334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class Callback : MulticastDelegate // TypeDefIndex: 32051
{

	// Methods

	// RVA: 0x54C6554 Offset: 0x54C6554 VA: 0x54C6554
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x54C65F8 Offset: 0x54C65F8 VA: 0x54C65F8 Slot: 13
	public virtual void Invoke(bool isStart, bool forward, int type);

	// RVA: 0x54C660C Offset: 0x54C660C VA: 0x54C660C Slot: 14
	public virtual IAsyncResult BeginInvoke(bool isStart, bool forward, int type, AsyncCallback callback, object object);

	// RVA: 0x54C6704 Offset: 0x54C6704 VA: 0x54C6704 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SupportedMono // TypeDefIndex: 32052
{

	// Fields
	public int value__; // 0x0
	public const UMAMaterialRefEffect.SupportedMono TweenPropertyMono = 0;
	public const UMAMaterialRefEffect.SupportedMono UVSeqPlayerMono = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MonoBehaviourWithWardrobeType // TypeDefIndex: 32053
{

	// Fields
	public MonoBehaviour m_Behaviours; // 0x10
	public int m_Type; // 0x18
	public UMAMaterialRefEffect.SupportedMono m_MonoType; // 0x1C

	// Methods

	// RVA: 0x54C4E90 Offset: 0x54C4E90 VA: 0x54C4E90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 32054
{

	// Fields
	public TweenProperty tween; // 0x10
	public UMAMaterialRefEffect <>4__this; // 0x18

	// Methods

	// RVA: 0x54C4BD0 Offset: 0x54C4BD0 VA: 0x54C4BD0
	public void .ctor() { }

	// RVA: 0x54C6710 Offset: 0x54C6710 VA: 0x54C6710
	internal void <ShowAnim>b__0() { }

	// RVA: 0x54C6730 Offset: 0x54C6730 VA: 0x54C6730
	internal void <ShowAnim>b__1() { }
}

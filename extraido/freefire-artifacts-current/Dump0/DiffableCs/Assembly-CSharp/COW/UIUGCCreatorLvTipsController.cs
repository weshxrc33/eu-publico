// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCreatorLvTipsController : UIPopupWindowController // TypeDefIndex: 23682
{

	// Fields
	private const float m_HeightSpace = 40;
	private static UIUGCCreatorLvTipsController m_CurrentTips; // 0x0
	private UIUGCCreatorLvTipsView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private Texture m_DefaultTexture; // 0x100
	private UINetworkTexture m_NetworkTexture; // 0x108

	// Methods

	// RVA: 0x408AD60 Offset: 0x408AD60 VA: 0x408AD60
	public static ResourceID GetResourceID() { }

	// RVA: 0x40840E0 Offset: 0x40840E0 VA: 0x40840E0
	public static UIUGCCreatorLvTipsController ShowTips(Vector3 anchorPos, string title, string description, string textureUrl = "") { }

	// RVA: 0x408AE14 Offset: 0x408AE14 VA: 0x408AE14
	private static UIUGCCreatorLvTipsController OpenTipsController() { }

	// RVA: 0x408B184 Offset: 0x408B184 VA: 0x408B184 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x408B674 Offset: 0x408B674 VA: 0x408B674 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x408B7F0 Offset: 0x408B7F0 VA: 0x408B7F0 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x408B084 Offset: 0x408B084 VA: 0x408B084
	public void SetData(Vector3 anchorPos, string title, string description, string textureUrl = "") { }

	// RVA: 0x408B964 Offset: 0x408B964 VA: 0x408B964
	public void SetText(string title, string description) { }

	// RVA: 0x408BAB8 Offset: 0x408BAB8 VA: 0x408BAB8
	public void SetTextureUrl(string textureUrl) { }

	// RVA: 0x408BD6C Offset: 0x408BD6C VA: 0x408BD6C
	private void RestoreDefaultTexture() { }

	// RVA: 0x408B4C0 Offset: 0x408B4C0 VA: 0x408B4C0
	private void EnsureNetworkTexture() { }

	// RVA: 0x408B85C Offset: 0x408B85C VA: 0x408B85C
	private void PrepareForShow() { }

	[IteratorStateMachine]
	// RVA: 0x408BC84 Offset: 0x408BC84 VA: 0x408BC84
	private IEnumerator SetPosition(Vector3 anchorPos) { }

	// RVA: 0x408BE9C Offset: 0x408BE9C VA: 0x408BE9C
	public void .ctor() { }

	// RVA: 0x408BEA4 Offset: 0x408BEA4 VA: 0x408BEA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x408BEAC Offset: 0x408BEAC VA: 0x408BEAC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x408BEB4 Offset: 0x408BEB4 VA: 0x408BEB4
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23681
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCCreatorLvTipsController <>4__this; // 0x20
	public Vector3 anchorPos; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x408BE70 Offset: 0x408BE70 VA: 0x408BE70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x408BEBC Offset: 0x408BEBC VA: 0x408BEBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x408BEC0 Offset: 0x408BEC0 VA: 0x408BEC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x408C120 Offset: 0x408C120 VA: 0x408C120 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x408C128 Offset: 0x408C128 VA: 0x408C128 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x408C168 Offset: 0x408C168 VA: 0x408C168 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

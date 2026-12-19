// Dll : Assembly-CSharp.dll
// Namespace: 
public class RendererVisibilityNotifier : MonoBehaviour // TypeDefIndex: 755
{

	// Fields
	[CompilerGenerated]
	private Action<RendererVisibilityNotifier> BecameVisibleEvent; // 0x20
	[CompilerGenerated]
	private Action<RendererVisibilityNotifier> BecameInvisibleEvent; // 0x28

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FAF7E8 Offset: 0x6FAF7E8 VA: 0x6FAF7E8
	public void add_BecameVisibleEvent(Action<RendererVisibilityNotifier> value) { }

	[CompilerGenerated]
	// RVA: 0x6FAF89C Offset: 0x6FAF89C VA: 0x6FAF89C
	public void remove_BecameVisibleEvent(Action<RendererVisibilityNotifier> value) { }

	[CompilerGenerated]
	// RVA: 0x6FAF950 Offset: 0x6FAF950 VA: 0x6FAF950
	public void add_BecameInvisibleEvent(Action<RendererVisibilityNotifier> value) { }

	[CompilerGenerated]
	// RVA: 0x6FAFA04 Offset: 0x6FAFA04 VA: 0x6FAFA04
	public void remove_BecameInvisibleEvent(Action<RendererVisibilityNotifier> value) { }

	// RVA: 0x6FAFAB8 Offset: 0x6FAFAB8 VA: 0x6FAFAB8
	private void OnBecameVisible() { }

	// RVA: 0x6FAFAD8 Offset: 0x6FAFAD8 VA: 0x6FAFAD8
	private void OnBecameInvisible() { }

	// RVA: 0x6FAFAF8 Offset: 0x6FAFAF8 VA: 0x6FAFAF8
	public void .ctor() { }
}

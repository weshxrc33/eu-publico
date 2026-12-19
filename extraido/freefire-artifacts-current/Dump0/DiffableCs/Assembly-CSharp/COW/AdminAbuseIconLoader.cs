// Dll : Assembly-CSharp.dll
// Namespace: COW
internal static class AdminAbuseIconLoader // TypeDefIndex: 15671
{

	// Methods

	// RVA: 0x1A41948 Offset: 0x1A41948 VA: 0x1A41948
	public static AdminAbuseIconLoader.AsyncSpriteBinding BindSpriteAsync(UISprite sprite, ResourceID resourceID, Func<bool> validator, Action<bool> completed, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AsyncSpriteBinding // TypeDefIndex: 15669
{

	// Fields
	private uint m_Ticket; // 0x10
	private bool m_Completed; // 0x14
	private Action<bool> m_Callback; // 0x18
	internal Action CancelOperation; // 0x20

	// Properties
	internal bool Completed { get; }

	// Methods

	// RVA: 0x1A41EAC Offset: 0x1A41EAC VA: 0x1A41EAC
	internal void .ctor(Action<bool> callback) { }

	// RVA: 0x1A4200C Offset: 0x1A4200C VA: 0x1A4200C
	internal bool get_Completed() { }

	// RVA: 0x1A41FA4 Offset: 0x1A41FA4 VA: 0x1A41FA4
	internal void SetTicket(uint ticket) { }

	// RVA: 0x1A41EE0 Offset: 0x1A41EE0 VA: 0x1A41EE0
	internal void Complete(bool success) { }

	// RVA: 0x1A42064 Offset: 0x1A42064 VA: 0x1A42064
	public void Cancel() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1_0 // TypeDefIndex: 15670
{

	// Fields
	public AdminAbuseIconLoader.AsyncSpriteBinding binding; // 0x10
	public UISprite sprite; // 0x18
	public Func<bool> validator; // 0x20
	public UIUtils.SpriteScaleType scaleType; // 0x28
	public bool makePixelPerfect; // 0x2C
	public ResourceID requestedID; // 0x30

	// Methods

	// RVA: 0x1A41EA4 Offset: 0x1A41EA4 VA: 0x1A41EA4
	public void .ctor() { }

	// RVA: 0x1A42250 Offset: 0x1A42250 VA: 0x1A42250
	internal void <BindSpriteAsync>b__0(bool success) { }

	// RVA: 0x1A423BC Offset: 0x1A423BC VA: 0x1A423BC
	internal bool <BindSpriteAsync>b__1() { }

	// RVA: 0x1A424C8 Offset: 0x1A424C8 VA: 0x1A424C8
	internal void <BindSpriteAsync>b__2(Action cancel) { }

	// RVA: 0x1A42554 Offset: 0x1A42554 VA: 0x1A42554
	internal void <BindSpriteAsync>b__3(uint ignored, bool success, Object obj) { }
}

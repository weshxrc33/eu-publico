// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAvatarProfileLoveController : UIBaseController // TypeDefIndex: 19769
{

	// Fields
	private UIAvatarProfileLoveView m_View; // 0xB0
	private AvatarProfile m_avatarprofile; // 0xB8
	private uint m_avatarid; // 0xC0
	private float m_curtime; // 0xC4
	private bool m_IsAwaken; // 0xC8
	private AvatarProfile m_oriavatarprofile; // 0xD0
	private AvatarProfile m_awakenavatarprofile; // 0xD8
	private uint m_oriavatarid; // 0xE0
	private uint m_awakenavatarid; // 0xE4
	protected uint m_DelayCallID; // 0xE8

	// Methods

	// RVA: 0x2D74E48 Offset: 0x2D74E48 VA: 0x2D74E48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D74EF4 Offset: 0x2D74EF4 VA: 0x2D74EF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D75144 Offset: 0x2D75144 VA: 0x2D75144
	private void onLoveClick() { }

	// RVA: 0x2D75FD8 Offset: 0x2D75FD8 VA: 0x2D75FD8
	public void SetDataId(AvatarProfile profile) { }

	// RVA: 0x2D75910 Offset: 0x2D75910 VA: 0x2D75910
	private void RequestOriLove(uint avatarid, bool flag) { }

	// RVA: 0x2D75B54 Offset: 0x2D75B54 VA: 0x2D75B54
	private void RequestAwakenLove(uint avatarid, bool flag) { }

	// RVA: 0x2D75D98 Offset: 0x2D75D98 VA: 0x2D75D98
	private void RequestLove(bool flag) { }

	// RVA: 0x2D760E8 Offset: 0x2D760E8 VA: 0x2D760E8
	public void .ctor() { }

	// RVA: 0x2D76170 Offset: 0x2D76170 VA: 0x2D76170
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 19766
{

	// Fields
	public UIAvatarProfileLoveController <>4__this; // 0x10
	public bool flag; // 0x18

	// Methods

	// RVA: 0x2D760D0 Offset: 0x2D760D0 VA: 0x2D760D0
	public void .ctor() { }

	// RVA: 0x2D76178 Offset: 0x2D76178 VA: 0x2D76178
	internal void <RequestOriLove>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 19767
{

	// Fields
	public UIAvatarProfileLoveController <>4__this; // 0x10
	public bool flag; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x2D760D8 Offset: 0x2D760D8 VA: 0x2D760D8
	public void .ctor() { }

	// RVA: 0x2D761B0 Offset: 0x2D761B0 VA: 0x2D761B0
	internal void <RequestAwakenLove>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x2D764A0 Offset: 0x2D764A0 VA: 0x2D764A0
	internal void <RequestAwakenLove>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 19768
{

	// Fields
	public UIAvatarProfileLoveController <>4__this; // 0x10
	public bool flag; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x2D760E0 Offset: 0x2D760E0 VA: 0x2D760E0
	public void .ctor() { }

	// RVA: 0x2D764D4 Offset: 0x2D764D4 VA: 0x2D764D4
	internal void <RequestLove>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x2D767C4 Offset: 0x2D767C4 VA: 0x2D767C4
	internal void <RequestLove>b__1() { }
}

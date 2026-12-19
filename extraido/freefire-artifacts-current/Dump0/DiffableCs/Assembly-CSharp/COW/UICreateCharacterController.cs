// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICreateCharacterController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20278
{

	// Fields
	private UICreateCharacterView m_View; // 0xB0
	private UIFFLogoController m_UIFFLogoCtrl; // 0xB8
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0xC0
	private uint m_AvatarId; // 0xC8
	private const string m_EnterAnimName = "FF_Renamed_Admission_ani";
	private const string m_ExitAnimName = "FF_Renamed_Appearance_ani";
	private uint m_DelayCallFinishHide; // 0xCC
	private float m_FinishWaitingDuration; // 0xD0
	private string m_UserInputName; // 0xD8
	private uint m_AvatarIdTmp; // 0xE0
	private Color PlaceHolderColor; // 0xE4
	private ulong StartTimeStamp; // 0xF8

	// Methods

	// RVA: 0x2FFAAE0 Offset: 0x2FFAAE0 VA: 0x2FFAAE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FFAB8C Offset: 0x2FFAB8C VA: 0x2FFAB8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FFB1CC Offset: 0x2FFB1CC VA: 0x2FFB1CC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2FFB440 Offset: 0x2FFB440 VA: 0x2FFB440 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2FFB508 Offset: 0x2FFB508 VA: 0x2FFB508
	public void SetNickNameAndID(string nickName, ulong accountId) { }

	// RVA: 0x2FFB238 Offset: 0x2FFB238 VA: 0x2FFB238
	private void InitFFLogo() { }

	// RVA: 0x2FFB658 Offset: 0x2FFB658 VA: 0x2FFB658
	public void PlayEnterAnim() { }

	// RVA: 0x2FFB6F4 Offset: 0x2FFB6F4 VA: 0x2FFB6F4
	public void FinishAndClose() { }

	[IteratorStateMachine]
	// RVA: 0x2FFB95C Offset: 0x2FFB95C VA: 0x2FFB95C
	private IEnumerator CloseUICoroutine(float delay) { }

	// RVA: 0x2FFBA50 Offset: 0x2FFBA50 VA: 0x2FFBA50
	private void OnInputChange() { }

	// RVA: 0x2FFBCE0 Offset: 0x2FFBCE0 VA: 0x2FFBCE0
	private void SetNickNameErrMessage(string errMessage) { }

	// RVA: 0x2FFBE50 Offset: 0x2FFBE50 VA: 0x2FFBE50
	private void OnRegisterClick() { }

	// RVA: 0x2FFC21C Offset: 0x2FFC21C VA: 0x2FFC21C
	public void OnGenerateNickName(string nickName) { }

	// RVA: 0x2FFC298 Offset: 0x2FFC298 VA: 0x2FFC298
	public void OnErrorUsername(UiErrorUsernameContext ctx) { }

	// RVA: 0x2FFC580 Offset: 0x2FFC580 VA: 0x2FFC580
	private void OnUseClick() { }

	// RVA: 0x2FFC618 Offset: 0x2FFC618 VA: 0x2FFC618
	public void CreateRandomName() { }

	// RVA: 0x2FFC6CC Offset: 0x2FFC6CC VA: 0x2FFC6CC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2FFC7AC Offset: 0x2FFC7AC VA: 0x2FFC7AC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2FFC838 Offset: 0x2FFC838 VA: 0x2FFC838
	public void .ctor() { }

	// RVA: 0x2FFC8E0 Offset: 0x2FFC8E0 VA: 0x2FFC8E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FFC8E8 Offset: 0x2FFC8E8 VA: 0x2FFC8E8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2FFC8F0 Offset: 0x2FFC8F0 VA: 0x2FFC8F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ErrorNameType // TypeDefIndex: 20276
{

	// Fields
	public int value__; // 0x0
	public const UICreateCharacterController.ErrorNameType DuplicateName = 0;
	public const UICreateCharacterController.ErrorNameType DirtyName = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseUICoroutine>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20277
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UICreateCharacterController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FFBA24 Offset: 0x2FFBA24 VA: 0x2FFBA24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FFC8F8 Offset: 0x2FFC8F8 VA: 0x2FFC8F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FFC8FC Offset: 0x2FFC8FC VA: 0x2FFC8FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FFC9C4 Offset: 0x2FFC9C4 VA: 0x2FFC9C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FFC9CC Offset: 0x2FFC9CC VA: 0x2FFC9CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FFCA0C Offset: 0x2FFCA0C VA: 0x2FFCA0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

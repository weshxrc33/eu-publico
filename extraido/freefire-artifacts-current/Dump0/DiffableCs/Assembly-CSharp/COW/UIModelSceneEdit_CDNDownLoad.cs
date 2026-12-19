// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSceneEdit_CDNDownLoad : MonoBehaviour // TypeDefIndex: 13854
{

	// Fields
	public UIModelSceneEdit_CDNDownLoad.EDownLoadType downLoadType; // 0x20
	public EWorkshop.SlotType curSlotType; // 0x24
	public uint curSlotID; // 0x28
	public uint dstSlotID; // 0x2C
	public EWorkshop.SlotType dstSlotType; // 0x30
	public CSDownloadWorkshopRes workShopUrlRes; // 0x38
	public UIModelSceneEdit.EWorkshopDownloadType workshopDownloadType; // 0x40
	public Action callback; // 0x48
	private bool needTips; // 0x50
	public CSPreviewWorkshopCodeRes previewUrlRes; // 0x58
	public string code; // 0x60
	public CSAllowRecreateRes allowRecreateUrlRes; // 0x68
	public SceneEditSlotInfo srcInfo; // 0x70
	public SceneEditSlotInfo slotInfo; // 0x78
	public bool showDownloadPop; // 0x80
	private string m_lastDownLoadError; // 0x88
	public float downloadTimeElapsed; // 0x90

	// Methods

	// RVA: 0x6B56798 Offset: 0x6B56798 VA: 0x6B56798
	public static UIModelSceneEdit_CDNDownLoad DownloadOneFileWithRetry(string url, UIModelSceneEdit_CDNDownLoad.DownLoadSuccess suc) { }

	[IDTag(0)]
	// RVA: 0x6B56984 Offset: 0x6B56984 VA: 0x6B56984
	public static UIModelSceneEdit_CDNDownLoad BeginDownLoad(CSDownloadWorkshopRes urlRes, UIModelSceneEdit.EWorkshopDownloadType downloadType, EWorkshop.SlotType type, uint slotID, uint destId, EWorkshop.SlotType destType = 5, Action callback, bool needTips = true) { }

	[IDTag(1)]
	// RVA: 0x6B56BB4 Offset: 0x6B56BB4 VA: 0x6B56BB4
	public static UIModelSceneEdit_CDNDownLoad BeginDownLoad(CSPreviewWorkshopCodeRes urlRes, string code, UIModelSceneEdit_CDNDownLoad.EDownLoadType type = 1) { }

	[IDTag(2)]
	// RVA: 0x6B56D04 Offset: 0x6B56D04 VA: 0x6B56D04
	public static UIModelSceneEdit_CDNDownLoad BeginDownLoad(CSAllowRecreateRes urlRes, SceneEditSlotInfo srcInfo, uint destId) { }

	[IDTag(3)]
	// RVA: 0x6B56E60 Offset: 0x6B56E60 VA: 0x6B56E60
	public static UIModelSceneEdit_CDNDownLoad BeginDownLoad(CSAllowRecreateRes urlRes, uint slotID) { }

	[IteratorStateMachine]
	// RVA: 0x6B568A0 Offset: 0x6B568A0 VA: 0x6B568A0
	private IEnumerator DownLoadOneFileWithRetry(string url, UIModelSceneEdit_CDNDownLoad.DownLoadSuccess suc) { }

	[IteratorStateMachine]
	// RVA: 0x6B56B0C Offset: 0x6B56B0C VA: 0x6B56B0C
	private IEnumerator DownLoad() { }

	// RVA: 0x6B56FEC Offset: 0x6B56FEC VA: 0x6B56FEC
	private void NotifySucc(byte[] projectBytes, byte[] runtimeBytes, byte[] coverBytes) { }

	// RVA: 0x6B571B4 Offset: 0x6B571B4 VA: 0x6B571B4
	private void NotifyFail() { }

	// RVA: 0x6B57268 Offset: 0x6B57268 VA: 0x6B57268
	private void Update() { }

	// RVA: 0x6B57370 Offset: 0x6B57370 VA: 0x6B57370
	private void OnDestroy() { }

	// RVA: 0x6B5748C Offset: 0x6B5748C VA: 0x6B5748C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDownLoadType // TypeDefIndex: 13849
{

	// Fields
	public int value__; // 0x0
	public const UIModelSceneEdit_CDNDownLoad.EDownLoadType WorkShop = 0;
	public const UIModelSceneEdit_CDNDownLoad.EDownLoadType PreviewWorkShop = 1;
	public const UIModelSceneEdit_CDNDownLoad.EDownLoadType SecEdit = 2;
	public const UIModelSceneEdit_CDNDownLoad.EDownLoadType InGameSecEdit = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class DownLoadSuccess : MulticastDelegate // TypeDefIndex: 13850
{

	// Methods

	// RVA: 0x6B57588 Offset: 0x6B57588 VA: 0x6B57588
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6B5763C Offset: 0x6B5763C VA: 0x6B5763C Slot: 13
	public virtual void Invoke(byte[] b);

	// RVA: 0x6B57650 Offset: 0x6B57650 VA: 0x6B57650 Slot: 14
	public virtual IAsyncResult BeginInvoke(byte[] b, AsyncCallback callback, object object);

	// RVA: 0x6B576A0 Offset: 0x6B576A0 VA: 0x6B576A0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 13851
{

	// Fields
	public byte[] projectBytes; // 0x10
	public byte[] exportBytes; // 0x18
	public byte[] coverBytes; // 0x20

	// Methods

	// RVA: 0x6B576AC Offset: 0x6B576AC VA: 0x6B576AC
	public void .ctor() { }

	// RVA: 0x6B576B4 Offset: 0x6B576B4 VA: 0x6B576B4
	internal void <DownLoad>b__0(byte[] downLoadBytes) { }

	// RVA: 0x6B576BC Offset: 0x6B576BC VA: 0x6B576BC
	internal void <DownLoad>b__1(byte[] downLoadBytes) { }

	// RVA: 0x6B576C4 Offset: 0x6B576C4 VA: 0x6B576C4
	internal void <DownLoad>b__2(byte[] downLoadBytes) { }

	// RVA: 0x6B576CC Offset: 0x6B576CC VA: 0x6B576CC
	internal void <DownLoad>b__3(byte[] downLoadBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownLoad>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13852
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIModelSceneEdit_CDNDownLoad <>4__this; // 0x20
	private UIModelSceneEdit_CDNDownLoad.<>c__DisplayClass24_0 <>8__1; // 0x28
	private string <exportUrl>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6B56FC0 Offset: 0x6B56FC0 VA: 0x6B56FC0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6B576D4 Offset: 0x6B576D4 VA: 0x6B576D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6B576D8 Offset: 0x6B576D8 VA: 0x6B576D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6B57DD0 Offset: 0x6B57DD0 VA: 0x6B57DD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6B57DD8 Offset: 0x6B57DD8 VA: 0x6B57DD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6B57E18 Offset: 0x6B57E18 VA: 0x6B57E18 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownLoadOneFileWithRetry>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13853
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public UIModelSceneEdit_CDNDownLoad <>4__this; // 0x28
	public UIModelSceneEdit_CDNDownLoad.DownLoadSuccess suc; // 0x30
	private bool <isSucc>5__2; // 0x38
	private float <retryDuration>5__3; // 0x3C
	private int <retryCount>5__4; // 0x40
	private double <recordTime>5__5; // 0x48
	private UnityWebRequest <www>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6B56F94 Offset: 0x6B56F94 VA: 0x6B56F94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6B57E20 Offset: 0x6B57E20 VA: 0x6B57E20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6B57F24 Offset: 0x6B57F24 VA: 0x6B57F24 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x6B587D4 Offset: 0x6B587D4 VA: 0x6B587D4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x6B588E8 Offset: 0x6B588E8 VA: 0x6B588E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6B588F0 Offset: 0x6B588F0 VA: 0x6B588F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6B58930 Offset: 0x6B58930 VA: 0x6B58930 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

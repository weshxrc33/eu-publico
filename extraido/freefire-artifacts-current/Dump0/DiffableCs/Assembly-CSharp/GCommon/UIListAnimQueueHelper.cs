// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIListAnimQueueHelper : MonoBehaviour // TypeDefIndex: 39380
{

	// Fields
	public float PlayInterval; // 0x20
	public bool m_PlayItemInfiniteTime; // 0x24
	private bool m_PlayItemAnim; // 0x25
	private uint m_TotalItemCnt; // 0x28
	private float m_LastPlayTime; // 0x2C
	private int m_LastPlayIndex; // 0x30

	// Properties
	public bool PlayItemAnim { get; }

	// Methods

	// RVA: 0x72EC9BC Offset: 0x72EC9BC VA: 0x72EC9BC
	public bool get_PlayItemAnim() { }

	// RVA: 0x72E5534 Offset: 0x72E5534 VA: 0x72E5534
	public void PlayItemAnimQueue(UIEasyListItemController[] itemCtrls, uint totalItemCnt, int realIndex) { }

	// RVA: 0x72EC9C4 Offset: 0x72EC9C4 VA: 0x72EC9C4
	private void BeforeAnimReset(uint totalItemCnt, int realIndex) { }

	// RVA: 0x72ECBE4 Offset: 0x72ECBE4 VA: 0x72ECBE4
	private void Update() { }

	// RVA: 0x72ECC44 Offset: 0x72ECC44 VA: 0x72ECC44
	public void PlayListItemAnimQueue(UIListAnimQueueItem[] itemCtrls, uint totalItemCnt, int realIndex) { }

	// RVA: 0x72ECD9C Offset: 0x72ECD9C VA: 0x72ECD9C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x72ECDC0 Offset: 0x72ECDC0 VA: 0x72ECDC0
	private int <PlayItemAnimQueue>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x72ECDC8 Offset: 0x72ECDC8 VA: 0x72ECDC8
	private int <PlayListItemAnimQueue>b__11_0() { }
}

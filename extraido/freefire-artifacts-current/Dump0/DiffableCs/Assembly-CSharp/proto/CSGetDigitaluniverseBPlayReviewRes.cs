// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetDigitaluniverseBPlayReviewRes // TypeDefIndex: 9114
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetDigitaluniverseBPlayReviewRes.EventReviewData> event_review; // 0x10
	[ProtoMember(2)]
	public List<CSGetDigitaluniverseBPlayReviewRes.CollectionReviewData> collection_review; // 0x18
	[ProtoMember(3)]
	public List<CSGetDigitaluniverseBPlayReviewRes.ClothReviewData> cloth_review; // 0x20

	// Methods

	// RVA: 0x3CAC3B4 Offset: 0x3CAC3B4 VA: 0x3CAC3B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class EventReviewData // TypeDefIndex: 9111
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint signin_reward_times; // 0x14
	[ProtoMember(3)]
	public uint peakday_reward_times; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] event_data; // 0x20

	// Methods

	// RVA: 0x3CAC4E8 Offset: 0x3CAC4E8 VA: 0x3CAC4E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class CollectionReviewData // TypeDefIndex: 9112
{

	// Fields
	[ProtoMember(1)]
	public uint collection_id; // 0x10
	[ProtoMember(2)]
	public uint kills; // 0x14
	[ProtoMember(3)]
	public uint match_cnt; // 0x18
	[ProtoMember(4)]
	public uint booyah_cnt; // 0x1C
	[ProtoMember(5)]
	public uint headshot_cnt; // 0x20

	// Methods

	// RVA: 0x3CAC4F0 Offset: 0x3CAC4F0 VA: 0x3CAC4F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ClothReviewData // TypeDefIndex: 9113
{

	// Fields
	[ProtoMember(1)]
	public uint anniversary_order; // 0x10
	[ProtoMember(2)]
	public bool owned; // 0x14

	// Methods

	// RVA: 0x3CAC4F8 Offset: 0x3CAC4F8 VA: 0x3CAC4F8
	public void .ctor() { }
}

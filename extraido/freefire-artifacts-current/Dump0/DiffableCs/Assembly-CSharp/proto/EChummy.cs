// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EChummy // TypeDefIndex: 7163
{

	// Methods

	// RVA: 0x3A8DA24 Offset: 0x3A8DA24 VA: 0x3A8DA24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RequestType // TypeDefIndex: 7158
{

	// Fields
	public int value__; // 0x0
	public const EChummy.RequestType RequestType_NONE = 0;
	public const EChummy.RequestType RequestType_DISMISS_MENTORING_GRADUATE = 1;
	public const EChummy.RequestType RequestType_DISMISS_MENTORING_UNDERGRADUATE = 2;
	public const EChummy.RequestType RequestType_DISMISS_MENTORING_AUTO_BREAK = 3;
	public const EChummy.RequestType RequestType_Create_MENTORING_APPRENTICE = 1024;
	public const EChummy.RequestType RequestType_Create_MENTORING_ENROLL_STUDENT = 1025;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MultiRelationType // TypeDefIndex: 7159
{

	// Fields
	public int value__; // 0x0
	public const EChummy.MultiRelationType MultiRelationType_NONE = 0;
	public const EChummy.MultiRelationType MultiRelationType_MENTORING = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Role // TypeDefIndex: 7160
{

	// Fields
	public int value__; // 0x0
	public const EChummy.Role Role_NONE = 0;
	public const EChummy.Role Role_MENTORING_MENTOR = 1;
	public const EChummy.Role Role_MENTORING_STUDENT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RelationState // TypeDefIndex: 7161
{

	// Fields
	public int value__; // 0x0
	public const EChummy.RelationState RelationState_NONE = 0;
	public const EChummy.RelationState RelationState_DISMISS_WAIT = 1;
	public const EChummy.RelationState RelationState_DISMISS_DECLINED = 2;
	public const EChummy.RelationState RelationState_DISMISS_GRADUATE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AddIntimacyEventType // TypeDefIndex: 7162
{

	// Fields
	public int value__; // 0x0
	public const EChummy.AddIntimacyEventType AddIntimacyEventType_NONE = 0;
	public const EChummy.AddIntimacyEventType AddIntimacyEventType_ENDMATCH = 1;
	public const EChummy.AddIntimacyEventType AddIntimacyEventType_SENDGIFT = 2;
	public const EChummy.AddIntimacyEventType AddIntimacyEventType_BR_SEASONEND = 3;
	public const EChummy.AddIntimacyEventType AddIntimacyEventType_CS_SEASONEND = 4;
}

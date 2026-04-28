using System;

namespace EB.Net
{
	// Token: 0x020000D6 RID: 214
	public enum WebSocketCloseStatus
	{
		// Token: 0x040003F3 RID: 1011
		NormalClosure = 1000,
		// Token: 0x040003F4 RID: 1012
		EndpointUnavailable,
		// Token: 0x040003F5 RID: 1013
		ProtocolError,
		// Token: 0x040003F6 RID: 1014
		InvalidMessageType,
		// Token: 0x040003F7 RID: 1015
		Empty = 0,
		// Token: 0x040003F8 RID: 1016
		InvalidPayloadData = 1007,
		// Token: 0x040003F9 RID: 1017
		PolicyViolation,
		// Token: 0x040003FA RID: 1018
		MessageTooBig = 1004,
		// Token: 0x040003FB RID: 1019
		MandatoryExtension = 1010,
		// Token: 0x040003FC RID: 1020
		InternalServerError
	}
}

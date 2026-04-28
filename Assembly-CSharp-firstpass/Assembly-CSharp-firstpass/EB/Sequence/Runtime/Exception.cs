using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000105 RID: 261
	public class Exception : Exception
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x00025C90 File Offset: 0x00023E90
		public Exception(Node node, string message)
			: base(message)
		{
			this.Node = node;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00025CA0 File Offset: 0x00023EA0
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00025CA8 File Offset: 0x00023EA8
		public Node Node { get; set; }
	}
}

using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Library
{
	// Token: 0x02000097 RID: 151
	public class TWException : ApplicationException
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x0001369E File Offset: 0x0001189E
		public TWException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000136A8 File Offset: 0x000118A8
		public TWException(string message) : base(message)
		{
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000136B1 File Offset: 0x000118B1
		public TWException()
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000136B9 File Offset: 0x000118B9
		public TWException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}

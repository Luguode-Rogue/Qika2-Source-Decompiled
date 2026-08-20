using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000037 RID: 55
	[DataContract]
	[Serializable]
	public abstract class RestResponseMessage : RestData
	{
		// Token: 0x0600013D RID: 317
		public abstract Message GetMessage();
	}
}

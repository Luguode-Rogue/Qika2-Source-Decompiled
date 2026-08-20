using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000034 RID: 52
	[DataContract]
	[Serializable]
	public abstract class RestFunctionResult : RestData
	{
		// Token: 0x06000135 RID: 309
		public abstract FunctionResult GetFunctionResult();
	}
}

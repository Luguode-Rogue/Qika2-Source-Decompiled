using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000035 RID: 53
	[DataContract]
	[Serializable]
	public class RestObjectFunctionResult : RestFunctionResult
	{
		// Token: 0x06000137 RID: 311 RVA: 0x00003EE0 File Offset: 0x000020E0
		public override FunctionResult GetFunctionResult()
		{
			return this._functionResult;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00003EE8 File Offset: 0x000020E8
		public RestObjectFunctionResult()
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00003EF0 File Offset: 0x000020F0
		public RestObjectFunctionResult(FunctionResult functionResult)
		{
			this._functionResult = functionResult;
		}

		// Token: 0x04000063 RID: 99
		[DataMember]
		private FunctionResult _functionResult;
	}
}

using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000032 RID: 50
	[DataContract]
	[Serializable]
	public abstract class RestData
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00003DC1 File Offset: 0x00001FC1
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00003DC9 File Offset: 0x00001FC9
		[DataMember]
		public string TypeName { get; set; }

		// Token: 0x0600012C RID: 300 RVA: 0x00003DD2 File Offset: 0x00001FD2
		protected RestData()
		{
			this.TypeName = base.GetType().FullName;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00003DEB File Offset: 0x00001FEB
		public string SerializeAsJson()
		{
			return JsonConvert.SerializeObject(this);
		}
	}
}

using System;
using System.Reflection;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000065 RID: 101
	public abstract class MemberDefinition
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000EC99 File Offset: 0x0000CE99
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000ECA1 File Offset: 0x0000CEA1
		public MemberTypeId Id { get; private set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000ECAA File Offset: 0x0000CEAA
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0000ECB2 File Offset: 0x0000CEB2
		public MemberInfo MemberInfo { get; private set; }

		// Token: 0x0600035D RID: 861 RVA: 0x0000ECBB File Offset: 0x0000CEBB
		protected MemberDefinition(MemberInfo memberInfo, MemberTypeId id)
		{
			this.MemberInfo = memberInfo;
			this.Id = id;
		}

		// Token: 0x0600035E RID: 862
		public abstract Type GetMemberType();

		// Token: 0x0600035F RID: 863
		public abstract object GetValue(object target);
	}
}

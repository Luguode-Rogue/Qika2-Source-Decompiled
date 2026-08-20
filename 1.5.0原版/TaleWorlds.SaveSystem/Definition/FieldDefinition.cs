using System;
using System.Reflection;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000061 RID: 97
	public class FieldDefinition : MemberDefinition
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000E9FC File Offset: 0x0000CBFC
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000EA04 File Offset: 0x0000CC04
		public FieldInfo FieldInfo { get; private set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000EA0D File Offset: 0x0000CC0D
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0000EA15 File Offset: 0x0000CC15
		public SaveableFieldAttribute SaveableFieldAttribute { get; private set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000EA1E File Offset: 0x0000CC1E
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000EA26 File Offset: 0x0000CC26
		public GetFieldValueDelegate GetFieldValueMethod { get; private set; }

		// Token: 0x06000348 RID: 840 RVA: 0x0000EA2F File Offset: 0x0000CC2F
		public FieldDefinition(FieldInfo fieldInfo, MemberTypeId id) : base(fieldInfo, id)
		{
			this.FieldInfo = fieldInfo;
			this.SaveableFieldAttribute = fieldInfo.GetCustomAttribute<SaveableFieldAttribute>();
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		public override Type GetMemberType()
		{
			return this.FieldInfo.FieldType;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000EA5C File Offset: 0x0000CC5C
		public override object GetValue(object target)
		{
			object result;
			if (this.GetFieldValueMethod != null)
			{
				result = this.GetFieldValueMethod(target);
			}
			else
			{
				result = this.FieldInfo.GetValue(target);
			}
			return result;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000EA8E File Offset: 0x0000CC8E
		public void InitializeForAutoGeneration(GetFieldValueDelegate getFieldValueMethod)
		{
			this.GetFieldValueMethod = getFieldValueMethod;
		}
	}
}

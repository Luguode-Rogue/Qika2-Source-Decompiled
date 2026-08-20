using System;
using System.Reflection;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000067 RID: 103
	public class PropertyDefinition : MemberDefinition
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000EDD5 File Offset: 0x0000CFD5
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000EDDD File Offset: 0x0000CFDD
		public PropertyInfo PropertyInfo { get; private set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000EDE6 File Offset: 0x0000CFE6
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0000EDEE File Offset: 0x0000CFEE
		public SaveablePropertyAttribute SaveablePropertyAttribute { get; private set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000EDF7 File Offset: 0x0000CFF7
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000EDFF File Offset: 0x0000CFFF
		public MethodInfo GetMethod { get; private set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000EE08 File Offset: 0x0000D008
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000EE10 File Offset: 0x0000D010
		public MethodInfo SetMethod { get; private set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000EE19 File Offset: 0x0000D019
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000EE21 File Offset: 0x0000D021
		public GetPropertyValueDelegate GetPropertyValueMethod { get; private set; }

		// Token: 0x06000372 RID: 882 RVA: 0x0000EE2C File Offset: 0x0000D02C
		public PropertyDefinition(PropertyInfo propertyInfo, MemberTypeId id) : base(propertyInfo, id)
		{
			this.PropertyInfo = propertyInfo;
			this.SaveablePropertyAttribute = propertyInfo.GetCustomAttribute<SaveablePropertyAttribute>();
			this.SetMethod = this.PropertyInfo.GetSetMethod(true);
			if (this.SetMethod == null && this.PropertyInfo.DeclaringType != null)
			{
				PropertyInfo property = this.PropertyInfo.DeclaringType.GetProperty(this.PropertyInfo.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null)
				{
					this.SetMethod = property.GetSetMethod(true);
				}
			}
			if (this.SetMethod == null)
			{
				Debug.FailedAssert(string.Concat(new string[]
				{
					"Property ",
					this.PropertyInfo.Name,
					" at Type ",
					this.PropertyInfo.DeclaringType.FullName,
					" does not have setter method."
				}), "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.SaveSystem\\Definition\\PropertyDefinition.cs", ".ctor", 39);
				throw new Exception(string.Concat(new string[]
				{
					"Property ",
					this.PropertyInfo.Name,
					" at Type ",
					this.PropertyInfo.DeclaringType.FullName,
					" does not have setter method."
				}));
			}
			this.GetMethod = this.PropertyInfo.GetGetMethod(true);
			if (this.GetMethod == null && this.PropertyInfo.DeclaringType != null)
			{
				PropertyInfo property2 = this.PropertyInfo.DeclaringType.GetProperty(this.PropertyInfo.Name);
				if (property2 != null)
				{
					this.GetMethod = property2.GetGetMethod(true);
				}
			}
			if (this.GetMethod == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Property ",
					this.PropertyInfo.Name,
					" at Type ",
					this.PropertyInfo.DeclaringType.FullName,
					" does not have getter method."
				}));
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000F028 File Offset: 0x0000D228
		public override Type GetMemberType()
		{
			return this.PropertyInfo.PropertyType;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000F038 File Offset: 0x0000D238
		public override object GetValue(object target)
		{
			object result;
			if (this.GetPropertyValueMethod != null)
			{
				result = this.GetPropertyValueMethod(target);
			}
			else
			{
				result = this.GetMethod.Invoke(target, new object[0]);
			}
			return result;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000F070 File Offset: 0x0000D270
		public void InitializeForAutoGeneration(GetPropertyValueDelegate getPropertyValueMethod)
		{
			this.GetPropertyValueMethod = getPropertyValueMethod;
		}
	}
}

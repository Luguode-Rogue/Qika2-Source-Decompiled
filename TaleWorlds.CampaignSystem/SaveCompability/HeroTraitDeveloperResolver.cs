using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;
using TaleWorlds.SaveSystem.Resolvers;

namespace TaleWorlds.CampaignSystem.SaveCompability
{
	// Token: 0x020000DA RID: 218
	public class HeroTraitDeveloperResolver : IConflictResolver
	{
		// Token: 0x06001503 RID: 5379 RVA: 0x0006247B File Offset: 0x0006067B
		public bool IsApplicable(ApplicationVersion version)
		{
			return version != ApplicationVersion.Empty && version.IsOlderThan(ApplicationVersion.FromString("v1.3.0", 0));
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0006249E File Offset: 0x0006069E
		public MemberTypeId GetFieldMemberWithId(MemberTypeId memberTypeId)
		{
			if (memberTypeId == new MemberTypeId(3, 10))
			{
				return new MemberTypeId(TypeDefinitionBase.GetClassLevel(this.GetNewType()), 10);
			}
			return MemberTypeId.Invalid;
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x000624C8 File Offset: 0x000606C8
		public Type GetNewType()
		{
			return typeof(PropertyOwner<PropertyObject>);
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000624D4 File Offset: 0x000606D4
		public MemberTypeId GetPropertyMemberWithId(MemberTypeId memberTypeId)
		{
			return MemberTypeId.Invalid;
		}
	}
}

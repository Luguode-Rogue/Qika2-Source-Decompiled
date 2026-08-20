using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;
using TaleWorlds.SaveSystem.Resolvers;

namespace TaleWorlds.CampaignSystem.SaveCompability
{
	// Token: 0x020000D5 RID: 213
	public class CharacterAttributesResolver : IConflictResolver
	{
		// Token: 0x060014ED RID: 5357 RVA: 0x000621E9 File Offset: 0x000603E9
		public bool IsApplicable(ApplicationVersion version)
		{
			return version != ApplicationVersion.Empty && version.IsOlderThan(ApplicationVersion.FromString("v1.3.0", 0));
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x0006220C File Offset: 0x0006040C
		public MemberTypeId GetFieldMemberWithId(MemberTypeId memberTypeId)
		{
			if (memberTypeId == new MemberTypeId(3, 10))
			{
				return new MemberTypeId(TypeDefinitionBase.GetClassLevel(this.GetNewType()), 10);
			}
			return MemberTypeId.Invalid;
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00062236 File Offset: 0x00060436
		public Type GetNewType()
		{
			return typeof(PropertyOwner<CharacterAttribute>);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00062242 File Offset: 0x00060442
		public MemberTypeId GetPropertyMemberWithId(MemberTypeId memberTypeId)
		{
			return MemberTypeId.Invalid;
		}
	}
}

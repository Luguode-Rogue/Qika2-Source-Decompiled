using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E0 RID: 736
	public class MonsterMissionDataCreator : IMonsterMissionDataCreator
	{
		// Token: 0x06002AFF RID: 11007 RVA: 0x000A6156 File Offset: 0x000A4356
		IMonsterMissionData IMonsterMissionDataCreator.CreateMonsterMissionData(Monster monster)
		{
			return new MonsterMissionData(monster);
		}
	}
}

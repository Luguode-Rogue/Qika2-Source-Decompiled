using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000293 RID: 659
	public abstract class MissionLogic : MissionBehavior
	{
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x000869E2 File Offset: 0x00084BE2
		public override MissionBehaviorType BehaviorType
		{
			get
			{
				return MissionBehaviorType.Logic;
			}
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000869E5 File Offset: 0x00084BE5
		public virtual InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = true;
			return null;
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000869EB File Offset: 0x00084BEB
		public virtual bool MissionEnded(ref MissionResult missionResult)
		{
			return false;
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000869EE File Offset: 0x00084BEE
		public virtual void OnBattleEnded()
		{
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000869F0 File Offset: 0x00084BF0
		public virtual void ShowBattleResults()
		{
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000869F2 File Offset: 0x00084BF2
		public virtual void OnRetreatMission()
		{
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000869F4 File Offset: 0x00084BF4
		public virtual void OnSurrenderMission()
		{
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000869F6 File Offset: 0x00084BF6
		public virtual void OnAutoDeployTeam(Team team)
		{
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000869F8 File Offset: 0x00084BF8
		public virtual List<EquipmentElement> GetExtraEquipmentElementsForCharacter(BasicCharacterObject character, bool getAllEquipments = false)
		{
			return null;
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000869FB File Offset: 0x00084BFB
		public virtual void OnMissionResultReady(MissionResult missionResult)
		{
		}
	}
}

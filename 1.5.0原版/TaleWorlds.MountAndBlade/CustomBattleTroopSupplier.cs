using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200020E RID: 526
	public class CustomBattleTroopSupplier : IMissionTroopSupplier
	{
		// Token: 0x06001E93 RID: 7827 RVA: 0x00069108 File Offset: 0x00067308
		public CustomBattleTroopSupplier(CustomBattleCombatant customBattleCombatant, bool isPlayerSide, bool isPlayerGeneral, bool isSallyOut, Func<BasicCharacterObject, bool> customAllocationConditions = null)
		{
			this._customBattleCombatant = customBattleCombatant;
			this._customAllocationConditions = customAllocationConditions;
			this._isPlayerSide = isPlayerSide;
			this._isPlayerGeneral = (isPlayerSide && isPlayerGeneral);
			this._isSallyOut = isSallyOut;
			this.ArrangePriorities();
			this._nextTroopRank = 0;
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x00069158 File Offset: 0x00067358
		private void ArrangePriorities()
		{
			this._characters = new PriorityQueue<float, BasicCharacterObject>(new GenericComparer<float>());
			int[] array = new int[8];
			int[] array2 = new int[8];
			int i;
			int j;
			for (i = 0; i < 8; i = j + 1)
			{
				array[i] = this._customBattleCombatant.Characters.Count((BasicCharacterObject character) => character.DefaultFormationClass == (FormationClass)i);
				j = i;
			}
			UnitSpawnPrioritizations unitSpawnPrioritization = this._isPlayerSide ? Game.Current.UnitSpawnPrioritization : UnitSpawnPrioritizations.HighLevel;
			int troopCountTotal = array.Sum();
			float num = 1000f;
			foreach (BasicCharacterObject basicCharacterObject in this._customBattleCombatant.Characters)
			{
				FormationClass formationClass = basicCharacterObject.GetFormationClass();
				float priority;
				if (this._isSallyOut)
				{
					priority = this.GetSallyOutAmbushProbabilityOfTroop(basicCharacterObject, troopCountTotal, ref num);
				}
				else
				{
					priority = this.GetDefaultProbabilityOfTroop(basicCharacterObject, troopCountTotal, unitSpawnPrioritization, ref num, ref array, ref array2);
				}
				array[(int)formationClass]--;
				array2[(int)formationClass]++;
				this._characters.Enqueue(priority, basicCharacterObject);
			}
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x000692A4 File Offset: 0x000674A4
		private float GetSallyOutAmbushProbabilityOfTroop(BasicCharacterObject character, int troopCountTotal, ref float heroProbability)
		{
			float num = 0f;
			if (character.IsHero)
			{
				float num2 = heroProbability;
				heroProbability = num2 - 1f;
				num = num2;
			}
			else
			{
				num += (float)character.Level;
				if (character.HasMount())
				{
					num += 100f;
				}
			}
			return num;
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x000692EC File Offset: 0x000674EC
		private float GetDefaultProbabilityOfTroop(BasicCharacterObject character, int troopCountTotal, UnitSpawnPrioritizations unitSpawnPrioritization, ref float heroProbability, ref int[] troopCountByFormationType, ref int[] enqueuedTroopCountByFormationType)
		{
			FormationClass formationClass = character.GetFormationClass();
			float num = (float)troopCountByFormationType[(int)formationClass] / (float)((unitSpawnPrioritization == UnitSpawnPrioritizations.Homogeneous) ? (enqueuedTroopCountByFormationType[(int)formationClass] + 1) : troopCountTotal);
			float num2;
			if (!character.IsHero)
			{
				num2 = num;
			}
			else
			{
				float num3 = heroProbability;
				heroProbability = num3 - 1f;
				num2 = num3;
			}
			float num4 = num2;
			if (!character.IsHero && (unitSpawnPrioritization == UnitSpawnPrioritizations.HighLevel || unitSpawnPrioritization == UnitSpawnPrioritizations.LowLevel))
			{
				num4 += (float)character.Level;
				if (unitSpawnPrioritization == UnitSpawnPrioritizations.LowLevel)
				{
					num4 *= -1f;
				}
			}
			return num4;
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0006935C File Offset: 0x0006755C
		public IEnumerable<IAgentOriginBase> SupplyTroops(int numberToAllocate)
		{
			List<BasicCharacterObject> list = this.AllocateTroops(numberToAllocate);
			CustomBattleAgentOrigin[] array = new CustomBattleAgentOrigin[list.Count];
			this._numAllocated += list.Count;
			for (int i = 0; i < array.Length; i++)
			{
				UniqueTroopDescriptor uniqueNo = new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed);
				CustomBattleAgentOrigin[] array2 = array;
				int num = i;
				CustomBattleCombatant customBattleCombatant = this._customBattleCombatant;
				BasicCharacterObject characterObject = list[i];
				bool isPlayerSide = this._isPlayerSide;
				int nextTroopRank = this._nextTroopRank;
				this._nextTroopRank = nextTroopRank + 1;
				array2[num] = new CustomBattleAgentOrigin(customBattleCombatant, characterObject, this, isPlayerSide, nextTroopRank, uniqueNo);
			}
			if (array.Length < numberToAllocate)
			{
				this._anyTroopRemainsToBeSupplied = false;
			}
			return array;
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x000693F0 File Offset: 0x000675F0
		public IAgentOriginBase SupplyOneTroop()
		{
			BasicCharacterObject basicCharacterObject = this.AllocateTroop();
			if (basicCharacterObject != null)
			{
				UniqueTroopDescriptor uniqueNo = new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed);
				CustomBattleCombatant customBattleCombatant = this._customBattleCombatant;
				BasicCharacterObject characterObject = basicCharacterObject;
				bool isPlayerSide = this._isPlayerSide;
				int nextTroopRank = this._nextTroopRank;
				this._nextTroopRank = nextTroopRank + 1;
				return new CustomBattleAgentOrigin(customBattleCombatant, characterObject, this, isPlayerSide, nextTroopRank, uniqueNo);
			}
			this._anyTroopRemainsToBeSupplied = false;
			return null;
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x00069448 File Offset: 0x00067648
		public IEnumerable<IAgentOriginBase> GetAllTroops()
		{
			CustomBattleAgentOrigin[] array = new CustomBattleAgentOrigin[this._customBattleCombatant.Characters.Count<BasicCharacterObject>()];
			int num = 0;
			foreach (BasicCharacterObject characterObject in this._customBattleCombatant.Characters)
			{
				array[num] = new CustomBattleAgentOrigin(this._customBattleCombatant, characterObject, this, this._isPlayerSide, -1, default(UniqueTroopDescriptor));
				num++;
			}
			return array;
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x000694D4 File Offset: 0x000676D4
		public BasicCharacterObject GetGeneralCharacter()
		{
			return this._customBattleCombatant.General;
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x000694E4 File Offset: 0x000676E4
		private List<BasicCharacterObject> AllocateTroops(int numberToAllocate)
		{
			if (numberToAllocate > this._characters.Count)
			{
				numberToAllocate = this._characters.Count;
			}
			List<BasicCharacterObject> list = new List<BasicCharacterObject>();
			while (numberToAllocate > 0 && this._characters.Count > 0)
			{
				BasicCharacterObject basicCharacterObject = this._characters.DequeueValue();
				if (this._customAllocationConditions == null || this._customAllocationConditions(basicCharacterObject))
				{
					list.Add(basicCharacterObject);
					numberToAllocate--;
				}
			}
			return list;
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x00069558 File Offset: 0x00067758
		private BasicCharacterObject AllocateTroop()
		{
			BasicCharacterObject result = null;
			while (this._characters.Count > 0)
			{
				BasicCharacterObject basicCharacterObject = this._characters.DequeueValue();
				if (this._customAllocationConditions == null || this._customAllocationConditions(basicCharacterObject))
				{
					result = basicCharacterObject;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0006959E File Offset: 0x0006779E
		public void OnTroopWounded()
		{
			this._numWounded++;
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x000695AE File Offset: 0x000677AE
		public void OnTroopKilled()
		{
			this._numKilled++;
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x000695BE File Offset: 0x000677BE
		public void OnTroopRouted()
		{
			this._numRouted++;
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000695CE File Offset: 0x000677CE
		public int NumRemovedTroops
		{
			get
			{
				return this._numWounded + this._numKilled + this._numRouted;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x000695E4 File Offset: 0x000677E4
		public int NumTroopsNotSupplied
		{
			get
			{
				return this._characters.Count - this._numAllocated;
			}
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x000695F8 File Offset: 0x000677F8
		public int GetNumberOfPlayerControllableTroops()
		{
			return this._customBattleCombatant.CountOfCharacters;
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x00069605 File Offset: 0x00067805
		public bool AnyTroopRemainsToBeSupplied
		{
			get
			{
				return this._anyTroopRemainsToBeSupplied;
			}
		}

		// Token: 0x04000A71 RID: 2673
		private readonly CustomBattleCombatant _customBattleCombatant;

		// Token: 0x04000A72 RID: 2674
		private PriorityQueue<float, BasicCharacterObject> _characters;

		// Token: 0x04000A73 RID: 2675
		private int _numAllocated;

		// Token: 0x04000A74 RID: 2676
		private int _numWounded;

		// Token: 0x04000A75 RID: 2677
		private int _numKilled;

		// Token: 0x04000A76 RID: 2678
		private int _numRouted;

		// Token: 0x04000A77 RID: 2679
		private Func<BasicCharacterObject, bool> _customAllocationConditions;

		// Token: 0x04000A78 RID: 2680
		private bool _anyTroopRemainsToBeSupplied = true;

		// Token: 0x04000A79 RID: 2681
		private readonly bool _isPlayerSide;

		// Token: 0x04000A7A RID: 2682
		private readonly bool _isPlayerGeneral;

		// Token: 0x04000A7B RID: 2683
		private readonly bool _isSallyOut;

		// Token: 0x04000A7C RID: 2684
		private int _nextTroopRank;
	}
}

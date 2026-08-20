using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200038F RID: 911
	public static class SkinVoiceManager
	{
		// Token: 0x0600347D RID: 13437 RVA: 0x000D8B05 File Offset: 0x000D6D05
		public static int GetVoiceDefinitionCountWithMonsterSoundAndCollisionInfoClassName(string className)
		{
			return MBAPI.IMBVoiceManager.GetVoiceDefinitionCountWithMonsterSoundAndCollisionInfoClassName(className);
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x000D8B12 File Offset: 0x000D6D12
		public static void GetVoiceDefinitionListWithMonsterSoundAndCollisionInfoClassName(string className, int[] definitionIndices)
		{
			MBAPI.IMBVoiceManager.GetVoiceDefinitionListWithMonsterSoundAndCollisionInfoClassName(className, definitionIndices);
		}

		// Token: 0x02000665 RID: 1637
		public enum CombatVoiceNetworkPredictionType
		{
			// Token: 0x040021E7 RID: 8679
			Prediction,
			// Token: 0x040021E8 RID: 8680
			OwnerPrediction,
			// Token: 0x040021E9 RID: 8681
			NoPrediction
		}

		// Token: 0x02000666 RID: 1638
		public struct SkinVoiceType
		{
			// Token: 0x17000AE0 RID: 2784
			// (get) Token: 0x060040FB RID: 16635 RVA: 0x000FB3CD File Offset: 0x000F95CD
			// (set) Token: 0x060040FC RID: 16636 RVA: 0x000FB3D5 File Offset: 0x000F95D5
			public string TypeID { get; private set; }

			// Token: 0x17000AE1 RID: 2785
			// (get) Token: 0x060040FD RID: 16637 RVA: 0x000FB3DE File Offset: 0x000F95DE
			// (set) Token: 0x060040FE RID: 16638 RVA: 0x000FB3E6 File Offset: 0x000F95E6
			public int Index { get; private set; }

			// Token: 0x060040FF RID: 16639 RVA: 0x000FB3EF File Offset: 0x000F95EF
			public SkinVoiceType(string typeID)
			{
				this.TypeID = typeID;
				this.Index = MBAPI.IMBVoiceManager.GetVoiceTypeIndex(typeID);
			}

			// Token: 0x06004100 RID: 16640 RVA: 0x000FB409 File Offset: 0x000F9609
			public TextObject GetName()
			{
				return GameTexts.FindText("str_taunt_name", this.TypeID);
			}
		}

		// Token: 0x02000667 RID: 1639
		public static class VoiceType
		{
			// Token: 0x040021EC RID: 8684
			public static readonly SkinVoiceManager.SkinVoiceType Grunt = new SkinVoiceManager.SkinVoiceType("Grunt");

			// Token: 0x040021ED RID: 8685
			public static readonly SkinVoiceManager.SkinVoiceType Jump = new SkinVoiceManager.SkinVoiceType("Jump");

			// Token: 0x040021EE RID: 8686
			public static readonly SkinVoiceManager.SkinVoiceType Yell = new SkinVoiceManager.SkinVoiceType("Yell");

			// Token: 0x040021EF RID: 8687
			public static readonly SkinVoiceManager.SkinVoiceType Pain = new SkinVoiceManager.SkinVoiceType("Pain");

			// Token: 0x040021F0 RID: 8688
			public static readonly SkinVoiceManager.SkinVoiceType Death = new SkinVoiceManager.SkinVoiceType("Death");

			// Token: 0x040021F1 RID: 8689
			public static readonly SkinVoiceManager.SkinVoiceType Stun = new SkinVoiceManager.SkinVoiceType("Stun");

			// Token: 0x040021F2 RID: 8690
			public static readonly SkinVoiceManager.SkinVoiceType Fear = new SkinVoiceManager.SkinVoiceType("Fear");

			// Token: 0x040021F3 RID: 8691
			public static readonly SkinVoiceManager.SkinVoiceType Climb = new SkinVoiceManager.SkinVoiceType("Climb");

			// Token: 0x040021F4 RID: 8692
			public static readonly SkinVoiceManager.SkinVoiceType Focus = new SkinVoiceManager.SkinVoiceType("Focus");

			// Token: 0x040021F5 RID: 8693
			public static readonly SkinVoiceManager.SkinVoiceType Debacle = new SkinVoiceManager.SkinVoiceType("Debacle");

			// Token: 0x040021F6 RID: 8694
			public static readonly SkinVoiceManager.SkinVoiceType Victory = new SkinVoiceManager.SkinVoiceType("Victory");

			// Token: 0x040021F7 RID: 8695
			public static readonly SkinVoiceManager.SkinVoiceType HorseStop = new SkinVoiceManager.SkinVoiceType("HorseStop");

			// Token: 0x040021F8 RID: 8696
			public static readonly SkinVoiceManager.SkinVoiceType HorseRally = new SkinVoiceManager.SkinVoiceType("HorseRally");

			// Token: 0x040021F9 RID: 8697
			public static readonly SkinVoiceManager.SkinVoiceType Drown = new SkinVoiceManager.SkinVoiceType("Drown");

			// Token: 0x040021FA RID: 8698
			public static readonly SkinVoiceManager.SkinVoiceType Infantry = new SkinVoiceManager.SkinVoiceType("Infantry");

			// Token: 0x040021FB RID: 8699
			public static readonly SkinVoiceManager.SkinVoiceType Cavalry = new SkinVoiceManager.SkinVoiceType("Cavalry");

			// Token: 0x040021FC RID: 8700
			public static readonly SkinVoiceManager.SkinVoiceType Archers = new SkinVoiceManager.SkinVoiceType("Archers");

			// Token: 0x040021FD RID: 8701
			public static readonly SkinVoiceManager.SkinVoiceType HorseArchers = new SkinVoiceManager.SkinVoiceType("HorseArchers");

			// Token: 0x040021FE RID: 8702
			public static readonly SkinVoiceManager.SkinVoiceType Everyone = new SkinVoiceManager.SkinVoiceType("Everyone");

			// Token: 0x040021FF RID: 8703
			public static readonly SkinVoiceManager.SkinVoiceType MixedFormation = new SkinVoiceManager.SkinVoiceType("Mixed");

			// Token: 0x04002200 RID: 8704
			public static readonly SkinVoiceManager.SkinVoiceType Move = new SkinVoiceManager.SkinVoiceType("Move");

			// Token: 0x04002201 RID: 8705
			public static readonly SkinVoiceManager.SkinVoiceType Follow = new SkinVoiceManager.SkinVoiceType("Follow");

			// Token: 0x04002202 RID: 8706
			public static readonly SkinVoiceManager.SkinVoiceType Charge = new SkinVoiceManager.SkinVoiceType("Charge");

			// Token: 0x04002203 RID: 8707
			public static readonly SkinVoiceManager.SkinVoiceType Advance = new SkinVoiceManager.SkinVoiceType("Advance");

			// Token: 0x04002204 RID: 8708
			public static readonly SkinVoiceManager.SkinVoiceType FallBack = new SkinVoiceManager.SkinVoiceType("FallBack");

			// Token: 0x04002205 RID: 8709
			public static readonly SkinVoiceManager.SkinVoiceType Stop = new SkinVoiceManager.SkinVoiceType("Stop");

			// Token: 0x04002206 RID: 8710
			public static readonly SkinVoiceManager.SkinVoiceType Retreat = new SkinVoiceManager.SkinVoiceType("Retreat");

			// Token: 0x04002207 RID: 8711
			public static readonly SkinVoiceManager.SkinVoiceType Mount = new SkinVoiceManager.SkinVoiceType("Mount");

			// Token: 0x04002208 RID: 8712
			public static readonly SkinVoiceManager.SkinVoiceType Dismount = new SkinVoiceManager.SkinVoiceType("Dismount");

			// Token: 0x04002209 RID: 8713
			public static readonly SkinVoiceManager.SkinVoiceType FireAtWill = new SkinVoiceManager.SkinVoiceType("FireAtWill");

			// Token: 0x0400220A RID: 8714
			public static readonly SkinVoiceManager.SkinVoiceType HoldFire = new SkinVoiceManager.SkinVoiceType("HoldFire");

			// Token: 0x0400220B RID: 8715
			public static readonly SkinVoiceManager.SkinVoiceType PickSpears = new SkinVoiceManager.SkinVoiceType("PickSpears");

			// Token: 0x0400220C RID: 8716
			public static readonly SkinVoiceManager.SkinVoiceType PickDefault = new SkinVoiceManager.SkinVoiceType("PickDefault");

			// Token: 0x0400220D RID: 8717
			public static readonly SkinVoiceManager.SkinVoiceType FaceEnemy = new SkinVoiceManager.SkinVoiceType("FaceEnemy");

			// Token: 0x0400220E RID: 8718
			public static readonly SkinVoiceManager.SkinVoiceType FaceDirection = new SkinVoiceManager.SkinVoiceType("FaceDirection");

			// Token: 0x0400220F RID: 8719
			public static readonly SkinVoiceManager.SkinVoiceType UseSiegeWeapon = new SkinVoiceManager.SkinVoiceType("UseSiegeWeapon");

			// Token: 0x04002210 RID: 8720
			public static readonly SkinVoiceManager.SkinVoiceType UseLadders = new SkinVoiceManager.SkinVoiceType("UseLadders");

			// Token: 0x04002211 RID: 8721
			public static readonly SkinVoiceManager.SkinVoiceType AttackGate = new SkinVoiceManager.SkinVoiceType("AttackGate");

			// Token: 0x04002212 RID: 8722
			public static readonly SkinVoiceManager.SkinVoiceType CommandDelegate = new SkinVoiceManager.SkinVoiceType("CommandDelegate");

			// Token: 0x04002213 RID: 8723
			public static readonly SkinVoiceManager.SkinVoiceType CommandUndelegate = new SkinVoiceManager.SkinVoiceType("CommandUndelegate");

			// Token: 0x04002214 RID: 8724
			public static readonly SkinVoiceManager.SkinVoiceType BoardAtWill = new SkinVoiceManager.SkinVoiceType("BoardAtWill");

			// Token: 0x04002215 RID: 8725
			public static readonly SkinVoiceManager.SkinVoiceType AvoidBoarding = new SkinVoiceManager.SkinVoiceType("AvoidBoarding");

			// Token: 0x04002216 RID: 8726
			public static readonly SkinVoiceManager.SkinVoiceType FormLine = new SkinVoiceManager.SkinVoiceType("FormLine");

			// Token: 0x04002217 RID: 8727
			public static readonly SkinVoiceManager.SkinVoiceType FormShieldWall = new SkinVoiceManager.SkinVoiceType("FormShieldWall");

			// Token: 0x04002218 RID: 8728
			public static readonly SkinVoiceManager.SkinVoiceType FormLoose = new SkinVoiceManager.SkinVoiceType("FormLoose");

			// Token: 0x04002219 RID: 8729
			public static readonly SkinVoiceManager.SkinVoiceType FormCircle = new SkinVoiceManager.SkinVoiceType("FormCircle");

			// Token: 0x0400221A RID: 8730
			public static readonly SkinVoiceManager.SkinVoiceType FormSquare = new SkinVoiceManager.SkinVoiceType("FormSquare");

			// Token: 0x0400221B RID: 8731
			public static readonly SkinVoiceManager.SkinVoiceType FormSkein = new SkinVoiceManager.SkinVoiceType("FormSkein");

			// Token: 0x0400221C RID: 8732
			public static readonly SkinVoiceManager.SkinVoiceType FormColumn = new SkinVoiceManager.SkinVoiceType("FormColumn");

			// Token: 0x0400221D RID: 8733
			public static readonly SkinVoiceManager.SkinVoiceType FormScatter = new SkinVoiceManager.SkinVoiceType("FormScatter");

			// Token: 0x0400221E RID: 8734
			public static readonly SkinVoiceManager.SkinVoiceType[] MpBarks = new SkinVoiceManager.SkinVoiceType[]
			{
				new SkinVoiceManager.SkinVoiceType("MpDefend"),
				new SkinVoiceManager.SkinVoiceType("MpAttack"),
				new SkinVoiceManager.SkinVoiceType("MpHelp"),
				new SkinVoiceManager.SkinVoiceType("MpSpot"),
				new SkinVoiceManager.SkinVoiceType("MpThanks"),
				new SkinVoiceManager.SkinVoiceType("MpSorry"),
				new SkinVoiceManager.SkinVoiceType("MpAffirmative"),
				new SkinVoiceManager.SkinVoiceType("MpNegative"),
				new SkinVoiceManager.SkinVoiceType("MpRegroup")
			};

			// Token: 0x0400221F RID: 8735
			public static readonly SkinVoiceManager.SkinVoiceType MpDefend = SkinVoiceManager.VoiceType.MpBarks[0];

			// Token: 0x04002220 RID: 8736
			public static readonly SkinVoiceManager.SkinVoiceType MpAttack = SkinVoiceManager.VoiceType.MpBarks[1];

			// Token: 0x04002221 RID: 8737
			public static readonly SkinVoiceManager.SkinVoiceType MpHelp = SkinVoiceManager.VoiceType.MpBarks[2];

			// Token: 0x04002222 RID: 8738
			public static readonly SkinVoiceManager.SkinVoiceType MpSpot = SkinVoiceManager.VoiceType.MpBarks[3];

			// Token: 0x04002223 RID: 8739
			public static readonly SkinVoiceManager.SkinVoiceType MpThanks = SkinVoiceManager.VoiceType.MpBarks[4];

			// Token: 0x04002224 RID: 8740
			public static readonly SkinVoiceManager.SkinVoiceType MpSorry = SkinVoiceManager.VoiceType.MpBarks[5];

			// Token: 0x04002225 RID: 8741
			public static readonly SkinVoiceManager.SkinVoiceType MpAffirmative = SkinVoiceManager.VoiceType.MpBarks[6];

			// Token: 0x04002226 RID: 8742
			public static readonly SkinVoiceManager.SkinVoiceType MpNegative = SkinVoiceManager.VoiceType.MpBarks[7];

			// Token: 0x04002227 RID: 8743
			public static readonly SkinVoiceManager.SkinVoiceType MpRegroup = SkinVoiceManager.VoiceType.MpBarks[8];

			// Token: 0x04002228 RID: 8744
			public static readonly SkinVoiceManager.SkinVoiceType Idle = new SkinVoiceManager.SkinVoiceType("Idle");

			// Token: 0x04002229 RID: 8745
			public static readonly SkinVoiceManager.SkinVoiceType Neigh = new SkinVoiceManager.SkinVoiceType("Neigh");

			// Token: 0x0400222A RID: 8746
			public static readonly SkinVoiceManager.SkinVoiceType Collide = new SkinVoiceManager.SkinVoiceType("Collide");
		}
	}
}

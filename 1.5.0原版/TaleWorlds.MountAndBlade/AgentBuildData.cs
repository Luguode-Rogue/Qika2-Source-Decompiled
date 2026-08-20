using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020000FC RID: 252
	public class AgentBuildData
	{
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x00016BCC File Offset: 0x00014DCC
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x00016BD4 File Offset: 0x00014DD4
		public AgentData AgentData { get; private set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00016BDD File Offset: 0x00014DDD
		public BasicCharacterObject AgentCharacter
		{
			get
			{
				return this.AgentData.AgentCharacter;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00016BEA File Offset: 0x00014DEA
		public Monster AgentMonster
		{
			get
			{
				return this.AgentData.AgentMonster;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00016BF7 File Offset: 0x00014DF7
		public Equipment AgentOverridenSpawnEquipment
		{
			get
			{
				return this.AgentData.AgentOverridenEquipment;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00016C04 File Offset: 0x00014E04
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00016C0C File Offset: 0x00014E0C
		public MissionEquipment AgentOverridenSpawnMissionEquipment { get; private set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00016C15 File Offset: 0x00014E15
		public int AgentEquipmentSeed
		{
			get
			{
				return this.AgentData.AgentEquipmentSeed;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00016C22 File Offset: 0x00014E22
		public bool AgentNoHorses
		{
			get
			{
				return this.AgentData.AgentNoHorses;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00016C2F File Offset: 0x00014E2F
		public string AgentMountKey
		{
			get
			{
				return this.AgentData.AgentMountKey;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x00016C3C File Offset: 0x00014E3C
		public bool AgentNoWeapons
		{
			get
			{
				return this.AgentData.AgentNoWeapons;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00016C49 File Offset: 0x00014E49
		public bool AgentNoArmor
		{
			get
			{
				return this.AgentData.AgentNoArmor;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00016C56 File Offset: 0x00014E56
		public bool AgentFixedEquipment
		{
			get
			{
				return this.AgentData.AgentFixedEquipment;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00016C63 File Offset: 0x00014E63
		public bool AgentCivilianEquipment
		{
			get
			{
				return this.AgentData.AgentCivilianEquipment;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00016C70 File Offset: 0x00014E70
		public uint AgentClothingColor1
		{
			get
			{
				return this.AgentData.AgentClothingColor1;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00016C7D File Offset: 0x00014E7D
		public uint AgentClothingColor2
		{
			get
			{
				return this.AgentData.AgentClothingColor2;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00016C8A File Offset: 0x00014E8A
		public bool BodyPropertiesOverriden
		{
			get
			{
				return this.AgentData.BodyPropertiesOverriden;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00016C97 File Offset: 0x00014E97
		public BodyProperties AgentBodyProperties
		{
			get
			{
				return this.AgentData.AgentBodyProperties;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00016CA4 File Offset: 0x00014EA4
		public bool AgeOverriden
		{
			get
			{
				return this.AgentData.AgeOverriden;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00016CB1 File Offset: 0x00014EB1
		public int AgentAge
		{
			get
			{
				return this.AgentData.AgentAge;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00016CBE File Offset: 0x00014EBE
		public bool PrepareImmediately
		{
			get
			{
				return this.AgentData.PrepareImmediately;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00016CCB File Offset: 0x00014ECB
		public bool GenderOverriden
		{
			get
			{
				return this.AgentData.GenderOverriden;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00016CD8 File Offset: 0x00014ED8
		public bool AgentIsFemale
		{
			get
			{
				return this.AgentData.AgentIsFemale;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00016CE5 File Offset: 0x00014EE5
		public int AgentRace
		{
			get
			{
				return this.AgentData.AgentRace;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x00016CF2 File Offset: 0x00014EF2
		public IAgentOriginBase AgentOrigin
		{
			get
			{
				return this.AgentData.AgentOrigin;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00016CFF File Offset: 0x00014EFF
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00016D07 File Offset: 0x00014F07
		public AgentControllerType AgentController { get; private set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00016D10 File Offset: 0x00014F10
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00016D18 File Offset: 0x00014F18
		public Team AgentTeam { get; private set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00016D21 File Offset: 0x00014F21
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00016D29 File Offset: 0x00014F29
		public bool AgentIsReinforcement { get; private set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00016D32 File Offset: 0x00014F32
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00016D3A File Offset: 0x00014F3A
		public bool AgentSpawnsIntoOwnFormation { get; private set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00016D43 File Offset: 0x00014F43
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00016D4B File Offset: 0x00014F4B
		public bool AgentSpawnsUsingOwnTroopClass { get; private set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00016D54 File Offset: 0x00014F54
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00016D5C File Offset: 0x00014F5C
		public float MakeUnitStandOutDistance { get; private set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00016D65 File Offset: 0x00014F65
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00016D6D File Offset: 0x00014F6D
		public Vec3? AgentInitialPosition { get; private set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00016D76 File Offset: 0x00014F76
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00016D7E File Offset: 0x00014F7E
		public Vec2? AgentInitialDirection { get; private set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00016D87 File Offset: 0x00014F87
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00016D8F File Offset: 0x00014F8F
		public Formation AgentFormation { get; private set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00016D98 File Offset: 0x00014F98
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00016DA0 File Offset: 0x00014FA0
		public int AgentFormationTroopSpawnCount { get; private set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00016DA9 File Offset: 0x00014FA9
		// (set) Token: 0x06000BE6 RID: 3046 RVA: 0x00016DB1 File Offset: 0x00014FB1
		public int AgentFormationTroopSpawnIndex { get; private set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00016DBA File Offset: 0x00014FBA
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x00016DC2 File Offset: 0x00014FC2
		public MissionPeer AgentMissionPeer { get; private set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00016DCB File Offset: 0x00014FCB
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x00016DD3 File Offset: 0x00014FD3
		public MissionPeer OwningAgentMissionPeer { get; private set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00016DDC File Offset: 0x00014FDC
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x00016DE4 File Offset: 0x00014FE4
		public bool AgentIndexOverriden { get; private set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00016DED File Offset: 0x00014FED
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00016DF5 File Offset: 0x00014FF5
		public int AgentIndex { get; private set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x00016DFE File Offset: 0x00014FFE
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x00016E06 File Offset: 0x00015006
		public bool AgentMountIndexOverriden { get; private set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00016E0F File Offset: 0x0001500F
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x00016E17 File Offset: 0x00015017
		public int AgentMountIndex { get; private set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x00016E20 File Offset: 0x00015020
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x00016E28 File Offset: 0x00015028
		public int AgentVisualsIndex { get; private set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00016E31 File Offset: 0x00015031
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00016E39 File Offset: 0x00015039
		public Banner AgentBanner { get; private set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00016E42 File Offset: 0x00015042
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00016E4A File Offset: 0x0001504A
		public ItemObject AgentBannerItem { get; private set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00016E53 File Offset: 0x00015053
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00016E5B File Offset: 0x0001505B
		public ItemObject AgentBannerReplacementWeaponItem { get; private set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00016E64 File Offset: 0x00015064
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x00016E6C File Offset: 0x0001506C
		public bool AgentCanSpawnOutsideOfMissionBoundary { get; private set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00016E75 File Offset: 0x00015075
		public bool RandomizeColors
		{
			get
			{
				return this.AgentCharacter != null && !this.AgentCharacter.IsHero && this.AgentMissionPeer == null;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00016E97 File Offset: 0x00015097
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x00016E9F File Offset: 0x0001509F
		public bool UseFaceCache { get; set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00016EA8 File Offset: 0x000150A8
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00016EB0 File Offset: 0x000150B0
		public int FaceCacheId { get; set; }

		// Token: 0x06000C02 RID: 3074 RVA: 0x00016EB9 File Offset: 0x000150B9
		private AgentBuildData()
		{
			this.AgentController = AgentControllerType.AI;
			this.AgentTeam = TaleWorlds.MountAndBlade.Team.Invalid;
			this.AgentFormation = null;
			this.AgentMissionPeer = null;
			this.AgentFormationTroopSpawnIndex = -1;
			this.UseFaceCache = false;
			this.FaceCacheId = 0;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00016EF6 File Offset: 0x000150F6
		public AgentBuildData(AgentData agentData) : this()
		{
			this.AgentData = agentData;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00016F05 File Offset: 0x00015105
		public AgentBuildData(IAgentOriginBase agentOrigin) : this()
		{
			this.AgentData = new AgentData(agentOrigin);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00016F19 File Offset: 0x00015119
		public AgentBuildData(BasicCharacterObject characterObject) : this()
		{
			this.AgentData = new AgentData(characterObject);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00016F2D File Offset: 0x0001512D
		public AgentBuildData Character(BasicCharacterObject characterObject)
		{
			this.AgentData.Character(characterObject);
			return this;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00016F3D File Offset: 0x0001513D
		public AgentBuildData Controller(AgentControllerType controller)
		{
			this.AgentController = controller;
			return this;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00016F47 File Offset: 0x00015147
		public AgentBuildData Team(Team team)
		{
			this.AgentTeam = team;
			return this;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00016F51 File Offset: 0x00015151
		public AgentBuildData IsReinforcement(bool isReinforcement)
		{
			this.AgentIsReinforcement = isReinforcement;
			return this;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00016F5B File Offset: 0x0001515B
		public AgentBuildData SpawnsIntoOwnFormation(bool spawnIntoOwnFormation)
		{
			this.AgentSpawnsIntoOwnFormation = spawnIntoOwnFormation;
			return this;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00016F65 File Offset: 0x00015165
		public AgentBuildData SpawnsUsingOwnTroopClass(bool spawnUsingOwnTroopClass)
		{
			this.AgentSpawnsUsingOwnTroopClass = spawnUsingOwnTroopClass;
			return this;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00016F6F File Offset: 0x0001516F
		public AgentBuildData MakeUnitStandOutOfFormationDistance(float makeUnitStandOutDistance)
		{
			this.MakeUnitStandOutDistance = makeUnitStandOutDistance;
			return this;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00016F79 File Offset: 0x00015179
		public AgentBuildData InitialPosition(in Vec3 position)
		{
			this.AgentInitialPosition = new Vec3?(position);
			return this;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00016F8D File Offset: 0x0001518D
		public AgentBuildData InitialDirection(in Vec2 direction)
		{
			this.AgentInitialDirection = new Vec2?(direction);
			return this;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00016FA4 File Offset: 0x000151A4
		public AgentBuildData InitialFrameFromSpawnPointEntity(GameEntity entity)
		{
			MatrixFrame globalFrame = entity.GetGlobalFrame();
			this.AgentInitialPosition = new Vec3?(globalFrame.origin);
			this.AgentInitialDirection = new Vec2?(globalFrame.rotation.f.AsVec2.Normalized());
			return this;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00016FF0 File Offset: 0x000151F0
		public AgentBuildData InitialFrameFromSpawnPointEntity(WeakGameEntity entity)
		{
			MatrixFrame globalFrame = entity.GetGlobalFrame();
			this.AgentInitialPosition = new Vec3?(globalFrame.origin);
			this.AgentInitialDirection = new Vec2?(globalFrame.rotation.f.AsVec2.Normalized());
			return this;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0001703B File Offset: 0x0001523B
		public AgentBuildData Formation(Formation formation)
		{
			this.AgentFormation = formation;
			return this;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00017045 File Offset: 0x00015245
		public AgentBuildData Monster(Monster monster)
		{
			this.AgentData.Monster(monster);
			return this;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00017055 File Offset: 0x00015255
		public AgentBuildData VisualsIndex(int index)
		{
			this.AgentVisualsIndex = index;
			return this;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0001705F File Offset: 0x0001525F
		public AgentBuildData Equipment(Equipment equipment)
		{
			this.AgentData.Equipment(equipment);
			return this;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0001706F File Offset: 0x0001526F
		public AgentBuildData MissionEquipment(MissionEquipment missionEquipment)
		{
			this.AgentOverridenSpawnMissionEquipment = missionEquipment;
			return this;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00017079 File Offset: 0x00015279
		public AgentBuildData EquipmentSeed(int seed)
		{
			this.AgentData.EquipmentSeed(seed);
			return this;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00017089 File Offset: 0x00015289
		public AgentBuildData NoHorses(bool noHorses)
		{
			this.AgentData.NoHorses(noHorses);
			return this;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00017099 File Offset: 0x00015299
		public AgentBuildData NoWeapons(bool noWeapons)
		{
			this.AgentData.NoWeapons(noWeapons);
			return this;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x000170A9 File Offset: 0x000152A9
		public AgentBuildData NoArmor(bool noArmor)
		{
			this.AgentData.NoArmor(noArmor);
			return this;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x000170B9 File Offset: 0x000152B9
		public AgentBuildData FixedEquipment(bool fixedEquipment)
		{
			this.AgentData.FixedEquipment(fixedEquipment);
			return this;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000170C9 File Offset: 0x000152C9
		public AgentBuildData CivilianEquipment(bool civilianEquipment)
		{
			this.AgentData.CivilianEquipment(civilianEquipment);
			return this;
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000170D9 File Offset: 0x000152D9
		public AgentBuildData SetPrepareImmediately()
		{
			this.AgentData.SetPrepareImmediately();
			return this;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000170E8 File Offset: 0x000152E8
		public AgentBuildData ClothingColor1(uint color)
		{
			this.AgentData.ClothingColor1(color);
			return this;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000170F8 File Offset: 0x000152F8
		public AgentBuildData ClothingColor2(uint color)
		{
			this.AgentData.ClothingColor2(color);
			return this;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00017108 File Offset: 0x00015308
		public AgentBuildData MissionPeer(MissionPeer missionPeer)
		{
			this.AgentMissionPeer = missionPeer;
			return this;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00017112 File Offset: 0x00015312
		public AgentBuildData OwningMissionPeer(MissionPeer missionPeer)
		{
			this.OwningAgentMissionPeer = missionPeer;
			return this;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001711C File Offset: 0x0001531C
		public AgentBuildData BodyProperties(BodyProperties bodyProperties)
		{
			this.AgentData.BodyProperties(bodyProperties);
			return this;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0001712C File Offset: 0x0001532C
		public AgentBuildData Age(int age)
		{
			this.AgentData.Age(age);
			return this;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0001713C File Offset: 0x0001533C
		public AgentBuildData TroopOrigin(IAgentOriginBase troopOrigin)
		{
			this.AgentData.TroopOrigin(troopOrigin);
			return this;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0001714C File Offset: 0x0001534C
		public AgentBuildData IsFemale(bool isFemale)
		{
			this.AgentData.IsFemale(isFemale);
			return this;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0001715C File Offset: 0x0001535C
		public AgentBuildData Race(int race)
		{
			this.AgentData.Race(race);
			return this;
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0001716C File Offset: 0x0001536C
		public AgentBuildData MountKey(string mountKey)
		{
			this.AgentData.MountKey(mountKey);
			return this;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0001717C File Offset: 0x0001537C
		public AgentBuildData Index(int index)
		{
			this.AgentIndex = index;
			this.AgentIndexOverriden = true;
			return this;
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0001718D File Offset: 0x0001538D
		public AgentBuildData MountIndex(int mountIndex)
		{
			this.AgentMountIndex = mountIndex;
			this.AgentMountIndexOverriden = true;
			return this;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0001719E File Offset: 0x0001539E
		public AgentBuildData Banner(Banner banner)
		{
			this.AgentBanner = banner;
			return this;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000171A8 File Offset: 0x000153A8
		public AgentBuildData BannerItem(ItemObject bannerItem)
		{
			this.AgentBannerItem = bannerItem;
			return this;
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x000171B2 File Offset: 0x000153B2
		public AgentBuildData BannerReplacementWeaponItem(ItemObject weaponItem)
		{
			this.AgentBannerReplacementWeaponItem = weaponItem;
			return this;
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x000171BC File Offset: 0x000153BC
		public AgentBuildData FormationTroopSpawnCount(int formationTroopCount)
		{
			this.AgentFormationTroopSpawnCount = formationTroopCount;
			return this;
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000171C6 File Offset: 0x000153C6
		public AgentBuildData FormationTroopSpawnIndex(int formationTroopIndex)
		{
			this.AgentFormationTroopSpawnIndex = formationTroopIndex;
			return this;
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000171D0 File Offset: 0x000153D0
		public AgentBuildData CanSpawnOutsideOfMissionBoundary(bool canSpawn)
		{
			this.AgentCanSpawnOutsideOfMissionBoundary = canSpawn;
			return this;
		}
	}
}

using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002C9 RID: 713
	public class AgentVisualsData
	{
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600292B RID: 10539 RVA: 0x0009C820 File Offset: 0x0009AA20
		// (set) Token: 0x0600292C RID: 10540 RVA: 0x0009C828 File Offset: 0x0009AA28
		public MBActionSet ActionSetData { get; private set; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600292D RID: 10541 RVA: 0x0009C831 File Offset: 0x0009AA31
		// (set) Token: 0x0600292E RID: 10542 RVA: 0x0009C839 File Offset: 0x0009AA39
		public MatrixFrame FrameData { get; private set; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x0600292F RID: 10543 RVA: 0x0009C842 File Offset: 0x0009AA42
		// (set) Token: 0x06002930 RID: 10544 RVA: 0x0009C84A File Offset: 0x0009AA4A
		public BodyProperties BodyPropertiesData { get; private set; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002931 RID: 10545 RVA: 0x0009C853 File Offset: 0x0009AA53
		// (set) Token: 0x06002932 RID: 10546 RVA: 0x0009C85B File Offset: 0x0009AA5B
		public Equipment EquipmentData { get; private set; }

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06002933 RID: 10547 RVA: 0x0009C864 File Offset: 0x0009AA64
		// (set) Token: 0x06002934 RID: 10548 RVA: 0x0009C86C File Offset: 0x0009AA6C
		public int RightWieldedItemIndexData { get; private set; }

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x0009C875 File Offset: 0x0009AA75
		// (set) Token: 0x06002936 RID: 10550 RVA: 0x0009C87D File Offset: 0x0009AA7D
		public int LeftWieldedItemIndexData { get; private set; }

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002937 RID: 10551 RVA: 0x0009C886 File Offset: 0x0009AA86
		// (set) Token: 0x06002938 RID: 10552 RVA: 0x0009C88E File Offset: 0x0009AA8E
		public SkeletonType SkeletonTypeData { get; private set; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06002939 RID: 10553 RVA: 0x0009C897 File Offset: 0x0009AA97
		// (set) Token: 0x0600293A RID: 10554 RVA: 0x0009C89F File Offset: 0x0009AA9F
		public Banner BannerData { get; private set; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x0600293B RID: 10555 RVA: 0x0009C8A8 File Offset: 0x0009AAA8
		// (set) Token: 0x0600293C RID: 10556 RVA: 0x0009C8B0 File Offset: 0x0009AAB0
		public GameEntity CachedWeaponSlot0Entity { get; private set; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x0600293D RID: 10557 RVA: 0x0009C8B9 File Offset: 0x0009AAB9
		// (set) Token: 0x0600293E RID: 10558 RVA: 0x0009C8C1 File Offset: 0x0009AAC1
		public GameEntity CachedWeaponSlot1Entity { get; private set; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x0600293F RID: 10559 RVA: 0x0009C8CA File Offset: 0x0009AACA
		// (set) Token: 0x06002940 RID: 10560 RVA: 0x0009C8D2 File Offset: 0x0009AAD2
		public GameEntity CachedWeaponSlot2Entity { get; private set; }

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06002941 RID: 10561 RVA: 0x0009C8DB File Offset: 0x0009AADB
		// (set) Token: 0x06002942 RID: 10562 RVA: 0x0009C8E3 File Offset: 0x0009AAE3
		public GameEntity CachedWeaponSlot3Entity { get; private set; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x0009C8EC File Offset: 0x0009AAEC
		// (set) Token: 0x06002944 RID: 10564 RVA: 0x0009C8F4 File Offset: 0x0009AAF4
		public GameEntity CachedWeaponSlot4Entity { get; private set; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06002945 RID: 10565 RVA: 0x0009C8FD File Offset: 0x0009AAFD
		// (set) Token: 0x06002946 RID: 10566 RVA: 0x0009C905 File Offset: 0x0009AB05
		public Scene SceneData { get; private set; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x0009C90E File Offset: 0x0009AB0E
		// (set) Token: 0x06002948 RID: 10568 RVA: 0x0009C916 File Offset: 0x0009AB16
		public Monster MonsterData { get; private set; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x0009C91F File Offset: 0x0009AB1F
		// (set) Token: 0x0600294A RID: 10570 RVA: 0x0009C927 File Offset: 0x0009AB27
		public bool PrepareImmediatelyData { get; private set; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600294B RID: 10571 RVA: 0x0009C930 File Offset: 0x0009AB30
		// (set) Token: 0x0600294C RID: 10572 RVA: 0x0009C938 File Offset: 0x0009AB38
		public bool UseScaledWeaponsData { get; private set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x0600294D RID: 10573 RVA: 0x0009C941 File Offset: 0x0009AB41
		// (set) Token: 0x0600294E RID: 10574 RVA: 0x0009C949 File Offset: 0x0009AB49
		public bool UseTranslucencyData { get; private set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x0600294F RID: 10575 RVA: 0x0009C952 File Offset: 0x0009AB52
		// (set) Token: 0x06002950 RID: 10576 RVA: 0x0009C95A File Offset: 0x0009AB5A
		public bool UseTesselationData { get; private set; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06002951 RID: 10577 RVA: 0x0009C963 File Offset: 0x0009AB63
		// (set) Token: 0x06002952 RID: 10578 RVA: 0x0009C96B File Offset: 0x0009AB6B
		public bool UseMorphAnimsData { get; private set; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06002953 RID: 10579 RVA: 0x0009C974 File Offset: 0x0009AB74
		// (set) Token: 0x06002954 RID: 10580 RVA: 0x0009C97C File Offset: 0x0009AB7C
		public uint ClothColor1Data { get; private set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06002955 RID: 10581 RVA: 0x0009C985 File Offset: 0x0009AB85
		// (set) Token: 0x06002956 RID: 10582 RVA: 0x0009C98D File Offset: 0x0009AB8D
		public uint ClothColor2Data { get; private set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06002957 RID: 10583 RVA: 0x0009C996 File Offset: 0x0009AB96
		// (set) Token: 0x06002958 RID: 10584 RVA: 0x0009C99E File Offset: 0x0009AB9E
		public float ScaleData { get; private set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06002959 RID: 10585 RVA: 0x0009C9A7 File Offset: 0x0009ABA7
		// (set) Token: 0x0600295A RID: 10586 RVA: 0x0009C9AF File Offset: 0x0009ABAF
		public string CharacterObjectStringIdData { get; private set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600295B RID: 10587 RVA: 0x0009C9B8 File Offset: 0x0009ABB8
		// (set) Token: 0x0600295C RID: 10588 RVA: 0x0009C9C0 File Offset: 0x0009ABC0
		public ActionIndexCache ActionCodeData { get; private set; } = ActionIndexCache.act_none;

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600295D RID: 10589 RVA: 0x0009C9C9 File Offset: 0x0009ABC9
		// (set) Token: 0x0600295E RID: 10590 RVA: 0x0009C9D1 File Offset: 0x0009ABD1
		public GameEntity EntityData { get; private set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600295F RID: 10591 RVA: 0x0009C9DA File Offset: 0x0009ABDA
		// (set) Token: 0x06002960 RID: 10592 RVA: 0x0009C9E2 File Offset: 0x0009ABE2
		public bool HasClippingPlaneData { get; private set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002961 RID: 10593 RVA: 0x0009C9EB File Offset: 0x0009ABEB
		// (set) Token: 0x06002962 RID: 10594 RVA: 0x0009C9F3 File Offset: 0x0009ABF3
		public string MountCreationKeyData { get; private set; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x0009C9FC File Offset: 0x0009ABFC
		// (set) Token: 0x06002964 RID: 10596 RVA: 0x0009CA04 File Offset: 0x0009AC04
		public bool AddColorRandomnessData { get; private set; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x0009CA0D File Offset: 0x0009AC0D
		// (set) Token: 0x06002966 RID: 10598 RVA: 0x0009CA15 File Offset: 0x0009AC15
		public int RaceData { get; private set; }

		// Token: 0x06002967 RID: 10599 RVA: 0x0009CA20 File Offset: 0x0009AC20
		public AgentVisualsData(AgentVisualsData agentVisualsData)
		{
			this.AgentVisuals = agentVisualsData.AgentVisuals;
			this.ActionSetData = agentVisualsData.ActionSetData;
			this.FrameData = agentVisualsData.FrameData;
			this.BodyPropertiesData = agentVisualsData.BodyPropertiesData;
			this.EquipmentData = agentVisualsData.EquipmentData;
			this.RightWieldedItemIndexData = agentVisualsData.RightWieldedItemIndexData;
			this.LeftWieldedItemIndexData = agentVisualsData.LeftWieldedItemIndexData;
			this.SkeletonTypeData = agentVisualsData.SkeletonTypeData;
			this.BannerData = agentVisualsData.BannerData;
			this.CachedWeaponSlot0Entity = agentVisualsData.CachedWeaponSlot0Entity;
			this.CachedWeaponSlot1Entity = agentVisualsData.CachedWeaponSlot1Entity;
			this.CachedWeaponSlot2Entity = agentVisualsData.CachedWeaponSlot2Entity;
			this.CachedWeaponSlot3Entity = agentVisualsData.CachedWeaponSlot3Entity;
			this.CachedWeaponSlot4Entity = agentVisualsData.CachedWeaponSlot4Entity;
			this.SceneData = agentVisualsData.SceneData;
			this.MonsterData = agentVisualsData.MonsterData;
			this.PrepareImmediatelyData = agentVisualsData.PrepareImmediatelyData;
			this.UseScaledWeaponsData = agentVisualsData.UseScaledWeaponsData;
			this.UseTranslucencyData = agentVisualsData.UseTranslucencyData;
			this.UseTesselationData = agentVisualsData.UseTesselationData;
			this.UseMorphAnimsData = agentVisualsData.UseMorphAnimsData;
			this.ClothColor1Data = agentVisualsData.ClothColor1Data;
			this.ClothColor2Data = agentVisualsData.ClothColor2Data;
			this.ScaleData = agentVisualsData.ScaleData;
			this.ActionCodeData = agentVisualsData.ActionCodeData;
			this.EntityData = agentVisualsData.EntityData;
			this.CharacterObjectStringIdData = agentVisualsData.CharacterObjectStringIdData;
			this.HasClippingPlaneData = agentVisualsData.HasClippingPlaneData;
			this.MountCreationKeyData = agentVisualsData.MountCreationKeyData;
			this.AddColorRandomnessData = agentVisualsData.AddColorRandomnessData;
			this.RaceData = agentVisualsData.RaceData;
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0009CBB2 File Offset: 0x0009ADB2
		public AgentVisualsData()
		{
			this.ClothColor1Data = uint.MaxValue;
			this.ClothColor2Data = uint.MaxValue;
			this.RightWieldedItemIndexData = -1;
			this.LeftWieldedItemIndexData = -1;
			this.ScaleData = 0f;
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x0009CBEC File Offset: 0x0009ADEC
		public AgentVisualsData Equipment(Equipment equipment)
		{
			this.EquipmentData = equipment;
			return this;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0009CBF6 File Offset: 0x0009ADF6
		public AgentVisualsData BodyProperties(BodyProperties bodyProperties)
		{
			this.BodyPropertiesData = bodyProperties;
			return this;
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x0009CC00 File Offset: 0x0009AE00
		public AgentVisualsData Frame(MatrixFrame frame)
		{
			this.FrameData = frame;
			return this;
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x0009CC0A File Offset: 0x0009AE0A
		public AgentVisualsData ActionSet(MBActionSet actionSet)
		{
			this.ActionSetData = actionSet;
			return this;
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x0009CC14 File Offset: 0x0009AE14
		public AgentVisualsData Scene(Scene scene)
		{
			this.SceneData = scene;
			return this;
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x0009CC1E File Offset: 0x0009AE1E
		public AgentVisualsData Monster(Monster monster)
		{
			this.MonsterData = monster;
			return this;
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x0009CC28 File Offset: 0x0009AE28
		public AgentVisualsData PrepareImmediately(bool prepareImmediately)
		{
			this.PrepareImmediatelyData = prepareImmediately;
			return this;
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0009CC32 File Offset: 0x0009AE32
		public AgentVisualsData UseScaledWeapons(bool useScaledWeapons)
		{
			this.UseScaledWeaponsData = useScaledWeapons;
			return this;
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x0009CC3C File Offset: 0x0009AE3C
		public AgentVisualsData SkeletonType(SkeletonType skeletonType)
		{
			this.SkeletonTypeData = skeletonType;
			return this;
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x0009CC46 File Offset: 0x0009AE46
		public AgentVisualsData UseMorphAnims(bool useMorphAnims)
		{
			this.UseMorphAnimsData = useMorphAnims;
			return this;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x0009CC50 File Offset: 0x0009AE50
		public AgentVisualsData ClothColor1(uint clothColor1)
		{
			this.ClothColor1Data = clothColor1;
			return this;
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x0009CC5A File Offset: 0x0009AE5A
		public AgentVisualsData ClothColor2(uint clothColor2)
		{
			this.ClothColor2Data = clothColor2;
			return this;
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x0009CC64 File Offset: 0x0009AE64
		public AgentVisualsData Banner(Banner banner)
		{
			this.BannerData = banner;
			return this;
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x0009CC6E File Offset: 0x0009AE6E
		public AgentVisualsData Race(int race)
		{
			this.RaceData = race;
			return this;
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x0009CC78 File Offset: 0x0009AE78
		public GameEntity GetCachedWeaponEntity(EquipmentIndex slotIndex)
		{
			switch (slotIndex)
			{
			case EquipmentIndex.WeaponItemBeginSlot:
				return this.CachedWeaponSlot0Entity;
			case EquipmentIndex.Weapon1:
				return this.CachedWeaponSlot1Entity;
			case EquipmentIndex.Weapon2:
				return this.CachedWeaponSlot2Entity;
			case EquipmentIndex.Weapon3:
				return this.CachedWeaponSlot3Entity;
			case EquipmentIndex.ExtraWeaponSlot:
				return this.CachedWeaponSlot4Entity;
			default:
				return null;
			}
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x0009CCC8 File Offset: 0x0009AEC8
		public AgentVisualsData CachedWeaponEntity(EquipmentIndex slotIndex, GameEntity cachedWeaponEntity)
		{
			switch (slotIndex)
			{
			case EquipmentIndex.WeaponItemBeginSlot:
				this.CachedWeaponSlot0Entity = cachedWeaponEntity;
				break;
			case EquipmentIndex.Weapon1:
				this.CachedWeaponSlot1Entity = cachedWeaponEntity;
				break;
			case EquipmentIndex.Weapon2:
				this.CachedWeaponSlot2Entity = cachedWeaponEntity;
				break;
			case EquipmentIndex.Weapon3:
				this.CachedWeaponSlot3Entity = cachedWeaponEntity;
				break;
			case EquipmentIndex.ExtraWeaponSlot:
				this.CachedWeaponSlot4Entity = cachedWeaponEntity;
				break;
			}
			return this;
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x0009CD1D File Offset: 0x0009AF1D
		public AgentVisualsData Entity(GameEntity entity)
		{
			this.EntityData = entity;
			return this;
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x0009CD27 File Offset: 0x0009AF27
		public AgentVisualsData UseTranslucency(bool useTranslucency)
		{
			this.UseTranslucencyData = useTranslucency;
			return this;
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x0009CD31 File Offset: 0x0009AF31
		public AgentVisualsData UseTesselation(bool useTesselation)
		{
			this.UseTesselationData = useTesselation;
			return this;
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x0009CD3B File Offset: 0x0009AF3B
		public AgentVisualsData ActionCode(in ActionIndexCache actionCode)
		{
			this.ActionCodeData = actionCode;
			return this;
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x0009CD4A File Offset: 0x0009AF4A
		public AgentVisualsData RightWieldedItemIndex(int rightWieldedItemIndex)
		{
			this.RightWieldedItemIndexData = rightWieldedItemIndex;
			return this;
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x0009CD54 File Offset: 0x0009AF54
		public AgentVisualsData LeftWieldedItemIndex(int leftWieldedItemIndex)
		{
			this.LeftWieldedItemIndexData = leftWieldedItemIndex;
			return this;
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x0009CD5E File Offset: 0x0009AF5E
		public AgentVisualsData Scale(float scale)
		{
			this.ScaleData = scale;
			return this;
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x0009CD68 File Offset: 0x0009AF68
		public AgentVisualsData CharacterObjectStringId(string characterObjectStringId)
		{
			this.CharacterObjectStringIdData = characterObjectStringId;
			return this;
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x0009CD72 File Offset: 0x0009AF72
		public AgentVisualsData HasClippingPlane(bool hasClippingPlane)
		{
			this.HasClippingPlaneData = hasClippingPlane;
			return this;
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x0009CD7C File Offset: 0x0009AF7C
		public AgentVisualsData MountCreationKey(string mountCreationKey)
		{
			this.MountCreationKeyData = mountCreationKey;
			return this;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x0009CD86 File Offset: 0x0009AF86
		public AgentVisualsData AddColorRandomness(bool addColorRandomness)
		{
			this.AddColorRandomnessData = addColorRandomness;
			return this;
		}

		// Token: 0x04000FD2 RID: 4050
		public MBAgentVisuals AgentVisuals;
	}
}

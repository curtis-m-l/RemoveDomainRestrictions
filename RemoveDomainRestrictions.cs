// ReSharper disable RedundantUsingDirective
using Dawnsbury.Audio;
using Dawnsbury.Core;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CharacterBuilder.FeatsDb;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Spellbook;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.TrueFeatDb.Archetypes.Multiclass;
using Dawnsbury.Core.CharacterBuilder.Selections.Options;
using Dawnsbury.Core.CharacterBuilder.Spellcasting;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Targeting.Targets;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.StatBlocks.Monsters.L10;
using Dawnsbury.Core.StatBlocks.Monsters.L5;
using Dawnsbury.Core.StatBlocks.Monsters.L9;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.IO;
using Dawnsbury.Modding;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Schema;

namespace RemoveDomainRestrictions
{
  public class RemoveDomainRestrictions
  {
    [DawnsburyDaysModMainMethod]
    public static void ModLoader()
    {


      /* All of the base game domains */
      List<FeatName> availableDomains = [FeatName.DomainAir, FeatName.DomainCold, FeatName.DomainConfidence, FeatName.DomainDeath, FeatName.DomainDestruction, FeatName.DomainFamily, FeatName.DomainFire, FeatName.DomainHealing, FeatName.DomainLightning, FeatName.DomainLuck, FeatName.DomainMagic, FeatName.DomainMight, FeatName.DomainMoon, FeatName.DomainTravel, FeatName.DomainTravel, FeatName.DomainUndeath, FeatName.DomainVoid, FeatName.DomainWater, FeatName.DomainZeal];

      /* Support for the 'Here there be Dragons' mod by user SilchasRuin */
      if (ModManager.TryParse("Dragon’}", out FeatName DragonDomain)) { availableDomains.Add(DragonDomain); }

      /* Support for the 'Deities Expanded' mod by user Fizz */
      if (ModManager.TryParse("PS_Metal", out FeatName MetalDomain)) { availableDomains.Add(MetalDomain); }
      if (ModManager.TryParse("PS_Pain", out FeatName PainDomain)) { availableDomains.Add(PainDomain); }
      if (ModManager.TryParse("PS_Sorrow", out FeatName SorrowDomain)) { availableDomains.Add(SorrowDomain); }
      if (ModManager.TryParse("PS_Tyranny", out FeatName TyrannyDomain)) { availableDomains.Add(TyrannyDomain); }
      if (ModManager.TryParse("PS_Change", out FeatName ChangeDomain)) { availableDomains.Add(ChangeDomain); }
      if (ModManager.TryParse("PS_Creation", out FeatName CreationDomain)) { availableDomains.Add(CreationDomain); }
      if (ModManager.TryParse("PS_Freedom", out FeatName FreedomDomain)) { availableDomains.Add(FreedomDomain); }
      if (ModManager.TryParse("PS_Trickery", out FeatName TrickeryDomain)) { availableDomains.Add(TrickeryDomain); }
      if (ModManager.TryParse("PS_Decay", out FeatName DecayDomain)) { availableDomains.Add(DecayDomain); }
      if (ModManager.TryParse("PS_Dust", out FeatName DustDomain)) { availableDomains.Add(DustDomain); }
      if (ModManager.TryParse("PS_Time", out FeatName TimeDomain)) { availableDomains.Add(TimeDomain); }
      if (ModManager.TryParse("PS_Toil", out FeatName ToilDomain)) { availableDomains.Add(ToilDomain); }
      if (ModManager.TryParse("PS_Earth", out FeatName EarthDomain)) { availableDomains.Add(EarthDomain); }
      if (ModManager.TryParse("PS_Nature", out FeatName NatureDomain)) { availableDomains.Add(NatureDomain); }
      if (ModManager.TryParse("PS_Abomination", out FeatName AbominationDomain)) { availableDomains.Add(AbominationDomain); }
      if (ModManager.TryParse("PS_Indulgence", out FeatName IndulgenceDomain)) { availableDomains.Add(IndulgenceDomain); }
      if (ModManager.TryParse("Protection", out FeatName ProtectionDomain)) { availableDomains.Add(ProtectionDomain); }

      Feat ASE_SsilameshnikDeity = new DeitySelectionFeat(
          ModManager.RegisterFeatName("Deity: Ssila’meshnik"),
          "Ssila’meshnik is the protean lord of fate, freedom, and paradox. Also known as the Lord of Paradox or the Colorless Lord, they seldom meddle in the lives of their worshippers, requiring only that they challenge themselves to live varied and interesting lives.\n\n" +
          "Adherents to Ssila’meshnik on Our Point of Light enjoy extensive freedom in their methods of worship, and enjoy exchanging views and traditions with fellow devotees they encounter throughout their lives. Owing to a lack of centralized authority and a strong encouragement towards seeking new experiences, worship of Ssila’meshnik is relatively uncommon, and their adherents can be found all over the world.",
          "{b}• Edicts:{/b} Embrace change, pursue freedom, present opposing perspectives, seek out new skills and experiences.\n" +
          "{b}• Anathema:{/b} Adhere to a single fate, honor an oath you are not expected to break, sow compromise among opposing groups",
          NineCornerAlignmentExtensions.All(),
          [FeatName.HealingFont, FeatName.HarmfulFont],
          availableDomains.ToArray(),
          ItemName.ElvenBranchedSpear,
          [SpellId.FleetStep, SpellId.MirrorImage, SpellId.DeflectCriticalHit, SpellId.SynapticPulse],
          Skill.Religion);
      AllFeats.GetFeatByFeatName(FeatName.Cleric).Subfeats?.Add(ASE_SsilameshnikDeity);
      ModManager.AddFeat(ASE_SsilameshnikDeity);
    }
  }
}
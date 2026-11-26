using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Xml.Linq;

namespace ConfigurableQuality
{
    internal enum RuleChoice
    {
        Inherit, Include, Exclude
    }

    internal sealed class RuleSet
    {
        public bool Default;
        public Dictionary<string, bool> Groups = new Dictionary<string, bool>(StringComparer.Ordinal);
        public Dictionary<string, RuleChoice> Categories = new Dictionary<string, RuleChoice>(StringComparer.Ordinal);
        public Dictionary<string, RuleChoice> Items = new Dictionary<string, RuleChoice>(StringComparer.Ordinal);
        public RuleSet Clone() => new RuleSet
        {
            Default = Default,
            Groups = new Dictionary<string, bool>(Groups, StringComparer.Ordinal),
            Categories = new Dictionary<string, RuleChoice>(Categories, StringComparer.Ordinal),
            Items = new Dictionary<string, RuleChoice>(Items, StringComparer.Ordinal)
        };
    }

    internal sealed class CategoryPath
    {
        public readonly string Id;
        public readonly int Depth;
        public CategoryPath(string id, int depth)
        {
            Id = id;
            Depth = depth;
        }
    }

    internal sealed class RuleTarget
    {
        public readonly string Id, Group;
        public readonly bool Supported;
        public readonly CategoryPath[] Categories;
        public RuleTarget(string id, string group, bool supported, CategoryPath[] categories)
        {
            Id = id;
            Group = group;
            Supported = supported;
            Categories = categories;
        }
    }

    internal sealed class RuleResolution
    {
        public readonly bool Enabled, Conflict;
        public readonly string ReasonKind, SourceId;
        public RuleResolution(bool enabled, string reason, string source, bool conflict = false)
        {
            Enabled = enabled;
            ReasonKind = reason;
            SourceId = source;
            Conflict = conflict;
        }
    }

    internal static class QualityRules
    {
        public static RuleResolution Resolve(RuleTarget item, RuleSet rules)
        {
            if (item == null || !item.Supported) return new RuleResolution(false, "Unsupported", item?.Id);
            RuleChoice choice;
            if (rules.Items.TryGetValue(item.Id, out choice) && choice != RuleChoice.Inherit) return new RuleResolution(choice == RuleChoice.Include, "Item", item.Id);
            int depth = -1;
            string source = null, excludedSource = null;
            bool include = false, exclude = false;
            foreach (var category in item.Categories)
            {
                if (!rules.Categories.TryGetValue(category.Id, out choice) || choice == RuleChoice.Inherit || category.Depth < depth) continue;
                if (category.Depth > depth)
                {
                    depth = category.Depth;
                    source = null;
                    excludedSource = null;
                    include = false;
                    exclude = false;
                }
                include |= choice == RuleChoice.Include;
                exclude |= choice == RuleChoice.Exclude;
                if (choice == RuleChoice.Exclude && (excludedSource == null || StringComparer.Ordinal.Compare(category.Id, excludedSource) < 0)) excludedSource = category.Id;
                // A stable winning identifier makes the explanation independent of enumeration order too.
                if (source == null || StringComparer.Ordinal.Compare(category.Id, source) < 0) source = category.Id;
            }
            if (depth >= 0) return new RuleResolution(include && !exclude, "Category", exclude ? excludedSource : source, include && exclude);
            return rules.Groups.TryGetValue(item.Group, out bool enabled)
                ? new RuleResolution(enabled, "Group", item.Group)
                : new RuleResolution(rules.Default, "Global", "");
        }
    }

    internal sealed class ProductionSettings
    {
        public bool useMaterialQuality = false;
        public bool useTableQuality = false;
        public bool useSkillReq = false;
        public int stdSupplyQuality = 2;
        public float tableFactor = .4f;
        public bool inspiredButchering = false;
        public bool inspiredChemistry = false;
        public bool inspiredCooking = false;
        public bool inspiredConstruction = false;
        public bool inspiredGathering = false;
        public bool inspiredHarvesting = false;
        public bool inspiredMining = false;
        public bool inspiredStonecutting = false;
        public bool skilledAnimals = false;
        public bool skilledButchering = false;
        public bool skilledHarvesting = false;
        public bool skilledMining = false;
        public bool skilledStoneCutting = false;
        public bool edificeQuality = false;
        public int minEdificeQuality = 0;
        public int maxEdificeQuality = 4;
        public bool workQuality = false;
        public int minWorkQuality = 0;
        public int maxWorkQuality = 4;
        public bool securityQuality = false;
        public int minSecurityQuality = 0;
        public int maxSecurityQuality = 4;
        public bool stuffQuality = false;
        public int minStuffQuality = 0;
        public int maxStuffQuality = 4;
        public bool ingredientQuality = false;
        public int minIngQuality = 2;
        public int maxIngQuality = 4;
        public int minTastyQuality = 0;
        public int maxTastyQuality = 4;
        public bool mealQuality = false;
        public int minMealQuality = 0;
        public int maxMealQuality = 4;
        public bool drugQuality = false;
        public int minDrugQuality = 0;
        public int maxDrugQuality = 4;
        public bool medQuality = false;
        public int minMedQuality = 0;
        public int maxMedQuality = 4;
        public bool manufQuality = false;
        public int minManufQuality = 0;
        public int maxManufQuality = 4;
        public bool apparelQuality = false;
        public int minApparelQuality = 0;
        public int maxApparelQuality = 6;
        public bool weaponQuality = false;
        public int minWeaponQuality = 0;
        public int maxWeaponQuality = 6;
        public bool shellQuality = false;
        public int minShellQuality = 0;
        public int maxShellQuality = 4;
        public bool bodyPartQuality = false;
        public int minBodyPartQuality = 0;
        public int maxBodyPartQuality = 6;
        public bool multSupplyFactor = false;
        public float awfulSupplyFactor = .8f;
        public float poorSupplyFactor = .9f;
        public float normalSupplyFactor = 1f;
        public float goodSupplyFactor = 1.1f;
        public float excSupplyFactor = 1.2f;
        public float masterSupplyFactor = 1.3f;
        public float legSupplyFactor = 1.4f;
        internal static ProductionSettings LegacyDefaults() => new ProductionSettings
        {
            useMaterialQuality = true, useTableQuality = true, useSkillReq = true, inspiredButchering = true, inspiredChemistry = true, inspiredCooking = true, inspiredConstruction = true, inspiredGathering = true, inspiredHarvesting = true, inspiredMining = true, inspiredStonecutting = true, edificeQuality = true, workQuality = true, securityQuality = true, stuffQuality = true, ingredientQuality = true, manufQuality = true, multSupplyFactor = true
        };
        public ProductionSettings Clone() => (ProductionSettings)MemberwiseClone();
    }

    internal enum EffectId
    {
        BuildingDurability, WeaponDurability, ApparelDurability, WorktableSpeed, ResearchSpeed, DoorSpeed, GeneratorOutput, ConsumerDemand, BatteryCapacity, BatteryEfficiency, FoodNutrition, FoodPoisoningRisk, MedicinePotency, DrugStrength, DrugDuration, EquipmentWork, EquipmentMovement, EquipmentMedicine, EquipmentSocial, EquipmentAbilities, MeleeCooldown, RangedCooldown, TurretCooldown, TrapDamage, LinkedFurniture,
        // Appended so saved settings and the family ranges of the effects above keep their meaning.
        // CeHandlingCost and MechEnergyUse were saved as "CeHandling" and "MechEnergy" while they were benefit factors;
        // Parse converts those entries.
        CeRange, CeHandlingCost, CeAccuracy, CeMelee, CeApparel,
        MechWork, MechCombat, MechArmor, MechEnergyUse,
        BionicEfficiency, BionicHitPoints
    }

    internal sealed class EffectSettings
    {
        public bool Enabled;
        // Opt-in: replace another mod's version of this effect instead of stepping aside for it.
        public bool TakeOver;
        public float[] Factors =
      {
 .95f,.98f,1f,1.02f,1.05f,1.1f,1.2f
};
        public EffectSettings Clone() => new EffectSettings
        {
            Enabled = Enabled,
            TakeOver = TakeOver,
            Factors = (float[])Factors.Clone()
        };
    }

    internal sealed class QualityConfiguration
    {
        public bool ProgressionCompatibility;
        public ProductionSettings Production = new ProductionSettings();
        public RuleSet Assignment = new RuleSet();
        public RuleSet VanillaRemoval = new RuleSet();
        public RuleSet Participation = new RuleSet();
        public RuleSet MarketValue = new RuleSet();
        public Dictionary<string, EffectSettings> Effects = new Dictionary<string, EffectSettings>(StringComparer.Ordinal);
        public Dictionary<string, bool> InactiveLegacy = new Dictionary<string, bool>(StringComparer.Ordinal);
        public string LegacyBackup = "";
        public readonly List<string> RecoveredFields = new List<string>();
        public float LinkedFurnitureBonusCap = .02f, LinkedFurniturePenaltyCap = .005f;
        public QualityConfiguration()
        {
            Participation.Default = true;
            MarketValue.Default = true;
            foreach (EffectId id in Enum.GetValues(typeof(EffectId))) Effects[id.ToString()] = new EffectSettings
            {
                Factors = QualityEffectCatalog.Curve(id)
            };
        }
        internal void EnablePresetProduction()
        {
            Production = ProductionSettings.LegacyDefaults();
            // Not a legacy group: old settings never gave parts quality, but a preset that turns on the bionics effects should.
            Production.bodyPartQuality = true;
            foreach (var pair in GroupFields) Assignment.Groups[pair.Key] = (bool)typeof(ProductionSettings).GetField(pair.Value).GetValue(Production);
        }
        public QualityConfiguration Clone() => new QualityConfiguration
        {
            ProgressionCompatibility = ProgressionCompatibility,
            Production = Production.Clone(),
            Assignment = Assignment.Clone(),
            VanillaRemoval = VanillaRemoval.Clone(),
            Participation = Participation.Clone(),
            MarketValue = MarketValue.Clone(),
            Effects = Effects.ToDictionary(p => p.Key, p => p.Value.Clone(), StringComparer.Ordinal),
            InactiveLegacy = new Dictionary<string, bool>(InactiveLegacy, StringComparer.Ordinal),
            LegacyBackup = LegacyBackup,
            LinkedFurnitureBonusCap = LinkedFurnitureBonusCap,
            LinkedFurniturePenaltyCap = LinkedFurniturePenaltyCap
        };
        public List<string> Validate()
        {
            var errors = new List<string>();
            foreach (var field in typeof(ProductionSettings).GetFields())
            {
                object value = field.GetValue(Production);
                if (value is float number && !QualityNumericRange.Production(field.Name).Contains(number)) errors.Add(field.Name);
                if (value is int tier && (tier < 0 || tier > 6)) errors.Add(field.Name);
                if (field.Name.StartsWith("min"))
                {
                    var maximum = typeof(ProductionSettings).GetField("max" + field.Name.Substring(3));
                    if (maximum != null && (int)value > (int)maximum.GetValue(Production)) errors.Add(field.Name);
                }
            }
            foreach (var pair in Effects) if (pair.Value == null || pair.Value.Factors == null || pair.Value.Factors.Length != 7 || pair.Value.Factors.Any(v => !QualityNumericRange.Effect.Contains(v))) errors.Add(pair.Key);
            if (!QualityNumericRange.LinkedBonus.Contains(LinkedFurnitureBonusCap)) errors.Add("LinkedFurnitureBonusCap");
            if (!QualityNumericRange.LinkedPenalty.Contains(LinkedFurniturePenaltyCap)) errors.Add("LinkedFurniturePenaltyCap");
            return errors;
        }
        public string Serialize()
        {
            // takeOver is written only when set, so presets saved before the option existed still round-trip exactly.
            var root = new XElement("quality", new XAttribute("schema", 1));
            root.Add(new XElement("production", typeof(ProductionSettings).GetFields().Select(f => new XElement(f.Name, Convert.ToString(f.GetValue(Production), CultureInfo.InvariantCulture)))));
            root.Add(WriteRules("assignment", Assignment), WriteRules("participation", Participation));
            root.Add(new XElement("effects", Effects.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new XElement("effect", new XAttribute("id", p.Key), new XAttribute("enabled", p.Value.Enabled), p.Value.TakeOver ? new XAttribute("takeOver", true) : null, string.Join(",", p.Value.Factors.Select(v => v.ToString("R", CultureInfo.InvariantCulture)))))));
            root.Add(new XElement("inactive", InactiveLegacy.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new XElement("item", new XAttribute("id", p.Key), p.Value))));
            root.Add(new XElement("legacyBackup", LegacyBackup), new XElement("linkedBonusCap", LinkedFurnitureBonusCap.ToString("R", CultureInfo.InvariantCulture)), new XElement("linkedPenaltyCap", LinkedFurniturePenaltyCap.ToString("R", CultureInfo.InvariantCulture)));
            root.Add(WriteRules("marketValue", MarketValue));
            root.Add(WriteRules("vanillaRemoval", VanillaRemoval));
            root.Add(new XElement("progressionCompatibility", ProgressionCompatibility));
            return root.ToString(SaveOptions.DisableFormatting);
        }
        static XElement WriteRules(string name, RuleSet rules) => new XElement(name, new XAttribute("default", rules.Default),
         new XElement("groups", rules.Groups.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new XElement("rule", new XAttribute("id", p.Key), p.Value))),
         new XElement("categories", rules.Categories.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new XElement("rule", new XAttribute("id", p.Key), p.Value))),
         new XElement("items", rules.Items.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new XElement("rule", new XAttribute("id", p.Key), p.Value))));
        static void ReadRules(XElement node, RuleSet rules)
        {
            if (node == null) return;
            if (bool.TryParse((string)node.Attribute("default"), out bool global)) rules.Default = global;
            foreach (var el in node.Element("groups")?.Elements() ?? Enumerable.Empty<XElement>()) if (!string.IsNullOrEmpty((string)el.Attribute("id")) && bool.TryParse(el.Value, out bool b)) rules.Groups[(string)el.Attribute("id")] = b;
            foreach (var kind in new[] { "categories","items" }
         ) foreach (var el in node.Element(kind)?.Elements() ?? Enumerable.Empty<XElement>()) if (!string.IsNullOrEmpty((string)el.Attribute("id")) && Enum.TryParse(el.Value, out RuleChoice r) && Enum.IsDefined(typeof(RuleChoice), r)) (kind == "categories" ? rules.Categories : rules.Items)[(string)el.Attribute("id")] = r;
        }
        public static QualityConfiguration Parse(string xml)
        {
            var result = new QualityConfiguration();
            if (string.IsNullOrEmpty(xml)) return result;
            var root = UpgradeEffects(XElement.Parse(xml));
            if (bool.TryParse(root.Element("progressionCompatibility")?.Value, out bool progression)) result.ProgressionCompatibility = progression;
            foreach (var field in typeof(ProductionSettings).GetFields())
            {
                string text = root.Element("production")?.Element(field.Name)?.Value;
                if (text != null)
                {
                    if (field.FieldType == typeof(bool) && bool.TryParse(text, out bool boolean)) field.SetValue(result.Production, boolean);
                    else if (field.FieldType == typeof(int) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int integer)) field.SetValue(result.Production, integer);
                    else if (field.FieldType == typeof(float) && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float number)) field.SetValue(result.Production, number);
                    else result.RecoveredFields.Add(field.Name);
                }
            }
            ReadRules(root.Element("assignment"), result.Assignment);
            ReadRules(root.Element("participation"), result.Participation);
            ReadRules(root.Element("marketValue"), result.MarketValue);
            ReadRules(root.Element("vanillaRemoval"), result.VanillaRemoval);
            foreach (var effect in root.Element("effects")?.Elements() ?? Enumerable.Empty<XElement>())
            {
                string id = (string)effect.Attribute("id");
                if (string.IsNullOrEmpty(id)) continue;
                var settings = result.Effects.TryGetValue(id, out var existing) ? existing : new EffectSettings();
                if (bool.TryParse((string)effect.Attribute("enabled"), out bool enabled)) settings.Enabled = enabled;
                if (bool.TryParse((string)effect.Attribute("takeOver"), out bool takeOver)) settings.TakeOver = takeOver;
                string[] numbers = effect.Value.Split(',');
                if (numbers.Length == 7) for (int i = 0; i < 7; i++)
                    {
                        if (float.TryParse(numbers[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float number)) settings.Factors[i] = number;
                        else result.RecoveredFields.Add(id);
                    }
                else result.RecoveredFields.Add(id);
                result.Effects[id] = settings;
            }
            foreach (var item in root.Element("inactive")?.Elements() ?? Enumerable.Empty<XElement>()) if (!string.IsNullOrEmpty((string)item.Attribute("id")) && bool.TryParse(item.Value, out bool value)) result.InactiveLegacy[(string)item.Attribute("id")] = value;
            result.LegacyBackup = root.Element("legacyBackup")?.Value ?? "";
            if (float.TryParse(root.Element("linkedBonusCap")?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float bonus)) result.LinkedFurnitureBonusCap = bonus;
            if (float.TryParse(root.Element("linkedPenaltyCap")?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float penalty)) result.LinkedFurniturePenaltyCap = penalty;
            return result;
        }
        public static QualityConfiguration ParseSnapshot(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) throw new FormatException("Empty preset.");
            // Upgraded before adding later fields, or an old "MechEnergy" entry would add MechEnergyUse switched off.
            var original = AddLaterFields(UpgradeEffects(XElement.Parse(xml)));
            var parsed = Parse(original.ToString(SaveOptions.DisableFormatting));
            if (parsed.RecoveredFields.Count != 0 || parsed.Validate().Count != 0 ||
                !XNode.DeepEquals(SnapshotShape(original), SnapshotShape(XElement.Parse(parsed.Serialize()))))
                throw new FormatException("Preset is incomplete, invalid or contains unsupported data. Restore a complete preset file.");
            return parsed;
        }
        // Effects that were saved as benefit factors, which divided the stat, under an id that changed when they became costs.
        private static readonly (string Old, EffectId Cost)[] benefitsMadeCosts =
        {
            ("CeHandling", EffectId.CeHandlingCost), ("MechEnergy", EffectId.MechEnergyUse)
        };
        // Converting an old entry keeps the player's switch, take-over choice and curve.
        private static XElement UpgradeEffects(XElement root)
        {
            var effects = root.Element("effects");
            if (effects == null) return root;
            foreach (var (oldId, cost) in benefitsMadeCosts)
            {
                var old = effects.Elements("effect").FirstOrDefault(e => (string)e.Attribute("id") == oldId);
                if (old == null) continue;
                old.Remove();
                if (effects.Elements("effect").Any(e => (string)e.Attribute("id") == cost.ToString())) continue;
                var factors = old.Value.Split(',').Select(text => QualityNumericRange.Effect.TryParse(text, out float v) ? v : float.NaN).ToArray();
                // Damaged factors are left for Parse to report as recovered, as for any other effect.
                if (factors.Length == 7 && factors.All(v => !float.IsNaN(v)))
                    old.Value = string.Join(",", QualityEffectCatalog.BenefitToCost(cost, factors).Select(v => v.ToString("R", CultureInfo.InvariantCulture)));
                old.SetAttributeValue("id", cost.ToString());
                effects.Add(old);
            }
            return root;
        }
        // A preset saved before a production field or effect existed lacks it. Adding it at its fresh-install default (group off,
        // effect off) keeps the player's preset loadable; a section that is missing outright is still treated as damage.
        private static XElement AddLaterFields(XElement root)
        {
            var defaults = XElement.Parse(new QualityConfiguration().Serialize());
            var production = root.Element("production");
            if (production != null)
                foreach (var field in defaults.Element("production").Elements())
                    if (production.Element(field.Name) == null) production.Add(new XElement(field));
            var effects = root.Element("effects");
            if (effects != null)
                foreach (var effect in defaults.Element("effects").Elements())
                    if (!effects.Elements().Any(e => (string)e.Attribute("id") == (string)effect.Attribute("id"))) effects.Add(new XElement(effect));
            return root;
        }
        // Comparing the parser's complete round trip catches every silently skipped, duplicated,
        // defaulted or unknown schema field without introducing a second value parser.
        private static XElement SnapshotShape(XElement node) => new XElement(node.Name,
            node.Attributes().OrderBy(a => a.Name.ToString(), StringComparer.Ordinal).Select(a => new XAttribute(a)),
            node.HasElements ? (object)node.Elements().Select(SnapshotShape).OrderBy(e => e.Name.ToString(), StringComparer.Ordinal).ThenBy(e => (string)e.Attribute("id"), StringComparer.Ordinal) : node.Value);
        public static readonly Dictionary<string, string> GroupFields = new Dictionary<string, string>
        {
            { "Stuff", "stuffQuality" }, { "WorkBuilding", "workQuality" },
            { "SecurityBuilding", "securityQuality" }, { "Building", "edificeQuality" },
            { "Weapon", "weaponQuality" }, { "Shell", "shellQuality" },
            { "Apparel", "apparelQuality" }, { "Drug", "drugQuality" },
            { "Medicine", "medQuality" }, { "Meal", "mealQuality" },
            { "TastyIngredient", "ingredientQuality" }, { "Ingredient", "ingredientQuality" },
            { "Manufactured", "manufQuality" }, { "BodyPart", "bodyPartQuality" }
        };

        public static QualityConfiguration MigrateLegacyXml(string xml)
        {
            var legacy = XElement.Parse(xml);
            if (!legacy.Elements().Any(e => typeof(ProductionSettings).GetField(e.Name.LocalName) != null || e.Name.LocalName == "supplyQuality" || e.Name.LocalName.StartsWith("indiv"))) return new QualityConfiguration();
            var production = new XElement("production", legacy.Elements().Select(e => new XElement(e)));
            if (legacy.Element("supplyQuality") != null) production.SetElementValue("multSupplyFactor", legacy.Element("supplyQuality").Value);
            foreach (string bound in new[] { "min","max" }
         )
                if (legacy.Element(bound + "WeaponQuality") == null && legacy.Element(bound + "WeapoQuality") != null)
                    production.SetElementValue(bound + "WeaponQuality", legacy.Element(bound + "WeapoQuality").Value);
            foreach (var field in typeof(ProductionSettings).GetFields())
                if (production.Element(field.Name) == null) production.Add(new XElement(field.Name, Convert.ToString(field.GetValue(ProductionSettings.LegacyDefaults()), CultureInfo.InvariantCulture)));
            var result = Parse(new XElement("quality", production).ToString());
            result.LegacyBackup = xml;
            foreach (var pair in GroupFields) result.Assignment.Groups[pair.Key] = (bool)typeof(ProductionSettings).GetField(pair.Value).GetValue(result.Production);
            var legacyModes = new[]
            {
                new[] { "stuff", "stuffDict", "indivStuff" },
                new[] { "buildings", "bldgDict", "indivBuildings" },
                new[] { "weapons", "weapDict", "indivWeapons" },
                new[] { "apparel", "appDict", "indivApparel" },
                new[] { "other", "otherDict", "indivOther" }
            };
            foreach (var dictionary in legacyModes)
            {
                bool enabled = bool.TryParse(legacy.Element(dictionary[2])?.Value, out bool flag) && flag;
                var keys = legacy.Element(dictionary[1])?.Element("keys")?.Elements().Select(e => e.Value).ToArray() ?? new string[0];
                var values = legacy.Element(dictionary[1])?.Element("values")?.Elements().Select(e => e.Value).ToArray() ?? new string[0];
                var entries = new Dictionary<string, bool>(StringComparer.Ordinal);
                for (int i = 0; i < Math.Min(keys.Length, values.Length); i++) if (!string.IsNullOrEmpty(keys[i]) && bool.TryParse(values[i], out bool value)) entries[keys[i]] = value;
                result.ImportLegacy(dictionary[0], entries, enabled);
            }
            return result;
        }
        public void ImportLegacy(string name, Dictionary<string, bool> values, bool enabled)
        {
            if (values == null) return;
            foreach (var pair in values) if (!string.IsNullOrEmpty(pair.Key))
                {
                    if (enabled) Assignment.Items[pair.Key] = pair.Value ? RuleChoice.Include : RuleChoice.Exclude;
                    else InactiveLegacy[name + ":" + pair.Key] = pair.Value;
                }
        }
    }

    internal sealed class QualityConfigurationSession
    {
        private readonly QualityConfiguration active;
        public QualityConfiguration Active => active.Clone();
        internal QualityConfiguration ActiveSnapshot => active;
        public QualityConfiguration Saved
        {
            get; private set;
        }
        public QualityConfiguration Draft
        {
            get; private set;
        }
        public QualityConfigurationSession(QualityConfiguration loaded)
        {
            active = loaded.Clone();
            Saved = loaded.Clone();
            Draft = loaded.Clone();
        }
        public List<string> Save(Action persist = null)
        {
            var errors = Draft.Validate();
            if (errors.Count != 0) return errors;
            var previous = Saved;
            // Verse serializes Saved, so stage it while writing and roll back on failure.
            Saved = Draft.Clone();
            try { persist?.Invoke(); }
            catch (Exception error)
            {
                Saved = previous;
                errors.Add("Persistence: " + error.Message);
            }
            return errors;
        }
        public void ReplaceDraft(QualityConfiguration configuration) => Draft = configuration.Clone();
        public void Import(QualityConfiguration configuration)
        {
            Saved = configuration.Clone();
            Draft = configuration.Clone();
        }
        public void Discard()
        {
            Draft = Saved.Clone();
        }
    }

    internal static class QualityEffectCatalog
    {
        public static bool IsCost(EffectId id) => id == EffectId.ConsumerDemand || id == EffectId.FoodPoisoningRisk || id == EffectId.MeleeCooldown || id == EffectId.RangedCooldown || id == EffectId.TurretCooldown || id == EffectId.CeHandlingCost || id == EffectId.MechEnergyUse;
        public static float[] Curve(EffectId id, bool medium = false)
        {
            if (!medium) return IsCost(id)
                ? new[] { 1.05f, 1.02f, 1f, .98f, .95f, .9f, .8f }
                : new[] { .95f, .98f, 1f, 1.02f, 1.05f, 1.1f, 1.2f };
            // Normal stays neutral; interpolate separately below and above Normal.
            var benefits = new[] { .6f, .8f, 1f, 1.375f, 1.75f, 2.125f, 2.5f };
            return IsCost(id) ? benefits.Select(factor => 1f / factor).ToArray() : benefits;
        }
        // Turns factors saved when an effect was a benefit (stat divided by them) into the same effect as a cost.
        // A Mild or Medium curve at any strength becomes that curve's cost version, so it keeps its curve and strength
        // in the editor; Mild costs are not reciprocals (0.8, not 0.833, at Legendary). Custom factors keep their exact effect.
        public static float[] BenefitToCost(EffectId id, float[] factors)
        {
            if (factors[2] == 1f)
                foreach (bool medium in new[] { false, true })
                {
                    // Same strength rule as the editor's GeneratedCurve and ClassifyEffectCurve.
                    var benefit = Curve(EffectId.BuildingDurability, medium);
                    float strength = (float)(Math.Log(factors[6]) / Math.Log(benefit[6]));
                    if (float.IsNaN(strength) || strength < .25f - .000001f || strength > 2.000001f) continue;
                    strength = Math.Max(.25f, Math.Min(2f, strength));
                    var matched = Scale(benefit, strength);
                    if (Enumerable.Range(0, 7).All(t => Math.Abs(factors[t] - matched[t]) <= .000001f * Math.Max(1f, Math.Abs(factors[t]))))
                        return Scale(Curve(id, medium), strength);
                }
            return factors.Select(v => Math.Min(10f, 1f / v)).ToArray();
        }
        private static float[] Scale(float[] curve, float strength) =>
            strength == 1f ? curve : curve.Select((v, tier) => tier == 2 ? 1f : (float)Math.Exp(strength * Math.Log(v))).ToArray();
    }
}

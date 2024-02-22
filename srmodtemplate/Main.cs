using AssetsLib;
using SimpleSRmodLibrary.Creation;
using SimpleSRmodLibrary.Ids;
using SRML;
using SRML.SR;
using SRML.Utils.Enum;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace srmodtemplate
{
    [EnumHolder]
    public static class Ids
    {
        // Ids
        public static readonly Identifiable.Id GAVI_SLIME;
        public static readonly Identifiable.Id GAVI_PLORT;
        public static readonly Identifiable.Id GAVI_GORDO;
        public static readonly PediaDirector.Id PEDIA_GAVI_SLIME;
        public static readonly Identifiable.Id BRONZE_SLIME;
        public static readonly Identifiable.Id BRONZE_PLORT;
        public static readonly Identifiable.Id BRONZE_GORDO;
        public static readonly PediaDirector.Id PEDIA_BRONZE_SLIME;
        public static readonly Identifiable.Id TAVI_SLIME;
        public static readonly Identifiable.Id TAVI_PLORT;
        public static readonly Identifiable.Id TAVI_GORDO;
        public static readonly PediaDirector.Id PEDIA_TAVI_SLIME;
        public static readonly Identifiable.Id TANGERINE_FRUIT;
        public static readonly SpawnResource.Id TANGERINE_FRUIT_FARM;
        public static readonly SpawnResource.Id TANGERINE_FRUIT_FARMDX;
        public static readonly PediaDirector.Id PEDIA_TANGERINE_FRUIT;
        public static readonly Identifiable.Id MOON_BERRY;
        public static readonly SpawnResource.Id MOON_BERRY_FARM;
        public static readonly SpawnResource.Id MOON_BERRY_FARMDX;
        public static readonly PediaDirector.Id PEDIA_MOON_BERRY;
        public static readonly RanchDirector.Palette GAVI_CHROMA;
        public static readonly RanchDirector.Palette TAVI_CHROMA;
        public static readonly Identifiable.Id GAVI_TARR_REPEL_LIQUID;
        public static readonly Gadget.Id GAVI_BENCH;
    }
    public class Main : ModEntryPoint
    {
        public override void PreLoad()
        {
            // Plort Creation

            PlortCreation.PlortPreLoad(Ids.GAVI_PLORT, "Gavi Plort", false);
            SpawnCreation.CreateSingleZoneSpawner(Ids.GAVI_SLIME, ZoneDirector.Zone.MOSS, 0.25f);

            PlortCreation.PlortPreLoad(Ids.BRONZE_PLORT, "Bronze Plort", false);
            SpawnCreation.CreateSingleZoneSpawner(Ids.BRONZE_SLIME, ZoneDirector.Zone.QUARRY, 0.333f);

            PlortCreation.PlortPreLoad(Ids.TAVI_PLORT, "Tavi Plort", false);
            SpawnCreation.CreateSingleZoneSpawner(Ids.TAVI_SLIME, ZoneDirector.Zone.MOSS, 0.25f);
            HarmonyInstance.PatchAll();
        }

        public override void Load()
        {
            // Color Variables
            var GaviTop = new Color32(0,50,0,255);
            var GaviMiddle = new Color32(0,255,0,255);
            var GaviBottom = new Color32(138, 255, 192, 255);

            var TaviBottom = new Color32(87, 162, 255, 255);
            var TaviMiddle = new Color32(0, 0, 255, 255);
            var TaviTop = new Color32(51, 0, 153, 255);
            
            var BronzeTop = new Color32(173, 110, 61, 255);
            var BronzeMiddle = new Color32(128, 75, 34, 255);
            var BronzeBottom = new Color32(110, 63, 27, 255);
            // Plorts And Slimes Gavi Slime:
            var GaviPlort = PlortCreation.CreatePlort("Gavi Plort", Ids.GAVI_PLORT, Vacuumable.Size.NORMAL, GaviTop, GaviMiddle,GaviBottom);
            PlortCreation.PlortLoad(Ids.GAVI_PLORT, 50f, 10f, GaviPlort, TextureUtils.LoadImage("GaviPlort.png").CreateSprite(), new Color32(175, 70, 10, 255), true, true, false);
            var GaviSlime = SlimeCreation.SlimeBaseCreate(Ids.GAVI_SLIME, "gavi_slime", "Gavi Slime", "gavislime", "Gavi Slime", Identifiable.Id.TABBY_SLIME, Identifiable.Id.TABBY_SLIME, Identifiable.Id.TABBY_SLIME, Identifiable.Id.TABBY_SLIME, SlimeEat.FoodGroup.FRUIT, Ids.TANGERINE_FRUIT, Ids.TANGERINE_FRUIT, Identifiable.Id.YARN_BALL_TOY, Ids.GAVI_PLORT, false, TextureUtils.LoadImage("GaviSlime.png").CreateSprite(), Vacuumable.Size.NORMAL, true, 0f, 0.1f,GaviTop,GaviMiddle,GaviBottom, Color.white,GaviTop,GaviTop,GaviBottom,GaviTop,GaviTop,GaviTop,GaviTop,GaviBottom,GaviMiddle, GaviMiddle);
            SlimeCreation.LoadSlime(GaviSlime);
            SlimePediaCreation.CreateSlimePediaForSlime(Ids.PEDIA_GAVI_SLIME, "hihihiha", "fruits", "mint mango", "this slime is the best slime, but not so the best", "none", "it makes them, so just give him fruit");
            SlimePediaCreation.LoadSlimePediaIcon(Ids.PEDIA_GAVI_SLIME, TextureUtils.LoadImage("GaviSlime.png").CreateSprite());
            SlimePediaCreation.PreLoadSlimePediaConnection(Ids.PEDIA_GAVI_SLIME, Ids.GAVI_SLIME, SRML.SR.PediaRegistry.PediaCategory.SLIMES);
            // Bronze Slime:
            var BronzePlort = PlortCreation.CreatePlort("Bronze Plort", Ids.BRONZE_PLORT, Vacuumable.Size.NORMAL, BronzeTop, BronzeMiddle, BronzeBottom);
            PlortCreation.PlortLoad(Ids.GAVI_PLORT, 50f, 10f, BronzePlort, TextureUtils.LoadImage("bronzeplort.png").CreateSprite(), new Color32(175, 70, 10, 255), true, true, false);
            var BronzeSlime = SlimeCreation.SlimeBaseCreate(Ids.BRONZE_SLIME, "bronze_slime", "Bronze Slime", "bronzeslime", "Bronze Slime", Identifiable.Id.ROCK_SLIME, Identifiable.Id.CRYSTAL_SLIME, Identifiable.Id.CRYSTAL_SLIME, Identifiable.Id.CRYSTAL_SLIME, SlimeEat.FoodGroup.VEGGIES, Identifiable.Id.ONION_VEGGIE, Identifiable.Id.ONION_VEGGIE, Identifiable.Id.CRYSTAL_BALL_TOY, Ids.BRONZE_PLORT, false, TextureUtils.LoadImage("BronzeSlime.png").CreateSprite(), Vacuumable.Size.NORMAL, true, 0f, 0.1f, BronzeTop, BronzeMiddle, BronzeBottom, Color.white, BronzeTop, BronzeTop, BronzeBottom, BronzeTop, BronzeTop, BronzeTop, BronzeTop, BronzeBottom, BronzeMiddle, BronzeMiddle);
            SlimeCreation.LoadSlime(BronzeSlime);
            SlimePediaCreation.CreateSlimePediaForSlime(Ids.PEDIA_BRONZE_SLIME, "hihihiha", "fruits", "mint mango", "this slime is the best slime, but not so the best", "none", "it makes them, so just give him fruit");
            SlimePediaCreation.LoadSlimePediaIcon(Ids.PEDIA_BRONZE_SLIME, TextureUtils.LoadImage("BronzeSlime.png").CreateSprite());
            SlimePediaCreation.PreLoadSlimePediaConnection(Ids.PEDIA_BRONZE_SLIME, Ids.BRONZE_SLIME, SRML.SR.PediaRegistry.PediaCategory.SLIMES);
            // Tavi Slime
            var TaviPlort = PlortCreation.CreatePlort("Tavi Plort", Ids.TAVI_PLORT, Vacuumable.Size.NORMAL, TaviTop, TaviMiddle, TaviBottom);
            PlortCreation.PlortLoad(Ids.TAVI_PLORT, 50f, 10f, TaviPlort, TextureUtils.LoadImage("taviplort.png").CreateSprite(), new Color32(175, 70, 10, 255), true, true, false);
            var TaviSlime = SlimeCreation.SlimeBaseCreate(Ids.TAVI_SLIME, "tavi_slime", "Tavi Slime", "tavislime", "Tavi Slime", Identifiable.Id.TABBY_SLIME, Identifiable.Id.TABBY_SLIME, Identifiable.Id.TABBY_SLIME, Identifiable.Id.TABBY_SLIME, SlimeEat.FoodGroup.FRUIT, Identifiable.Id.WILD_HONEY_CRAFT, Identifiable.Id.WILD_HONEY_CRAFT, Identifiable.Id.YARN_BALL_TOY, Ids.TAVI_PLORT, false, TextureUtils.LoadImage("TaviSlime.png").CreateSprite(), Vacuumable.Size.NORMAL, true, 0f, 0.1f, TaviTop, TaviMiddle, TaviBottom, Color.white, TaviTop, TaviTop, TaviBottom, TaviTop, TaviTop, TaviTop, TaviTop, TaviBottom, TaviMiddle, TaviMiddle);
            SlimeCreation.LoadSlime(TaviSlime);
            SlimePediaCreation.CreateSlimePediaForSlime(Ids.PEDIA_TAVI_SLIME, "hihihiha", "fruits", "mint mango", "this slime is the best slime, but not so the best", "none", "it makes them, so just give him fruit");
            SlimePediaCreation.LoadSlimePediaIcon(Ids.PEDIA_TAVI_SLIME, TextureUtils.LoadImage("TaviSlime.png").CreateSprite());
            SlimePediaCreation.PreLoadSlimePediaConnection(Ids.PEDIA_TAVI_SLIME, Ids.TAVI_SLIME, SRML.SR.PediaRegistry.PediaCategory.SLIMES);
            // Chromas
            var GaviChroma = ChromaCreation.CreateChromaPack(Ids.GAVI_CHROMA,TextureUtils.LoadImage("Chroma.png").CreateSprite(),11,0,ProgressDirector.ProgressType.NONE,0,ChromaCreation.EasyCreateRedCyan(new Color32(88, 238, 109, 255), false),ChromaCreation.EasyCreateGreenMagenta(new Color32(52, 100, 60, 255), false),ChromaCreation.EasyCreateBlueYellow(new Color32(127, 160, 136, 255), false),ChromaCreation.EasyCreateBlackWhite(new Color32(35, 65, 28, 255), false));
            ChromaCreation.LoadChromaPack(GaviChroma);
            var TaviChroma = ChromaCreation.CreateChromaPack(Ids.TAVI_CHROMA, TextureUtils.LoadImage("TaviChroma.png").CreateSprite(), 11, 0, ProgressDirector.ProgressType.NONE, 0, ChromaCreation.EasyCreateRedCyan(new Color32(88, 109, 238, 255), false), ChromaCreation.EasyCreateGreenMagenta(new Color32(52, 60, 100, 255), false), ChromaCreation.EasyCreateBlueYellow(new Color32(127, 136, 160, 255), false), ChromaCreation.EasyCreateBlackWhite(new Color32(35, 28, 65, 255), false));
            ChromaCreation.LoadChromaPack(TaviChroma);
            var Liquid = LiquidCreation.CreateLiquid(Ids.GAVI_TARR_REPEL_LIQUID,"Tarr Replent", Identifiable.Id.GLITCH_DEBUG_SPRAY_LIQUID, TextureUtils.LoadImage("AntiTarrSpray.png").CreateSprite(),new Color32(0, 255, 0, 255), LiquidCreation.CreateLiquidMaterial(Identifiable.Id.GLITCH_DEBUG_SPRAY_LIQUID,"liquid", TextureUtils.LoadImage("LiquidRamp.png"),0.5f, 0.5f, 0.5f, 0.5f, 0.5f,0.5f, TextureUtils.LoadImage("none.png"),0.5f));

              var GaviBench = GadgetCreation.CreateGadget(Ids.GAVI_BENCH,new Component[0], Gadget.Id.SLIME_STAGE,"Gavi Bench",Gadget.Id.NONE,ProgressDirector.ProgressType.UNLOCK_LAB,0f,new GadgetCreation.BoxColliderInstructions() { addBoxCollider = false }, 25, -1, false, -1,new Gadget.Id[0],
                new GadgetDefinition.CraftCost[] { new GadgetDefinition.CraftCost() { id = Ids.GAVI_PLORT, amount = 25 },
              new GadgetDefinition.CraftCost() { id = Identifiable.Id.WILD_HONEY_CRAFT, amount = 25 }}, true, TextureUtils.LoadImage("Placeholder.png").CreateSprite(), PediaDirector.Id.DECORATIONS);
                 GadgetCreation.LoadGadget(GaviBench.Item1,Ids.GAVI_BENCH,"GAVI BENCH","BENCH", GadgetRegistry.GadgetClassification.DECO);
            // Gordos
            ValueTuple<SlimeDefinition, GameObject> slimeInfoForLoad = GordoCreation.CreateGordoWithIcon(Ids.GAVI_GORDO, "Gavi Gordo", Identifiable.Id.TABBY_GORDO, Ids.GAVI_SLIME, Ids.GAVI_SLIME, "Gavi", ZoneDirector.Zone.MOSS, "gavi_gordo", Ids.GAVI_SLIME, 35, TextureUtils.CreateSprite(TextureUtils.LoadImage("GaviGordo.png", FilterMode.Bilinear, TextureWrapMode.Repeat)));
            SlimeCreation.LoadSlime(slimeInfoForLoad);
            ValueTuple<SlimeDefinition, GameObject> slimeInfoForLoad2 = GordoCreation.CreateGordoWithIcon(Ids.TAVI_GORDO, "Tavi Gordo", Identifiable.Id.TABBY_GORDO, Ids.TAVI_SLIME, Ids.TAVI_SLIME, "Tavi", ZoneDirector.Zone.MOSS, "tavi_gordo", Ids.TAVI_SLIME, 35, TextureUtils.CreateSprite(TextureUtils.LoadImage("TaviGordo.png", FilterMode.Bilinear, TextureWrapMode.Repeat)));
            SlimeCreation.LoadSlime(slimeInfoForLoad2);
            ValueTuple<SlimeDefinition, GameObject> slimeInfoForLoad3 = GordoCreation.CreateGordoWithIcon(Ids.BRONZE_GORDO, "Bronze Gordo", Identifiable.Id.CRYSTAL_GORDO, Ids.BRONZE_SLIME, Ids.BRONZE_SLIME, "Bronze", ZoneDirector.Zone.QUARRY, "bronze_gordo", Ids.BRONZE_SLIME, 35, TextureUtils.CreateSprite(TextureUtils.LoadImage("BronzeGordo.png", FilterMode.Bilinear, TextureWrapMode.Repeat)));
            SlimeCreation.LoadSlime(slimeInfoForLoad3);
            // Food
            GameObject gameObject3 = CropCreation.CreateCropNoFModel(Ids.TANGERINE_FRUIT, "Charged Tangerine", Identifiable.Id.POGO_FRUIT, CropCreation.CreateCropMaterial(Identifiable.Id.POGO_FRUIT, TextureUtils.LoadImage("TangerineRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat), TextureUtils.LoadImage("TangerineRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat), TextureUtils.LoadImage("TangerineRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat), TextureUtils.LoadImage("TangerineRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat)), new Vector3(0.25f, 0.25f, 0.25f), new Vector3(1.5f, 1.5f, 1.5f), false);
            CropCreation.LoadCrop(Ids.TANGERINE_FRUIT, gameObject3, false, false, true, false);
            VacItemCreation.NewVacItem(Vacuumable.Size.NORMAL, gameObject3, Ids.TANGERINE_FRUIT, "Charged Tangerine", TextureUtils.CreateSprite(TextureUtils.LoadImage("Tangerine.png", FilterMode.Bilinear, TextureWrapMode.Repeat)),GaviMiddle);
            
            GameObject gameObject4 = CropCreation.CreateCropNoFModel(Ids.MOON_BERRY, "Midnight Berry", Identifiable.Id.POGO_FRUIT, CropCreation.CreateCropMaterial(Identifiable.Id.POGO_FRUIT, TextureUtils.LoadImage("MoonRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat), TextureUtils.LoadImage("MoonRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat), TextureUtils.LoadImage("MoonRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat), TextureUtils.LoadImage("MoonRamp.png", FilterMode.Bilinear, TextureWrapMode.Repeat)), new Vector3(0.25f, 0.25f, 0.25f), new Vector3(1.5f, 1.5f, 1.5f), false);
            CropCreation.LoadCrop(Ids.MOON_BERRY, gameObject4, false, false, true, false);
            VacItemCreation.NewVacItem(Vacuumable.Size.NORMAL, gameObject4, Ids.MOON_BERRY, "Midnight Berry", TextureUtils.CreateSprite(TextureUtils.LoadImage("MoonBerry.png", FilterMode.Bilinear, TextureWrapMode.Repeat)), TaviMiddle);
        }

        public override void PostLoad()
        {
            // Pedia Names
            TranslationPatcher.AddPediaTranslation("m.palette.name.gavi_chroma", "Gavi");
            TranslationPatcher.AddPediaTranslation("m.palette.name.tavi_chroma", "Tavi");
            TranslationPatcher.AddPediaTranslation("t.pedia_gavi_slime", "Gavi Slime");
            TranslationPatcher.AddPediaTranslation("t.pedia_tavi_slime", "Tavi Slime");
            TranslationPatcher.AddPediaTranslation("t.pedia_bronze_slime", "Bronze Slime");
        }
    }
}

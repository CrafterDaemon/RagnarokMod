using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.BardPro.Percussion;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.BardItems.Percussion
{
    public class AuricDamru : BardItem
    {
        // TODO: Rework me. This ain't it, chief.
        public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

        public override void SetStaticDefaults()
        {
            Empowerments.AddInfo<AttackSpeed>(4, 0);
            Empowerments.AddInfo<LifeRegeneration>(5, 0);
            Empowerments.AddInfo<MovementSpeed>(5, 0);
            Empowerments.AddInfo<FlightTime>(5, 0);
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2?(new Vector2(0f, 10f));
        }

        public override void SetBardDefaults()
        {
            Item.damage = 1500;
            InspirationCost = 2;
            Item.width = 30;
            Item.height = 30;
            Item.scale = 0.7f;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.holdStyle = 3;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.knockBack = 0f;
            Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.UseSound = new SoundStyle?(SoundID.Item1);
            Item.UseSound = new SoundStyle?(ThoriumSounds.Bongo);
            Item.shoot = ModContent.ProjectileType<AuricDamruShock>();
            Item.shootSpeed = 0f;
            Item.autoReuse = true;
            Item.Calamity().donorItem = true;

            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override bool CanPlayInstrument(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.shootSpeed = 17f;
            }
            else
            {
                Item.shootSpeed = 0f;
            }
            return base.CanPlayInstrument(player);
        }


        public override bool AltFunctionUse(Player player) => true;

        public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<AuricDamruFlareBomb>(), (int)(damage * 1f), knockback, player.whoAmI);
                return false;
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<AuricDamruShock>(), damage, knockback, player.whoAmI);
                return false;
            }
        }

        public override void OnPlayInstrument(Player player)
        {
            int num = 50;
            for (int i = 0; i < num; i++)
            {
                Vector2 vector = (-Vector2.UnitY.RotatedBy((double)(i * 6.2831855f / num), default)).RotatedBy((double)player.velocity.ToRotation(), default);
                Dust dust = Dust.NewDustPerfect(player.Center + vector * 15f, DustID.Flare, new Vector2?(vector * 4f), 0, default, 1f);
                dust.scale = 1.35f;
                dust.noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe(1);
            recipe.AddIngredient(ModContent.ItemType<AuricBar>(), 5);
            recipe.AddIngredient(ModContent.ItemType<Bongos>(), 1);
            recipe.AddTile<CosmicAnvil>();
            recipe.Register();
        }
    }
}

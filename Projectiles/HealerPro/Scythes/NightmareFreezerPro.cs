
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using RagnarokMod.Dusts;
using RagnarokMod.Items.HealerItems.Scythes;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Scythe;
using Terraria.DataStructures;

namespace RagnarokMod.Projectiles.HealerPro.Scythes
{
    public class NightmareFreezerPro : ScythePro
    {
        public int ProjectileTimer;
        public int counter = 0;

        public override void SafeSetStaticDefaults()
        {
        }

        public override void SafeSetDefaults()
        {
            base.Projectile.Size = new Vector2(204, 182);
            dustOffset = new Vector2(-35f, 7f);
            dustType = DustID.BorealWood;
            base.rotationSpeed = 0.25f;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;
            Projectile.light = 1f;
            fadeOutSpeed = 10;
            rotationSpeed = 0.25f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];
            ProjectileTimer = player.HeldItem.useTime * (Projectile.extraUpdates + 1);

            base.OnSpawn(source);
        }

        public override void SafeAI()
        {
            Player player = Main.player[Projectile.owner];

            if (Projectile.owner != Main.myPlayer)
                return;

            if (player.active && !player.dead &&
                player.channel &&
                !player.noItems &&
                !player.CCed &&
                player.HeldItem.type == ModContent.ItemType<NightmareFreezer>())
            {
                ProjectileTimer++;

                if (ProjectileTimer >= player.HeldItem.useTime * (Projectile.extraUpdates + 1))
                {
                    ProjectileTimer = 0;

                    Vector2 velocity2 = player.Center - Main.MouseWorld;
                    Vector2 vel = velocity2.SafeNormalize(Vector2.UnitX);
                    float multiplier = -20f;

                    Vector2 vel2 = vel.RotatedBy(MathHelper.ToRadians(8));
                    Vector2 vel3 = vel.RotatedBy(MathHelper.ToRadians(-8));
                    Vector2 vel4 = vel.RotatedBy(MathHelper.ToRadians(4));
                    Vector2 vel5 = vel.RotatedBy(MathHelper.ToRadians(-4));

                    counter++;

                    int projectileType1 = counter == 1
                        ? ModContent.ProjectileType<NightmareFreezerPro2>()
                        : ModContent.ProjectileType<NightmareFreezerPro3>();

                    int projectileType2 = counter == 1
                        ? ModContent.ProjectileType<NightmareFreezerPro3>()
                        : ModContent.ProjectileType<NightmareFreezerPro2>();

                    IEntitySource source = Projectile.GetSource_FromThis();

                    Projectile.NewProjectile(source, Projectile.Center, vel * multiplier, projectileType1, Projectile.damage, Projectile.knockBack, Projectile.owner);
                    Projectile.NewProjectile(source, Projectile.Center, vel2 * multiplier, projectileType1, Projectile.damage, Projectile.knockBack, Projectile.owner);
                    Projectile.NewProjectile(source, Projectile.Center, vel3 * multiplier, projectileType1, Projectile.damage, Projectile.knockBack, Projectile.owner);

                    Projectile.NewProjectile(source, Projectile.Center, vel4 * multiplier, projectileType2, Projectile.damage, Projectile.knockBack, Projectile.owner);
                    Projectile.NewProjectile(source, Projectile.Center, vel5 * multiplier, projectileType2, Projectile.damage, Projectile.knockBack, Projectile.owner);

                    if (counter >= 2)
                        counter = 0;
                }
            }
            else
            {
                ProjectileTimer = 0;
            }
        }

        public override void SafeOnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Voidfrost>(), 180);
            target.AddBuff(BuffID.Frozen, 60);
            target.AddBuff(BuffID.Frostburn2, 300);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Fade with projectile alpha
            lightColor *= MathHelper.Lerp(1f, 0f, Projectile.alpha / 255f);

            // Main scythe texture
            Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(Texture);
            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                Projectile.rotation + MathHelper.PiOver4 * Projectile.spriteDirection,
                texture.Size() / 2f,
                Projectile.scale,
                Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                0f
            );

            // afterimage
            Color scytheColor = Color.DarkCyan *
                                MathHelper.Lerp(0.15f, 0f, Projectile.alpha / 255f);
            scytheColor.A = 0;

            Texture2D slashTexture = (Texture2D)ModContent.Request<Texture2D>("RagnarokMod/Effects/Assets/Slash_3");
            float slashScale = 2.65f;

            // Two forward-facing afterimages
            Main.EntitySpriteDraw(slashTexture, Projectile.Center - Main.screenPosition, null, scytheColor,
                Projectile.rotation, slashTexture.Size() / 2f, Projectile.scale * slashScale,
                Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);

            Main.EntitySpriteDraw(slashTexture, Projectile.Center - Main.screenPosition, null, scytheColor,
                Projectile.rotation, slashTexture.Size() / 2f, Projectile.scale * slashScale,
                Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);

            // Two mirrored afterimages (rotated by 180)
            Main.EntitySpriteDraw(slashTexture, Projectile.Center - Main.screenPosition, null, scytheColor,
                Projectile.rotation + MathHelper.Pi, slashTexture.Size() / 2f, Projectile.scale * slashScale,
                Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);

            Main.EntitySpriteDraw(slashTexture, Projectile.Center - Main.screenPosition, null, scytheColor,
                Projectile.rotation + MathHelper.Pi, slashTexture.Size() / 2f, Projectile.scale * slashScale,
                Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);

            return false;
        }
    }
}

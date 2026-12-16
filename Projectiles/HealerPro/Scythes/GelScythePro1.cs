using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.HealerItems.Scythes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes
{
    public class GelScythePro1 : ScythePro
    {
        private int gelProjectileTimer;

        public override void SafeSetStaticDefaults()
        {
        }

        public override void SafeSetDefaults()
        {
            Projectile.aiStyle = 0;
            Projectile.light = 0.5f;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 26;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.DamageType = ThoriumDamageBase<HealerDamage>.Instance;
            fadeOutTime = 10;
            fadeOutSpeed = 30;
            rotationSpeed = 0.25f;
            Projectile.Size = new Vector2(92f, 84f);
            Projectile.scale = 1.5f;

            dustOffset = new Vector2(-15f, 15f);
            dustType = DustID.PinkSlime;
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
                player.HeldItem.type == ModContent.ItemType<JellySlicer>())
            {
                gelProjectileTimer++;

                if (gelProjectileTimer >= player.HeldItem.useTime * 2)
                {
                    gelProjectileTimer = 0;

                    Vector2 velocity2 = player.Center - Main.MouseWorld;
                    Vector2 vel = velocity2.SafeNormalize(Vector2.UnitX);
                    float multiplier = -14f;

                    int count = 3;
                    float spread = MathHelper.ToRadians(15f);

                    for (int i = 0; i < count; i++)
                    {
                        float rotation = MathHelper.Lerp(
                            -spread,
                            spread,
                            i / (float)(count - 1)
                        );

                        Vector2 perturbedSpeed = (vel * multiplier).RotatedBy(rotation);

                        Projectile.NewProjectile(
                            Projectile.GetSource_FromThis(),
                            Projectile.Center,
                            perturbedSpeed,
                            ModContent.ProjectileType<GelScythePro2>(),
                            Projectile.damage,
                            Projectile.knockBack,
                            Projectile.owner
                        );
                    }
                }
            }
            else
            {
                gelProjectileTimer = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;

            Vector2 origin = texture.Size() / 2f;

            Color drawColor = Projectile.GetAlpha(lightColor);

            if (Main.player[Projectile.owner].direction != 1)
            {
                Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.FlipHorizontally,
                0);
            }
            else
            {
                Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                drawColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0);
            }

            return false;
        }
    }
}

using Microsoft.Xna.Framework;
using RagnarokMod.Items.HealerItems.Scythes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes
{
    public class WindReaverPro : ScythePro
    {
        private int projectileTimer;
        private int counter;

        public override void SafeSetStaticDefaults()
        {
        }

        public override void SafeAI()
        {
            Player player = Main.player[Projectile.owner];

            if (Projectile.owner != Main.myPlayer)
                return;

            if (player.dead || !player.active || !player.channel ||
                player.noItems || player.CCed ||
                player.HeldItem.type != ModContent.ItemType<WindReaver>())
            {
                return;
            }

            projectileTimer++;

            int useTime = player.HeldItem.useTime * (Projectile.extraUpdates + 1);

            if (projectileTimer < useTime)
                return;

            projectileTimer = 0;

            counter++;

            if (counter >= 2)
            {
                counter = 0;

                Vector2 velocity = (player.Center - Main.MouseWorld).SafeNormalize(Vector2.UnitX);
                velocity *= -20f;

                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    Projectile.Center,
                    velocity,
                    ModContent.ProjectileType<WindSlashPro>(),
                    Projectile.damage,
                    Projectile.knockBack,
                    Projectile.owner
                );
            }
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
            rotationSpeed = 0.33f;
            //scytheCount = 2;
            Projectile.Size = new Vector2(168f, 208f);
            dustOffset = new Vector2(0f, 28f);
            //dustCount = 4;
            dustType = 76;

        }
    }
}

using CalamityEntropyLegacy.Core;
using CalamityMod.Items;
using CalamityMod.Projectiles.Magic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityEntropyLegacy.Content.Items.Books.BookMarks
{
    public class BookMarkFlesh : BookMark
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Pink;
            Item.value = CalamityGlobalItem.RarityPinkBuyPrice;
        }
        public override Texture2D UITexture => BookMark.GetUITexture("Flesh");
        public override void ModifyStat(EBookStatModifer modifer)
        {
            modifer.PenetrateAddition += 1;
            if (!CrossModSystem.IEoRBalancing)
            {
                modifer.lifeSteal += 0.25f;
            }
        }
        public override Color tooltipColor => Color.Red;
        public override EBookProjectileEffect getEffect()
        {
            return new FleshBMEffect();
        }
    }
    public class FleshBMEffect : EBookProjectileEffect
    {
        public override void OnHitNPC(Projectile projectile, NPC target, int damageDone)
        {
            if (((EBookBaseProjectile)projectile.ModProjectile).hitCount == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, CEUtils.randomRot().ToRotationVector2() * 4, ModContent.ProjectileType<BloodBeam>(), (damageDone / 9).Softlimitation(200), projectile.knockBack / 3, projectile.owner);
                }
            }

            var plr = projectile.GetOwner();

            if (CrossModSystem.IEoRBalancing && plr.statLife < plr.statLifeMax2 && Main.rand.NextBool(4))
            {
                if (Main.myPlayer != projectile.owner)
                    return;

                if (!target.CanBeChasedBy(projectile))
                    return;

                Projectile.NewProjectile(
                    projectile.GetSource_FromThis(),
                    projectile.Center,
                    Microsoft.Xna.Framework.Vector2.Zero,
                    305,
                    0,
                    0f,
                    projectile.owner,
                    plr.whoAmI,
                    1,
                    0f
                );

                plr.lifeSteal -= 2;
            }
        }
    }
}
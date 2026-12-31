using CalamityEntropyLegacy.Content.Projectiles;
using CalamityEntropyLegacy.Core;
using CalamityMod.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityEntropyLegacy.Content.Items.Weapons.Whips
{
    public class ForeseeWhip : BaseWhipItem
    {
        public override int TagDamage => CrossModSystem.IEoRBalancing ? 5 : 10;
        public override float TagDamageMult => 1.05f;
        public override float TagCritChance => 0.10f;
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<ForeseeWhipProj>(), 100, 3, 4, 24);
            Item.rare = ItemRarityID.Yellow;
            Item.value = CalamityGlobalItem.RarityYellowBuyPrice;
            Item.autoReuse = true;
        }
    }
}

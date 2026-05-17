namespace Lab2.Builder;

public sealed class GameDirector
{
    public Character CreateDreamHero(HeroBuilder builder)
    {
        return builder
            .WithName("Astra Solis")
            .WithRole("Hero of the Dawn")
            .WithHeight(181)
            .WithBuild("Athletic")
            .WithHairColor("Silver")
            .WithEyeColor("Emerald")
            .AddClothing("Cloak of Dawn")
            .AddClothing("Reinforced boots")
            .AddInventory("Starblade")
            .AddInventory("Healing kit")
            .AddGoodDeed("Protected the city from invaders")
            .AddGoodDeed("Helped the weak")
            .Build();
    }

    public Character CreateWorstEnemy(EnemyBuilder builder)
    {
        return builder
            .WithName("Noctis Vale")
            .WithRole("Nemesis of the Realm")
            .WithHeight(192)
            .WithBuild("Heavy")
            .WithHairColor("Black")
            .WithEyeColor("Crimson")
            .AddClothing("Dark armor")
            .AddClothing("Shadow cape")
            .AddInventory("Curse orb")
            .AddInventory("Poison daggers")
            .AddEvilDeed("Stole the kingdom's relic")
            .AddEvilDeed("Broke the peace treaty")
            .Build();
    }
}
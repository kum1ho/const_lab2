namespace Lab2.Builder;

public sealed class HeroBuilder : ICharacterBuilder<HeroBuilder>
{
    private readonly Character character = new();

    public HeroBuilder WithName(string name)
    {
        character.Name = name;
        return this;
    }

    public HeroBuilder WithRole(string role)
    {
        character.Role = role;
        return this;
    }

    public HeroBuilder WithHeight(int heightCm)
    {
        character.HeightCm = heightCm;
        return this;
    }

    public HeroBuilder WithBuild(string buildType)
    {
        character.BuildType = buildType;
        return this;
    }

    public HeroBuilder WithHairColor(string hairColor)
    {
        character.HairColor = hairColor;
        return this;
    }

    public HeroBuilder WithEyeColor(string eyeColor)
    {
        character.EyeColor = eyeColor;
        return this;
    }

    public HeroBuilder AddClothing(string clothingItem)
    {
        character.Clothing.Add(clothingItem);
        return this;
    }

    public HeroBuilder AddInventory(string inventoryItem)
    {
        character.Inventory.Add(inventoryItem);
        return this;
    }

    public HeroBuilder AddGoodDeed(string goodDeed)
    {
        character.GoodDeeds.Add(goodDeed);
        return this;
    }

    public Character Build()
    {
        return character;
    }
}
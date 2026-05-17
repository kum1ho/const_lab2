namespace Lab2.Builder;

public sealed class EnemyBuilder : ICharacterBuilder<EnemyBuilder>
{
    private readonly Character character = new();

    public EnemyBuilder WithName(string name)
    {
        character.Name = name;
        return this;
    }

    public EnemyBuilder WithRole(string role)
    {
        character.Role = role;
        return this;
    }

    public EnemyBuilder WithHeight(int heightCm)
    {
        character.HeightCm = heightCm;
        return this;
    }

    public EnemyBuilder WithBuild(string buildType)
    {
        character.BuildType = buildType;
        return this;
    }

    public EnemyBuilder WithHairColor(string hairColor)
    {
        character.HairColor = hairColor;
        return this;
    }

    public EnemyBuilder WithEyeColor(string eyeColor)
    {
        character.EyeColor = eyeColor;
        return this;
    }

    public EnemyBuilder AddClothing(string clothingItem)
    {
        character.Clothing.Add(clothingItem);
        return this;
    }

    public EnemyBuilder AddInventory(string inventoryItem)
    {
        character.Inventory.Add(inventoryItem);
        return this;
    }

    public EnemyBuilder AddEvilDeed(string evilDeed)
    {
        character.EvilDeeds.Add(evilDeed);
        return this;
    }

    public Character Build()
    {
        return character;
    }
}
namespace Lab2.Builder;

public interface ICharacterBuilder<TBuilder>
    where TBuilder : ICharacterBuilder<TBuilder>
{
    TBuilder WithName(string name);

    TBuilder WithRole(string role);

    TBuilder WithHeight(int heightCm);

    TBuilder WithBuild(string buildType);

    TBuilder WithHairColor(string hairColor);

    TBuilder WithEyeColor(string eyeColor);

    TBuilder AddClothing(string clothingItem);

    TBuilder AddInventory(string inventoryItem);

    Character Build();
}
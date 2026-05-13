namespace Domain;

public static class AllergenTypeExtensions
{
    public static string ToValue(this EAllergenType allergenType) => allergenType switch
    {
        EAllergenType.Gluten => "gluten",
        EAllergenType.Crustaceans => "crustaceans",
        EAllergenType.Eggs => "eggs",
        EAllergenType.Fish => "fish",
        EAllergenType.Peanuts => "peanuts",
        EAllergenType.Soybeans => "soybeans",
        EAllergenType.Milk => "milk",
        EAllergenType.Nuts => "nuts",
        EAllergenType.Celery => "celery",
        EAllergenType.Mustard => "mustard",
        EAllergenType.SesameSeeds => "sesame seeds",
        EAllergenType.SulphurDioxideAndSulfites => "sulphur dioxide and sulfites",
        EAllergenType.Lupin => "lupin",
        EAllergenType.Molluscs => "molluscs",
        _ => throw new ArgumentOutOfRangeException(nameof(allergenType), allergenType, null)
    };
}
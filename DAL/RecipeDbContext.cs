using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class RecipeDbContext : DbContext
{
	public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options)
	{
	}

	public DbSet<Recipe> Recipes => Set<Recipe>();

	public DbSet<Ingredient> Ingredients => Set<Ingredient>();

	public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

	public DbSet<IngredientAllergen> IngredientAllergens => Set<IngredientAllergen>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Recipe>(entity =>
		{
			entity.Property(r => r.Name)
				.HasMaxLength(200)
				.IsRequired();

			entity.Property(r => r.Instructions)
				.IsRequired();

			entity.HasMany(r => r.RecipeIngredients)
				.WithOne(ri => ri.Recipe)
				.HasForeignKey(ri => ri.RecipeId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		modelBuilder.Entity<Ingredient>(entity =>
		{
			entity.Property(i => i.Name)
				.HasMaxLength(200)
				.IsRequired();

			entity.HasMany(i => i.RecipeIngredients)
				.WithOne(ri => ri.Ingredient)
				.HasForeignKey(ri => ri.IngredientId)
				.OnDelete(DeleteBehavior.Restrict);

			entity.HasMany(i => i.IngredientAllergens)
				.WithOne(ia => ia.Ingredient)
				.HasForeignKey(ia => ia.IngredientId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		modelBuilder.Entity<RecipeIngredient>(entity =>
		{
			entity.HasIndex(ri => new { ri.RecipeId, ri.IngredientId })
				.IsUnique();

			entity.Property(ri => ri.AmountInReferenceUnits)
				.IsRequired();
		});

		modelBuilder.Entity<IngredientAllergen>(entity =>
		{
			entity.HasIndex(ia => new { ia.IngredientId, ia.AllergenType })
				.IsUnique();

			entity.Property(ia => ia.AllergenType)
				.HasConversion<int>()
				.IsRequired();
		});
	}
}

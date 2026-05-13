namespace Domain;

public static class MealCourseExtensions
{
    public static string ToValue(this EMealCourse mealCourse) => mealCourse switch
    {
        EMealCourse.Appetizer => "appetizer",
        EMealCourse.MainCourse => "main course",
        EMealCourse.Dessert => "dessert",
        EMealCourse.SideDish => "side dish",
        EMealCourse.Salad => "salad",
        EMealCourse.Soup => "soup",
        EMealCourse.Beverage => "beverage",
        _ => throw new ArgumentOutOfRangeException(nameof(mealCourse), mealCourse, null)
    };

}
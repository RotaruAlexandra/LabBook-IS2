using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace LabBook.Helpers;

public static class EnumExtensions
{
    public static string DisplayName(this Enum value) =>
        value.GetType().GetMember(value.ToString()).FirstOrDefault()
            ?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
}

public sealed record Result(IReadOnlyList<string> Errors)
{
    public bool Ok => Errors.Count == 0;
    public static Result Success => new(Array.Empty<string>());
    public static Result Fail(params string[] errors) => new(errors);
    public static Result Fail(IEnumerable<string> errors) => new(errors.ToList());
}

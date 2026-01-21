namespace IZI.DA.Presentation.Validation;

public static class ValidationHelper
{
    public static bool IsInvalidDate(DateTime? date)
    {
        if (!date.HasValue)
            return true;

        return !DateTime.TryParse(date.Value.ToString("o"), out _);
    }

}


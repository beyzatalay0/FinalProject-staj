using Core.Utilities.Results;

namespace Core.Utilities.Business;

public class BusinessRule
{
    public static IResult Run(params IResult[] Logics)
    {
        foreach (var Logic in Logics)
        {
            if (!Logic.Success)
            {
                return Logic;
            }
        }

        return null;
    }
}
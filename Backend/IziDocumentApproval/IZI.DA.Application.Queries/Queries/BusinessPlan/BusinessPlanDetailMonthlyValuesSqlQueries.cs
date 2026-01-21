namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanDetailMonthlyValuesSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessPlanDetailMonthlyValues ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanDetailMonthlyValues WHERE Id = @Id ORDER BY Created DESC";

    public const string QueryGetByBusinessPlanDetailId = @"SELECT * FROM BusinessPlanDetailMonthlyValues WHERE BusinessPlanDetailId = @BusinessPlanDetailId ORDER BY Created DESC";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanDetailMonthlyValues (
                Id,
                BusinessPlanDetailId,
                Month,
                Year,
                Value,
                Created,
                Modified
            )
            VALUES (
                @Id,
                @BusinessPlanDetailId,
                @Month,
                @Year,
                @Value,
                @Created,
                @Modified
            )";

    public const string QueryUpdate = @"
            UPDATE BusinessPlanDetailMonthlyValues
            SET
                BusinessPlanDetailId = @BusinessPlanDetailId,
                Month = @Month,
                Year = @Year,
                Value = @Value,
                Modified = @Modified
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanDetailMonthlyValues WHERE Id = @Id";

    public const string QueryDeleteByDetailIds = @"DELETE FROM BusinessPlanDetailMonthlyValues WHERE BusinessPlanDetailId IN @BusinessPlanDetailIds";

    public const string QueryGetByDetailId = @"SELECT * FROM BusinessPlanDetailMonthlyValues WHERE BusinessPlanDetailId = @BusinessPlanDetailId ORDER BY Year, Month";
}


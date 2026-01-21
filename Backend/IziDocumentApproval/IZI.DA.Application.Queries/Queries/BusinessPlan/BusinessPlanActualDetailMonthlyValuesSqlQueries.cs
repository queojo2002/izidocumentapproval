namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanActualDetailMonthlyValuesSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessPlanActualDetailMonthlyValues ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanActualDetailMonthlyValues WHERE Id = @Id ORDER BY Created DESC";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanActualDetailMonthlyValues (
                Id,
                BusinessPlanActualDetailId,
                [Index],
                Title,
                Month,
                Year,
                Value,
                Created,
                Modified
            )
            VALUES (
                @Id,
                @BusinessPlanActualDetailId,
                @Index,
                @Title,
                @Month,
                @Year,
                @Value,
                @Created,
                @Modified
            )";

    public const string QueryUpdate = @"
            UPDATE BusinessPlanActualDetailMonthlyValues
            SET
                BusinessPlanActualDetailId = @BusinessPlanActualDetailId,
                [Index] = @Index,
                Title = @Title,
                Month = @Month,
                Year = @Year,
                Value = @Value,
                Modified = @Modified
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanActualDetailMonthlyValues WHERE Id = @Id";

    public const string QueryGetByBusinessPlanActualDetailId = @"
            SELECT * 
            FROM BusinessPlanActualDetailMonthlyValues 
            WHERE BusinessPlanActualDetailId = @BusinessPlanActualDetailId 
            ORDER BY Year, Month, [Index]";
}


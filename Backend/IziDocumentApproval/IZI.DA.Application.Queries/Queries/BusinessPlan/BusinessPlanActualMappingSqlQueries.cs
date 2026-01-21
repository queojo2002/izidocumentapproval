namespace IZI.DA.Application.Queries.Queries.BusinessPlan;

public static class BusinessPlanActualMappingSqlQueries
{

    public const string QueryGetAll = @"SELECT * FROM BusinessPlanActualMapping ORDER BY Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessPlanActualMapping WHERE Id = @Id";

    public const string QueryGetByBusinessPlanActualId = @"
            SELECT * 
            FROM BusinessPlanActualMapping 
            WHERE BusinessPlanActualId = @BusinessPlanActualId";

    public const string QueryInsert = @"
            INSERT INTO BusinessPlanActualMapping (
                Id,
                BusinessPlanActualId,
                BusinessPlanId,
                Created,
                Modified
            )
            VALUES (
                @Id,
                @BusinessPlanActualId,
                @BusinessPlanId,
                @Created,
                @Modified
            );";

    public const string QueryUpdate = @"
            UPDATE BusinessPlanActualMapping
            SET
                BusinessPlanActualId = @BusinessPlanActualId,
                BusinessPlanId = @BusinessPlanId,
                Modified = @Modified
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM BusinessPlanActualMapping WHERE Id = @Id";

    public const string QueryDeleteByActualId = @"DELETE FROM BusinessPlanActualMapping WHERE BusinessPlanActualId = @BusinessPlanActualId";
}


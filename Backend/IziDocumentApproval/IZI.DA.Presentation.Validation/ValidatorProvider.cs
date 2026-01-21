namespace IZI.DA.Presentation.Validation;
public class ValidatorProvider
{
    /*private readonly IValidator<UserRegisterRequest> _registerRequestValidator;
    private readonly IValidator<UserLoginRequest> _loginRequestValidator;
    private readonly IValidator<CategoryAssessmentTypeModel> _categoryAssessmentTypeValidator;
    private readonly IValidator<CategoryObjectGroupModel> _categoryObjectGroupValidator;
    private readonly IValidator<CategorySourcePlanningModel> _categorySourcePlanningValidator;
    private readonly IValidator<CategoryStatusModel> _categoryStatusValidator;
    private readonly IValidator<CategoryTimeTypeModel> _categoryTimeTypeValidator;
    private readonly IValidator<CategoryJobStatusModel> _categoryJobStatusValidator;
    private readonly IValidator<TypeAssessmentModel> _typeAssessmentValidator;
    private readonly IValidator<CategoryCriteriaModel> _categoryCriteriaValidator;
    private readonly IValidator<EvaluationsModel> _evaluationsValidator;
    private readonly IValidator<EvaluationsCriteriaModel> _evaluationsCriteriaValidator;
    private readonly IValidator<CategoryReviewModel> _categoryReviewValidator;*/


    public ValidatorProvider(
        /*IValidator<UserRegisterRequest> registerRequestValidator,
        IValidator<UserLoginRequest> loginRequestValidator,
        IValidator<CategoryAssessmentTypeModel> categoryAssessmentTypeValidator,
        IValidator<CategoryObjectGroupModel> categoryObjectGroupValidator,
        IValidator<CategorySourcePlanningModel> categorySourcePlanningValidator,
        IValidator<CategoryStatusModel> categoryStatusValidator,
        IValidator<CategoryTimeTypeModel> categoryTimeTypeValidator,
        IValidator<CategoryJobStatusModel> categoryJobStatusValidator,
        IValidator<TypeAssessmentModel> typeAssessmentValidator,
        IValidator<CategoryCriteriaModel> categoryCriteriaValidator,
        IValidator<EvaluationsModel> evaluationsValidator,
        IValidator<EvaluationsCriteriaModel> evaluationsCriteriaValidator,
        IValidator<CategoryReviewModel> categoryReviewValidator*/
        )
    {
        /* _registerRequestValidator = registerRequestValidator;
         _loginRequestValidator = loginRequestValidator;
         _categoryAssessmentTypeValidator = categoryAssessmentTypeValidator;
         _categoryObjectGroupValidator = categoryObjectGroupValidator;
         _categorySourcePlanningValidator = categorySourcePlanningValidator;
         _categoryStatusValidator = categoryStatusValidator;
         _categoryTimeTypeValidator = categoryTimeTypeValidator;
         _categoryJobStatusValidator = categoryJobStatusValidator;
         _typeAssessmentValidator = typeAssessmentValidator;
         _categoryCriteriaValidator = categoryCriteriaValidator;
         _evaluationsValidator = evaluationsValidator;
         _evaluationsCriteriaValidator = evaluationsCriteriaValidator;
         _categoryReviewValidator = categoryReviewValidator;*/
    }

    /*public ValidationResult Validate(UserRegisterRequest request)
    {
        return _registerRequestValidator.Validate(request);
    }

    public ValidationResult Validate(UserLoginRequest request)
    {
        return _loginRequestValidator.Validate(request);
    }

    public ValidationResult Validate(CategoryAssessmentTypeModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryAssessmentTypeValidator.Validate(request);
        }
        return _categoryAssessmentTypeValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }
    public ValidationResult Validate(CategoryReviewModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryReviewValidator.Validate(request);
        }
        return _categoryReviewValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(CategoryObjectGroupModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryObjectGroupValidator.Validate(request);
        }
        return _categoryObjectGroupValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(CategorySourcePlanningModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categorySourcePlanningValidator.Validate(request);
        }
        return _categorySourcePlanningValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(CategoryStatusModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryStatusValidator.Validate(request);
        }
        return _categoryStatusValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(CategoryTimeTypeModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryTimeTypeValidator.Validate(request);
        }
        return _categoryTimeTypeValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(CategoryJobStatusModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryJobStatusValidator.Validate(request);
        }
        return _categoryJobStatusValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(TypeAssessmentModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _typeAssessmentValidator.Validate(request);
        }
        return _typeAssessmentValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(CategoryCriteriaModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _categoryCriteriaValidator.Validate(request);
        }
        return _categoryCriteriaValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(EvaluationsModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _evaluationsValidator.Validate(request);
        }
        return _evaluationsValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }

    public ValidationResult Validate(EvaluationsCriteriaModel request, string ruleSet = "Insert")
    {
        if (string.IsNullOrEmpty(ruleSet))
        {
            return _evaluationsCriteriaValidator.Validate(request);
        }
        return _evaluationsCriteriaValidator.Validate(request, options => options.IncludeRuleSets(ruleSet));
    }*/


}
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;
namespace IZI.DA.Application.Implement;

public class UnitOfWork : IUnitOfWork
{
    public IUserRepository User { get; }
    public IRoleRepository Role { get; }
    public IProfileRepository Profile { get; }
    public IUserRoleRepository UserRole { get; }
    public ICompanyInfoRepository CompanyInfo { get; }
    public IKHMasterDataRepository KHMasterData { get; }
    public IPLMasterDataRepository PLMasterData { get; }
    public IUserTypeRepository UserType { get; }
    public IUnitRepository Unit { get; }
    public INavigationRepository Navigation { get; }
    public INotificationRepository Notification { get; }
    public IFieldRepository Field { get; }
    public IFieldOptionRepository FieldOption { get; }
    public IAppRepository App { get; }
    public IAppFieldSectionRepository AppFieldSection { get; }
    public IAppFieldSectionFieldRepository AppFieldSectionField { get; }
    public ICategoryRepository Category { get; }
    public ICategoryItemRepository CategoryItem { get; }
    public IMenuAppRepository MenuApp { get; }
    public IMenuRepository Menu { get; }
    public IAppFieldRepository AppField { get; }
    public IAppLogRepository AppLog { get; }
    public IWorkflowTemplateRepository WorkflowTemplate { get; }
    public IWorkflowStepRepository WorkflowStep { get; }
    public IWorkFlowRepository WorkFlow { get; }
    public IWorkFlowHistoryRepository WorkFlowHistory { get; }
    public IAnalystRepository Analyst { get; }
    public IAppDataLinkConfigRepository AppDataLinkConfig { get; }
    public IAppDataLinkMappingRepository AppDataLinkMapping { get; }
    public IGeneralJournalsDraftrRepository GeneralJournalsDraftr { get; }
    public IGeneralJournalsDraftByFieldRepository GeneralJournalsDraftByField { get; }
    public IGeneralJournalsDraftMappingRepository GeneralJournalsDraftMapping { get; }
    public IMappingColumnRepository MappingColumn { get; }
    public IGeneralJournalDetailRepository GeneralJournalDetail { get; }
    public IDocumentsIncomingTextRepository DocumentsIncomingText { get; }
    public IReceivingDepartmentDocumentRepository ReceivingDepartmentDocument { get; }
    public IFormulaRepository Formula { get; }
    public IGeneralJournalTypeRepository GeneralJournalType { get; }
    public IObjectMasterRepository ObjectMaster { get; }
    public IUnitOfMeasureRepository UnitOfMeasure { get; }
    public IVatRateRepository VatRate { get; }
    public IStatusRepository Status { get; }
    public IFinancialAccountRepository FinancialAccount { get; }
    public ITaskManagementRepository TaskManagement { get; }
    public IDiscussionRepository Discussion { get; }
    public IAttachmentFileRepository AttachmentFile { get; }
    public IDocumentForwardingRepository DocumentForwarding { get; }
    public IDocumentsInternalTextRepository DocumentsInternalText { get; }
    public IWorkflowDocumentRepository WorkflowDocument { get; }
    public IGeneralJournalRepository GeneralJournal { get; }
    public IAccrualBalanceSheetRepository AccrualBalanceSheet { get; }
    public ITermLockRepository TermLock { get; }
    public IDocumentTemplateDataRepository DocumentTemplateData { get; }
    public IAccountingBalanceSheetRepository AccountingBalanceSheet { get; }
    public ICashFlowRepository CashFlow { get; }
    public ICashFlowTemplateRepository CashFlowTemplate { get; }
    public IExplanationRepository Explanation { get; }
    public IBusinessActivityResultRepository BusinessActivityResult { get; }
    public IBusinessActivityResultTemplateRepository BusinessActivityResultTemplate { get; }
    public IGeneralJournalDraftDetailsRepository GeneralJournalDraftDetails { get; }
    public ILinkDocumentRepository LinkDocument { get; }
    public IBusinessPlanTemplateRepository BusinessPlanTemplate { get; }
    public IBusinessPlanTemplateDetailsRepository BusinessPlanTemplateDetails { get; }
    public IBusinessPlanRepository BusinessPlan { get; }
    public IBusinessPlanActualRepository BusinessPlanActual { get; }
    public IExplanationTemplateMappingRepository ExplanationTemplateMapping { get; }
    public ITrialRegistrationsRepository TrialRegistration { get; }
    public IDocumentDraftRepository DocumentDraft { get; }
    public IDocumentsOutgoingTextRepository DocumentsOutgoingText { get; }
    public IDocumentTypeRepository DocumentType { get; }
    public IPartnerRepository Partner { get; }
    public IConfidentialLevelRepository ConfidentialLevel { get; }
    public IUrgencyLevelRepository UrgencyLevel { get; }
    public IDocumentMappingPartnerRepository DocumentMappingPartner { get; }
    public IDocumentForwardingMappingDocumentRepository DocumentForwardingMappingDocument { get; }
    public IHandlerRepository Handler { get; set; }
    public IAppForwardingRepository AppForwarding { get; set; }
    public IAppForWardingLogRepository AppForWardingLog { get; }
    public IAnnouncementRepository Announcement { get; set; }
    public ISearchIndexRepository SearchIndex { get; set; }
    public IEmailTemplateRepository EmailTemplate { get; set; }
    public IWorkScheduleRepository WorkSchedule { get; set; }
    public IChatRepository Chat { get; set; }
    public ISignatureRepository Signature { get; set; }
    public ICommentRepository Comment { get; }
    public ICommentLikeRepository CommentLike { get; }
    public IWorkFlowDocumentHistoryRepository WorkFlowDocumentHistory { get; set; }
    public IGeneralInformationRepository GeneralInformation { get; set; }
    public IDelegateRepository Delegate { get; set; }
    public UnitOfWork(
           IUserRepository userRepository,
           IRoleRepository roleRepository,
           ICompanyInfoRepository companyInfoRepository,
           IKHMasterDataRepository kHMasterDataRepository,
           IPLMasterDataRepository pLMasterDataRepository,
           IProfileRepository profileRepository,
           IUserRoleRepository userRoleRepository,
           IUserTypeRepository userTypeRepository,
           IUnitRepository unitRepository,
           INavigationRepository navigationRepository,
           IFieldOptionRepository fieldOptionRepository,
           IFieldRepository fieldRepository,
           IAppRepository appRepository,
           IAppFieldSectionRepository appFieldSectionRepository,
           IAppFieldSectionFieldRepository appFieldSectionFieldRepository,
           IMenuAppRepository menuAppRepository,
           IMenuRepository menuRepository,
           IAppFieldRepository appFieldRepository,
           IAppLogRepository appLogRepository,
           ICategoryRepository categoryRepository,
           ICategoryItemRepository categoryItemRepository,
           IWorkflowTemplateRepository workflowTemplateRepository,
           IWorkflowStepRepository workflowStepRepository,
           IWorkFlowRepository workFlowRepository,
           IWorkFlowHistoryRepository workFlowHistoryRepository,
           IAnalystRepository analyst,
           IAppDataLinkConfigRepository appDataLinkConfig,
           IAppDataLinkMappingRepository appDataLinkMapping,
           INotificationRepository notification,
           IGeneralJournalsDraftrRepository generalJournalsDraftrRepository,
           IGeneralJournalsDraftByFieldRepository generalJournalsDraftByFieldRepository,
           IGeneralJournalsDraftMappingRepository generalJournalsDraftMappingRepository,
           IMappingColumnRepository mappingColumnRepository,
           IGeneralJournalDetailRepository generalJournalDetailRepository,
           IDocumentsIncomingTextRepository documentsIncomingTextRepository,
           IReceivingDepartmentDocumentRepository receivingDepartmentDocumentRepository,
           IFormulaRepository formulaRepository,
           IGeneralJournalTypeRepository generalJournalTypeRepository,
           IObjectMasterRepository objectMaster,
           IUnitOfMeasureRepository unitOfMeasure,
           IVatRateRepository vatRate,
           IStatusRepository status,
           ITaskManagementRepository taskManagementRepository,
           IDiscussionRepository discussionRepository,
           IAttachmentFileRepository attachmentFileRepository,
           IDocumentForwardingRepository documentForwardingRepository,
           IFinancialAccountRepository financialAccountRepository,
           IDocumentsInternalTextRepository documentsInternalTextRepository,
           IWorkflowDocumentRepository workflowDocumentRepository,
           IGeneralJournalRepository generalJournalRepository,
           ITermLockRepository termLock,
           IDocumentTemplateDataRepository documentTemplateDataRepository,
           IAccrualBalanceSheetRepository accrualBalanceSheetRepository,
           IAccountingBalanceSheetRepository accountingBalanceSheetRepository,
           ICashFlowRepository cashFlowRepository,
           ICashFlowTemplateRepository cashFlowTemplateRepository,
           IBusinessActivityResultRepository businessActivityResultRepository,
           IBusinessActivityResultTemplateRepository businessActivityResultTemplateRepository,
           IExplanationRepository explanationRepository,
           ILinkDocumentRepository linkDocumentRepository,
           IGeneralJournalDraftDetailsRepository generalJournalDraftDetailsRepository,
           IBusinessPlanTemplateRepository businessPlanTemplateRepository,
           IBusinessPlanTemplateDetailsRepository businessPlanTemplateDetailsRepository,
           IBusinessPlanRepository businessPlanRepository,
           IBusinessPlanActualRepository businessPlanActualRepository,
           IExplanationTemplateMappingRepository explanationTemplateMappingRepository,
           ITrialRegistrationsRepository trialRegistrationsRepository,
           IDocumentDraftRepository documentDraftRepository,
           IDocumentsOutgoingTextRepository documentsOutgoingTextRepository,
           IPartnerRepository partnerRepository,
           IConfidentialLevelRepository confidentialLevelRepository,
           IUrgencyLevelRepository urgencyLevelRepository,
           IDocumentTypeRepository documentTypeRepository,
           IDocumentMappingPartnerRepository documentMappingPartnerRepository,
           IDocumentForwardingMappingDocumentRepository documentForwardingMappingDocumentRepository,
           IHandlerRepository handlerRepository,
           IAppForwardingRepository appForwardingRepository,
           IAppForWardingLogRepository appForWardingLogRepository,
           IAnnouncementRepository announcementRepository,
           ISearchIndexRepository searchIndexRepository,
           IEmailTemplateRepository emailTemplateRepository,
           IWorkScheduleRepository workScheduleRepository,
           IChatRepository chatRepository,
           ISignatureRepository signatureRepository,
           ICommentLikeRepository commentLikeRepository,
           ICommentRepository commentRepository,
           IWorkFlowDocumentHistoryRepository workFlowDocumentHistoryRepository,
           IGeneralInformationRepository generalInformationRepository,
           IDelegateRepository delegateRepository

    )
    {
        User = userRepository;
        CompanyInfo = companyInfoRepository;
        KHMasterData = kHMasterDataRepository;
        PLMasterData = pLMasterDataRepository;
        Profile = profileRepository;
        Role = roleRepository;
        UserRole = userRoleRepository;
        UserType = userTypeRepository;
        Unit = unitRepository;
        Navigation = navigationRepository;
        Field = fieldRepository;
        FieldOption = fieldOptionRepository;
        App = appRepository;
        AppFieldSection = appFieldSectionRepository;
        AppFieldSectionField = appFieldSectionFieldRepository;
        MenuApp = menuAppRepository;
        Menu = menuRepository;
        AppField = appFieldRepository;
        AppLog = appLogRepository;
        Category = categoryRepository;
        CategoryItem = categoryItemRepository;
        WorkflowTemplate = workflowTemplateRepository;
        WorkflowStep = workflowStepRepository;
        WorkFlow = workFlowRepository;
        WorkFlowHistory = workFlowHistoryRepository;
        Analyst = analyst;
        AppDataLinkConfig = appDataLinkConfig;
        AppDataLinkMapping = appDataLinkMapping;
        Notification = notification;
        GeneralJournalsDraftr = generalJournalsDraftrRepository;
        GeneralJournalsDraftByField = generalJournalsDraftByFieldRepository;
        GeneralJournalsDraftMapping = generalJournalsDraftMappingRepository;
        MappingColumn = mappingColumnRepository;
        GeneralJournalDetail = generalJournalDetailRepository;
        DocumentsIncomingText = documentsIncomingTextRepository;
        ReceivingDepartmentDocument = receivingDepartmentDocumentRepository;
        Formula = formulaRepository;
        GeneralJournalType = generalJournalTypeRepository;
        ObjectMaster = objectMaster;
        UnitOfMeasure = unitOfMeasure;
        VatRate = vatRate;
        Status = status;
        TaskManagement = taskManagementRepository;
        Discussion = discussionRepository;
        AttachmentFile = attachmentFileRepository;
        DocumentForwarding = documentForwardingRepository;
        FinancialAccount = financialAccountRepository;
        DocumentsInternalText = documentsInternalTextRepository;
        WorkflowDocument = workflowDocumentRepository;
        GeneralJournal = generalJournalRepository;
        AccrualBalanceSheet = accrualBalanceSheetRepository;
        TermLock = termLock;
        DocumentTemplateData = documentTemplateDataRepository;
        AccountingBalanceSheet = accountingBalanceSheetRepository;
        CashFlow = cashFlowRepository;
        CashFlowTemplate = cashFlowTemplateRepository;
        Explanation = explanationRepository;
        BusinessActivityResult = businessActivityResultRepository;
        BusinessActivityResultTemplate = businessActivityResultTemplateRepository;
        GeneralJournalDraftDetails = generalJournalDraftDetailsRepository;
        LinkDocument = linkDocumentRepository;
        BusinessPlanTemplate = businessPlanTemplateRepository;
        BusinessPlanTemplateDetails = businessPlanTemplateDetailsRepository;
        BusinessPlan = businessPlanRepository;
        ExplanationTemplateMapping = explanationTemplateMappingRepository;
        BusinessPlanActual = businessPlanActualRepository;
        TrialRegistration = trialRegistrationsRepository;
        DocumentDraft = documentDraftRepository;
        DocumentsOutgoingText = documentsOutgoingTextRepository;
        Partner = partnerRepository;
        ConfidentialLevel = confidentialLevelRepository;
        UrgencyLevel = urgencyLevelRepository;
        DocumentType = documentTypeRepository;
        DocumentMappingPartner = documentMappingPartnerRepository;
        DocumentForwardingMappingDocument = documentForwardingMappingDocumentRepository;
        Handler = handlerRepository;
        AppForwarding = appForwardingRepository;
        AppForWardingLog = appForWardingLogRepository;
        Announcement = announcementRepository;
        SearchIndex = searchIndexRepository;
        EmailTemplate = emailTemplateRepository;
        WorkSchedule = workScheduleRepository;
        Chat = chatRepository;
        Signature = signatureRepository;
        Comment = commentRepository;
        CommentLike = commentLikeRepository;
        WorkFlowDocumentHistory = workFlowDocumentHistoryRepository;
        GeneralInformation = generalInformationRepository;
        Delegate = delegateRepository;
    }
}
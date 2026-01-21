using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;

namespace IZI.DA.Application.Interface;

public interface IUnitOfWork
{
    IUserRepository User { get; }
    IRoleRepository Role { get; }
    IProfileRepository Profile { get; }
    ICompanyInfoRepository CompanyInfo { get; }
    IKHMasterDataRepository KHMasterData { get; }
    IPLMasterDataRepository PLMasterData { get; }
    IUserRoleRepository UserRole { get; }
    IUserTypeRepository UserType { get; }
    IUnitRepository Unit { get; }
    INavigationRepository Navigation { get; }
    INotificationRepository Notification { get; }
    IFieldRepository Field { get; }
    IFieldOptionRepository FieldOption { get; }
    IAppRepository App { get; }
    ICategoryRepository Category { get; }
    ICategoryItemRepository CategoryItem { get; }
    IMenuAppRepository MenuApp { get; }
    IMenuRepository Menu { get; }
    IAppFieldRepository AppField { get; }
    IAppFieldSectionRepository AppFieldSection { get; }
    IAppFieldSectionFieldRepository AppFieldSectionField { get; }
    IAppLogRepository AppLog { get; }
    IWorkflowTemplateRepository WorkflowTemplate { get; }
    IWorkflowStepRepository WorkflowStep { get; }
    IWorkFlowRepository WorkFlow { get; }
    IWorkFlowHistoryRepository WorkFlowHistory { get; }
    IAnalystRepository Analyst { get; }
    IAppDataLinkConfigRepository AppDataLinkConfig { get; }
    IAppDataLinkMappingRepository AppDataLinkMapping { get; }
    IGeneralJournalsDraftrRepository GeneralJournalsDraftr { get; }
    IGeneralJournalsDraftByFieldRepository GeneralJournalsDraftByField { get; }
    IGeneralJournalsDraftMappingRepository GeneralJournalsDraftMapping { get; }
    IMappingColumnRepository MappingColumn { get; }
    IGeneralJournalDetailRepository GeneralJournalDetail { get; }
    IDocumentsIncomingTextRepository DocumentsIncomingText { get; }
    IReceivingDepartmentDocumentRepository ReceivingDepartmentDocument { get; }
    IGeneralJournalTypeRepository GeneralJournalType { get; }
    IFormulaRepository Formula { get; }
    IObjectMasterRepository ObjectMaster { get; }
    IUnitOfMeasureRepository UnitOfMeasure { get; }
    IVatRateRepository VatRate { get; }
    IStatusRepository Status { get; }
    IFinancialAccountRepository FinancialAccount { get; }
    ITaskManagementRepository TaskManagement { get; }
    IDiscussionRepository Discussion { get; }
    IAttachmentFileRepository AttachmentFile { get; }
    IDocumentForwardingRepository DocumentForwarding { get; }
    IDocumentsInternalTextRepository DocumentsInternalText { get; }
    IWorkflowDocumentRepository WorkflowDocument { get; }
    IGeneralJournalRepository GeneralJournal { get; }
    IAccrualBalanceSheetRepository AccrualBalanceSheet { get; }
    ITermLockRepository TermLock { get; }
    IDocumentTemplateDataRepository DocumentTemplateData { get; }
    IAccountingBalanceSheetRepository AccountingBalanceSheet { get; }
    ICashFlowRepository CashFlow { get; }
    ICashFlowTemplateRepository CashFlowTemplate { get; }
    IExplanationRepository Explanation { get; }
    IBusinessActivityResultTemplateRepository BusinessActivityResultTemplate { get; }
    IBusinessActivityResultRepository BusinessActivityResult { get; }
    IGeneralJournalDraftDetailsRepository GeneralJournalDraftDetails { get; }
    ILinkDocumentRepository LinkDocument { get; }
    IBusinessPlanTemplateRepository BusinessPlanTemplate { get; }
    IBusinessPlanTemplateDetailsRepository BusinessPlanTemplateDetails { get; }
    IBusinessPlanRepository BusinessPlan { get; }
    IBusinessPlanActualRepository BusinessPlanActual { get; }
    IExplanationTemplateMappingRepository ExplanationTemplateMapping { get; }
    ITrialRegistrationsRepository TrialRegistration { get; }
    IDocumentDraftRepository DocumentDraft { get; }
    IDocumentsOutgoingTextRepository DocumentsOutgoingText { get; }
    IDocumentTypeRepository DocumentType { get; }
    IPartnerRepository Partner { get; }
    IConfidentialLevelRepository ConfidentialLevel { get; }
    IUrgencyLevelRepository UrgencyLevel { get; }
    IDocumentMappingPartnerRepository DocumentMappingPartner { get; }
    IDocumentForwardingMappingDocumentRepository DocumentForwardingMappingDocument { get; }
    IHandlerRepository Handler { get; }
    IAppForwardingRepository AppForwarding { get; }
    IAppForWardingLogRepository AppForWardingLog { get; }
    IAnnouncementRepository Announcement { get; }
    ISearchIndexRepository SearchIndex { get; }
    IEmailTemplateRepository EmailTemplate { get; }
    IWorkScheduleRepository WorkSchedule { get; }
    IChatRepository Chat { get; }
    ISignatureRepository Signature { get; }
    ICommentLikeRepository CommentLike { get; }
    ICommentRepository Comment { get; }
    IWorkFlowDocumentHistoryRepository WorkFlowDocumentHistory { get; }
    IGeneralInformationRepository GeneralInformation { get; }
    IDelegateRepository Delegate { get; }

}
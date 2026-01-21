import { Action, configureStore, ThunkAction } from "@reduxjs/toolkit";
import createSagaMiddleware from "redux-saga";
// import { createLogger } from "redux-logger";
import { AuthApisService } from "@API/services/AuthApis.service";
import { CategoryService } from "@API/services/Category.service";
import { FieldService } from "@API/services/Field.service";
import { NavigationApisService } from "@API/services/Navigation.service";
import { NewsApisService } from "@API/services/NewsApis.service";
import { NotificationService } from "@API/services/Notification.service";
import { RoleApisService } from "@API/services/Role.service";
import { UnitApisService } from "@API/services/UnitApis.service";
import { UserApisService } from "@API/services/UserApis.service";
import { UserTypeApisService } from "@API/services/UserType.service";
import { WorkFlowApisService } from "@API/services/WorkFlowApis.service";
import { WorkFlowDocumentApisService } from "@API/services/WorkFlowDocumentApis.service";
import { WorkflowStepApisService } from "@API/services/WorkflowStepApis.service";
import { WorkflowTemplateApisService } from "@API/services/WorkflowTemplateApis.service";
import { setupListeners } from "@reduxjs/toolkit/query";
import { AccountingBalanceSheetService } from "~/API/services/AccountingBalanceSheet.service";
import { AccrualBalanceSheetService } from "~/API/services/AccrualBalanceSheet.service";
import { AnalystService } from "~/API/services/Analyst.service";
import { AnnouncementService } from "~/API/services/Announcement.service";
import { AppService } from "~/API/services/App.service";
import { AppDataLinkConfigService } from "~/API/services/AppDataLinkConfig.service";
import { AppDataLinkMappingService } from "~/API/services/AppDataLinkMapping.service";
import { AppFieldService } from "~/API/services/AppField.service";
import { AppFieldSectionService } from "~/API/services/AppFieldSection.service";
import { AppLogService } from "~/API/services/AppLog.service";
import { AttachmentFileService } from "~/API/services/AttachmentFile.Service";
import { BusinessActivityResultService } from "~/API/services/BusinessActivityResult.service";
import { BusinessPlanService } from "~/API/services/BusinessPlan.service";
import { BusinessPlanActualService } from "~/API/services/BusinessPlanActual.service";
import { BusinessPlanTemplateService } from "~/API/services/BusinessPlanTemplate.service";
import { CashFlowService } from "~/API/services/CashFlow.service";
import { CategoryItemService } from "~/API/services/CategoryItem.service";
import { CommentService } from "~/API/services/Comment.service";
import { CompanyInfoApisService } from "~/API/services/CompanyInfoApis.service";
import { ConfidentialLevelService } from "~/API/services/ConfidentialLevel.service";
import { DelegateService } from "~/API/services/Delegate.Service";
import { DocumentService } from "~/API/services/Document.service";
import { DocumentDraftService } from "~/API/services/DocumentDraft.service";
import { DocumentsInternalTextService } from "~/API/services/DocumentsInternalText.service";
import { DocumentsOutgoingTextService } from "~/API/services/DocumentsOutgoingText.service";
import { DocumentTemplateDataService } from "~/API/services/DocumentTemplateData.service";
import { DocumentTypeService } from "~/API/services/DocumentType.service";
import { EmailTemplateService } from "~/API/services/EmailTemplate.service";
import { ExplanationService } from "~/API/services/Explanation.service";
import { ExplanationTemplateMappingService } from "~/API/services/ExplanationTemplateMapping.service";
import { FinancialAccountService } from "~/API/services/FinancialAccountApis.service";
import { FormulaService } from "~/API/services/Formula.service";
import { GeneralInformationService } from "~/API/services/GeneralInformation.service";
import { GeneralJournalsApisService } from "~/API/services/GeneralJournalsApis.service";
import { GeneralJournalsDraftApisService } from "~/API/services/GeneralJournalsDraftApis.service";
import { GeneralJournalTypeService } from "~/API/services/GeneralJournalType.service";
import { KHMasterDataService } from "~/API/services/KHMasterData.service";
import { MenuService } from "~/API/services/Menu.service";
import { MenusService } from "~/API/services/Menus.service";
import { ObjectMasterService } from "~/API/services/ObjectMaster.service";
import { PartnerService } from "~/API/services/Partner.service";
import { PLMasterDataService } from "~/API/services/PLMasterData.service";
import { ProfileService } from "~/API/services/Profile.service";
import { SearchApisService } from "~/API/services/Search.service";
import { SignatureService } from "~/API/services/Signature.service";
import { StatusService } from "~/API/services/Status.service";
import { TaskManagementService } from "~/API/services/TaskManagement.service";
import { TermLockService } from "~/API/services/TermLock.service";
import { TrialRegistrationsService } from "~/API/services/TrialRegistrations.service";
import { UnitOfMeasureService } from "~/API/services/UnitOfMeasure.service";
import { UrgencyLevelService } from "~/API/services/UrgencyLevel.service";
import { VatRateService } from "~/API/services/VatRate.service";
import { ChatAIService } from "~/API/services/ChatAI.service";
import { rtkQueryErrorLogger } from "~/app/middleware";
import rootSaga from "./rootSaga";
import userAuthSlice from "./userAuthSlice";
const sagaMiddleware = createSagaMiddleware();
// const logger = createLogger();
const arrMiddleware: any[] = [
  sagaMiddleware,
  FieldService.middleware,
  AppFieldService.middleware,
  AppFieldSectionService.middleware,
  MenusService.middleware,
  AppLogService.middleware,
  UserApisService.middleware,
  AuthApisService.middleware,
  UnitApisService.middleware,
  UserTypeApisService.middleware,
  RoleApisService.middleware,
  NavigationApisService.middleware,
  WorkflowTemplateApisService.middleware,
  WorkflowStepApisService.middleware,
  WorkFlowApisService.middleware,
  NewsApisService.middleware,
  NotificationService.middleware,
  AppService.middleware,
  MenuService.middleware,
  AnalystService.middleware,
  CategoryService.middleware,
  AppDataLinkConfigService.middleware,
  AppDataLinkMappingService.middleware,
  GeneralJournalsDraftApisService.middleware,
  CategoryItemService.middleware,
  DocumentService.middleware,
  ProfileService.middleware,
  CompanyInfoApisService.middleware,
  PLMasterDataService.middleware,
  KHMasterDataService.middleware,
  FormulaService.middleware,
  GeneralJournalTypeService.middleware,
  ObjectMasterService.middleware,
  UnitOfMeasureService.middleware,
  VatRateService.middleware,
  StatusService.middleware,
  FinancialAccountService.middleware,
  TaskManagementService.middleware,
  DocumentsInternalTextService.middleware,
  GeneralJournalsApisService.middleware,
  AccrualBalanceSheetService.middleware,
  AccountingBalanceSheetService.middleware,
  TermLockService.middleware,
  AttachmentFileService.middleware,
  DocumentTemplateDataService.middleware,
  ExplanationService.middleware,
  CashFlowService.middleware,
  BusinessActivityResultService.middleware,
  BusinessPlanTemplateService.middleware,
  BusinessPlanService.middleware,
  BusinessPlanActualService.middleware,
  ExplanationTemplateMappingService.middleware,
  DocumentDraftService.middleware,
  DocumentsOutgoingTextService.middleware,
  DocumentTypeService.middleware,
  ConfidentialLevelService.middleware,
  PartnerService.middleware,
  UrgencyLevelService.middleware,
  AnnouncementService.middleware,
  TrialRegistrationsService.middleware,
  SearchApisService.middleware,
  EmailTemplateService.middleware,
  SignatureService.middleware,
  CommentService.middleware,
  WorkFlowDocumentApisService.middleware,
  GeneralInformationService.middleware,
  DelegateService.middleware,
  ChatAIService.middleware,
  rtkQueryErrorLogger
];

// if (process.env.NODE_ENV === "development") {
//   arrMiddleware.push(logger);
// }

export const store = configureStore({
  reducer: {
    userAuthSlice: userAuthSlice.reducer,
    [FieldService.reducerPath]: FieldService.reducer,
    [AppFieldService.reducerPath]: AppFieldService.reducer,
    [AppFieldSectionService.reducerPath]: AppFieldSectionService.reducer,
    [MenusService.reducerPath]: MenusService.reducer,
    [AppLogService.reducerPath]: AppLogService.reducer,
    [UserApisService.reducerPath]: UserApisService.reducer,
    [AuthApisService.reducerPath]: AuthApisService.reducer,
    [UnitApisService.reducerPath]: UnitApisService.reducer,
    [UserTypeApisService.reducerPath]: UserTypeApisService.reducer,
    [RoleApisService.reducerPath]: RoleApisService.reducer,
    [NavigationApisService.reducerPath]: NavigationApisService.reducer,
    [WorkflowTemplateApisService.reducerPath]: WorkflowTemplateApisService.reducer,
    [WorkflowStepApisService.reducerPath]: WorkflowStepApisService.reducer,
    [WorkFlowApisService.reducerPath]: WorkFlowApisService.reducer,
    [NewsApisService.reducerPath]: NewsApisService.reducer,
    [NotificationService.reducerPath]: NotificationService.reducer,
    [AppService.reducerPath]: AppService.reducer,
    [MenuService.reducerPath]: MenuService.reducer,
    [AnalystService.reducerPath]: AnalystService.reducer,
    [CategoryService.reducerPath]: CategoryService.reducer,
    [AppDataLinkConfigService.reducerPath]: AppDataLinkConfigService.reducer,
    [AppDataLinkMappingService.reducerPath]: AppDataLinkMappingService.reducer,
    [GeneralJournalsDraftApisService.reducerPath]: GeneralJournalsDraftApisService.reducer,
    [CategoryItemService.reducerPath]: CategoryItemService.reducer,
    [DocumentService.reducerPath]: DocumentService.reducer,
    [ProfileService.reducerPath]: ProfileService.reducer,
    [CompanyInfoApisService.reducerPath]: CompanyInfoApisService.reducer,
    [PLMasterDataService.reducerPath]: PLMasterDataService.reducer,
    [KHMasterDataService.reducerPath]: KHMasterDataService.reducer,
    [FormulaService.reducerPath]: FormulaService.reducer,
    [GeneralJournalTypeService.reducerPath]: GeneralJournalTypeService.reducer,
    [ObjectMasterService.reducerPath]: ObjectMasterService.reducer,
    [UnitOfMeasureService.reducerPath]: UnitOfMeasureService.reducer,
    [VatRateService.reducerPath]: VatRateService.reducer,
    [StatusService.reducerPath]: StatusService.reducer,
    [TaskManagementService.reducerPath]: TaskManagementService.reducer,
    [FinancialAccountService.reducerPath]: FinancialAccountService.reducer,
    [DocumentsInternalTextService.reducerPath]: DocumentsInternalTextService.reducer,
    [GeneralJournalsApisService.reducerPath]: GeneralJournalsApisService.reducer,
    [AccrualBalanceSheetService.reducerPath]: AccrualBalanceSheetService.reducer,
    [AccountingBalanceSheetService.reducerPath]: AccountingBalanceSheetService.reducer,
    [TermLockService.reducerPath]: TermLockService.reducer,
    [AttachmentFileService.reducerPath]: AttachmentFileService.reducer,
    [DocumentTemplateDataService.reducerPath]: DocumentTemplateDataService.reducer,
    [ExplanationService.reducerPath]: ExplanationService.reducer,
    [CashFlowService.reducerPath]: CashFlowService.reducer,
    [BusinessActivityResultService.reducerPath]: BusinessActivityResultService.reducer,
    [BusinessPlanTemplateService.reducerPath]: BusinessPlanTemplateService.reducer,
    [BusinessPlanService.reducerPath]: BusinessPlanService.reducer,
    [BusinessPlanActualService.reducerPath]: BusinessPlanActualService.reducer,
    [ExplanationTemplateMappingService.reducerPath]: ExplanationTemplateMappingService.reducer,
    [DocumentDraftService.reducerPath]: DocumentDraftService.reducer,
    [DocumentsOutgoingTextService.reducerPath]: DocumentsOutgoingTextService.reducer,
    [DocumentTypeService.reducerPath]: DocumentTypeService.reducer,
    [ConfidentialLevelService.reducerPath]: ConfidentialLevelService.reducer,
    [PartnerService.reducerPath]: PartnerService.reducer,
    [UrgencyLevelService.reducerPath]: UrgencyLevelService.reducer,
    [AnnouncementService.reducerPath]: AnnouncementService.reducer,
    [TrialRegistrationsService.reducerPath]: TrialRegistrationsService.reducer,
    [SearchApisService.reducerPath]: SearchApisService.reducer,
    [EmailTemplateService.reducerPath]: EmailTemplateService.reducer,
    [SignatureService.reducerPath]: SignatureService.reducer,
    [CommentService.reducerPath]: CommentService.reducer,
    [WorkFlowDocumentApisService.reducerPath]: WorkFlowDocumentApisService.reducer,
    [GeneralInformationService.reducerPath]: GeneralInformationService.reducer,
    [DelegateService.reducerPath]: DelegateService.reducer,
    [ChatAIService.reducerPath]: ChatAIService.reducer
  },
  devTools: false,
  middleware: (getDefaultMiddleware) => getDefaultMiddleware().concat(...arrMiddleware)
});
setupListeners(store.dispatch);
sagaMiddleware.run(rootSaga);

export type AppDispatch = typeof store.dispatch;
export type RootState = ReturnType<typeof store.getState>;
export type AppThunk<ReturnType = void> = ThunkAction<ReturnType, RootState, unknown, Action<string>>;

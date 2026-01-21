import { lazy } from "react";
const lazyImports = {
  AnalystDynamic: lazy(() =>
    import("@admin/features/analystDynamic").then((module) => ({
      default: module.AnalystDynamic
    }))
  ),
  RenderComponentsDynamic: lazy(() =>
    import("@admin/features/app/components/RenderComponentsDynamic").then((module) => ({
      default: module.RenderComponentsDynamic
    }))
  ),
  RenderAnalystDynamic: lazy(() =>
    import("@admin/features/analystDynamic/components/RenderAnalystDynamic").then((module) => ({
      default: module.RenderAnalystDynamic
    }))
  ),
  App: lazy(() =>
    import("@admin/features/app").then((module) => ({
      default: module.App
    }))
  ),
  AppDetails: lazy(() =>
    import("@admin/features/app").then((module) => ({
      default: module.AppDetails
    }))
  ),
  AppLog: lazy(() =>
    import("@admin/features/appLog").then((module) => ({
      default: module.AppLog
    }))
  ),
  Category: lazy(() =>
    import("@admin/features/category").then((module) => ({
      default: module.Category
    }))
  ),
  Field: lazy(() =>
    import("@admin/features/field").then((module) => ({
      default: module.Field
    }))
  ),
  Document: lazy(() =>
    import("~/package/admin/features/document").then((module) => ({
      default: module.Document
    }))
  ),
  DocumentsIncomingText: lazy(() =>
    import("~/package/admin/features/document").then((module) => ({
      default: module.DocumentsIncomingText
    }))
  ),
  DocumentsInternalText: lazy(() =>
    import("@admin/features/document").then((module) => ({
      default: module.DocumentsInternalText
    }))
  ),
  DocumentDraft: lazy(() =>
    import("@admin/features/documentDraft").then((module) => ({
      default: module.DocumentDraft
    }))
  ),
  GeneralJournalsDraft: lazy(() =>
    import("~/package/admin/features/generalJournalsDraft").then((module) => ({
      default: module.GeneralJournalsDraft
    }))
  ),
  Menu: lazy(() =>
    import("@admin/features/menu").then((module) => ({
      default: module.Menu
    }))
  ),
  Notification: lazy(() =>
    import("~/package/admin/features/notification/pages/Notification").then((module) => ({
      default: module.Notification
    }))
  ),
  Role: lazy(() =>
    import("@admin/features/role").then((module) => ({
      default: module.Role
    }))
  ),
  Task: lazy(() =>
    import("@admin/features/task").then((module) => ({
      default: module.Task
    }))
  ),
  Unit: lazy(() =>
    import("@admin/features/unit").then((module) => ({
      default: module.Unit
    }))
  ),
  UserManage: lazy(() =>
    import("@admin/features/userManage").then((module) => ({
      default: module.UserManage
    }))
  ),
  UserType: lazy(() =>
    import("@admin/features/userType").then((module) => ({
      default: module.UserType
    }))
  ),
  WorkflowTemplate: lazy(() =>
    import("@admin/features/workflowTemplate").then((module) => ({
      default: module.WorkflowTemplate
    }))
  ),
  Profile: lazy(() =>
    import("@admin/features/profile").then((module) => ({
      default: module.Profile
    }))
  ),
  CompanyInfo: lazy(() =>
    import("@admin/features/companyInfo").then((module) => ({
      default: module.CompanyInfo
    }))
  ),
  Dashboard: lazy(() =>
    import("@admin/features/dashBoard").then((module) => ({
      default: module.Dashboard
    }))
  ),
  PLMasterData: lazy(() =>
    import("~/package/admin/features/plMasterData").then((module) => ({
      default: module.PLMasterData
    }))
  ),
  KHMasterData: lazy(() =>
    import("~/package/admin/features/khMasterData").then((module) => ({
      default: module.KHMasterData
    }))
  ),
  Formula: lazy(() =>
    import("~/package/admin/features/formula").then((module) => ({
      default: module.Formula
    }))
  ),
  GeneralJournalType: lazy(() =>
    import("~/package/admin/features/generalJournalType").then((module) => ({
      default: module.GeneralJournalType
    }))
  ),
  ObjectMaster: lazy(() =>
    import("~/package/admin/features/objectMaster").then((module) => ({
      default: module.ObjectMaster
    }))
  ),
  UnitOfMeasure: lazy(() =>
    import("~/package/admin/features/unitOfMeasure").then((module) => ({
      default: module.UnitOfMeasure
    }))
  ),
  VatRate: lazy(() =>
    import("~/package/admin/features/vatRate").then((module) => ({
      default: module.VatRate
    }))
  ),
  Status: lazy(() =>
    import("~/package/admin/features/status").then((module) => ({
      default: module.Status
    }))
  ),
  FinancialAccount: lazy(() =>
    import("~/package/admin/features/financialAccount").then((module) => ({
      default: module.FinancialAccount
    }))
  ),
  GeneralJournals: lazy(() =>
    import("~/package/admin/features/generalJournals").then((module) => ({
      default: module.GeneralJournals
    }))
  ),
  AccrualBalanceSheet: lazy(() =>
    import("~/package/admin/features/accrualBalanceSheet").then((module) => ({
      default: module.AccrualBalanceSheet
    }))
  ),
  AccountingBalanceSheets: lazy(() =>
    import("~/package/admin/features/accountingBalanceSheet").then((module) => ({
      default: module.AccountingBalanceSheets
    }))
  ),
  TermLock: lazy(() =>
    import("~/package/admin/features/termLock").then((module) => ({
      default: module.TermLock
    }))
  ),
  DocumentTemplate: lazy(() =>
    import("~/package/admin/features/documentTemplate").then((module) => ({
      default: module.DocumentTemplate
    }))
  ),
  CashFlow: lazy(() =>
    import("~/package/admin/features/cashFlow").then((module) => ({
      default: module.CashFlowPage
    }))
  ),
  BusinessActivityResultPage: lazy(() =>
    import("~/package/admin/features/businessActivityResult").then((module) => ({
      default: module.BusinessActivityResultPage
    }))
  ),
  Explanation: lazy(() =>
    import("~/package/admin/features/explanation").then((module) => ({
      default: module.Explanation
    }))
  ),
  BusinessPlanPage: lazy(() =>
    import("~/package/admin/features/businessPlan").then((module) => ({
      default: module.BusinessPlanPage
    }))
  ),
  BusinessPlanActualPage: lazy(() =>
    import("~/package/admin/features/businessPlanActual").then((module) => ({
      default: module.BusinessPlanActualPage
    }))
  ),
  DocumentTypePage: lazy(() =>
    import("~/package/admin/features/documentType").then((module) => ({
      default: module.DocumentTypePage
    }))
  ),
  ConfidentialLevelPage: lazy(() =>
    import("~/package/admin/features/confidentialLevel").then((module) => ({
      default: module.ConfidentialLevelPage
    }))
  ),
  UrgencyLevelPage: lazy(() =>
    import("~/package/admin/features/urgencyLevel").then((module) => ({
      default: module.UrgencyLevelPage
    }))
  ),
  PartnerPage: lazy(() =>
    import("~/package/admin/features/partner").then((module) => ({
      default: module.PartnerPage
    }))
  ),
  AnnouncementPage: lazy(() =>
    import("~/package/admin/features/announcement").then((module) => ({
      default: module.AnnouncementPage
    }))
  ),
  TrialRegistrations: lazy(() =>
    import("~/package/admin/features/trialRegistrations").then((module) => ({
      default: module.TrialRegistrations
    }))
  ),
  GeneralSettingsPage: lazy(() =>
    import("~/package/admin/features/generalSettings").then((module) => ({
      default: module.GeneralSettingsPage
    }))
  ),
  Signature: lazy(() =>
    import("~/package/admin/features/signature").then((module) => ({
      default: module.Signature
    }))
  ),
  GeneralInformation: lazy(() =>
    import("~/package/admin/features/generalInformation").then((module) => ({
      default: module.NewAndUpdateGeneralInformation
    }))
  )
};
export const {
  GeneralInformation,
  AnalystDynamic,
  RenderAnalystDynamic,
  RenderComponentsDynamic,
  App,
  AppDetails,
  AppLog,
  Category,
  Field,
  GeneralJournalsDraft,
  Menu,
  Notification,
  Role,
  Unit,
  UserManage,
  UserType,
  Task,
  WorkflowTemplate,
  Profile,
  CompanyInfo,
  Document,
  DocumentsInternalText,
  Dashboard,
  PLMasterData,
  KHMasterData,
  Formula,
  GeneralJournalType,
  ObjectMaster,
  UnitOfMeasure,
  VatRate,
  Status,
  FinancialAccount,
  GeneralJournals,
  AccrualBalanceSheet,
  AccountingBalanceSheets,
  TermLock,
  DocumentTemplate,
  CashFlow,
  BusinessActivityResultPage,
  Explanation,
  BusinessPlanPage,
  BusinessPlanActualPage,
  DocumentsIncomingText,
  DocumentDraft,
  DocumentTypePage,
  ConfidentialLevelPage,
  UrgencyLevelPage,
  PartnerPage,
  AnnouncementPage,
  TrialRegistrations,
  GeneralSettingsPage,
  Signature
} = lazyImports;

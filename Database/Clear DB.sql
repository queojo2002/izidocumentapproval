use [Htex_V2]


--- clear công việc
DECLARE @KeepTaskId UNIQUEIDENTIFIER = 'a0b71bee-e450-416b-9845-556f007b3283';
DELETE FROM TaskManagementHistories WHERE TaskManagementId <> @KeepTaskId;
DELETE FROM TaskExtendAttachmentMappings WHERE TaskExtendId IN (
    SELECT te.Id
    FROM TaskExtends te
    WHERE te.TaskManagementId <> @KeepTaskId
);
DELETE FROM TaskExtends
DELETE FROM TaskAttachmentMappings
DELETE FROM TaskManagementLog
DELETE FROM TaskDepartmentMappings WHERE TaskManagementId <> @KeepTaskId;
DELETE FROM TaskManagements WHERE Id <> @KeepTaskId;
--- end clear công việc


--- clear văn bản
DELETE FROM DocumentAttachmentMappings
DELETE FROM DocumentDiscussionMappings
DELETE FROM DocumentForwarding
DELETE FROM DocumentForwardingMappingDocument
DELETE FROM DocumentKeyWord
DELETE FROM DocumentMappingPartner
DELETE FROM Documents
DELETE FROM DocumentsDraft
DELETE FROM DocumentsIncomingText
DELETE FROM DocumentsInternalText
DELETE FROM DocumentsOutgoingText
DELETE FROM DocumentTemplateData
DELETE FROM DocumentTemplates
DELETE FROM DocumentHistories
DELETE FROM DocumentUploadAttachmentMappings
DELETE FROM DocumentUploadTemplates
DELETE FROM WorkflowDocument
DELETE FROM WorkflowDocumentInstances
DELETE FROM WorkflowDocumentHistory
--- end clear văn bản

DELETE FROM GeneralJournalDraftDetails
DELETE FROM GeneralJournalsDraft
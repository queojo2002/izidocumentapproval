const CONSTANTS = {
  DATE_FORMAT: "DD-MM-YYYY",
  DATE_TIME_FORMAT: "DD-MM-YYYY HH:mm:ss",
  DATE_TIME_FORMAT_API: "YYYY-MM-DD",
  DOCUMENT_TYPE_ID: "334103d4-a3a5-4127-aa43-f0f802614e2b",
  REGISTRY_TYPE_ID: "e3357b68-ae5c-48cf-99c8-c567c2680241",
  SECRET_TYPE_ID: "be05bc56-50d2-49fe-acf9-c53ea42e217a",
  URGENT_TYPE_ID: "c1b437c1-6233-439d-92cd-a8b0f21e3760"
};

const WORKFLOW_STATUS = {
  DRAFT: 0,
  WAITING_FOR_APPROVAL: 1,
  REQUEST_TO_CHANGE: 2,
  ASSIGNED: 3,
  REJECTED: 4,
  COMPLETED: 5
};

const ACTION_ITEM = {
  ADD_NEW: 0,
  UPDATE: 1,
  SEEN_DETAIL: 2
};

const ACTION_WORKFLOW = {
  APPROVE: "APPROVE",
  REJECT: "REJECT",
  REQUEST_EDIT: "REQUEST_EDIT",
  DELEGATE: "DELEGATE",
  SAVE_DRAFT: "SAVE_DRAFT",
  SUBMIT: "SUBMIT",
  SUBMIT_DRAFT: "SUBMIT_DRAFT",
  RESUBMIT: "RESUBMIT",
  UPDATE_DRAFT: "UPDATE_DRAFT",
  UPDATE_SUBMIT: "UPDATE_SUBMIT",
  SENDFORWARD: "SENDFORWARD"
};

const DEFAULT_ACTION_LABELS = {
  approve: "Duyệt",
  reject: "Từ chối",
  requestEdit: "Yêu cầu chỉnh sửa",
  forward: "Chuyển tiếp"
};

const TYPE_GET = {
  TYPE_GET_DRAFT: 0,
  TYPE_GET_TODO: 1,
  TYPE_GET_DONE: 2,
  TYPE_GET_ALL: 3,
  TYPE_GET_LOG: 4
};

const WORKFLOW_STEP_STATUS = {
  ALL_USER: 1,
  UNIT: 2,
  ROLE: 3,
  USER: 4,
  UNIT_AND_ROLE: 5
};

const TYPE_ACTION_TASK = {
  ADD: "add",
  EDIT_TASK: "editTask",
  EDIT_PROJECT: "editProject",
  ASSIGN_TASK: "assignTask"
};

const OPTIONS = {
  DOCUMENT_RECEIVE_METHOD: [
    { value: "isDirect", label: "Direct" },
    { value: "isEmail", label: "Email" },
    { value: "isFax", label: "Fax" },
    { value: "isPostOffice", label: "Post Office" }
  ]
};

const DEFAULT_TIME_ZONE = "Asia/Ho_Chi_Minh";

const VIEW_DOCUMENT_STATUS = {
  SEEN: "Seen",
  UNSEEN: "Unseen"
};

const DOCUMENT_TYPE = {
  IN_COME: 0,
  OUT_COME: 1,
  INTERNAL: 2
};

const DEFAULT_PAGE_SIZE = 20;
const DEFAULT_PAGE = 1;

const DOCUMENT_REF_TYPE = {
  INCOME: "DocumentIn",
  OUTCOME: "DocumentOut",
  INTERNAL: "DocumentInternal"
};

const VOTE_TYPE = {
  NONE: 0,
  APPROVE: 1,
  REJECT: 2,
  REQUEST_TO_CHANGE: 3,
  CANCEL: 4,
  OUT_OF_PERIOD: 5
};

const TASK_STATUS = {
  NEW: "New",
  VIEWED: "Viewed",
  IN_PROCESS: "In Process",
  REPORTING: "Reporting",
  COMPLETED: "Completed"
};

const TASK_TAB = {
  ALL: "1",
  MY_TASK: "2",
  ASSIGNED_BY_ME: "3",
  COLLABORATE: "4",
  NOT_COMPLETED: "5",
  DONE_ON_TIME: "6",
  DONE_EARLY: "7",
  DONE_LATE: "8",
  MY_DEPARTMENT_TASK: "9"
};

export default CONSTANTS;

export {
  ACTION_ITEM,
  ACTION_WORKFLOW,
  DEFAULT_ACTION_LABELS,
  DEFAULT_PAGE,
  DEFAULT_PAGE_SIZE,
  DEFAULT_TIME_ZONE,
  DOCUMENT_REF_TYPE,
  DOCUMENT_TYPE,
  OPTIONS,
  TASK_STATUS,
  TASK_TAB,
  TYPE_ACTION_TASK,
  TYPE_GET,
  VIEW_DOCUMENT_STATUS,
  VOTE_TYPE,
  WORKFLOW_STATUS,
  WORKFLOW_STEP_STATUS
};

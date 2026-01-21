import {
  CheckOutlined,
  CloseOutlined,
  EditOutlined,
  SaveOutlined,
  SendOutlined,
  UserAddOutlined,
  UserOutlined
} from "@ant-design/icons";
import {
  Button,
  Checkbox,
  Col,
  Collapse,
  DatePicker,
  Drawer,
  Empty,
  Form,
  Input,
  InputNumber,
  List,
  message,
  Radio,
  Row,
  Select,
  Space,
  Spin,
  Tabs,
  Tag,
  Typography
} from "antd";
import dayjs from "dayjs";
import { saveAs } from "file-saver";
import { useCallback, useEffect, useState } from "react";
import { useGetAppByAppIdQuery, useGetAppByIdQuery } from "~/API/services/App.service";
import { useInsertDynamicDataMutation, useUpdateDynamicDataMutation } from "~/API/services/AppField.service";
import { useGetListDelegateByUserIdQuery } from "~/API/services/Delegate.Service";
import { useGetListUserQuery, useGetUserQuery } from "~/API/services/UserApis.service";
import { useGetListOpinionsByInstanceAndStepQuery } from "~/API/services/WorkFlowApis.service";
import {
  useGetListWorkflowStepByIdTemplateQuery,
  useGetWorkflowStepByIdQuery
} from "~/API/services/WorkflowStepApis.service";
import {
  useGetWorkflowAppByAppIdQuery,
  useGetWorkflowTemplateByIdQuery
} from "~/API/services/WorkflowTemplateApis.service";
import { AppFieldWithSectionDTO } from "~/models/AppFieldCustomDTO";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { FieldType } from "~/models/FieldTypeDTO";
import {
  HandleActionWorkFlow,
  HandleError,
  ModalContent,
  normFile,
  UploadAnyFileForm
} from "~/package/admin/components";
import { EditableDynamicTable } from "~/package/admin/components/Editable/EditableDynamicTable";
import { CustomUploadFileDragAnyFile } from "~/package/admin/components/UploadService/CustomUploadFileDragAnyFile";
import { HandleActionFreeWorkFlow } from "~/package/admin/components/WorkFlowOverall/HandleActionFreeWorkFlow";
import { HandleActionFreeWorkFlowNew } from "~/package/admin/components/WorkFlowOverall/HandleActionFreeWorkFlowNew";
import { HandleActionWorkFlowForward } from "~/package/admin/components/WorkFlowOverall/HandleActionWorkFlowForward";
import { HandleActionWorkFlowNew } from "~/package/admin/components/WorkFlowOverall/HandleActionWorkFlowNew";
import PreviewWordContent from "~/package/admin/features/app/components/PreviewWordContent";
import { ACTION_ITEM, ACTION_WORKFLOW, WORKFLOW_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { uuidv4 } from "~/units/helpers";
import { normalizeUploadedFiles } from "~/units/normalizeUploadedFiles";
import { CategoryListDynamic } from "./FormDynamicComponents/CategoryListDynamic";
import { ListUnitDynamic } from "./FormDynamicComponents/ListUnitDynamic";
import { ListUserDynamic } from "./FormDynamicComponents/ListUserDynamic";
import { LocationDynamic } from "./FormDynamicComponents/LocationDynamic";
import { LookupDynamic } from "./FormDynamicComponents/LookupDynamic";
interface IProps {
  setVisible: (value: boolean) => void;
  visible: boolean;
  refetchAppFieldByAppCode: () => void;
  idTableNew?: string;
  appId?: string;
  action?: number | null;
  onAfterClose: () => void;
}

function _NewAndUpdateDataInApp(props: IProps) {
  const { setVisible, idTableNew, refetchAppFieldByAppCode, appId, visible, action, onAfterClose } = props;

  const [form] = Form.useForm();

  const [, setIsEdit] = useState<boolean>(false);
  const [selectedProvinces, setSelectedProvinces] = useState<Record<string, string | undefined>>({});
  const [isOpenWorkFlow, setIsOpenWorkFlow] = useState<boolean>(false);
  const [isOpenWorkFlowProcess, setIsOpenWorkFlowProcess] = useState<boolean>(false);
  const [isOpenFreeWorkFlow, setIsOpenFreeWorkFlow] = useState<boolean>(false);
  const [isOpenFreeWorkFlowProcess, setIsOpenFreeWorkFlowProcess] = useState<boolean>(false);
  const [isOpenWorkFlowForward, setIsOpenWorkFlowForward] = useState<boolean>(false);
  const [isSaveDraft, setIsSaveDraft] = useState<boolean>(false);
  const [isWorkflow, setIsWorkflow] = useState<boolean>(false);
  const [payload, setPayload] = useState<any>(null);
  const [workflowStatus, setWorkflowStatus] = useState<number | null>(null);
  const [formAction, setFormAction] = useState<string | null>(null);
  const [appFieldCustomData, setAppFieldCustomData] = useState<any | null>(null);
  const [textButton, setTextButton] = useState<string | null>(null);
  const [templateId, setTemplateId] = useState<string | undefined>(undefined);

  const { data: user } = useGetUserQuery({ fetch: false });

  const {
    data: App,
    isLoading: LoadingApp,
    isFetching: FetchingApp
  } = useGetAppByIdQuery(
    {
      idApp: appId!
    },
    {
      skip: !appId
    }
  );

  const {
    data: DataByIdTableNew,
    isLoading: LoadingDataByIdTableNew,
    refetch: refetchDataByIdTableNew
  } = useGetAppByAppIdQuery(
    { appId: appId!, idTableNew: idTableNew! },
    {
      skip: !appId || !idTableNew,
      refetchOnMountOrArgChange: true
    }
  );

  const { data: listDelegate, isLoading: loadingListDelegate } = useGetListDelegateByUserIdQuery(
    { userId: DataByIdTableNew?.payload?.workflowInstances?.userId! },
    { skip: !DataByIdTableNew?.payload?.workflowInstances?.userId }
  );
  const {
    data: OpinionsByInstance,
    isLoading: LoadingOpinionsByInstance,
    refetch: refetchOpinionsByInstance
  } = useGetListOpinionsByInstanceAndStepQuery(
    {
      idWorkFlowInstance: DataByIdTableNew?.payload?.workflowInstances?.id!,
      currentStepId: DataByIdTableNew?.payload?.workflowInstances?.currentStepId!
    },
    {
      skip:
        !DataByIdTableNew?.payload?.workflowInstances?.id ||
        !DataByIdTableNew?.payload?.workflowInstances?.currentStepId
    }
  );
  const { data: WorkflowStep, isLoading: LoadingWorkflowStep } = useGetWorkflowStepByIdQuery(
    {
      idWorkflowStep: DataByIdTableNew?.payload?.workflowInstances?.currentStepId!
    },
    {
      skip: !DataByIdTableNew?.payload?.workflowInstances?.currentStepId
    }
  );

  const { data: WorkflowApp, isLoading: isLoadingWorkflowApp } = useGetWorkflowAppByAppIdQuery(
    {
      appId: appId || ""
    },
    {
      skip: !appId
    }
  );

  const { data: WorkflowTemplateById, isLoading: LoadingWorkflowTemplateById } = useGetWorkflowTemplateByIdQuery(
    { idWorkflowTemplate: templateId! },
    { skip: !templateId }
  );

  const { data: WorkflowStepByIdTemplate, isLoading: LoadingWorkflowStepByIdTemplate } =
    useGetListWorkflowStepByIdTemplateQuery(
      {
        pageNumber: 0,
        pageSize: 0,
        idTemplate: templateId!
      },
      {
        skip: !templateId
      }
    );

  const ListWorkflowStepByIdTemplate =
    WorkflowStepByIdTemplate?.listPayload?.slice().sort((x, y) => (x.stepOrder ?? 0) - (y.stepOrder ?? 0)) || [];

  const delegates = listDelegate?.listPayload ?? [];

  const isDelegatedUser = delegates.some((d: any) => {
    if (d.toUserId !== user?.payload?.data?.id || d.appId !== appId) return false;
    const now = dayjs();
    const from = d.fromDate
      ? dayjs(d.fromDate).startOf("day") // 00:00:00
      : null;

    const to = d.toDate
      ? dayjs(d.toDate).endOf("day") // 23:59:59.999
      : null;
    if (from && now.isBefore(from)) return false;
    if (to && now.isAfter(to)) return false;

    return true;
  });

  const { data: dataUser } = useGetListUserQuery({ pageNumber: 0, pageSize: 0 });

  const [newDataInApp, { isLoading: LoadingInsertAppField }] = useInsertDynamicDataMutation();
  const [updateDataInApp, { isLoading: LoadingUpdateDataInApp }] = useUpdateDynamicDataMutation();
  const steps = OpinionsByInstance?.listPayload ?? [];
  const currentStepOrder = OpinionsByInstance?.listPayload?.find(
    (u: any) => u.workflowStepId === DataByIdTableNew?.payload?.workflowInstances?.currentStepId
  )?.stepOrder;
  const userMap = Object.fromEntries((dataUser?.listPayload || []).map((u: any) => [u.id, u]));

  const renderButtons = useCallback(() => {
    const isDraft = workflowStatus === WORKFLOW_STATUS.DRAFT;
    const isRequestEdit = workflowStatus === WORKFLOW_STATUS.REQUEST_TO_CHANGE;
    const isInWorkflow = !isDraft;
    const isEditableUser =
      DataByIdTableNew?.payload?.workflowInstances?.userId === user?.payload?.data?.id || isDelegatedUser;
    const listUserForward = DataByIdTableNew?.payload?.listWorkflowForward ?? [];
    const isUserWaitingForward = listUserForward.some(
      (item: any) => item.forwardUserId === user?.payload?.data?.id && item.opinionStatus === "Waiting"
    );
    const isFinal =
      ListWorkflowStepByIdTemplate[ListWorkflowStepByIdTemplate.length - 1]?.id ===
      DataByIdTableNew?.payload?.workflowInstances?.currentStepId;

    switch (action) {
      // Thêm mới
      case ACTION_ITEM.ADD_NEW:
        return (
          <>
            <Button
              icon={<SaveOutlined />}
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.SAVE_DRAFT);
                setIsSaveDraft(true);
                form.submit();
              }}
            >
              Lưu nháp
            </Button>

            <Button
              icon={<SendOutlined />}
              type="primary"
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.SUBMIT);
                setIsSaveDraft(false);
                setTextButton(WorkflowTemplateById?.payload?.startButton ?? "");
                form.submit();
              }}
            >
              {/* Gửi duyệt */}
              {WorkflowTemplateById?.payload?.startButton}
            </Button>
          </>
        );

      // Xem chi tiết
      case ACTION_ITEM.SEEN_DETAIL:
        if (isDraft) {
          return (
            <Button
              icon={<SendOutlined />}
              type="primary"
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.SUBMIT_DRAFT);
                setIsSaveDraft(false);
                setTextButton(WorkflowTemplateById?.payload?.startButton ?? "");
                form.submit();
              }}
            >
              {/* Gửi duyệt */}
              {WorkflowTemplateById?.payload?.startButton}
            </Button>
          );
        }

        if (isInWorkflow) {
          if (isRequestEdit && isEditableUser) {
            return (
              <Button
                type="primary"
                icon={<SendOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.RESUBMIT);
                  setIsSaveDraft(false);
                  setTextButton(WorkflowTemplateById?.payload?.startButton ?? "");
                  form.submit();
                }}
              >
                {/* Gửi duyệt lại */}
                {WorkflowTemplateById?.payload?.startButton}
              </Button>
            );
          }

          if (isEditableUser) {
            return (
              <>
                <Button
                  danger
                  icon={<CloseOutlined />}
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.REJECT);
                    setTextButton(
                      WorkflowTemplateById?.payload?.freedom ? "Từ chối" : WorkflowStep?.payload.rejectButton ?? ""
                    );
                    form.submit();
                  }}
                >
                  {WorkflowTemplateById?.payload?.freedom ? "Từ chối" : WorkflowStep?.payload.rejectButton}
                </Button>

                <Button
                  icon={<EditOutlined />}
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.REQUEST_EDIT);
                    setTextButton(
                      WorkflowTemplateById?.payload?.freedom
                        ? "Chỉnh sửa lại"
                        : WorkflowStep?.payload.requestEditButton ?? ""
                    );
                    form.submit();
                  }}
                >
                  {WorkflowTemplateById?.payload?.freedom ? "Chỉnh sửa lại" : WorkflowStep?.payload.requestEditButton}
                </Button>

                <Button
                  icon={<UserAddOutlined />}
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.DELEGATE);
                    setTextButton(
                      WorkflowTemplateById?.payload?.freedom ? "Chuyển tiếp" : WorkflowStep?.payload.forwardButton ?? ""
                    );
                    form.submit();
                  }}
                >
                  {WorkflowTemplateById?.payload?.freedom ? "Chuyển tiếp" : WorkflowStep?.payload.forwardButton}
                </Button>

                <Button
                  icon={<CheckOutlined />}
                  type="primary"
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.APPROVE);
                    setTextButton(
                      WorkflowTemplateById?.payload?.freedom
                        ? DataByIdTableNew?.payload?.workflowInstances?.createdById === user?.payload?.data?.id
                          ? WorkflowTemplateById?.payload?.finalButton
                          : "Duyệt"
                        : isFinal
                        ? WorkflowTemplateById?.payload?.finalButton ?? ""
                        : WorkflowStep?.payload?.approveButton ?? ""
                    );

                    form.submit();
                  }}
                >
                  {WorkflowTemplateById?.payload?.freedom
                    ? DataByIdTableNew?.payload?.workflowInstances?.createdById === user?.payload?.data?.id
                      ? WorkflowTemplateById?.payload?.finalButton
                      : "Duyệt"
                    : isFinal
                    ? WorkflowTemplateById?.payload?.finalButton ?? ""
                    : WorkflowStep?.payload?.approveButton ?? ""}
                </Button>
              </>
            );
          }
          if (isUserWaitingForward) {
            return (
              <Button
                type="primary"
                icon={<SendOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.SENDFORWARD);
                  setTextButton("Gửi ý kiến");
                  form.submit();
                }}
              >
                Gửi ý kiến
              </Button>
            );
          }
        }
        break;

      // Chỉnh sửa
      case ACTION_ITEM.UPDATE:
        if (isDraft) {
          return (
            <>
              <Button
                icon={<SaveOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.UPDATE_DRAFT);
                  setIsSaveDraft(true);
                  form.submit();
                }}
              >
                Lưu thay đổi
              </Button>

              <Button
                type="primary"
                icon={<SendOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.UPDATE_SUBMIT);
                  setIsSaveDraft(false);
                  setTextButton(WorkflowTemplateById?.payload?.startButton ?? "");
                  form.submit();
                }}
              >
                {/* Gửi duyệt */}
                {WorkflowTemplateById?.payload?.startButton}
              </Button>
            </>
          );
        }

        if (isRequestEdit && isEditableUser) {
          return (
            <Button
              type="primary"
              icon={<SendOutlined />}
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.RESUBMIT);
                setIsSaveDraft(false);
                setTextButton(WorkflowTemplateById?.payload?.startButton ?? "");
                form.submit();
              }}
            >
              {/* Gửi duyệt lại */}
              {WorkflowTemplateById?.payload?.startButton}
            </Button>
          );
        }
        break;

      default:
        return null;
    }
  }, [
    DataByIdTableNew,
    user?.payload?.data?.id,
    action,
    workflowStatus,
    isDelegatedUser,
    WorkflowStep,

    ListWorkflowStepByIdTemplate
  ]);

  const onFinish = async (payload: any) => {
    try {
      payload.Status = isSaveDraft || (appId && idTableNew) ? 0 : 1;

      if (payload?.Attachment) {
        const fileList = payload?.Attachment;
        if (!Array.isArray(fileList) || fileList.length === 0) {
          payload.Attachment = null;
        } else {
          const hasInvalid = fileList.some((item: any) => item?.status !== "done");
          const hasFileSizeTooLarge = fileList.some((item: any) =>
            item?.error?.message?.includes("File size exceeds the maximum allowed")
          );
          if (hasFileSizeTooLarge) {
            message.error("Có tệp vượt quá kích thước cho phép (Chỉ cho phép tệp nhỏ hơn 10MB).");
            return;
          } else if (hasInvalid) {
            message.error("Có tệp chưa tải lên xong hoặc bị lỗi.");
            return;
          }
          payload.Attachment = normalizeUploadedFiles(fileList);
        }
      } else {
        payload.Attachment = null;
      }

      for (const { key } of appFieldCustomData?.appFields?.filter((item: any) => item.field.type === FieldType.File) ||
        []) {
        const fileList = payload?.[key];
        if (!Array.isArray(fileList) || fileList.length === 0) continue;

        const hasInvalid = fileList.some((item) => item.status !== "done");
        if (hasInvalid) {
          message.error("Có tệp chưa tải lên xong hoặc bị lỗi.");
          return;
        }

        payload[key] = normalizeUploadedFiles(fileList);
      }
      for (const item of appFieldCustomData?.appFields || []) {
        const { key, field } = item;
        const type = field.type;
        const value = payload?.[key];
        // if (type === FieldType.Category) {
        //   const valueCategory = ListCategoryItems?.listPayload?.find((x) => x.value === value)?.id;
        //   payload[`Id_${key}`] = valueCategory;
        // }

        if (type !== FieldType.Details || !Array.isArray(value)) {
          continue;
        }

        for (const detailItem of item.appFieldsDetails || []) {
          const { key: detailKey, field: detailField } = detailItem;
          const detailType = detailField.type;

          if (detailType !== FieldType.File && detailType !== FieldType.DateTime) {
            continue;
          }

          for (const row of value) {
            const detailValue = row[detailKey];

            if (detailType === FieldType.DateTime) {
              if (detailValue) {
                row[detailKey] = dayjs(detailValue).format("YYYY-MM-DD HH:mm:ss");
              }
            } else if (detailType === FieldType.File) {
              if (!Array.isArray(detailValue) || detailValue.length === 0) continue;

              const hasInvalid = detailValue.some((file: any) => file.status !== "done");
              if (hasInvalid) {
                message.error("Có tệp trong bảng chi tiết chưa tải lên xong hoặc bị lỗi.");
                return;
              }

              row[detailKey] = normalizeUploadedFiles(detailValue);
            }
          }
        }
      }

      switch (formAction) {
        // 1. Lưu nháp (thêm mới)
        case ACTION_WORKFLOW.SAVE_DRAFT:
          payload.Status = 0;
          payload["appId"] = appId;
          const result = await newDataInApp({ data: payload }).unwrap();
          if (result.success) {
            form.resetFields();
            setVisible(false);
          }
          break;

        // 2. Lưu thay đổi (bản nháp)
        case ACTION_WORKFLOW.UPDATE_DRAFT:
          payload.Status = 0;
          payload["idTableNew"] = idTableNew;
          payload["appId"] = appId;
          const resultUpdate = await updateDataInApp({
            data: {
              ...payload,
              sendApproval: false
            }
          }).unwrap();
          if (resultUpdate.success) {
            setVisible(false);
          }
          break;

        // 3. Gửi duyệt (thêm mới hoặc bản nháp)
        case ACTION_WORKFLOW.SUBMIT:
        case ACTION_WORKFLOW.UPDATE_SUBMIT:
        case ACTION_WORKFLOW.SUBMIT_DRAFT:
          payload.Status = 1;
          payload["idTableNew"] = idTableNew;
          payload["appId"] = appId;
          setPayload(payload);
          {
            WorkflowTemplateById?.payload?.freedom ? setIsOpenFreeWorkFlow(true) : setIsOpenWorkFlow(true);
          }
          break;

        // 4. Gửi lại duyệt (yêu cầu chỉnh sửa)
        case ACTION_WORKFLOW.RESUBMIT:
          payload.Status = 1;
          payload["idTableNew"] = idTableNew;
          payload["appId"] = appId;
          setPayload(payload);
          {
            WorkflowTemplateById?.payload?.freedom ? setIsOpenFreeWorkFlow(true) : setIsOpenWorkFlow(true);
          }
          break;

        // 5. Các hành động workflow
        case ACTION_WORKFLOW.APPROVE:
        case ACTION_WORKFLOW.REJECT:
        case ACTION_WORKFLOW.REQUEST_EDIT:
          payload["idTableNew"] = idTableNew;
          setPayload(payload);
          {
            WorkflowTemplateById?.payload?.freedom
              ? setIsOpenFreeWorkFlowProcess(true)
              : setIsOpenWorkFlowProcess(true);
          }
          break;

        case ACTION_WORKFLOW.SENDFORWARD:
        case ACTION_WORKFLOW.DELEGATE:
          payload["idTableNew"] = idTableNew;
          setPayload(payload);
          setIsOpenWorkFlowForward(true);
          break;
        default:
          message.warning("Không xác định hành động.");
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      if (appId && idTableNew) {
        await refetchDataByIdTableNew();
      }
      await refetchAppFieldByAppCode();
    }
  };

  const getFileType = (fileName: string) => {
    if (!fileName) return "";
    const extension = fileName?.split(".").pop()?.toLowerCase() ?? "";
    switch (extension) {
      case "pdf":
        return "application/pdf";
      case "doc":
      case "docx":
        return "application/msword";
      case "xls":
      case "xlsx":
        return "application/vnd.ms-excel";
      case "png":
      case "jpg":
      case "jpeg":
        return "image/jpeg";
      default:
        return "application/octet-stream";
    }
  };

  const isDateObject = (v: any) =>
    v instanceof Date || (v && typeof v === "object" && typeof v.isValid === "function" && v.isValid());

  const calculateFormula = (formula: string, values: Record<string, any>): number | null => {
    try {
      const matches = [...formula.matchAll(/\[(.*?)\]/g)].map((m) => m[1]);

      let parsed = formula;
      matches.forEach((key) => {
        const rawValue = values[key];
        let value: number;

        if (rawValue && isDateObject(rawValue)) {
          value = dayjs(rawValue).startOf("day").diff(dayjs("1970-01-01"), "day");
        } else {
          value = Number(rawValue) || 0;
        }

        parsed = parsed.replaceAll(`[${key}]`, value.toString());
      });

      const result = eval(parsed);
      if (isNaN(result)) return null;

      const rounded = Math.round(result * 100) / 100;

      return rounded;
    } catch {
      return null;
    }
  };

  const convertDefaultValue = (type: FieldType, value: any, isMultiple?: boolean) => {
    if (value === null || value === "00000000-0000-0000-0000-000000000000" || value === "") return null;
    if (value === "CreatorUnit" && type === FieldType.ListUnit) value = user?.payload?.data?.unitId;
    else if (type === FieldType.ListUnit && isMultiple) {
      if (Array.isArray(value)) return value;
      if (typeof value === "string" && value.includes(",")) {
        return value.split(",").map((x) => x.trim());
      }
      return isMultiple ? [value] : value;
    }
    if (value === "CreatorUser" && type === FieldType.ListUser) value = user?.payload?.data?.id;
    else if (type === FieldType.ListUser && isMultiple) {
      if (Array.isArray(value)) return value;
      if (typeof value === "string" && value.includes(",")) {
        return value.split(",").map((x) => x.trim());
      }
      return isMultiple ? [value] : value;
    }
    switch (type) {
      case FieldType.DateTime:
        return dayjs(value);

      case FieldType.Number:
      case FieldType.Percent:
      case FieldType.Currency:
      case FieldType.Decimal:
        return Number(value);

      case FieldType.Checkbox:
        return Array.isArray(value) ? value : [value];

      default:
        return value;
    }
  };

  const onValuesChange = (_: any, allValues: Record<string, any>) => {
    const tempValues = { ...allValues };
    // Tính toàn bộ field.type === Calculate (ngoài Details)
    appFieldCustomData?.appFields.forEach((item: any) => {
      const { key, field, expression } = item;

      if (field.type === FieldType.Calculate && expression) {
        const value = calculateFormula(expression, tempValues);
        tempValues[key] = value;
        form.setFieldsValue({ [key]: value });
      }
    });

    // Tính cho field.type === Details
    appFieldCustomData?.appFields.forEach((item: any) => {
      const { key, field } = item;

      if (field.type === FieldType.Details) {
        const list = allValues[key];

        const newList = list.map((rowItem: any) => {
          const tempItem = { ...rowItem };

          appFieldCustomData?.appFields.forEach((f: any) => {
            f.appFieldsDetails?.forEach((detailField: any) => {
              const {
                field: { type },
                expression,
                key: detailKey
              } = detailField;

              if (type === FieldType.Calculate && expression) {
                const calcResult = calculateFormula(expression, tempItem);
                tempItem[detailKey] = calcResult;
              }
            });
          });

          return tempItem;
        });

        form.setFieldsValue({ [key]: newList });
      }
    });
  };

  const FormContent = useCallback(
    () => (
      <Row gutter={16}>
        <Form.Item name="appId" label="App ID" initialValue={appId} hidden />
        <Col span={24}>
          <Form.Item
            name="Title"
            label="Tiêu đề phiếu"
            rules={[
              { required: true, message: "Vui lòng nhập tiêu đề phiếu" },
              { max: 250, message: "Tiêu đề tối đa 250 ký tự" }
            ]}
          >
            <Input
              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
              placeholder="Nhập tiêu đề cho phiếu..."
              maxLength={250}
            />
          </Form.Item>
        </Col>

        {appFieldCustomData?.appFieldsWithSections?.map((fieldWithSection: AppFieldWithSectionDTO) => {
          const { appFieldSection, appFields } = fieldWithSection;

          return (
            <Collapse
              defaultActiveKey={[appFieldSection.id]}
              key={appFieldSection.id}
              style={{ width: "100%", marginBottom: 16, marginLeft: 8, marginRight: 8, padding: 0 }}
            >
              <Collapse.Panel
                header={appFieldSection.name}
                key={appFieldSection.id}
                style={{ width: "100%", padding: 0 }}
              >
                {appFields.map((item: AppFieldDTO) => {
                  const {
                    key,
                    name,
                    options,
                    maxLength,
                    min,
                    max,
                    picker,
                    appFieldsDetails,
                    appIdLookup,
                    isMultiple,
                    categoryId,
                    isLinked,
                    defaultValue
                  } = item;
                  const { type, description } = item.field;
                  const commonProps = { name: key, label: name, tooltip: description };

                  switch (type) {
                    case FieldType.Email:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: `Vui lòng nhập ${name}` }]}
                          >
                            <Input
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              type="email"
                              maxLength={250}
                              placeholder="Nhập email..."
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Phone:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[
                              { required: item.isRequired, message: "Vui lòng nhập số điện thoại" },
                              {
                                pattern: /^[0-9]{10,11}$/,
                                message: "Số điện thoại không hợp lệ (10-11 số)"
                              }
                            ]}
                          >
                            <Input
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              type="tel"
                              maxLength={11}
                              placeholder="Nhập số điện thoại..."
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Dropdown:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <Select
                            // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            >
                              {options?.map((option: any) => (
                                <Select.Option key={option.id} value={option.value}>
                                  {option.label}
                                </Select.Option>
                              ))}
                            </Select>
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Radio:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <Radio.Group
                            // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            >
                              {options?.map((option: any) => (
                                <Radio key={option.id} value={option.value}>
                                  {option.label}
                                </Radio>
                              ))}
                            </Radio.Group>
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Checkbox:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <Checkbox.Group
                              options={options?.map((option: any) => ({
                                label: option.label,
                                value: option.value
                              }))}
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.DateTime:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <DatePicker
                              format={
                                picker === "date"
                                  ? "DD-MM-YYYY"
                                  : picker === "time"
                                  ? "HH:mm:ss"
                                  : picker === "year"
                                  ? "YYYY"
                                  : picker === "month"
                                  ? "MM-YYYY"
                                  : picker === "quarter"
                                  ? "Q-YYYY"
                                  : "DD-MM-YYYY HH:mm:ss"
                              }
                              presets={
                                picker === "date"
                                  ? [
                                      { label: "Hôm nay", value: dayjs() },
                                      { label: "Ngày mai", value: dayjs().add(1, "day") },
                                      { label: "3 ngày tới", value: dayjs().add(3, "day") },
                                      { label: "5 ngày tới", value: dayjs().add(5, "day") },
                                      { label: "7 ngày tới", value: dayjs().add(7, "day") },
                                      { label: "1 tháng tới", value: dayjs().add(1, "month") },
                                      { label: "3 tháng tới", value: dayjs().add(3, "month") },
                                      { label: "6 tháng tới", value: dayjs().add(6, "month") },
                                      { label: "1 năm tới", value: dayjs().add(1, "year") }
                                    ]
                                  : undefined
                              }
                              style={{ width: "100%" }}
                              placeholder="Chọn ngày giờ..."
                              picker={picker as any}
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Text:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                          >
                            <Input
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              type="text"
                              maxLength={maxLength ?? 0}
                              placeholder={`Nhập nội dung của ${item.name} vào đây`}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Number:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: `Vui lòng nhập ${name}` }]}
                          >
                            <InputNumber
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              min={min ?? -2147483648}
                              max={max ?? 2147483647}
                              placeholder={`Nhập giá trị của ${item.name} vào đây`}
                              style={{ width: "100%" }}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.TextArea:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                          >
                            <Input.TextArea
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              rows={4}
                              maxLength={maxLength ?? 0}
                              placeholder={`Nhập nội dung của ${item.name} vào đây`}
                              style={{ width: "100%" }}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.File:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            rules={[
                              { required: item.isRequired, message: "Vui lòng chọn" },
                              {
                                validator: (_, value) => {
                                  if (value && value.length > 0) {
                                    const hasInvalid = value.some((item: any) => item.status !== "done");
                                    if (hasInvalid) {
                                      return Promise.reject(new Error("Có tệp chưa tải lên xong hoặc bị lỗi."));
                                    }
                                    return Promise.resolve();
                                  }
                                  return Promise.resolve();
                                }
                              }
                            ]}
                            getValueFromEvent={normFile}
                            valuePropName="fileList"
                          >
                            <UploadAnyFileForm multiple />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Percent:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                          >
                            <InputNumber
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              min={0}
                              max={999.99}
                              addonAfter="%"
                              placeholder="Nhập giá trị của %"
                              style={{ width: "100%" }}
                              precision={2}
                              step={0.01}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Currency:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                          >
                            <InputNumber
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              max={Number.MAX_SAFE_INTEGER}
                              placeholder="Nhập giá trị của VND"
                              style={{ width: "100%" }}
                              precision={2}
                              formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                              parser={(value) => Number(value?.replace(/\$\s?|(,*)/g, ""))}
                              addonAfter="VND"
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Decimal:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                          >
                            <InputNumber
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                              stringMode
                              style={{ width: "100%" }}
                              placeholder="Nhập giá trị"
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Category:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                          >
                            <CategoryListDynamic
                              categoryId={categoryId ?? ""}
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Calculate:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item {...commonProps} name={key}>
                            <InputNumber
                              stringMode
                              style={{ width: "100%", color: "blue" }}
                              disabled
                              formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                              parser={(value) => Number(value?.replace(/\$\s?|(,*)/g, ""))}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Location:
                      return (
                        <Col span={24}>
                          <Collapse defaultActiveKey={[key]} style={{ width: "100%", marginBottom: 16 }}>
                            <Collapse.Panel header={name} key={key} style={{ width: "100%" }}>
                              <Row gutter={16}>
                                <Col span={!selectedProvinces[key] ? 24 : 12}>
                                  <Form.Item
                                    {...commonProps}
                                    initialValue={convertDefaultValue(type, defaultValue)}
                                    name={[key, "province"]}
                                    label="Tỉnh/Thành phố"
                                    rules={[{ required: item.isRequired, message: `Vui lòng chọn Tỉnh/Thành phố` }]}
                                  >
                                    <LocationDynamic
                                      type="province"
                                      value={selectedProvinces[key]}
                                      onChange={(value: any) => {
                                        setSelectedProvinces((prev) => ({ ...prev, [key]: value }));
                                        form.setFieldsValue({ [key]: { ward: undefined } });
                                      }}
                                    />
                                  </Form.Item>
                                </Col>
                                <Col span={12}>
                                  <Form.Item
                                    {...commonProps}
                                    initialValue={convertDefaultValue(type, defaultValue)}
                                    name={[key, "ward"]}
                                    label="Phường/Xã"
                                    rules={[
                                      {
                                        required: item.isRequired || !!selectedProvinces[key],
                                        message: `Vui lòng chọn Phường/Xã`
                                      }
                                    ]}
                                    hidden={!selectedProvinces[key]}
                                  >
                                    <LocationDynamic
                                      type="ward"
                                      provinceId={selectedProvinces[key]}
                                      // disabled={!selectedProvinces[key] || action === ACTION_ITEM.SEEN_DETAIL}
                                    />
                                  </Form.Item>
                                </Col>
                              </Row>
                            </Collapse.Panel>
                          </Collapse>
                        </Col>
                      );
                    case FieldType.Details:
                      return (
                        <Col span={24} key={key}>
                          <Collapse defaultActiveKey={[key]} style={{ width: "100%", marginBottom: 16 }}>
                            <Collapse.Panel header={name} key={key} style={{ width: "100%" }}>
                              <Form.List {...commonProps} name={key} initialValue={[]}>
                                {(fields, { add, remove }) => (
                                  <EditableDynamicTable
                                    dataDynamic={fields}
                                    appFieldsDetails={appFieldsDetails ?? []}
                                    form={form}
                                    add={add}
                                    remove={remove}
                                    parentName={key}
                                    setIsEdit={setIsEdit}
                                    viewOnly={action === ACTION_ITEM.SEEN_DETAIL}
                                    isLinked={isLinked ?? false}
                                  />
                                )}
                              </Form.List>
                            </Collapse.Panel>
                          </Collapse>
                        </Col>
                      );
                    case FieldType.ListUser:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue, isMultiple ?? false)}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <ListUserDynamic
                              isMultiple={isMultiple ?? false}
                              value={form.getFieldValue(key)}
                              onChange={(value: any) => form.setFieldsValue({ [key]: value })}
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.ListUnit:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue, isMultiple ?? false)}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <ListUnitDynamic
                              isMultiple={isMultiple ?? false}
                              value={form.getFieldValue(key)}
                              onChange={(value: any) => form.setFieldsValue({ [key]: value })}
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            />
                          </Form.Item>
                        </Col>
                      );
                    case FieldType.Lookup:
                      return (
                        <Col span={24} key={key}>
                          <Form.Item
                            {...commonProps}
                            initialValue={convertDefaultValue(type, defaultValue)}
                            name={key}
                            //initialValue={null}
                            rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                          >
                            <LookupDynamic
                              appIdLookup={appIdLookup ?? undefined}
                              isMultiple={isMultiple ?? false}
                              value={form.getFieldValue(key)}
                              onChange={(value) => form.setFieldsValue({ [key]: value })}
                              // disabled={action === ACTION_ITEM.SEEN_DETAIL}
                            />
                          </Form.Item>
                        </Col>
                      );
                    default:
                      return null;
                  }
                })}
              </Collapse.Panel>
            </Collapse>
          );
        })}

        {appFieldCustomData?.hasAttachment && (
          <Col span={24}>
            <Form.Item label="Tệp đính kèm" name={"Attachment"} getValueFromEvent={normFile} valuePropName="fileList">
              <CustomUploadFileDragAnyFile
                multiple
                onDownload={(file) => {
                  saveAs(file.url!, file.name);
                }}
              />
            </Form.Item>
          </Col>
        )}
      </Row>
    ),
    [appFieldCustomData?.appFields, DataByIdTableNew, form, idTableNew]
  );

  useEffect(() => {
    if (DataByIdTableNew && idTableNew && appFieldCustomData?.appFields) {
      form.resetFields();
      form.setFieldsValue({ Title: DataByIdTableNew?.payload?.data?.Title });

      appFieldCustomData?.appFields?.forEach((item: any) => {
        const { key, field, isMultiple } = item;
        const { type } = field;

        let value = DataByIdTableNew?.payload?.data?.[key];

        if (type === FieldType.DateTime && value) {
          value = dayjs(value);
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.Checkbox) {
          if (typeof value === "string" && value.trim().startsWith("[")) {
            value = JSON.parse(value);
          }
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.Lookup && value) {
          if (Array.isArray(value)) {
            form.setFieldsValue({ [key]: value.map((v: any) => v.Id) });
          } else {
            form.setFieldsValue({ [key]: value });
          }
        } else if (type === FieldType.File && value) {
          value = JSON.parse(value);

          const fileList = normalizeUploadedFiles(value).map((file: any) => ({
            uid: `${file.asset_id}`,
            name: file.name,
            idFile: file.asset_id,
            status: "done",
            url: file.url,
            type: getFileType(file.name),
            originalFileName: file.name,
            originalFileId: file.asset_id,
            asset_id: file.asset_id
          }));

          form.setFieldsValue({ [key]: fileList });
        } else if (type === FieldType.Details) {
          if (!Array.isArray(value)) return;
          const newValue = value.map((item: any) => JSON.parse(JSON.stringify(item)));

          item.appFieldsDetails?.forEach((detailItem: AppFieldDTO) => {
            const { key: detailKey, field } = detailItem;
            const { type: detailType } = field;

            newValue.forEach((item: any) => {
              if (detailType === FieldType.DateTime && item[detailKey]) {
                item[detailKey] = dayjs(item[detailKey]);
              } else if (detailType === FieldType.Checkbox && item[detailKey]) {
                item[detailKey] = JSON.parse(item[detailKey]);
              } else if (detailType === FieldType.Lookup && item[detailKey]) {
                if (Array.isArray(item[detailKey])) {
                  item[detailKey] = item[detailKey].map((v: any) => v.Id);
                }
              } else if (detailType === FieldType.File && item[detailKey]) {
                const fileList = normalizeUploadedFiles(JSON.parse(item[detailKey])).map((file: any) => ({
                  uid: `${file.asset_id}`,
                  name: file.name,
                  idFile: file.asset_id,
                  status: "done",
                  url: file.url,
                  type: getFileType(file.name),
                  originalFileName: file.name,
                  originalFileId: file.asset_id
                }));

                item[detailKey] = fileList;
              } else if (detailType === FieldType.ListUser) {
                if (typeof item[detailKey] === "string" && item[detailKey].trim().startsWith("[")) {
                  item[detailKey] = JSON.parse(item[detailKey]);
                }
              } else if (detailType === FieldType.ListUnit) {
                if (typeof item[detailKey] === "string" && item[detailKey].trim().startsWith("[")) {
                  item[detailKey] = JSON.parse(item[detailKey]);
                }
              } else if (detailType === FieldType.Location) {
                const jsonValue = JSON.parse(item[detailKey]);
                setSelectedProvinces((prev) => ({ ...prev, [key]: jsonValue.province }));
                item[detailKey] = jsonValue;
              }
            });
          });

          form.setFieldsValue({ [key]: newValue });
        } else if (type === FieldType.ListUnit) {
          if (typeof value === "string" && value.trim().startsWith("[")) {
            value = JSON.parse(value);
          } else if (value === "null" && isMultiple) {
            value = [];
          }
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.ListUser) {
          if (typeof value === "string" && value.trim().startsWith("[")) {
            value = JSON.parse(value);
          } else if (value === "null" && isMultiple) {
            value = [];
          }
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.Location) {
          const jsonValue = JSON.parse(value);
          value = jsonValue;
          setSelectedProvinces((prev) => ({ ...prev, [key]: jsonValue.province }));
          form.setFieldsValue({ [key]: value });
        } else {
          form.setFieldsValue({ [key]: value });
        }
      });

      if (DataByIdTableNew?.payload?.data?.["Attachment"]) {
        const fileList = normalizeUploadedFiles(JSON.parse(DataByIdTableNew?.payload?.data?.["Attachment"])).map(
          (file: any) => ({
            uid: `${file.asset_id}`,
            name: file.name,
            idFile: file.asset_id,
            status: "done",
            url: file.url,
            type: getFileType(file.name),
            originalFileName: file.name,
            originalFileId: file.asset_id
          })
        );
        form.setFieldsValue({ Attachment: fileList });
      }

      const workflowInstances = DataByIdTableNew?.payload?.workflowInstances;

      if (!workflowInstances) {
        setWorkflowStatus(WORKFLOW_STATUS.DRAFT);
      } else {
        if (workflowInstances.isCompleted) {
          setWorkflowStatus(WORKFLOW_STATUS.COMPLETED);
        } else if (workflowInstances.isRequestToChange) {
          setWorkflowStatus(WORKFLOW_STATUS.REQUEST_TO_CHANGE);
        } else if (workflowInstances.isTerminated) {
          setWorkflowStatus(WORKFLOW_STATUS.REJECTED);
        } else if (workflowInstances.isAssignment) {
          setWorkflowStatus(WORKFLOW_STATUS.ASSIGNED);
        } else {
          setWorkflowStatus(WORKFLOW_STATUS.WAITING_FOR_APPROVAL);
        }
      }
    } else {
      form.resetFields();
    }
  }, [appFieldCustomData?.appFields, DataByIdTableNew, form, idTableNew]);

  useEffect(() => {
    if (!workflowStatus) {
      setIsWorkflow(false);
    } else {
      setIsWorkflow(workflowStatus !== WORKFLOW_STATUS.DRAFT);
    }
  }, [workflowStatus]);

  useEffect(() => {
    if (App?.payload) {
      setAppFieldCustomData(App?.payload as any);
    }
  }, [App?.payload]);

  useEffect(() => {
    if (DataByIdTableNew?.payload?.workflowInstances) {
      refetchOpinionsByInstance();
    }
  }, [DataByIdTableNew?.payload?.workflowInstances]);
  useEffect(() => {
    if (idTableNew && DataByIdTableNew?.payload?.templateId) {
      setTemplateId(DataByIdTableNew.payload.templateId);
      return;
    }

    if (!idTableNew && WorkflowApp?.payload?.id) {
      setTemplateId(WorkflowApp.payload.id);
    }
  }, [idTableNew, DataByIdTableNew, WorkflowApp]);

  return (
    <Drawer
      destroyOnClose={true}
      headerStyle={{ height: "100%" }}
      closeIcon={false}
      title={
        <Row
          justify="space-between"
          style={{
            alignItems: "center",
            alignContent: "center"
          }}
        >
          <Col>
            <Typography.Text
              style={{
                fontSize: 16,
                color: "black"
              }}
            >
              {action === ACTION_ITEM.SEEN_DETAIL
                ? "Xem chi tiết dữ liệu"
                : idTableNew
                ? "Chỉnh sửa dữ liệu"
                : "Thêm mới dữ liệu vào ứng dụng"}
            </Typography.Text>
          </Col>
          <Col>
            <Space size="middle">
              <Button
                loading={LoadingInsertAppField || LoadingUpdateDataInApp}
                hidden={action === ACTION_ITEM.SEEN_DETAIL}
                icon={<CloseOutlined />}
                onClick={() => {
                  if (appId && idTableNew) {
                    setVisible(false);
                  } else {
                    setVisible(false);
                    form.resetFields();
                  }
                }}
              >
                {action === ACTION_ITEM.SEEN_DETAIL ? "Đóng" : appId && idTableNew ? "Hủy bỏ" : "Hủy bỏ"}
              </Button>

              {renderButtons()}

              <Button
                type="text"
                icon={<CloseOutlined style={{ fontSize: 16, color: "#000", alignItems: "center", marginLeft: 3 }} />}
                onClick={() => setVisible(false)}
              />
            </Space>
          </Col>
        </Row>
      }
      placement="right"
      width="100%"
      height="100%"
      onClose={() => setVisible(false)}
      open={visible}
      afterOpenChange={(open) => {
        if (!open) {
          onAfterClose?.();
        }
      }}
    >
      <ModalContent visible={isOpenWorkFlow} setVisible={setIsOpenWorkFlow} title={"Gửi"} width={"40%"}>
        <HandleActionWorkFlowNew
          appId={appId || "00000000-0000-0000-0000-000000000000"}
          itemId={idTableNew}
          setVisible={setIsOpenWorkFlow}
          setVisibleDrawerMain={setVisible}
          refetchAppFieldByAppCode={refetchAppFieldByAppCode}
          refetchDataByIdTableNew={refetchDataByIdTableNew}
          payload={payload}
          formMain={form}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
          textButton={textButton}
          uuidModal={uuidv4()}
        />
      </ModalContent>
      <ModalContent visible={isOpenFreeWorkFlow} setVisible={setIsOpenFreeWorkFlow} title={"Gửi"} width={"40%"}>
        <HandleActionFreeWorkFlowNew
          appId={appId || "00000000-0000-0000-0000-000000000000"}
          itemId={idTableNew}
          setVisible={setIsOpenFreeWorkFlow}
          setVisibleDrawerMain={setVisible}
          refetchAppFieldByAppCode={refetchAppFieldByAppCode}
          refetchDataByIdTableNew={refetchDataByIdTableNew}
          payload={payload}
          formMain={form}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
          textButton={textButton}
        />
      </ModalContent>

      <ModalContent
        visible={isOpenWorkFlowProcess}
        setVisible={setIsOpenWorkFlowProcess}
        title={
          formAction === ACTION_WORKFLOW.APPROVE
            ? "Đồng ý"
            : formAction === ACTION_WORKFLOW.REJECT
            ? "Từ chối"
            : formAction === ACTION_WORKFLOW.REQUEST_EDIT
            ? "Yêu cầu chỉnh sửa"
            : formAction === ACTION_WORKFLOW.DELEGATE
            ? "Xác nhận chuyển tiếp"
            : "Đồng ý"
        }
        width={"40%"}
      >
        <HandleActionWorkFlow
          appId={appId || "00000000-0000-0000-0000-000000000000"}
          uuidModal={uuidv4()}
          itemId={idTableNew || ""}
          setVisible={setIsOpenWorkFlowProcess}
          setVisibleDrawerMain={setVisible}
          refetchAppFieldByAppCode={refetchAppFieldByAppCode}
          refetchDataByIdTableNew={refetchDataByIdTableNew}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
          textButton={textButton}
        />
      </ModalContent>

      <ModalContent
        visible={isOpenFreeWorkFlowProcess}
        setVisible={setIsOpenFreeWorkFlowProcess}
        title={
          formAction === ACTION_WORKFLOW.APPROVE
            ? "Đồng ý"
            : formAction === ACTION_WORKFLOW.REJECT
            ? "Từ chối"
            : formAction === ACTION_WORKFLOW.REQUEST_EDIT
            ? "Yêu cầu chỉnh sửa"
            : formAction === ACTION_WORKFLOW.DELEGATE
            ? "Xác nhận chuyển tiếp"
            : "Đồng ý"
        }
        width={"40%"}
      >
        <HandleActionFreeWorkFlow
          appId={appId || "00000000-0000-0000-0000-000000000000"}
          itemId={idTableNew || ""}
          setVisible={setIsOpenFreeWorkFlowProcess}
          setVisibleDrawerMain={setVisible}
          refetchAppFieldByAppCode={refetchAppFieldByAppCode}
          refetchDataByIdTableNew={refetchDataByIdTableNew}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
          textButton={textButton}
        />
      </ModalContent>

      <ModalContent
        visible={isOpenWorkFlowForward}
        setVisible={setIsOpenWorkFlowForward}
        title={"Gửi ý kiến"}
        width={"40%"}
      >
        <HandleActionWorkFlowForward
          appId={appId || "00000000-0000-0000-0000-000000000000"}
          uuidModal={uuidv4()}
          itemId={idTableNew || ""}
          setVisible={setIsOpenWorkFlowForward}
          setVisibleDrawerMain={setVisible}
          refetchAppFieldByAppCode={refetchAppFieldByAppCode}
          refetchDataByIdTableNew={refetchDataByIdTableNew}
          refetchDataForward={refetchOpinionsByInstance}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
          textButton={textButton}
        />
      </ModalContent>
      <Spin
        spinning={
          LoadingInsertAppField ||
          LoadingUpdateDataInApp ||
          LoadingDataByIdTableNew ||
          LoadingApp ||
          FetchingApp ||
          LoadingOpinionsByInstance ||
          loadingListDelegate ||
          LoadingWorkflowStep ||
          LoadingWorkflowTemplateById ||
          LoadingWorkflowStepByIdTemplate ||
          isLoadingWorkflowApp
        }
      >
        <Form
          layout="vertical"
          labelCol={{ span: 24 }}
          wrapperCol={{ span: 24 }}
          form={form}
          onFinish={onFinish}
          onValuesChange={onValuesChange}
          initialValues={{ required: true }}
        >
          {isWorkflow && idTableNew ? (
            <Tabs
              defaultActiveKey={action === ACTION_ITEM.SEEN_DETAIL ? "0" : "1"}
              type="card"
              size="large"
              tabBarStyle={{ color: "#8D949C" }}
              style={{ width: "100%" }}
            >
              {action === ACTION_ITEM.SEEN_DETAIL && (
                <Tabs.TabPane tab="Mẫu in" key="0">
                  <PreviewWordContent appId={appId || ""} idTableNew={idTableNew || ""} />
                </Tabs.TabPane>
              )}
              <Tabs.TabPane
                tab={action === ACTION_ITEM.SEEN_DETAIL ? "Chi tiết dữ liệu" : idTableNew ? "Chỉnh sửa" : "Thêm mới"}
                key="1"
              >
                <FormContent />
              </Tabs.TabPane>
              <Tabs.TabPane
                tab={action === ACTION_ITEM.SEEN_DETAIL ? "Ý kiến chuyển tiếp" : idTableNew ? "Ý kiến" : "Ý kiến"}
                key="2"
              >
                {steps.length ? (
                  <Collapse>
                    {steps
                      .filter((step: any) => !currentStepOrder || step.stepOrder <= currentStepOrder)
                      .map((step: any) => (
                        <Collapse.Panel
                          key={step.workflowStepId}
                          header={
                            <span>
                              Bước {step.stepOrder}: {step.workflowStepName}
                              <Tag color="blue" style={{ marginLeft: 8 }}>
                                {step.opinions?.filter((o: any) => o.opinionStatus === "Commented").length ?? 0}/
                                {step.opinions?.length ?? 0} ý kiến
                              </Tag>
                            </span>
                          }
                        >
                          {step.opinions?.length ? (
                            <List
                              itemLayout="vertical"
                              dataSource={step.opinions}
                              renderItem={(opinion: any) => (
                                <List.Item>
                                  <div
                                    style={{
                                      borderBottom: "1px solid #999",
                                      whiteSpace: "pre-wrap",
                                      paddingTop: "10px",
                                      paddingBottom: "10px",
                                      paddingLeft: "5px",
                                      paddingRight: "5px",
                                      marginBottom: "2px"
                                    }}
                                  >
                                    {opinion.opinion || <i style={{ color: "#999" }}>Chưa có nội dung ý kiến</i>}
                                  </div>

                                  <span>Người ý kiến: </span>
                                  <UserOutlined style={{ color: "#1677ff" }} />
                                  <span> </span>
                                  <strong>{opinion.forwardUserName}</strong>
                                  <Tag
                                    style={{ marginLeft: 8 }}
                                    color={opinion.opinionStatus === "Waiting" ? "orange" : "green"}
                                  >
                                    {opinion.opinionStatus === "Waiting" ? "Đang chờ" : "Đã gửi"}
                                  </Tag>
                                  <br />
                                  <span>Yêu cầu bởi: </span>
                                  <strong>
                                    {userMap[DataByIdTableNew?.payload?.workflowInstances.userId]?.fullName}
                                  </strong>

                                  <div>
                                    <span>Ngày yêu cầu: </span>
                                    {opinion.createdDate ? dayjs(opinion.createdDate).format("DD/MM/YYYY HH:mm") : ""}
                                  </div>
                                  <div>
                                    <span>Ngày ý kiến: </span>
                                    {opinion.commentedDate
                                      ? dayjs(opinion.commentedDate).format("DD/MM/YYYY HH:mm")
                                      : ""}
                                  </div>
                                </List.Item>
                              )}
                            />
                          ) : (
                            <Empty description="Chưa có ý kiến" />
                          )}
                        </Collapse.Panel>
                      ))}
                  </Collapse>
                ) : (
                  <Empty description="Chưa có ý kiến chuyển tiếp" />
                )}
              </Tabs.TabPane>
            </Tabs>
          ) : (
            <FormContent />
          )}
        </Form>
      </Spin>
    </Drawer>
  );
}

export const NewAndUpdateDataInApp = WithErrorBoundaryCustom(_NewAndUpdateDataInApp);

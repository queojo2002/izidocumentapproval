import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Col, Divider, Form, Row, Spin } from "antd";
import dayjs from "dayjs";
import { useTranslation } from "react-i18next";
import { useGetListFinancialAccountQuery } from "~/API/services/FinancialAccountApis.service";
import { useGetGeneralJournalDetailByIdQuery } from "~/API/services/GeneralJournalsApis.service";
import CONSTANTS from "~/units/constants";
import { formatCurrencyVND } from "~/units/helpers";

interface IProps {
  id?: string | null;
  setVisible: (v: boolean) => void;
}
function _GeneralJournalDetailView(props: IProps) {
  const { t } = useTranslation();
  const { id, setVisible } = props;
  const [form] = Form.useForm();

  const { data: GeneralJournalDetail, isLoading: LoadingGeneralJournalDetail } = useGetGeneralJournalDetailByIdQuery(
    { id: id || "" },
    { skip: !id }
  );

  const { data: ListAccountFinance, isLoading: LoadingListAccountFinance } = useGetListFinancialAccountQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const onFinish = async (values: any) => {
    setVisible(false);
  };

  return (
    <Spin spinning={LoadingGeneralJournalDetail || LoadingListAccountFinance}>
      <Form form={form} layout="horizontal" onFinish={onFinish}>
        <Divider />
        <Row gutter={[24, 0]}>
          <Col span={12}>
            <Form.Item name="documentNo" label={t("GeneralJournal.documentNo")}>
              <b>{GeneralJournalDetail?.payload?.documentNo || "-"}</b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("GeneralJournal.amount")}>
              {formatCurrencyVND(GeneralJournalDetail?.payload?.amount || 0) || "-"}
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={t("GeneralJournal.documentDate")}>
              {dayjs(GeneralJournalDetail?.payload?.documentDate || "").format(CONSTANTS.DATE_FORMAT) || "-"}
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("GeneralJournal.dateOfPeriod")}>
              {dayjs(GeneralJournalDetail?.payload?.dateOfPeriod || "").format(CONSTANTS.DATE_FORMAT) || "-"}
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("GeneralJournal.debitAccount")}>
              {ListAccountFinance?.listPayload?.find(
                (item) => item.id === GeneralJournalDetail?.payload?.debitAccountId
              )?.accountNo || "-"}
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("GeneralJournal.creditAccount")}>
              {ListAccountFinance?.listPayload?.find(
                (item) => item.id === GeneralJournalDetail?.payload?.creditAccountId
              )?.accountNo || "-"}
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={t("GeneralJournal.description")}>
              {GeneralJournalDetail?.payload?.description || "-"}
            </Form.Item>
          </Col>
        </Row>
        <Divider />
      </Form>
    </Spin>
  );
}
export const GeneralJournalDetailView = WithErrorBoundaryCustom(_GeneralJournalDetailView);

import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Divider, Form, Spin } from "antd";

interface IProps {
  id?: string | null;
  setVisible: (v: boolean) => void;
}
function _AccountingBalanceSheetDetailView(props: IProps) {
  const { setVisible } = props;
  const [form] = Form.useForm();

  const onFinish = async (values: any) => {
    setVisible(false);
  };

  return (
    <Spin spinning={false}>
      <Form form={form} layout="horizontal" onFinish={onFinish}>
        <Divider />
        {/* <Row gutter={[24, 0]}>
          <Col span={12}>
            <Form.Item name="documentNo" label={t("AccountingBalanceSheet.documentNo")}>
              <b>{AccountingBalanceSheetDetail?.payload?.documentNo || "-"}</b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("AccountingBalanceSheet.amount")}>
              {formatCurrencyVND(AccountingBalanceSheetDetail?.payload?.amount || 0) || "-"}
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={t("AccountingBalanceSheet.documentDate")}>
              {dayjs(AccountingBalanceSheetDetail?.payload?.documentDate || "").format(CONSTANTS.DATE_FORMAT) || "-"}
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("AccountingBalanceSheet.dateOfPeriod")}>
              {dayjs(AccountingBalanceSheetDetail?.payload?.dateOfPeriod || "").format(CONSTANTS.DATE_FORMAT) || "-"}
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("AccountingBalanceSheet.debitAccount")}>
              {ListAccountFinance?.listPayload?.find(
                (item) => item.id === AccountingBalanceSheetDetail?.payload?.debitAccountId
              )?.accountNo || "-"}
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={t("AccountingBalanceSheet.creditAccount")}>
              {ListAccountFinance?.listPayload?.find(
                (item) => item.id === AccountingBalanceSheetDetail?.payload?.creditAccountId
              )?.accountNo || "-"}
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={t("AccountingBalanceSheet.description")}>
              {AccountingBalanceSheetDetail?.payload?.description || "-"}
            </Form.Item>
          </Col>
        </Row> */}
        <Divider />
      </Form>
    </Spin>
  );
}
export const AccountingBalanceSheetDetailView = WithErrorBoundaryCustom(_AccountingBalanceSheetDetailView);

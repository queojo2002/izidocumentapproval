import { ApartmentOutlined } from "@ant-design/icons";
import { useGetListFinancialAccountAvailableQuery } from "@API/services/FinancialAccountApis.service";
import { FinancialAccountDTO } from "@models/FinancialAccountDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Card, Col, Row, Spin, Tree, Typography } from "antd";
import { arrayToTree } from "~/package/admin/features/financialAccount";

const renderTreeNodes = (nodes: FinancialAccountDTO[]) => {
  return nodes.map((node) => {
    if (node.children && node.children.length > 0) {
      return (
        <Tree.TreeNode
          title={<Typography.Text strong>{node.accountName}</Typography.Text>}
          key={node.id}
          icon={<ApartmentOutlined />}
        >
          {renderTreeNodes(node.children)}
        </Tree.TreeNode>
      );
    }
    return (
      <Tree.TreeNode
        title={<Typography.Text strong>{node.accountName}</Typography.Text>}
        key={node.id}
        icon={<ApartmentOutlined />}
      />
    );
  });
};

function _DepartmentChart() {
  const { data: ListFinancialAccount, isLoading: LoadingListFinancialAccount } =
    useGetListFinancialAccountAvailableQuery({ pageSize: 0, pageNumber: 0 });
  const data = arrayToTree(ListFinancialAccount?.listPayload ?? []);
  return (
    <div className="DepartmentChart">
      <Spin spinning={LoadingListFinancialAccount}>
        <Row
          style={{
            width: "calc(100vh - 64px)"
          }}
        >
          <Col span={24}>
            <Card>
              <Tree showIcon showLine>
                {renderTreeNodes(data)}
              </Tree>
            </Card>
          </Col>
        </Row>
      </Spin>
    </div>
  );
}

export const DepartmentChart = WithErrorBoundaryCustom(_DepartmentChart);

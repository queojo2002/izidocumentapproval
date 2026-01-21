import { ApartmentOutlined } from "@ant-design/icons";
import { useGetListFinancialAccountByIdParentQuery } from "@API/services/FinancialAccountApis.service";
import { FinancialAccountDTO } from "@models/FinancialAccountDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Card, Col, Row, Spin, Tree, Typography } from "antd";

interface DepartmentChartOnlyProps {
  id?: string;
}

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

function _DepartmentChartOnly(props: DepartmentChartOnlyProps) {
  const { id } = props;
  const { data: ListFinancialAccount, isLoading: LoadingListFinancialAccount } =
    useGetListFinancialAccountByIdParentQuery(
      { idParent: id! },
      {
        skip: !id
      }
    );
  return (
    <div className="DepartmentChartOnly">
      <Spin spinning={LoadingListFinancialAccount}>
        <Row>
          <Col span={24}>
            <Card>
              <Tree showIcon showLine>
                {renderTreeNodes(ListFinancialAccount?.listPayload ?? [])}
              </Tree>
            </Card>
          </Col>
        </Row>
      </Spin>
    </div>
  );
}

export const DepartmentChartOnly = WithErrorBoundaryCustom(_DepartmentChartOnly);

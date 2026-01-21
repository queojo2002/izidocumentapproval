import { FinancialAccountDTO } from "@models/FinancialAccountDTO";
import { Tag } from "antd";
import { MenuDTO } from "~/models/MenuDTO";

export const renderTree = (nodes: FinancialAccountDTO[]): any => {
  return nodes.map((node) => {
    const nodeData = {
      title: <Tag> {node.accountName}</Tag>,
      id: node.id,
      value: node.id,
      key: node.id,
      accountName: node.accountName,
      accountNo: node.accountNo,
      parentFinanceAccountId: node.parentFinanceAccountId,
      modified: node.modified,
      created: node.created,
      createdByFullName: node.createdByFullName,
      modifiedByFullName: node.modifiedByFullName
    };

    if (node.children && node.children.length > 0) {
      return {
        ...nodeData,
        children: renderTree(node.children)
      };
    }

    return nodeData;
  });
};

export const renderTreeMenu = (nodes: MenuDTO[]): any => {
  return nodes.map((node) => {
    const nodeData = {
      title: <Tag> {node.name}</Tag>,
      id: node.id,
      value: node.id,
      key: node.id,
      name: node.name,
      code: node.code,
      parentId: node.parentId,
      isActivated: node.isActivated
    };

    if (node.children && node.children.length > 0) {
      return {
        ...nodeData,
        children: renderTreeMenu(node.children)
      };
    }

    return nodeData;
  });
};

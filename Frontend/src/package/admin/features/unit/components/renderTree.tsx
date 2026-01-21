import { UnitDTO } from "@models/unitDto";
import { Tag } from "antd";
import { MappingMenuDTO } from "~/models/MappingMenuDTO";
import { MenuDTO } from "~/models/MenuDTO";

export const renderTree = (nodes: UnitDTO[]): any => {
  return nodes.map((node) => {
    const nodeData = {
      title: <Tag> {node.unitName}</Tag>,
      id: node.id,
      value: node.id,
      key: node.id,
      unitName: node.unitName,
      unitCode: node.unitCode,
      parentId: node.parentId,
      status: node.status,
      createdBy: node.createdBy,
      createdDate: node.createdDate,
      isHide: node.isHide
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
export const renderTreeMappingMenu = (nodes: MappingMenuDTO[]): any => {
  return nodes.map((node) => {
    const nodeData = {
      title: <Tag> {node.menuName}</Tag>,
      id: node.id,
      value: node.idMenu,
      key: node.idMenu,
      name: node.menuName,
      //code: node.code,
      parentId: node.idParent
    };

    if (node.children && node.children.length > 0) {
      return {
        ...nodeData,
        children: renderTreeMappingMenu(node.children)
      };
    }

    return nodeData;
  });
};

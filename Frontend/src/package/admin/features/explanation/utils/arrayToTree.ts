import { ExplanationTemplateDetail } from "@models/explanation";

export function arrayToTree(menuItems: ExplanationTemplateDetail[]) {
  const map = new Map<string, ExplanationTemplateDetail & { children: ExplanationTemplateDetail[] }>();

  // Tạo map với id
  for (const item of menuItems) {
    const key = item.id?.toLowerCase();
    if (key) {
      map.set(key, { ...item, children: [] });
    }
  }

  const menuTree: (ExplanationTemplateDetail & { children: ExplanationTemplateDetail[] })[] = [];

  for (const item of menuItems) {
    const key = item.id?.toLowerCase();
    const parentKey = item.idParent ? item.idParent.toLowerCase() : null;

    const menuItem = key ? map.get(key) : null;
    if (menuItem) {
      if (!parentKey || !map.has(parentKey)) {
        // node gốc
        menuTree.push(menuItem);
      } else {
        // node con
        const parentItem = map.get(parentKey);
        parentItem?.children.push(menuItem);
      }
    }
  }

  return menuTree;
}

export function buildLevels(items: ExplanationTemplateDetail[]) {
  const map = new Map<string, any>();

  items.forEach((item) => {
    map.set(item.uid!, { ...item, children: [], level: 0, collapsed: false });
  });

  const roots: any[] = [];

  items.forEach((item) => {
    const node = map.get(item.uid!);
    if (!node) return;

    if (item.idParent && map.has(item.idParent)) {
      const parent = map.get(item.idParent)!;
      node.level = parent.level + 1;
      parent.children.push(node);
    } else {
      roots.push(node);
    }
  });

  return roots; // 🔑 giữ nguyên dạng cây, không flatten
}

export function addChild(tree: any[], parentId: string, newNode: any): any[] {
  return tree.map((node) => {
    if (node.uid === parentId) {
      return {
        ...node,
        collapsed: false,
        children: [...(node.children || []), { ...newNode, level: (node.level || 0) + 1 }]
      };
    }
    return {
      ...node,
      ...(node.children ? { children: addChild(node.children, parentId, newNode) } : {})
    };
  });
}
export function flattenTree(nodes: any[]): any[] {
  const result: any[] = [];

  const traverse = (list: any[]) => {
    for (const node of list) {
      const { children, ...rest } = node; // bỏ children ra
      result.push(rest);

      if (node.children && node.children.length > 0) {
        traverse(node.children);
      }
    }
  };

  traverse(nodes);
  return result;
}
export const rebuildIndex = (nodes: ExplanationTemplateDetail[]): ExplanationTemplateDetail[] => {
  return nodes.map((node, idx) => {
    const newNode = {
      ...node,
      index: idx + 1 // đánh lại index trong scope hiện tại
    };

    if (node.children && node.children.length > 0) {
      newNode.children = rebuildIndex(node.children);
    }

    return newNode;
  });
};

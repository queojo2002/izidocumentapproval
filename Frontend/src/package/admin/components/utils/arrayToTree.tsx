import { ExplanationTemplateMapping } from "@models/explanation";

export function arrayToTree(menuItems: ExplanationTemplateMapping[]) {
  const map = new Map<string, ExplanationTemplateMapping & { children: ExplanationTemplateMapping[] }>();

  // Tạo map với id
  for (const item of menuItems) {
    const key = item.id?.toLowerCase();
    if (key) {
      map.set(key, { ...item, children: [] });
    }
  }

  const menuTree: (ExplanationTemplateMapping & { children: ExplanationTemplateMapping[] })[] = [];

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

export function buildLevels(items: ExplanationTemplateMapping[]) {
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

  return roots;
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
export const flattenTree = (nodes: any[]): any[] => {
  let flat: any[] = [];

  nodes.forEach((node) => {
    const { children, ...rest } = node;

    // giữ nguyên toàn bộ dữ liệu gốc (index, idParent, ...)
    flat.push({ ...rest });

    if (children && children.length > 0) {
      flat = flat.concat(flattenTree(children));
    }
  });

  return flat;
};

export const rebuildIndex = (nodes: ExplanationTemplateMapping[]): ExplanationTemplateMapping[] => {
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

export function getAncestorChain(tree: any[], nodeId?: string): any[] {
  if (!nodeId) return [];
  // map id -> node
  const map = new Map<string, any>();
  const traverse = (nodes: any[]) => {
    nodes.forEach((n) => {
      map.set(n.id, n);
      if (n.children) traverse(n.children);
    });
  };
  traverse(tree);

  const result: any[] = [];
  let current = map.get(nodeId);

  while (current?.idParent) {
    const parent = map.get(current.idParent);
    if (!parent) break;

    // lấy siblings cùng cấp với current
    if (parent.children) {
      parent.children.forEach((sibling: any) => {
        if (sibling.id !== current.id) {
          result.push(sibling);
        }
      });
    }

    // thêm parent vào danh sách
    result.push(parent);

    current = parent;
  }

  return result;
}

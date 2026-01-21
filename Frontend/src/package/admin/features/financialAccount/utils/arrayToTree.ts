import { FinancialAccountDTO } from "@models/FinancialAccountDTO";

export function arrayToTree(menuItems: FinancialAccountDTO[]) {
  const map = new Map<string, FinancialAccountDTO & { children: FinancialAccountDTO[] }>();

  // Đầu tiên, tạo một map với Id là khóa
  for (const item of menuItems) {
    map.set(item.id, { ...item, children: [] });
  }

  // Sau đó, duyệt qua các phần tử để xây dựng cây
  const menuTree: (FinancialAccountDTO & { children: FinancialAccountDTO[] })[] = [];
  for (const item of menuItems) {
    const menuItem = map.get(item.id);
    if (menuItem) {
      if (!item.parentFinanceAccountId || !map.has(item.parentFinanceAccountId)) {
        // Phần tử cấp cao nhất hoặc không có cha hợp lệ
        menuTree.push(menuItem);
      } else {
        // Phần tử con
        const parentItem = map.get(item.parentFinanceAccountId);
        if (parentItem) {
          parentItem.children.push(menuItem);
        }
      }
    }
  }
  return menuTree;
}

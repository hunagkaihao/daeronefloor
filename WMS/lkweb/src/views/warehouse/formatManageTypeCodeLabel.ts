import { ManageType } from '/@/services/ServiceProxies';
import type { SelectItem } from '/@/utils/SelectItem';

/** 终端库位为该值时，CTUStockOut(17) 在列表中显示为空容器出库 */
const CTU_STOCK_OUT_AS_EMPTY_BOX_END_CELL = '91-6-1';

function isManageTypeCTUStockOut(code: unknown): boolean {
  return (
    code === ManageType.CTUStockOut ||
    code === ManageType[ManageType.CTUStockOut] ||
    code === 17 ||
    code === '17'
  );
}

export function formatManageTypeCodeLabel(text: unknown, endCell: unknown, items: SelectItem[]): string {
  const end = endCell == null || endCell === undefined ? '' : String(endCell);
  if (isManageTypeCTUStockOut(text) && end === CTU_STOCK_OUT_AS_EMPTY_BOX_END_CELL) {
    return '空容器出库';
  }
  const parsed = parseInt(String(text), 10);
  const item = items.filter(
    (f) => f.key == text || f.value == text || (!Number.isNaN(parsed) && f.key == parsed),
  )[0];
  return item ? item.label : `未知类型(${text})`;
}

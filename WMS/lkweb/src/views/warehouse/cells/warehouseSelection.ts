/**
 * 将库位筛选中的仓库名称、数字字符串或 ID 转为后端要求的非负 Int32。
 * @param value 下拉框或历史缓存中的选中值；空值表示全部仓库。
 * @param options 当前仓库选项，label 为仓库名称，value 为仓库 ID。
 * @returns 仓库 ID；0 表示全部仓库。无效值抛出错误，避免错误请求或意外查询全部仓库。
 */
export function resolveWarehouseId(
  value: unknown,
  options: ReadonlyArray<{ value: number; label: string }>
): number {
  if (value == null || (typeof value === 'string' && value.trim() === '')) return 0;

  const selectedValue = typeof value === 'string'
    ? options.find((item) => item.label === value.trim())?.value ?? value.trim()
    : value;
  const id = typeof selectedValue === 'number'
    ? selectedValue
    : typeof selectedValue === 'string' && /^\d+$/.test(selectedValue)
      ? Number(selectedValue)
      : NaN;

  if (!Number.isInteger(id) || id < 0 || id > 2147483647) {
    throw new Error('请选择有效的所属仓库');
  }
  return id;
}

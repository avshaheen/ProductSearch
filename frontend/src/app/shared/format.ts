const price = new Intl.NumberFormat('en-AE', { style: 'currency', currency: 'AED', maximumFractionDigits: 0 });

/** 459 -> "AED 459" */
export function formatPrice(value: number): string {
  return price.format(value);
}

// The same formula of Magnifier.cs, in the app.
export const reach = 150;

export const getMagnifiedSize = (distance, { size, peak }) => {
  const weight = distance >= reach ? 0 : (Math.cos(Math.PI * distance / reach) + 1) / 2;
  return size + (peak - size) * weight;
};

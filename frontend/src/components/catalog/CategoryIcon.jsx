const illustrations = {
  fruit: (
    <>
      <path d="M32 19c-5-8-18-6-22 3-5 10 3 25 13 28 4 1 6-2 9-2s6 3 10 2c10-3 18-18 13-28-4-9-17-11-23-3Z" fill="#e99158" />
      <path d="M32 20c-1-6 1-11 5-15M34 15C41 3 51 6 54 8c-4 7-12 11-20 7Z" fill="#60935c" />
      <path d="M15 26c-2 4-1 8 0 11" stroke="#f9ce9b" />
    </>
  ),
  vegetable: (
    <>
      <path d="M21 21c5-4 16-1 19 5 3 7-9 20-25 30 2-17 1-29 6-35Z" fill="#e7954f" />
      <path d="M31 22C21 19 19 10 21 5c7 2 12 7 13 14 0-10 6-15 11-17 2 8-1 15-9 21Z" fill="#6b9d61" />
      <path d="m22 32 7 3m-10 5 5 2" stroke="#b66d3e" />
    </>
  ),
  dairy: (
    <>
      <path d="M21 13h23l5 11v28H17V24Z" fill="#f6edcf" />
      <path d="M21 13 26 6h17l1 7M17 24h32M37 24v28" fill="none" />
      <path d="M23 31h9v11h-9Z" fill="#a8c6bd" />
    </>
  ),
  bakery: (
    <>
      <path d="M9 39c-3-8 5-18 15-23 12-6 27-7 32 1 5 9-7 19-21 25-12 5-23 5-26-3Z" fill="#e5b777" />
      <path d="M22 19c2 4 5 7 9 9m1-14c2 5 5 8 9 10m-28 1c2 4 5 7 8 9" fill="none" />
    </>
  ),
  drink: (
    <>
      <path d="M23 7h18v7H23z" fill="#d9ac6c" />
      <path d="M24 14h16v7l7 8v20c0 3-2 5-5 5H22c-3 0-5-2-5-5V29l7-8Z" fill="#a6c9ae" />
      <path d="M17 32h30v12H17z" fill="#f7edd5" />
    </>
  ),
  market: (
    <>
      <path d="M10 27h44l-5 23H15Z" fill="#d8b486" />
      <path d="m19 27 9-17m17 17L36 10M22 35l2 10m8-10v10m10-10-2 10" fill="none" />
    </>
  ),
};

function categoryKind(name) {
  const value = (name || "").toLowerCase();
  if (/fruit|berry|citrus/.test(value)) return "fruit";
  if (/veget|greens|produce/.test(value)) return "vegetable";
  if (/dairy|milk|cheese/.test(value)) return "dairy";
  if (/bak|bread|pastry/.test(value)) return "bakery";
  if (/drink|beverage|juice/.test(value)) return "drink";
  return "market";
}

export function CategoryIcon({ name }) {
  const kind = categoryKind(name);

  return (
    <span className={"category-art category-art--" + kind} aria-hidden="true">
      <svg viewBox="0 0 64 64" fill="none" stroke="#44513d" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round">
        {illustrations[kind]}
      </svg>
    </span>
  );
}

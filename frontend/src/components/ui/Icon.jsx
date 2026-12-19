const paths = {
  leaf: "M20 4c-9 0-15 4-15 11a5 5 0 0 0 5 5c7 0 11-7 10-16Z M4 21c3-6 7-9 12-12",
  user: "M20 21v-2a7 7 0 0 0-7-7h-2a7 7 0 0 0-7 7v2 M16 6a4 4 0 1 1-8 0 4 4 0 0 1 8 0Z",
  menu: "M3 6h18 M3 12h18 M3 18h18",
  arrow: "M4 12h16 M14 6l6 6-6 6",
  chevronRight: "m9 18 6-6-6-6",
  filter: "M3 5h18 M6 12h12 M9 19h6 M7 3v4 M17 10v4 M11 17v4",
  cart: "M3 3h2l2.5 12h11L21 7H6 M9 20h.01 M18 20h.01",
  bell: "M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9 M10 21h4",
  search: "m21 21-5-5 M18 10a8 8 0 1 1-16 0 8 8 0 0 1 16 0",
  plus: "M12 5v14 M5 12h14",
  close: "m6 6 12 12 M6 18 18 6",
  trash: "M3 6h18 M9 6V3h6v3 M5 6l1 15h12l1-15 M10 10v7 M14 10v7",
  chevron: "m6 9 6 6 6-6",
  check: "m5 12 4 4L19 6",
  bag: "M5 7h14l1 14H4L5 7 M9 8V5a3 3 0 0 1 6 0v3",
};
export function Icon({ name, size = 20, ...props }) {
  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.8"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
      {...props}
    >
      <path d={paths[name] || paths.bag} />
    </svg>
  );
}

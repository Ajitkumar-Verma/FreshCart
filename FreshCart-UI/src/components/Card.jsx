export function Card({ children, className = "", as: Tag = "article", ...attributes }) {
  return (
    <Tag className={`card ${className}`.trim()} {...attributes}>
      {children}
    </Tag>
  );
}

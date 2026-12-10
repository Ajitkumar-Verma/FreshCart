export function Card({ children, className = "", ...attributes }) {
  return (
    <article className={`card ${className}`} {...attributes}>
      {children}
    </article>
  );
}

function PriorityBadge({ priority }) {
  const priorityClass = priority?.toLowerCase();

  return (
    <span className={`priority-badge ${priorityClass}`}>
      {priority}
    </span>
  );
}

export default PriorityBadge;
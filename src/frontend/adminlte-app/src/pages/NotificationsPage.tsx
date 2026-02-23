import { useNotificationStore } from '../stores/notificationStore';

export function NotificationsPage() {
  const { notifications, markAsRead, remove } = useNotificationStore();

  return (
    <section className="content">
      <h1>Notificações</h1>
      {notifications.length === 0 && <p>Sem notificações.</p>}
      {notifications.map((n) => (
        <div key={n.id} className="card card-outline card-primary mb-2">
          <div className="card-body">
            <h5>{n.title}</h5>
            <p>{n.message}</p>
            <button className="btn btn-sm btn-success me-2" onClick={() => markAsRead(n.id)}>Marcar como lida</button>
            <button className="btn btn-sm btn-danger" onClick={() => remove(n.id)}>Excluir</button>
          </div>
        </div>
      ))}
    </section>
  );
}

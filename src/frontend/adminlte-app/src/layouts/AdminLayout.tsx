import { PropsWithChildren } from 'react';
import { Link } from 'react-router-dom';

export function AdminLayout({ children }: PropsWithChildren) {
  return (
    <div className="wrapper">
      <nav className="main-header navbar navbar-expand navbar-white navbar-light">
        <span className="navbar-brand">AdminLTE MultiTenant</span>
      </nav>
      <aside className="main-sidebar sidebar-dark-primary elevation-4">
        <Link to="/" className="brand-link">Dashboard</Link>
        <div className="sidebar">
          <ul className="nav nav-pills nav-sidebar flex-column">
            <li className="nav-item"><Link to="/" className="nav-link">Início</Link></li>
            <li className="nav-item"><Link to="/notifications" className="nav-link">Notificações</Link></li>
          </ul>
        </div>
      </aside>
      <div className="content-wrapper p-3">{children}</div>
    </div>
  );
}

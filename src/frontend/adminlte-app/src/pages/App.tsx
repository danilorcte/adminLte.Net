import { Route, Routes } from 'react-router-dom';
import { DashboardPage } from './DashboardPage';
import { NotificationsPage } from './NotificationsPage';
import { AdminLayout } from '../layouts/AdminLayout';

export function App() {
  return (
    <AdminLayout>
      <Routes>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/notifications" element={<NotificationsPage />} />
      </Routes>
    </AdminLayout>
  );
}

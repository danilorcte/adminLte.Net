import { create } from 'zustand';

type Notification = {
  id: string;
  title: string;
  message: string;
  read: boolean;
};

type NotificationStore = {
  notifications: Notification[];
  push: (item: Notification) => void;
  markAsRead: (id: string) => void;
  remove: (id: string) => void;
};

export const useNotificationStore = create<NotificationStore>((set) => ({
  notifications: [],
  push: (item) => set((state) => ({ notifications: [item, ...state.notifications] })),
  markAsRead: (id) => set((state) => ({ notifications: state.notifications.map((n) => n.id === id ? { ...n, read: true } : n) })),
  remove: (id) => set((state) => ({ notifications: state.notifications.filter((n) => n.id !== id) }))
}));

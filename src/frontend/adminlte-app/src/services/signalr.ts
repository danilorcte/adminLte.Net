import * as signalR from '@microsoft/signalr';

export function createNotificationsConnection(accessToken: string) {
  return new signalR.HubConnectionBuilder()
    .withUrl('/hubs/notifications', {
      accessTokenFactory: () => accessToken
    })
    .withAutomaticReconnect()
    .build();
}

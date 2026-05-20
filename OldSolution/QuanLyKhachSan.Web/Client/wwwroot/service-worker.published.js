// This is the service worker with the combined offline experience (Offline page + Offline copy of pages)
// https://googlechrome.github.io/samples/service-worker/basic/
self.addEventListener('install', event => event.waitUntil(self.skipWaiting()));
self.addEventListener('activate', event => event.waitUntil(self.clients.claim()));
self.addEventListener('fetch', () => { });

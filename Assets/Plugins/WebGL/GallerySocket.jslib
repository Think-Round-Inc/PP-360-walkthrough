mergeInto(LibraryManager.library, {
  $GallerySocket: { connection: null, snapshot: null },

  GalleryConnect__deps: ['$GallerySocket'],
  GalleryConnect: function (endpointPointer) {
    var endpoint = UTF8ToString(endpointPointer);
    if (!endpoint) {
      if (location.hostname !== 'localhost' && location.hostname !== '127.0.0.1') return -1;
      endpoint = 'ws://127.0.0.1:8080/gallery';
    }
    try {
      var url = new URL(endpoint);
      var local = url.hostname === 'localhost' || url.hostname === '127.0.0.1';
      if (url.protocol !== 'wss:' && !(local && url.protocol === 'ws:')) return -1;
      var socket = new WebSocket(url.href);
      GallerySocket.connection = socket;
      GallerySocket.snapshot = null;
      socket.onmessage = function (event) {
        if (GallerySocket.connection === socket && typeof event.data === 'string' && event.data.length <= 16384)
          GallerySocket.snapshot = event.data;
      };
      socket.onclose = function () {
        if (GallerySocket.connection === socket) {
          GallerySocket.connection = null;
          GallerySocket.snapshot = null;
        }
      };
      return 1;
    } catch (error) {
      return -1;
    }
  },

  GalleryConnectionState__deps: ['$GallerySocket'],
  GalleryConnectionState: function () {
    var socket = GallerySocket.connection;
    if (!socket) return 0;
    if (socket.readyState === WebSocket.OPEN) return 2;
    return socket.readyState === WebSocket.CONNECTING ? 1 : 0;
  },

  GallerySendPosition__deps: ['$GallerySocket'],
  GallerySendPosition: function (x, y, z) {
    var socket = GallerySocket.connection;
    if (socket && socket.readyState === WebSocket.OPEN && socket.bufferedAmount < 4096)
      socket.send(JSON.stringify({ x: x, y: y, z: z }));
  },

  GalleryReadSnapshot__deps: ['$GallerySocket', 'malloc'],
  GalleryReadSnapshot: function () {
    var snapshot = GallerySocket.snapshot;
    if (!snapshot) return 0;
    GallerySocket.snapshot = null;
    var size = lengthBytesUTF8(snapshot) + 1;
    var buffer = _malloc(size);
    if (buffer) stringToUTF8(snapshot, buffer, size);
    return buffer;
  },

  GalleryDisconnect__deps: ['$GallerySocket'],
  GalleryDisconnect: function () {
    var socket = GallerySocket.connection;
    GallerySocket.connection = null;
    GallerySocket.snapshot = null;
    if (socket) socket.close();
  }
});

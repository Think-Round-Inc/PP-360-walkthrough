import { createServer } from 'node:http';
import { WebSocket, WebSocketServer } from 'ws';

const maxVisitors = 64;
const colorCount = 7; // The Inspector palette on GalleryPresence uses the same order.
const poseTimeoutMs = 15_000;
const allowedOrigins = new Set((process.env.GALLERY_ORIGINS ?? '')
  .split(',').map(origin => origin.trim()).filter(Boolean));
const visitors = new Map();
let nextId = 1;

const server = createServer((request, response) => {
  const healthy = request.method === 'GET' && request.url === '/health';
  response.writeHead(healthy ? 200 : 404, { 'Content-Type': 'text/plain' });
  response.end(healthy ? 'OK\n' : 'Not found\n');
});
const sockets = new WebSocketServer({ noServer: true, maxPayload: 512 });

server.on('upgrade', (request, socket, head) => {
  if (request.url !== '/gallery') {
    socket.end('HTTP/1.1 404 Not Found\r\nConnection: close\r\n\r\n');
    return;
  }
  if (allowedOrigins.size && !allowedOrigins.has(request.headers.origin)) {
    socket.end('HTTP/1.1 403 Forbidden\r\nConnection: close\r\n\r\n');
    return;
  }
  if (visitors.size >= maxVisitors) {
    socket.end('HTTP/1.1 503 Service Unavailable\r\nConnection: close\r\n\r\n');
    return;
  }
  sockets.handleUpgrade(request, socket, head, client => sockets.emit('connection', client));
});

function pickColor() {
  const usage = Array(colorCount).fill(0);
  for (const visitor of visitors.values()) usage[visitor.color]++;
  return usage.indexOf(Math.min(...usage));
}

function parsePose(data) {
  let pose;
  try {
    pose = JSON.parse(data.toString());
  } catch {
    return null;
  }
  if (!pose || ![pose.x, pose.y, pose.z].every(Number.isFinite)) return null;
  if ([pose.x, pose.y, pose.z].some(value => Math.abs(value) > 10_000)) return null;
  return {
    x: Math.round(pose.x * 100) / 100,
    y: Math.round(pose.y * 100) / 100,
    z: Math.round(pose.z * 100) / 100
  };
}

sockets.on('connection', socket => {
  const visitor = {
    id: nextId++, color: pickColor(), pose: null, lastPoseAt: Date.now(), lastMessageAt: 0
  };
  visitors.set(socket, visitor);
  socket.on('error', () => socket.terminate());
  socket.on('close', () => visitors.delete(socket));
  socket.on('message', (data, isBinary) => {
    const now = Date.now();
    if (isBinary || now - visitor.lastMessageAt < 40) return;
    visitor.lastMessageAt = now;
    const pose = parsePose(data);
    if (!pose) return;
    visitor.pose = pose;
    visitor.lastPoseAt = now;
  });
});

setInterval(() => {
  const now = Date.now();
  const visible = [];
  for (const [socket, visitor] of visitors) {
    if (now - visitor.lastPoseAt > poseTimeoutMs) {
      visitors.delete(socket);
      socket.terminate();
      continue;
    }
    if (visitor.pose) visible.push({ id: visitor.id, color: visitor.color, ...visitor.pose });
  }

  const poses = JSON.stringify(visible);
  for (const [socket, visitor] of visitors) {
    if (socket.readyState === WebSocket.OPEN && socket.bufferedAmount < 16_384) {
      socket.send(`{"self":${visitor.id},"visitors":${poses}}`);
    }
  }
}, 100).unref();

const port = Number(process.env.PORT ?? 8080);
server.listen(port, process.env.HOST ?? '127.0.0.1', () => {
  console.log(`Gallery presence listening on ${JSON.stringify(server.address())}`);
});

import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  vus: 10,
  duration: '30s',
  thresholds: {
    http_req_duration: ['p(95)<500'],
    checks: ['rate>0.95'],
  },
};

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5080';

export default function () {
  const getResponse = http.get(`${BASE_URL}/api/books`);
  check(getResponse, {
    'GET books returns 200': (r) => r.status === 200,
    'GET books returns non-empty array': (r) => {
      try { return Array.isArray(r.json()) && r.json().length > 0; }
      catch (_) { return false; }
    },
  });

  const postResponse = http.post(
    `${BASE_URL}/api/books`,
    JSON.stringify({
      title: `Load test ${__VU}-${__ITER}`,
      author: 'k6',
      isbn: `K6-${__VU}-${__ITER}`,
    }),
    { headers: { 'Content-Type': 'application/json' } }
  );
  check(postResponse, {
    'POST book returns 201': (r) => r.status === 201,
    'POST response contains title': (r) => {
      try { return r.json('title') !== null; }
      catch (_) { return false; }
    },
  });
  sleep(1);
}

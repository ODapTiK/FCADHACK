'use server';

export const request = async (url, method = 'GET', body = null, headers = {'Content-Type': 'application/json'}) => {
    const res = await fetch(url, { method, headers, body, cache: 'no-store' });

    if (!res.ok) {
        throw new Error(res.status);
    }

    return await (res.headers.get('Content-type').includes('json') ? res.json() : res.text());
}
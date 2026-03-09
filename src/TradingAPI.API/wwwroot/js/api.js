const API = {
    async getStocks() {
        const res = await fetch('/api/stocks');
        if (!res.ok) throw await this._error(res);
        return res.json();
    },

    async getOrders() {
        const res = await fetch('/api/orders');
        if (!res.ok) throw await this._error(res);
        return res.json();
    },

    async createOrder(order) {
        const res = await fetch('/api/orders', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(order),
        });
        if (!res.ok) throw await this._error(res);
        return res.json();
    },

    async cancelOrder(id) {
        const res = await fetch(`/api/orders/${id}/cancel`, { method: 'PUT' });
        if (!res.ok) throw await this._error(res);
        return res.json();
    },

    async getTradesBySymbol(symbol) {
        const res = await fetch(`/api/trades/symbol/${encodeURIComponent(symbol)}`);
        if (!res.ok) throw await this._error(res);
        return res.json();
    },

    async _error(res) {
        let msg;
        try {
            const body = await res.json();
            msg = body.detail || body.title || body.message || JSON.stringify(body);
        } catch {
            msg = res.statusText;
        }
        return new Error(msg);
    },
};

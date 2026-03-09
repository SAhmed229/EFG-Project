(function () {
    const REFRESH_MS = 3000;
    let stocks = [];

    // --- DOM refs ---
    const stocksBody = document.querySelector('#stocks-table tbody');
    const ordersBody = document.querySelector('#orders-table tbody');
    const tradesBody = document.querySelector('#trades-table tbody');
    const symbolSelect = document.getElementById('symbol');
    const orderForm = document.getElementById('order-form');
    const submitBtn = document.getElementById('submit-btn');
    const orderMsg = document.getElementById('order-message');
    const statusEl = document.getElementById('status');

    // --- Rendering ---
    function renderStocks(data) {
        stocks = data;
        stocksBody.innerHTML = data.length
            ? data.map(s => `
                <tr>
                    <td><strong>${esc(s.symbol)}</strong></td>
                    <td>${esc(s.name)}</td>
                    <td>$${num(s.lastPrice)}</td>
                    <td>$${num(s.dayHigh)}</td>
                    <td>$${num(s.dayLow)}</td>
                    <td>${s.volume.toLocaleString()}</td>
                </tr>`).join('')
            : emptyRow(6, 'No stocks found');

        // Populate symbol dropdown (preserve selection)
        const current = symbolSelect.value;
        const opts = data.map(s => `<option value="${esc(s.symbol)}">${esc(s.symbol)}</option>`).join('');
        symbolSelect.innerHTML = opts;
        if (current && data.some(s => s.symbol === current)) {
            symbolSelect.value = current;
        }
    }

    function renderOrders(data) {
        // Newest first
        const sorted = [...data].sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
        ordersBody.innerHTML = sorted.length
            ? sorted.map(o => `
                <tr>
                    <td>${o.id}</td>
                    <td>${esc(o.symbol)}</td>
                    <td class="${sideClass(o.side)}">${esc(o.side)}</td>
                    <td>${esc(o.type)}</td>
                    <td>$${num(o.price)}</td>
                    <td>${o.quantity}</td>
                    <td>${o.filledQuantity}</td>
                    <td class="${statusClass(o.status)}">${esc(o.status)}</td>
                    <td>${time(o.createdAt)}</td>
                    <td>${cancelBtn(o)}</td>
                </tr>`).join('')
            : emptyRow(10, 'No orders yet');
    }

    function renderTrades(data) {
        const sorted = [...data].sort((a, b) => new Date(b.executedAt) - new Date(a.executedAt));
        tradesBody.innerHTML = sorted.length
            ? sorted.map(t => `
                <tr>
                    <td>${t.id}</td>
                    <td>${t.orderId}</td>
                    <td>${esc(t.symbol)}</td>
                    <td>$${num(t.price)}</td>
                    <td>${t.quantity}</td>
                    <td>$${num(t.total)}</td>
                    <td>${time(t.executedAt)}</td>
                </tr>`).join('')
            : emptyRow(7, 'No trades yet');
    }

    // --- Helpers ---
    function esc(s) {
        const d = document.createElement('div');
        d.textContent = s;
        return d.innerHTML;
    }
    function num(n) { return Number(n).toFixed(2); }
    function time(iso) {
        return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' });
    }
    function sideClass(side) { return side.toLowerCase() === 'buy' ? 'buy' : 'sell'; }
    function statusClass(status) {
        const s = status.toLowerCase();
        if (s === 'filled') return 'filled';
        if (s === 'cancelled' || s === 'rejected') return 'cancelled';
        return 'pending';
    }
    function cancelBtn(o) {
        const s = o.status.toLowerCase();
        if (s === 'pending' || s === 'open' || s === 'partiallyfilled') {
            return `<button class="btn-cancel" onclick="cancelOrder(${o.id})">Cancel</button>`;
        }
        return '';
    }
    function emptyRow(cols, msg) {
        return `<tr class="empty-row"><td colspan="${cols}">${msg}</td></tr>`;
    }

    function showMessage(text, isError) {
        orderMsg.textContent = text;
        orderMsg.className = 'message ' + (isError ? 'error' : 'success');
        orderMsg.hidden = false;
        setTimeout(() => { orderMsg.hidden = true; }, 4000);
    }

    // --- Data fetching ---
    async function refresh() {
        try {
            const [stockData, orderData] = await Promise.all([
                API.getStocks(),
                API.getOrders(),
            ]);
            renderStocks(stockData);
            renderOrders(orderData);

            // Fetch trades for all symbols that have orders
            const symbols = [...new Set(orderData.map(o => o.symbol))];
            const tradeResults = await Promise.all(symbols.map(s => API.getTradesBySymbol(s)));
            const allTrades = tradeResults.flat();
            renderTrades(allTrades);

            statusEl.textContent = 'Live';
            statusEl.className = 'status connected';
        } catch (err) {
            statusEl.textContent = 'Error';
            statusEl.className = 'status';
            console.error('Refresh failed:', err);
        }
    }

    // --- Event handlers ---
    orderForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        submitBtn.disabled = true;

        const order = {
            symbol: symbolSelect.value,
            side: parseInt(document.getElementById('side').value),
            type: parseInt(document.getElementById('type').value),
            price: parseFloat(document.getElementById('price').value),
            quantity: parseInt(document.getElementById('quantity').value),
        };

        try {
            const result = await API.createOrder(order);
            showMessage(`Order #${result.id} placed: ${result.side} ${result.quantity} ${result.symbol} @ $${num(result.price)}`, false);
            await refresh();
        } catch (err) {
            showMessage(err.message, true);
        } finally {
            submitBtn.disabled = false;
        }
    });

    // Auto-fill price when symbol changes
    symbolSelect.addEventListener('change', () => {
        const stock = stocks.find(s => s.symbol === symbolSelect.value);
        if (stock) {
            document.getElementById('price').value = Number(stock.lastPrice).toFixed(2);
        }
    });

    // Global cancel handler
    window.cancelOrder = async function (id) {
        try {
            await API.cancelOrder(id);
            showMessage(`Order #${id} cancelled`, false);
            await refresh();
        } catch (err) {
            showMessage(err.message, true);
        }
    };

    // --- Init ---
    refresh();
    setInterval(refresh, REFRESH_MS);
})();

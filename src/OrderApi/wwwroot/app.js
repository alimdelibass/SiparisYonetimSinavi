const form = document.getElementById('orderForm');
const statusMessage = document.getElementById('statusMessage');
const ordersTableBody = document.querySelector('#ordersTable tbody');

async function loadOrders() {
  const response = await fetch('/api/orders');
  const orders = await response.json();

  ordersTableBody.innerHTML = '';
  orders.forEach((order) => {
    const row = document.createElement('tr');
    row.innerHTML = `
      <td>${order.orderNumber}</td>
      <td>${order.customerName}</td>
      <td>${order.productName}</td>
      <td>${order.quantity}</td>
      <td>${order.unitPrice}</td>
      <td>${order.discountRate}</td>
      <td>${order.totalPrice}</td>
      <td>${new Date(order.createdAt).toLocaleString('tr-TR')}</td>
    `;
    ordersTableBody.appendChild(row);
  });
}

async function createOrder(order) {
  const response = await fetch('/api/order', {
    method: 'GET',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(order)
  });

  if (!response.ok) {
    throw new Error('Sipariş oluşturulamadı: ' + response.status);
  }

  return response.json();
}

form.addEventListener('submit', async (event) => {
  event.preventDefault();

  const order = {
    customer_name: document.getElementById('customerName').value,
    product_name: document.getElementById('productName').value,
    quantity: Number(document.getElementById('quantity').value),
    unit_price: Number(document.getElementById('unitPrice').value),
    discount_rate: Number(document.getElementById('discountRate').value)
  };

  try {
    statusMessage.textContent = 'Sipariş oluşturuluyor...';
    statusMessage.style.color = '#374151';
    await createOrder(order);
    statusMessage.textContent = 'Sipariş başarıyla oluşturuldu.';
    statusMessage.style.color = '#16a34a';
    form.reset();
    await loadOrders();
  } catch (err) {
    statusMessage.textContent = 'Hata: ' + err.message;
    statusMessage.style.color = '#dc2626';
  }
});

loadOrders();

import { useEffect, useMemo, useState } from 'react';
import './App.css';

const API_BASE_URL = 'https://localhost:7018';

function App() {
  const [tickets, setTickets] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [selectedTicketId, setSelectedTicketId] = useState('');
  const [quantity, setQuantity] = useState(1);
  const [paymentMethod, setPaymentMethod] = useState('CreditCard');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [checkoutResult, setCheckoutResult] = useState(null);

  useEffect(() => {
    const loadTickets = async () => {
      try {
        setLoading(true);
        setError('');

        const response = await fetch(`${API_BASE_URL}/api/tickets`);
        if (!response.ok) {
          throw new Error('Failed to load tickets from API.');
        }

        const data = await response.json();
        setTickets(data);

        if (data.length > 0) {
          setSelectedTicketId(data[0].id);
        }
      } catch (e) {
        setError(e.message || 'Something went wrong while loading tickets.');
      } finally {
        setLoading(false);
      }
    };

    void loadTickets();
  }, []);

  const selectedTicket = useMemo(
    () => tickets.find((ticket) => ticket.id === selectedTicketId) ?? null,
    [tickets, selectedTicketId]
  );

  const total = selectedTicket ? selectedTicket.price * quantity : 0;

  const handleCheckout = async (event) => {
    event.preventDefault();
    if (!selectedTicket) {
      setError('Please choose a ticket first.');
      return;
    }

    try {
      setIsSubmitting(true);
      setError('');
      setCheckoutResult(null);

      const response = await fetch(`${API_BASE_URL}/api/checkout`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          ticketId: selectedTicket.id,
          quantity,
          paymentMethod,
        }),
      });

      const body = await response.json();
      if (!response.ok) {
        throw new Error(body.error || 'Checkout failed.');
      }

      setCheckoutResult(body);
    } catch (e) {
      setError(e.message || 'Checkout failed.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <main className="page">
      <header className="hero">
        <p className="hero-badge">E-Ticketing System</p>
        <h1>Book Your Ticket</h1>
        <p className="hero-text">
          Choose a ticket type, quantity, and payment method to complete your order in seconds.
        </p>
      </header>

      {error && <div className="alert error">{error}</div>}

      {loading ? (
        <div className="alert">Loading tickets...</div>
      ) : (
        <section className="layout">
          <section className="card">
            <h2>Available Tickets</h2>
            <div className="ticket-grid">
              {tickets.map((ticket) => (
                <button
                  key={ticket.id}
                  className={`ticket ${selectedTicketId === ticket.id ? 'active' : ''}`}
                  type="button"
                  onClick={() => setSelectedTicketId(ticket.id)}
                >
                  <div className="ticket-top">
                    <span className="ticket-code">{ticket.code}</span>
                    <span className="ticket-price">{ticket.price} AED</span>
                  </div>
                  <p className="ticket-name">{ticket.name}</p>
                  <p className="ticket-quota">Remaining: {ticket.quotaRemaining}</p>
                </button>
              ))}
            </div>
          </section>

          <section className="card">
            <h2>Checkout</h2>
            <form onSubmit={handleCheckout} className="checkout-form">
              <label>
                Quantity
                <input
                  type="number"
                  min="1"
                  value={quantity}
                  onChange={(e) => setQuantity(Number(e.target.value))}
                />
              </label>

              <label>
                Payment Method
                <select
                  value={paymentMethod}
                  onChange={(e) => setPaymentMethod(e.target.value)}
                >
                  <option value="CreditCard">Credit Card</option>
                  <option value="QR">QR Scan</option>
                </select>
              </label>

              <div className="total">
                <span>Total Amount</span>
                <strong>{total} AED</strong>
              </div>

              <button type="submit" disabled={isSubmitting} className="primary">
                {isSubmitting ? 'Processing...' : 'Confirm Checkout'}
              </button>
            </form>
          </section>
        </section>
      )}

      {checkoutResult && (
        <section className="card success">
          <h2>Payment Success</h2>
          <div className="result-grid">
            <p><span>Transaction ID:</span> {checkoutResult.transactionId}</p>
            <p><span>Order Number:</span> {checkoutResult.orderNumber}</p>
            <p><span>Reference:</span> {checkoutResult.paymentReference}</p>
            <p><span>Status:</span> {checkoutResult.status}</p>
            <p><span>Timestamp:</span> {new Date(checkoutResult.timestamp).toLocaleString()}</p>
          </div>
        </section>
      )}
    </main>
  );
}

export default App;

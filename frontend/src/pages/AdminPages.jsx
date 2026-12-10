import { useEffect, useState } from "react";
import { adminApi } from "../apis/adminApi";
import { freshcartApi } from "../apis/freshcartApi";
import { shopApi } from "../apis/shopApi";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";

function AdminPage({ title, eyebrow, children }) {
  return (
    <section className="section admin-page">
      <p className="eyebrow">{eyebrow || "PLATFORM CONTROL"}</p>
      <h1>{title}</h1>
      {children}
    </section>
  );
}

function DataPanel({ load, title, render }) {
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    load()
      .then((result) => setItems(result.data || []))
      .catch((exception) => setError(exception.message));
  }, [load]);

  return (
    <div className="management-panel">
      <h2>{title}</h2>
      {error && <p className="field__error">{error}</p>}
      {!error && !items.length && <p className="muted">No records found.</p>}
      {items.map((item) => render(item))}
    </div>
  );
}

export function AdminUsersPage() {
  return (
    <AdminPage title="Users">
      <DataPanel
        title="All users"
        load={adminApi.users}
        render={(user) => (
          <div className="user-row" key={user.id}>
            <div>
              <strong>{user.displayName}</strong>
              <small>{user.email}</small>
            </div>
            <span>{user.roles?.join(", ") || "Customer"}</span>
          </div>
        )}
      />
    </AdminPage>
  );
}

export function AdminRefundsPage() {
  return (
    <AdminQueuePage
      title="Refunds"
      load={adminApi.pendingRefunds}
      action={adminApi.settleRefund}
    />
  );
}

export function AdminDisputesPage() {
  return (
    <AdminQueuePage
      title="Disputes"
      load={adminApi.pendingDisputes}
      action={adminApi.resolveDispute}
    />
  );
}

export function AdminReviewsPage() {
  return (
    <AdminQueuePage
      title="Review reports"
      load={adminApi.pendingReviewReports}
      action={adminApi.resolveReviewReport}
    />
  );
}

function AdminQueuePage({ title, load, action }) {
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    load()
      .then((result) => setItems(result.data || []))
      .catch((exception) => setError(exception.message));
  }, [load]);

  const resolve = async (item) => {
    try {
      await action(item.id, {
        status: 2,
        resolution: "Resolved by administrator",
      });
      setItems((current) => current.filter((entry) => entry.id !== item.id));
    } catch (exception) {
      setError(exception.message);
    }
  };

  return (
    <AdminPage title={title}>
      <div className="management-panel">
        {error && <p className="field__error">{error}</p>}
        {!error && !items.length && (
          <p className="muted">No pending records found.</p>
        )}
        {items.map((item) => (
          <div className="user-row" key={item.id}>
            <div>
              <strong>
                {item.reason || item.message || `Record ${item.id}`}
              </strong>
              <small>
                {item.createdOn && new Date(item.createdOn).toLocaleString()}
              </small>
            </div>
            <Button onClick={() => resolve(item)}>Resolve</Button>
          </div>
        ))}
      </div>
    </AdminPage>
  );
}

export function AdminProductsPage() {
  const [products, setProducts] = useState([]);
  const [error, setError] = useState("");
  const [editing, setEditing] = useState(null);

  const load = () =>
    freshcartApi
      .listProducts()
      .then((result) => setProducts(result.data || []))
      .catch((exception) => setError(exception.message));
  useEffect(() => {
    load();
  }, []);

  const save = async (event) => {
    event.preventDefault();
    try {
      const body = {
        ...editing,
        unitQuantity: Number(editing.unitQuantity),
        unitPrice: Number(editing.unitPrice),
      };
      if (editing.id) await freshcartApi.updateProduct(editing.id, body);
      else await freshcartApi.createProduct(body);
      setEditing(null);
      load();
    } catch (exception) {
      setError(exception.message);
    }
  };

  const remove = async (id) => {
    if (!window.confirm("Delete this product?")) return;
    try {
      await freshcartApi.deleteProduct(id);
      load();
    } catch (exception) {
      setError(exception.message);
    }
  };

  return (
    <AdminPage title="Products">
      <Button
        onClick={() =>
          setEditing({
            name: "",
            description: "",
            sku: "",
            unitName: "kg",
            unitQuantity: 1,
            unitPrice: 0,
            currencyCode: "INR",
          })
        }
      >
        Add product
      </Button>
      {error && <p className="field__error">{error}</p>}
      {editing && (
        <form className="form-card" onSubmit={save}>
          <h2>{editing.id ? "Edit product" : "Add product"}</h2>
          <input
            className="input"
            required
            placeholder="Name"
            value={editing.name}
            onChange={(event) =>
              setEditing({ ...editing, name: event.target.value })
            }
          />
          <textarea
            className="textarea"
            placeholder="Description"
            value={editing.description || ""}
            onChange={(event) =>
              setEditing({ ...editing, description: event.target.value })
            }
          />
          <input
            className="input"
            required
            placeholder="SKU"
            value={editing.sku}
            onChange={(event) =>
              setEditing({ ...editing, sku: event.target.value })
            }
          />
          <div className="form-grid">
            <input
              className="input"
              required
              placeholder="Unit name"
              value={editing.unitName}
              onChange={(event) =>
                setEditing({ ...editing, unitName: event.target.value })
              }
            />
            <input
              className="input"
              type="number"
              placeholder="Quantity"
              value={editing.unitQuantity}
              onChange={(event) =>
                setEditing({ ...editing, unitQuantity: event.target.value })
              }
            />
            <input
              className="input"
              type="number"
              placeholder="Price"
              value={editing.unitPrice}
              onChange={(event) =>
                setEditing({ ...editing, unitPrice: event.target.value })
              }
            />
            <input
              className="input"
              placeholder="Currency"
              value={editing.currencyCode}
              onChange={(event) =>
                setEditing({ ...editing, currencyCode: event.target.value })
              }
            />
          </div>
          <Button type="submit">Save</Button>
          <button
            type="button"
            className="text-button"
            onClick={() => setEditing(null)}
          >
            Cancel
          </button>
        </form>
      )}
      <div className="management-panel">
        <h2>Catalog products</h2>
        {products.map((product) => (
          <div className="user-row" key={product.id}>
            <div>
              <strong>{product.name}</strong>
              <small>
                {product.sku} · {product.shopName || "Shop not assigned"}
              </small>
            </div>
            <span>
              ₹{Number(product.unitPrice || product.price || 0).toFixed(2)}
            </span>
            <button className="text-button" onClick={() => setEditing(product)}>
              Edit
            </button>
            <button className="text-button" onClick={() => remove(product.id)}>
              Delete
            </button>
          </div>
        ))}
        {!products.length && <p className="muted">No products found.</p>}
      </div>
    </AdminPage>
  );
}

export function AdminInventoryPage() {
  return (
    <AdminPage title="Inventory">
      <DataPanel
        title="Shop inventory"
        load={() =>
          shopApi
            .mine()
            .then((result) =>
              result.data?.[0]
                ? shopApi.inventory(result.data[0].id)
                : { data: [] },
            )
        }
        render={(item) => (
          <div className="user-row" key={item.id}>
            <div>
              <strong>{item.productName || item.variantName}</strong>
              <small>{item.shopName || "Inventory item"}</small>
            </div>
            <span>{item.quantityOnHand ?? item.quantity ?? 0} available</span>
          </div>
        )}
      />
    </AdminPage>
  );
}

export function AdminReportsPage() {
  const [report, setReport] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const to = new Date().toISOString().slice(0, 10);
    const from = new Date(Date.now() - 30 * 86400000)
      .toISOString()
      .slice(0, 10);
    adminApi
      .platformSales(from, to)
      .then((result) => setReport(result.data))
      .catch((exception) => setError(exception.message));
  }, []);

  return (
    <AdminPage title="Reports">
      <div className="stats-row">
        <Card>
          <strong>₹{Number(report?.grossTotal || 0).toFixed(2)}</strong>
          <span>Gross sales</span>
        </Card>
        <Card>
          <strong>{report?.orderCount || 0}</strong>
          <span>Orders</span>
        </Card>
        <Card>
          <strong>₹{Number(report?.subtotal || 0).toFixed(2)}</strong>
          <span>Subtotal</span>
        </Card>
      </div>
      {error && <p className="field__error">{error}</p>}
    </AdminPage>
  );
}

import { useEffect, useState } from "react";
import { useParams } from "react-router-dom"
import { useNavigate } from "react-router-dom";
import './Menu.css'

type Order = {
  orderId: number
  tableId: number
  orderItems: OrderItem[];
}

type Category = {
  categoryId: number
  categoryName: string 
}

const OrderItemStatuses = [
  "Pending",
  "Preparing",
  "Ready",
  "Served"
];

type OrderItem = {
  orderItemId: number;
  orderId: number;
  menuItemId: number;
  quantity: number;
  unitPrice: number;
  menuItemName: string
  orderItemStatus: number
}

type MenuItem = {
  menuItemId: number
  menuItemName: string
  description: string
  stockQuantity: number
  unitPrice: number
  availableStock: number
}

type Payment = {
  orderId: number;
  total: number;
}

function Menu() {
  const { tableId } = useParams();
  const [order, setOrder] = useState<Order | null>(null);
  const [category, setCategory] = useState<Category[]>([]);
  const [selectedCategory, setSelectedCategory] = useState<number | null>(null);
  const [menuItems, setMenuItems] = useState<MenuItem[]>([]);
  const [orderError, setOrderError] = useState("")
  const [categoryError, setCategoryError] = useState("")
  const [showKitchenConfirmation, setShowKitchenConfirmation] = useState(false);
  const [orderSuccess, setOrderSuccess] = useState("");
  const [payment, setPayment] = useState<Payment | null>(null);
  const [sendingOrder, setSendingOrder] = useState(false);

  const navigate = useNavigate();

  const orderTotal = order?.orderItems.reduce(
    (total, item) => total + item.quantity * item.unitPrice,
    0
  ) ?? 0;

  const pendingItems = order?.orderItems.filter(
  item => item.orderItemStatus === 0
  ) ?? [];

  const canPay = order !== null &&
  order.orderItems.length > 0 &&
  order.orderItems.every(item => item.orderItemStatus === 3);

  useEffect(() => {
    const getOrder = async () => {
      setOrderError("")
      const token = localStorage.getItem("token")
      try
      {
        const response = await fetch(`http://localhost:5056/api/orders/table/${tableId}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setOrderError("Unable to get order for table.")
          return
        }

        const data = await response.json()

        setOrder(data)
      }
      catch
      {
        setOrderError("Unable to connect to server.")
      }
    }

    getOrder()

    const intervalId = setInterval(getOrder, 5000)

    return () => clearInterval(intervalId)
  }, [tableId])

  useEffect(() => {
    const getCategories = async () => {
      setCategoryError("")
      const token = localStorage.getItem("token")
      try
      {
        const response = await fetch(`http://localhost:5056/api/menu/categories`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setCategoryError("Unable to get categories")
          return
        }

        const data = await response.json()

        setCategory(data)
      }
      catch
      {
        setCategoryError("Unable to connect to server.")
      }
    }

    getCategories()
  }, [])

  const getMenuItemsByCategory = async (categoryId: number) => {
    setCategoryError("")
    const token = localStorage.getItem("token")
    try
    {
      const response = await fetch(`http://localhost:5056/api/menu/categories/${categoryId}/items`, {
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

      if(!response.ok)
      {
        setCategoryError("Unable to get menu items for category.")
        return
      }

      const data = await response.json()

      setMenuItems(data)
      setSelectedCategory(categoryId);
    }
    catch 
    {
      setCategoryError("Unable to connect to server.")
    }
  }

  const addItemToOrder = async (orderId: number, menuItemId: number) => {
    setOrderSuccess("");
    setOrderError("");
    const token = localStorage.getItem("token")
    try
    {
      const response = await fetch(`http://localhost:5056/api/orders/${orderId}/items/${menuItemId}`,
        {
          method: 'POST',
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

      if(!response.ok)
      {
        setOrderError("Unable to add item to order.")
        return
      }

      const data = await response.json()

      setOrder(data)
    }
    catch
    {
      setOrderError("Unable to connect to server.")
    }
  }

  const sendOrderToKitchen = async (orderId: number) => {
  setOrderError("");
  setOrderSuccess("");
  setSendingOrder(true);
  const token = localStorage.getItem("token")
  try {
    const response = await fetch(
      `http://localhost:5056/api/orders/${orderId}/send-to-kitchen`,
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

    if (!response.ok) {
      setOrderError("Unable to send order to kitchen.");
      return;
    }

    const data = await response.json();

    setOrder(data);
    setShowKitchenConfirmation(false);

    setOrderSuccess("Order successfully sent to the kitchen!");
  }
  catch 
  {
    setOrderError("Unable to connect to server.");
  }
  finally 
  {
  setSendingOrder(false);
  }
}

const markItemAsServed = async (orderItemId: number) => {
  setOrderError("");
  const token = localStorage.getItem("token")
  try {
    const response = await fetch(
      `http://localhost:5056/api/orders/order-items/${orderItemId}/served`,
      {
        method: "PUT",
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    );

    if (!response.ok) {
      setOrderError("Unable to mark item as served.");
      return;
    }

    const updatedItem = await response.json();

    setOrder(currentOrder => {
      if (!currentOrder) return currentOrder;

      return {
        ...currentOrder,
        orderItems: currentOrder.orderItems.map(item =>
          item.orderItemId === orderItemId ? updatedItem : item
        )
      };
    });
  }
  catch {
    setOrderError("Unable to connect to server.");
  }
}

const completeOrder = async (orderId: number) => {
  setOrderError("");
  const token = localStorage.getItem("token")
  try {
    const response = await fetch(
      `http://localhost:5056/api/orders/${orderId}/complete`,
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

    if (!response.ok) {
      const error = await response.json();
      setOrderError(error.detail ?? "Unable to complete payment.");
      return;
    }

    const data: Payment = await response.json();

    setPayment(data);
  }
  catch 
  {
    setOrderError("Unable to connect to server.");
  }
}

  if (payment) {
  return (
    <div className="payment-success">
      <h1>Payment Successful!</h1>
      <h2>Order #{payment.orderId}</h2>
      <p>Total Paid: {payment.total.toFixed(2)}</p>
      <h3>Thank you for dining with us!</h3>

      <button onClick={() => navigate("/floor-plan")}>
        Return to Floor Plan
      </button>
    </div>
  );
}
  return (
    <div className="menu-page">

      <div className="menu-content">
        <h1 className="menu-heading">Menu</h1>
        <p className="table-heading">Table {tableId}</p>
        {orderError && <p>{orderError}</p>}
        {orderSuccess && <p className="success-message">{orderSuccess}</p>}
        {categoryError && <p>{categoryError}</p>}

        {selectedCategory === null ? (
          <div className="category-list">
            {category.map(item => (
              <button
                key={item.categoryId}
                onClick={() => getMenuItemsByCategory(item.categoryId)}
              >
                {item.categoryName}
              </button>
            ))}
          </div>
        ) : (
          <div className="menu-items-list">
            <button 
              className="back-to-category"
              onClick={() => setSelectedCategory(null)}
            >
              Back to Categories
            </button>
            
            {menuItems.map(item => (
              <div className="menu-item" key={item.menuItemId}>
                <h3>{item.menuItemName}</h3>
                <p>{item.description}</p>
                <p className="menu-item-price">
                  {item.unitPrice.toFixed(2)}
                </p>
                {item.availableStock <= 0 ? (
                  <button 
                    className="out-of-stock-button" 
                    disabled
                  >
                    Out of Stock
                  </button>
                ) : (
                <button
                  className="add-to-order-button"
                  onClick={() => {
                    if (order) {
                      addItemToOrder(order.orderId, item.menuItemId);
                    }
                  }}
                >
                  Add to Order
                </button>
                )}
              </div>
            ))}
          </div>
        )}
      </div>
        
        <div className="order-container">
          {order && (
            <>
              <h2>Order #{order.orderId}</h2>
              <p>Table {order.tableId}</p>

              <div className="order-items">
                {order.orderItems.map(item => (
                  <div className="order-item" key={item.orderItemId}>
                    <div>
                      <strong>{item.menuItemName}</strong>
                      <p>Quantity: {item.quantity}</p>
                      <p>Status: {OrderItemStatuses[item.orderItemStatus]}</p>
                      {item.orderItemStatus === 2 && (
                        <button
                          className="mark-as-served-button"
                          onClick={() => markItemAsServed(item.orderItemId)}
                        >
                          Mark as Served
                        </button>
                      )}
                    </div>
                    
                    <span>
                      {(item.quantity * item.unitPrice).toFixed(2)}
                    </span>
                    
                  </div>
                ))}
            </div>

            <div className="order-total">
              <strong>Total</strong>
              <strong>{orderTotal.toFixed(2)}</strong>
            </div>

            {canPay && (
              <button 
                className="pay-button"
                onClick={() => {
                  if(order) {
                    completeOrder(order.orderId)
                  }
                }}
              >
                Pay
              </button>
            )}

            {pendingItems.length > 0 && (
              <button
                className="send-to-kitchen-button"
                onClick={() => setShowKitchenConfirmation(true)}
              >
                Send to Kitchen
              </button>
            )}
          </>
        )}
      </div>
      {showKitchenConfirmation && (
        <div className="kitchen-confirmation">
          <div className="kitchen-confirmation-panel">
            <h2>Send to Kitchen?</h2>

            <p>Are you sure you want to send these items?</p>

            {pendingItems.map(item => (
              <div key={item.orderItemId}>
                <strong>{item.menuItemName}</strong>
                <p>Quantity: {item.quantity}</p>
              </div>
            ))}

            <button 
              className="cancel-kitchen-button"
              disabled={sendingOrder}
              onClick={() => setShowKitchenConfirmation(false)}
            >
              Cancel
            </button>

            <button
              className="confirm-kitchen-button"
              disabled={sendingOrder}
              onClick={() => {
                if (order) {
                  sendOrderToKitchen(order.orderId);
                }
              }}
            >
              {sendingOrder ? "Sending..." : "Confirm & Send"}
            </button>
          </div>
        </div>
      )}
    </div>
  )
}

export default Menu
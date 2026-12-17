import { useEffect, useState } from "react"
import * as signalR from "@microsoft/signalr"
import './Bar.css'

type BarOrder = {
  orderId: number
  tableId: number
  orderItems: OrderItem[];
}

type OrderItem = {
  orderItemId: number
  orderId: number
  menuItemId: number
  menuItemName: string
  quantity: number
  unitPrice: number
  orderItemStatus: number
}

const OrderItemStatuses = [
  "Pending",
  "Preparing",
  "Ready",
  "Served"
];

function Bar() {

  const [barOrders, setBarOrders] = useState<BarOrder[]>([])
  const [orderError, setOrderError] = useState("")
  const [updatingItemId, setUpdatingItemId] = useState<number | null>(null)

  useEffect(() => {
    const getDrinkOrders = async () => {
      setOrderError("")
      const token = localStorage.getItem("token")
      try
      {
        const response = await fetch(`http://localhost:5056/api/bar/drinks/preparing`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setOrderError("Unable to get orders.")
          return
        }

        const data = await response.json()

        setBarOrders(data)
      }
      catch
      {
        setOrderError("Unable to connect to the server.")
      }
    }

    getDrinkOrders()

    const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5056/hubs/restaurant", {
      accessTokenFactory: () => localStorage.getItem("token") ?? ""
    })
    .withAutomaticReconnect()
    .build()

    connection.on("DrinksUpdated", () => {
      getDrinkOrders()
    })

    connection.onreconnected(async () => {
      await connection.invoke("JoinBar")
    })

    connection.start()
    .then(() => connection.invoke("JoinBar"))
    .catch(error => console.error("SignalR connection error:", error))

    return () => {
      connection.stop()
    }
  }, [])

  const markItemReady = async (orderItemId: number) => {
    setUpdatingItemId(orderItemId)
    const token = localStorage.getItem("token")
    try
    {
      const response = await fetch(`http://localhost:5056/api/bar/order-items/${orderItemId}/ready`,
        {
          method: "PUT",
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

      if(!response.ok)
      {
        setOrderError("Unable to mark order item as ready.")
        return
      }

      setBarOrders(currentOrders =>
        currentOrders
          .map(order => ({
            ...order,
            orderItems: order.orderItems.filter(
              item => item.orderItemId !== orderItemId
            )
          }))
          .filter(order => order.orderItems.length > 0)
      )
    }
    catch 
    {
      setOrderError("Unable to connect to server.")
    }
    finally
    {
      setUpdatingItemId(null)
    }
  }
  return (
    <div className="bar-page">
      {orderError && <p>{orderError}</p>}

      {barOrders.length === 0 && <p>No drink orders currently.</p>}
      
      {barOrders.map(order => (
        <div className="bar-order-card" key={order.orderId}>
          <div className="bar-order-header">
          <h2>Order {order.orderId}</h2>
          <p>Table {order.tableId}</p>
        </div>
          
          {order.orderItems.map(item => (
            <div className="bar-order-item" key={item.orderItemId}>
              <strong>{item.menuItemName}</strong>
              <span>Quantity: {item.quantity}</span>
              <span>{OrderItemStatuses[item.orderItemStatus]}</span>
              <button 
                disabled={updatingItemId === item.orderItemId}
                onClick={() => markItemReady(item.orderItemId)}
              >
                {updatingItemId === item.orderItemId ? "Updating..." : "Mark Ready"}
              </button>
            </div>
          ))}
        </div>
      ))}
    </div>
  )
}

export default Bar
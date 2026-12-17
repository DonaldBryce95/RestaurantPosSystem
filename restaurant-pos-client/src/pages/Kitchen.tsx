import { useState, useEffect } from "react"
import * as signalR from "@microsoft/signalr"
import './Kitchen.css'

type KitchenOrder = {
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


function Kitchen() {
  const [kitchenOrders, setKitchenOrders] = useState<KitchenOrder[]>([])
  const [orderError, setOrderError] = useState("")
  const [updatingItemId, setUpdatingItemId] = useState<number | null>(null)

  useEffect(() => {
    const getOrders = async () => {
      setOrderError("")
      const token = localStorage.getItem("token")
      try
      {
        const response = await fetch(`http://localhost:5056/api/kitchen/order-items/preparing`, {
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

        setKitchenOrders(data)
      }
      catch
      {
        setOrderError("Unable to connect to server.")
      }
    }
    getOrders()

     const connection = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5056/hubs/restaurant", {
        accessTokenFactory: () => localStorage.getItem("token") ?? ""
      })
      .withAutomaticReconnect()
      .build()

      connection.onreconnected(async () => {
        await connection.invoke("JoinKitchen")
      })
  
      connection.on("FoodUpdated", () => {
        getOrders()
      })
  
      connection.start()
      .then(() => connection.invoke("JoinKitchen"))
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
      const response = await fetch(`http://localhost:5056/api/kitchen/order-items/${orderItemId}/ready`,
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

      setKitchenOrders(currentOrders =>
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
    <div className="kitchen-page">
      {orderError && <p>{orderError}</p>}
      
      {kitchenOrders.length === 0 && (
        <p>No food orders currently.</p>
      )}
      {kitchenOrders.map(order => (
        <div className="kitchen-order-card" key={order.orderId}>
          <div className="kitchen-order-header">
          <h2>Order {order.orderId}</h2>
          <p>Table {order.tableId}</p>
        </div>
          
          {order.orderItems.map(item => (
            <div className="kitchen-order-item" key={item.orderItemId}>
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

export default Kitchen
import { useEffect, useState } from "react"
import './AdminMenuItems.css'
import { useNavigate } from "react-router-dom"

type InventoryItem = {
  inventoryItemId: number
  menuItemId: number
  stockQuantity: number
  menuItemName: string
  description: string
  unitPrice: number 
}

function AdminMenuItems() {
  const [inventoryItems, setInventoryItems] = useState<InventoryItem[]>([])
  const [inventoryItemError, setInventoryItemError] = useState("")

  const navigate = useNavigate()

  useEffect(() => {
    const getInventoryItems = async () => {
      setInventoryItemError("")
      const token = localStorage.getItem("token")
      try
      {
        const response = await fetch(`http://localhost:5056/api/admin/inventoryItems`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setInventoryItemError("Unable to get menu items.")
          return
        }

        const data = await response.json()

        setInventoryItems(data)
      }
      catch 
      {
        setInventoryItemError("Unable to connect to the server.")
      }
    }

    getInventoryItems()
  }, [])

  const handleDelete = async (inventoryitemId: number ) => {
    setInventoryItemError("")
    const token = localStorage.getItem("token")
    try 
    {
      const response = await fetch(`http://localhost:5056/api/admin/inventoryItems/${inventoryitemId}`, 
        {
          method: "DELETE",
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
      )

      if (!response.ok) {
        setInventoryItemError("Unable to delete menu item.")
        return
      }

      setInventoryItems(prev =>
        prev.filter(item => item.inventoryItemId !== inventoryitemId)
      )
    }
    catch 
    {
      setInventoryItemError("Unable to connect to server.")
    }
  }
  return (
    <div className="admin-menuitems-page">
      {inventoryItemError && <p>{inventoryItemError}</p>}
      <div className="admin-menuitems-header">
        <h1>Menu Items</h1>

        <button onClick={() => navigate("/admin-menuitems/add")}>
          + Add Menu Item
        </button>
      </div>
      <table>
        <thead>
          <tr>
            <th>Menu Item</th>
            <th>Description</th>
            <th>Price</th>
            <th>Stock</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {inventoryItems.map(item => (
            <tr key={item.inventoryItemId}>
              <td>{item.menuItemName}</td>
              <td>{item.description}</td>
              <td>{item.unitPrice.toFixed(2)}</td>
              <td>{item.stockQuantity}</td>
              <td>
                <button onClick={() => navigate(`/admin-menuitems/edit/${item.inventoryItemId}`)}>
                  Edit
                </button>
                <button onClick={() => handleDelete(item.inventoryItemId)}>
                  Delete
                </button>
              </td>
            </tr>
          ))}
        </tbody>
    </table>
    </div>
  )
}

export default AdminMenuItems